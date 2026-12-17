using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public sealed partial class Sketchbook
    {
        public LotChange AcceptLotFrontage(long lotId, LotFrontage candidate, long revision, out LotDiagnostic diagnostic)
        {
            diagnostic = new LotDiagnostic(LotRefusal.StaleFrontage, lotId);
            if (revision != Revision || !Lots.TryGet(lotId, out var lot)) return null;
            var assessment = Lots.Assessment(lotId);
            bool exists = false;
            foreach (var current in assessment.Candidates)
                if (current.EdgeIndex == candidate.EdgeIndex && current.Start == candidate.Start &&
                    current.End == candidate.End && current.RoadId == candidate.RoadId)
                { exists = true; break; }
            if (!exists) return null;

            var network = new LotNetworkGeometry(roads, Layout);
            var ring = lot.Boundary.Vertices;
            int edge = candidate.EdgeIndex;
            var origin = ring[edge];
            var direction = (ring[(edge + 1) % ring.Count] - origin) * (1 / lot.Boundary.EdgeLength(edge));
            var contact = network.ContactIntervals(candidate.RoadId, origin, direction, candidate.Start, candidate.End);
            if (contact.Count != 1 || contact[0].Start != candidate.Start || contact[0].End != candidate.End ||
                candidate.End - candidate.Start < LotNetworkGeometry.MinimumFrontage)
            {
                diagnostic = new LotDiagnostic(LotRefusal.InvalidFrontage, lotId, candidate.RoadId);
                return null;
            }

            var references = new List<AssessedFrontage>();
            double unassigned = candidate.Start;
            foreach (var existing in assessment.Frontages)
            {
                var reference = existing.Reference;
                double from = Math.Max(candidate.Start, reference.Start);
                double to = Math.Min(candidate.End, reference.End);
                if (reference.EdgeIndex != edge || from >= to)
                { references.Add(existing); continue; }

                AddNew(unassigned, from);
                unassigned = to;
                var bindings = new List<FrontageSupport> { Binding(from, to) };
                foreach (var span in existing.Lineage)
                {
                    if (span.Start < from)
                        bindings.Add(new FrontageSupport(span.Start, Math.Min(span.End, from), span.RoadId,
                            ambiguous: span.Ambiguous));
                    if (span.End > to)
                        bindings.Add(new FrontageSupport(Math.Max(span.Start, to), span.End, span.RoadId,
                            ambiguous: span.Ambiguous));
                }
                references.Add(new AssessedFrontage(reference, FrontageBindings.Normalize(bindings),
                    Array.Empty<FrontageSupport>()));
            }
            AddNew(unassigned, candidate.End);
            references.Sort((a,b) => a.Reference.EdgeIndex == b.Reference.EdgeIndex ?
                a.Reference.Start.CompareTo(b.Reference.Start) : a.Reference.EdgeIndex.CompareTo(b.Reference.EdgeIndex));
            var sameLot = new[] { lot };
            return AssessLots(LotChangeKind.AcceptFrontage, sameLot, sameLot, Lots.NextLotId, out diagnostic,
                network: network, approved: references);

            FrontageSupport Binding(double start, double end) => new FrontageSupport(start, end, candidate.RoadId);
            void AddNew(double start, double end)
            {
                if (start >= end) return;
                var reference = new LotFrontage(edge, start, end, candidate.RoadId);
                references.Add(new AssessedFrontage(reference, Array.AsReadOnly(new[] { Binding(start, end) }),
                    Array.Empty<FrontageSupport>()));
            }
        }
    }
}

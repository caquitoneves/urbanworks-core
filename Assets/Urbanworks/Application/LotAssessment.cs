using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public enum LotAssessmentState { NoValidFrontage, Valid, ValidWithLostFrontages, Pending, Inconclusive, Invalid }

    public readonly struct LotFrontage
    {
        public int EdgeIndex { get; }
        public double Start { get; }
        public double End { get; }
        public long RoadId { get; }

        public LotFrontage(int edgeIndex, double start, double end, long roadId)
        {
            EdgeIndex = edgeIndex;
            Start = start + 0.0;
            End = end + 0.0;
            RoadId = roadId;
        }
    }

    public readonly struct FrontageSupport
    {
        public double Start { get; }
        public double End { get; }
        public long RoadId { get; }
        public bool HasContact { get; }
        public bool Ambiguous { get; }

        internal FrontageSupport(double start, double end, long roadId, bool contact = false, bool ambiguous = false)
        {
            Start = start + 0.0;
            End = end + 0.0;
            RoadId = roadId;
            HasContact = contact;
            Ambiguous = ambiguous;
        }
    }

    public sealed class AssessedFrontage
    {
        public LotFrontage Reference { get; }
        // The lineage spans are session references. The support spans include measured contact.
        public IReadOnlyList<FrontageSupport> Lineage { get; }
        public IReadOnlyList<FrontageSupport> Supports { get; }

        internal AssessedFrontage(LotFrontage reference, IReadOnlyList<FrontageSupport> lineage,
            IReadOnlyList<FrontageSupport> supports)
        {
            Reference = reference;
            Lineage = lineage;
            Supports = supports;
        }
    }

    public sealed class LotAssessment
    {
        public long LotId { get; }
        public LotAssessmentState State { get; }
        public double IntrusionArea { get; }
        public Point? IntrusionLocation { get; }
        public IReadOnlyList<AssessedFrontage> Frontages { get; }
        public IReadOnlyList<LotFrontage> Candidates { get; }
        public double ConfirmedFrontageLength { get; }
        // These IDs, the reference spans above, the canonical boundary, terrain and
        // the rules/algorithm version form the semantic dependencies. Revision is
        // intentionally not a dependency of an untouched assessment.
        public IReadOnlyList<long> Roads { get; }
        public IReadOnlyList<long> Junctions { get; }
        public SetbackRules Setbacks { get; }
        public IReadOnlyList<LotEdgeKind> EdgeKinds { get; }
        // A null region means no eligible frontage assessment. An empty region
        // means the area was calculated and the setbacks consume the lot.
        public PlanarRegion BuildableRegion { get; }
        public int RuleVersion => 1;
        public int AlgorithmVersion => 2;

        internal LotAssessment(long id, LotAssessmentState state, double area, Point? location,
            List<AssessedFrontage> frontages, List<LotFrontage> candidates, long[] roads, long[] junctions,
            SetbackRules setbacks, LotEdgeKind[] edges, PlanarRegion buildable)
        {
            LotId = id;
            State = state;
            IntrusionArea = area;
            IntrusionLocation = location;
            Frontages = frontages.AsReadOnly();
            Candidates = candidates.AsReadOnly();
            foreach (var frontage in frontages)
                foreach (var support in frontage.Supports)
                    if (support.HasContact && !support.Ambiguous)
                        ConfirmedFrontageLength += support.End - support.Start;
            Roads = Array.AsReadOnly(roads);
            Junctions = Array.AsReadOnly(junctions);
            Setbacks = setbacks;
            EdgeKinds = Array.AsReadOnly(edges);
            BuildableRegion = buildable;
        }
    }

    public sealed class LotAssessmentChange
    {
        public long LotId => (After ?? Before).LotId;
        public LotAssessment Before { get; }
        public LotAssessment After { get; }

        internal LotAssessmentChange(LotAssessment before, LotAssessment after)
        {
            Before = before;
            After = after;
        }
    }
}

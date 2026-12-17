using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public interface ILotCandidates
    {
        IReadOnlyList<long> Find(NetworkDelta delta);
    }

    // Candidate discovery only. All geometry and frontage verdicts come from the revalidator.
    internal sealed class LotCandidates : ILotCandidates
    {
        private readonly SortedDictionary<long, NetworkEnvelope> bounds = new SortedDictionary<long, NetworkEnvelope>();
        private readonly Dictionary<long, HashSet<long>> roads = new Dictionary<long, HashSet<long>>();
        private readonly Dictionary<long, HashSet<long>> junctions = new Dictionary<long, HashSet<long>>();

        internal void Update(long lotId, LotPolygon boundary,
            IReadOnlyList<long> oldRoads, IReadOnlyList<long> oldJunctions,
            IReadOnlyList<long> newRoads, IReadOnlyList<long> newJunctions)
        {
            Remove(roads, oldRoads);
            Remove(junctions, oldJunctions);
            if (boundary == null)
            {
                bounds.Remove(lotId);
                return;
            }
            bounds[lotId] = LotNetworkGeometry.Bounds(boundary);
            Add(roads, newRoads);
            Add(junctions, newJunctions);

            void Remove(Dictionary<long, HashSet<long>> index, IReadOnlyList<long> keys)
            {
                foreach (long key in keys)
                    if (index.TryGetValue(key, out var lots))
                    {
                        lots.Remove(lotId);
                        if (lots.Count == 0) index.Remove(key);
                    }
            }

            void Add(Dictionary<long, HashSet<long>> index, IReadOnlyList<long> keys)
            {
                foreach (long key in keys)
                {
                    if (!index.TryGetValue(key, out var lots)) index.Add(key, lots = new HashSet<long>());
                    lots.Add(lotId);
                }
            }
        }

        public IReadOnlyList<long> Find(NetworkDelta delta)
        {
            if (delta == null) throw new ArgumentNullException(nameof(delta));
            var result = new SortedSet<long>();
            foreach (var road in delta.Before) Include(roads, road.Id);
            foreach (var road in delta.After) Include(roads, road.Id);
            foreach (var road in delta.Removed) Include(roads, road.Id);
            foreach (long id in delta.ChangedJunctions) Include(junctions, id);
            foreach (var lot in bounds)
                foreach (var dirty in delta.DirtyRegion)
                    if (lot.Value.Intersects(dirty))
                    {
                        result.Add(lot.Key);
                        break;
                    }
            return new List<long>(result).AsReadOnly();

            void Include(Dictionary<long, HashSet<long>> index, long key)
            {
                if (index.TryGetValue(key, out var lots)) result.UnionWith(lots);
            }
        }
    }
}

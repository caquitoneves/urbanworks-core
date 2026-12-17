using System;

namespace Urbanworks.Domain
{
    // Natural ground of the world (ADR 0002 and its revision of 16/12/2026). Heights are metres,
    // queried in plan (X, Z). Design grades of roads are element data: they are never read from
    // or recomputed by the terrain. Quantities derived from relief are computed, never stored.
    public interface ITerrain
    {
        double HeightAt(Point p);
    }

    // Phase 1 terrain: a single horizontal plane. FlatTerrain.Zero is the implicit convention of
    // every network saved so far (ground at y = 0).
    public sealed class FlatTerrain : ITerrain
    {
        public static readonly FlatTerrain Zero=new FlatTerrain(0.0);

        public FlatTerrain(double height)
        {
            if(!Point.IsFinite(height))throw new ArgumentOutOfRangeException(nameof(height));
            Height=height;
        }

        public double Height {get;}
        public double HeightAt(Point p)=>Height;
    }
}

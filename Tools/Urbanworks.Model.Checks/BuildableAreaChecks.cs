using System;
using System.Globalization;
using System.Linq;
using Urbanworks.Domain;

static class BuildableAreaChecks
{
    static LotPolygon Polygon(params (double X, double Z)[] vertices)
    {
        Require(LotPolygon.TryCreate(vertices.Select(p => new Point(p.X, p.Z)).ToArray(),
            out var lot, out var fault, out _), fault.ToString());
        return lot;
    }

    static void Require(bool passed, string message)
    {
        if (!passed) throw new InvalidOperationException("U08.5 · " + message);
    }

    public static void Run()
    {
        var rectangle = Polygon((0, 0), (20, 0), (20, 20), (0, 20));
        var area = BuildableArea.Calculate(rectangle, [3, 1.5, 2, 1.5], out var chords);
        Require(chords == 0 && area.PartCount == 1 && PolygonOps.QuantizedArea(area) == 255,
            "front, two side setbacks and rear setback on a rectangle");
        var exact = BuildableArea.Calculate(rectangle, [0, 10, 0, 10], out _);
        var justPositive = BuildableArea.Calculate(rectangle, [0, 10, 0, 9.9999], out _);
        Require(exact.IsEmpty && PolygonOps.QuantizedArea(exact) == 0 &&
            PolygonOps.QuantizedArea(justPositive) == .002, "zero area versus one grid cell of width");

        var l = Polygon((0, 0), (20, 0), (20, 10), (10, 10), (10, 20), (0, 20));
        Corner(l, 2, 4, 240 - Math.PI * 83 / 35, 280, "unequal");
        Corner(l, 2, 2, 260 - Math.PI, 112, "equal");
        Corner(l, 0, 4, 260 - Math.PI * 52 / 35, 364, "zero");

        var neck = Polygon((0, 0), (10, 0), (10, 4), (18, 4), (18, 0), (28, 0),
            (28, 10), (18, 10), (18, 6), (10, 6), (10, 10), (0, 10));
        var separated = BuildableArea.Calculate(neck, Enumerable.Repeat(2.0, neck.Count).ToArray(), out _);
        Require(separated.PartCount == 2 && PolygonOps.QuantizedArea(separated) > 0,
            "setbacks can split a lot into two buildable parts");
        var island = Polygon((8, 8), (12, 8), (12, 12), (8, 12));
        var hole = PolygonOps.Difference(PlanarRegion.Of(rectangle), PlanarRegion.Of(island));
        Require(hole.PartCount == 1 && hole[0].HoleCount == 1 && PolygonOps.QuantizedArea(hole) == 384,
            "derived regions preserve holes and subtract their area");
    }

    static void Corner(LotPolygon lot, double incoming, double outgoing, double expected, int expectedChords, string name)
    {
        var region = BuildableArea.Calculate(lot, [0, 0, incoming, outgoing, 0, 0], out var chords);
        double measured = PolygonOps.QuantizedArea(region);
        Console.WriteLine(FormattableString.Invariant($"U08.5 corner {name}: {measured:F8} m²; analytic {expected:F8} m²; {chords} chords"));
        Require(Math.Abs(measured - expected) <= .005, $"reentrant corner {name} outside 0.005 m²");
        Require(chords == expectedChords, $"reentrant corner {name} sampling differs");
        var outline = region[0].Outer;
        if (incoming > 0 && outgoing > 0)
            Require(outline.Any(p => p.X == 10 && p.Z == 10 - incoming) &&
                outline.Any(p => p.X == 10 - outgoing && p.Z == 10),
                $"reentrant corner {name} shares quantized endpoints with both strips");
    }
}

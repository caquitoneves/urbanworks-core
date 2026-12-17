using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Urbanworks.Application;
using Urbanworks.Domain;

static class TerritorialChecks
{
    static int states;
    const string Profile = "local-mao-dupla";

    static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException("U08.4 · " + message);
    }

    static Dictionary<string,Band[]> Catalog() => new Dictionary<string, Band[]>
    {
        { Profile, new[]
            {
                new Band { kind = "Sidewalk", width = 2 },
                new Band { kind = "TravelLane", width = 8 },
                new Band { kind = "Sidewalk", width = 2 }
            }
        }
    };

    static Sketchbook City() => new Sketchbook(Catalog());

    static LotPolygon Lot(double x, double z, double right, double back)
    {
        Check(LotPolygon.TryCreate(new[] { new Point(x, z), new Point(right, z),
            new Point(right, back), new Point(x, back) }, out var result, out var fault, out _), fault.ToString());
        return result;
    }

    static Sketchbook.Change Road(Sketchbook book, Point start, Point end)
    {
        Check(Alignment.TryCreate(start, (start + end) * .5, end, 12, out var axis, out var error), error);
        var change = book.Propose(Profile, axis, out error);
        Check(change != null, error);
        return change;
    }

    internal static byte[] Bytes(LotAssessment assessment)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(assessment.LotId);
        writer.Write((int)assessment.State);
        writer.Write(assessment.IntrusionArea);
        writer.Write(assessment.IntrusionLocation.HasValue);
        if (assessment.IntrusionLocation.HasValue)
        {
            writer.Write(assessment.IntrusionLocation.Value.X);
            writer.Write(assessment.IntrusionLocation.Value.Z);
        }
        writer.Write(assessment.RuleVersion);
        writer.Write(assessment.AlgorithmVersion);
        writer.Write(assessment.Setbacks.Front);
        writer.Write(assessment.Setbacks.Side);
        writer.Write(assessment.Setbacks.Back);
        writer.Write(assessment.EdgeKinds.Count);
        foreach (var kind in assessment.EdgeKinds) writer.Write((int)kind);
        var region = assessment.BuildableRegion;
        writer.Write(region != null);
        if (region != null)
        {
            writer.Write(PolygonOps.QuantizedArea(region));
            writer.Write(region.PartCount);
            for (int i = 0; i < region.PartCount; i++)
            {
                Ring(region[i].Outer);
                writer.Write(region[i].HoleCount);
                for (int j = 0; j < region[i].HoleCount; j++) Ring(region[i].Hole(j));
            }
        }
        writer.Write(assessment.Roads.Count);
        foreach (long id in assessment.Roads) writer.Write(id);
        writer.Write(assessment.Junctions.Count);
        foreach (long id in assessment.Junctions) writer.Write(id);
        writer.Write(assessment.Frontages.Count);
        foreach (var frontage in assessment.Frontages)
        {
            Reference(frontage.Reference);
            Supports(frontage.Lineage);
            Supports(frontage.Supports);
        }
        writer.Write(assessment.Candidates.Count);
        foreach (var candidate in assessment.Candidates) Reference(candidate);
        writer.Flush();
        return stream.ToArray();

        void Ring(IReadOnlyList<Point> points)
        {
            writer.Write(points.Count);
            foreach (var point in points)
            {
                writer.Write(point.X);
                writer.Write(point.Z);
            }
        }

        void Reference(LotFrontage value)
        {
            writer.Write(value.EdgeIndex);
            writer.Write(value.Start);
            writer.Write(value.End);
            writer.Write(value.RoadId);
        }

        void Supports(IReadOnlyList<FrontageSupport> values)
        {
            writer.Write(values.Count);
            foreach (var value in values)
            {
                writer.Write(value.Start);
                writer.Write(value.End);
                writer.Write(value.RoadId);
                writer.Write(value.HasContact);
                writer.Write(value.Ambiguous);
            }
        }
    }

    static void Compare(Sketchbook book)
    {
        var reconstructed = book.RebuildLotAssessments();
        Check(reconstructed.Count == book.Lots.Count, "rebuild contains every lot");
        foreach (var assessment in reconstructed)
        {
            Check(Bytes(assessment).SequenceEqual(Bytes(book.Lots.Assessment(assessment.LotId))),
                $"incremental vs full rebuild, revision {book.Revision}, lot {assessment.LotId}");
            Check(assessment.IntrusionArea <= .5, "I4");
            states++;
        }
    }

    public static void Run()
    {
        states = 0;
        Frontages(false);
        Frontages(true);
        Veto();
        CornerAndAvenue();
        CompareEdits();
        Console.WriteLine($"U08.4 · {states} lot evaluations byte-identical to full rebuild, including Undo/Redo");
        Classification();
        MixedEdits();
    }

    static void Frontages(bool reversed)
    {
        var book = City();
        var a = new Point(0, 0);
        var b = new Point(120, 0);
        var road = Road(book, reversed ? b : a, reversed ? a : b);
        Check(book.Commit(road), "road");
        long source = road.After[0].Id;
        var create = book.CreateLot(Lot(20, 6, 100, 35), new[] { new LotFrontage(0, 0, 80, source) }, out var refusal);
        Check(book.Commit(create), refusal.Refusal.ToString());
        Check(book.Commit(book.CreateLot(Lot(400, 400, 440, 440), out _)), "distant lot");
        var distant = book.Lots.Assessment(2);
        var original = book.Lots.Assessment(1);
        Check(original.State == LotAssessmentState.Valid, "full contact");
        Check(original.EdgeKinds.SequenceEqual(new[] { LotEdgeKind.Front, LotEdgeKind.Side, LotEdgeKind.Back, LotEdgeKind.Side }),
            "front, neighbours and back on a single-front lot");
        var cut = book.Split(source, new Point(60, 0), out var error);
        Check(cut != null && cut.LotAssessments.Count == 1 &&
            book.Lots.Assessment(1) == original, $"split preview isolated: {error}");
        Check(book.Commit(cut), "split commit");
        var split = book.Lots.Assessment(1);
        var frontage = split.Frontages.Single();
        Check(frontage.Reference.Start == 0 && frontage.Reference.End == 80 && frontage.Reference.RoadId == source,
            "retain canonical reference through a seam");
        Check(frontage.Supports.Count == 2 && frontage.Supports.All(s => s.HasContact) &&
            frontage.Supports[0].End == frontage.Supports[1].Start, "two valid canonical spans");
        Check(ReferenceEquals(distant, book.Lots.Assessment(2)), "I3: distant assessment unchanged");
        Compare(book);
        var successor = cut.After.Single(r => r.Id != source).Id;
        Check(book.Commit(book.RemoveRoad(successor, out error)), error);
        var lost = book.Lots.Assessment(1);
        Check(lost.State == LotAssessmentState.ValidWithLostFrontages &&
            lost.Frontages.Single().Supports.Any(s => s.RoadId == successor && !s.HasContact),
            "remove a successor with a different ID");
        Check(lost.EdgeKinds.SequenceEqual(original.EdgeKinds) &&
            PolygonOps.QuantizedArea(lost.BuildableRegion) == PolygonOps.QuantizedArea(original.BuildableRegion),
            "a partially supported frontage keeps the full-edge setback");
        Compare(book);
        var removed = cut.After.Single(r => r.Id == successor);
        var replacement = Road(book, removed.Path.Start, removed.Path.End);
        Check(book.Commit(replacement), "unrelated replacement");
        Check(book.Lots.Assessment(1).Candidates.Any(c => c.RoadId == replacement.After[0].Id) &&
            book.Lots.Assessment(1).State == LotAssessmentState.ValidWithLostFrontages, "I6: candidate without inheritance");
        Compare(book);
        book.Undo();
        Check(Bytes(lost).SequenceEqual(Bytes(book.Lots.Assessment(1))), "restored lost state");
        Compare(book);
        book.Undo();
        Check(Bytes(split).SequenceEqual(Bytes(book.Lots.Assessment(1))), "restored split state");
        Compare(book);
        book.Redo();
        Compare(book);
        book.Redo();
        Compare(book);
    }

    static void Veto()
    {
        var book = City();
        var road = Road(book, new Point(0, 0), new Point(120, 0));
        Check(book.Commit(road), "veto fixture road");
        Check(book.CreateLot(Lot(20, 5.94, 30, 35), out var d) == null &&
            d.Refusal == LotRefusal.RoadIntrusion && d.Area > .5 && d.Location.HasValue, "creation veto above threshold");
        var boundary = book.CreateLot(Lot(20, 5.95, 30, 35), out d);
        Check(boundary != null && boundary.Assessments.Single().After.IntrusionArea == .5,
            "quantized equality at the veto limit is accepted");
        Check(book.Commit(book.CreateLot(Lot(20, 5.96, 30, 35), out d)), d.Refusal.ToString());
        Check(book.ReshapeLot(1, Lot(20, 5.94, 30, 35), out d) == null && d.Refusal == LotRefusal.RoadIntrusion,
            "reshape veto above threshold");
        Check(book.MoveLotVertex(1, 0, new Point(20, 5.92), out d) == null && d.Refusal == LotRefusal.RoadIntrusion,
            "vertex veto above threshold");
        Check(book.Commit(book.CreateLot(Lot(30, 5.96, 40, 35), out d)), d.Refusal.ToString());
        Check(book.MergeLots(new long[] { 1, 2 }, Lot(20, 5.96, 40, 35), out d) == null &&
            d.Refusal == LotRefusal.RoadIntrusion, "merged intrusion is measured as a whole");
        long revision = book.Revision;
        var bytes = book.Save();
        Check(book.MoveGroup(new[] { road.After[0].Id }, Array.Empty<long>(), new Point(0, .1), out _, out var diagnostic) == null &&
            diagnostic.HasValue && diagnostic.Value.Kind == SpatialDiagnosticKind.LotIntrusion &&
            diagnostic.Value.LotId == 1 && diagnostic.Value.Area > .5 &&
            revision == book.Revision && bytes.SequenceEqual(book.Save()), "road veto is ordered and atomic");
        Compare(book);
    }

    static void CompareEdits()
    {
        for (int seed = 1; seed <= 8; seed++)
        {
            var rng = new Random(seed);
            var book = City();
            var roads = new List<long>();
            for (int i = 0; i < 8; i++)
            {
                double z = i * 90;
                var change = Road(book, new Point(0, z), new Point(120, z));
                Check(book.Commit(change), "grid road");
                roads.Add(change.After[0].Id);
                for (int j = 0; j < 3; j++)
                {
                    var lot = Lot(5 + j * 35, z + 6.25, 30 + j * 35, z + 35);
                    Check(book.Commit(book.CreateLot(lot,
                        new[] { new LotFrontage(0, 0, 25, roads[i]) }, out var d)), d.Refusal.ToString());
                }
            }
            Compare(book);
            for (int step = 0; step < 60; step++)
            {
                switch (rng.Next(5))
                {
                    case 0: book.Undo(); break;
                    case 1: book.Redo(); break;
                    default:
                        long id = roads[rng.Next(roads.Count)];
                        var change = book.MoveGroup(new[] { id }, Array.Empty<long>(),
                            new Point(0, rng.Next(2) == 0 ? -.25 : .25), out _, out _);
                        if (change != null) Check(book.Commit(change), "commit random edit");
                        break;
                }
                Compare(book);
            }
        }
    }

    static void CornerAndAvenue()
    {
        var book = City();
        var avenue = Road(book, new Point(0, 0), new Point(220, 0));
        Check(book.Commit(avenue), "avenue");
        long id = avenue.After[0].Id;
        for (int i = 0; i < 3; i++)
        {
            double x = 24 + 66 * i;
            Check(book.Commit(book.CreateLot(Lot(x, 6, x + 29, 42),
                new[] { new LotFrontage(0, 0, 29, id) }, out var d)), d.Refusal.ToString());
        }
        var change = book.MoveGroup(new[] { id }, Array.Empty<long>(), new Point(0, -5), out var error, out _);
        Check(change != null && change.LotAssessments.Count == 3 &&
            change.LotAssessments.All(x => x.After.State == LotAssessmentState.NoValidFrontage &&
                x.After.BuildableRegion == null), error);
        Check(change.Delta.DirtyRegion.Max(x => x.Max.Z) >= 9.525,
            "dirty region includes the maximum applicable setback");
        Check(book.Commit(change), "avenue move");
        Compare(book);
        // The avenue is now too far for the dirty envelopes to touch the lots, but its
        // ID is still a reference. A second edit must find those lost frontages.
        var farther = book.MoveGroup(new[] { id }, Array.Empty<long>(), new Point(0, -2), out error, out _);
        Check(farther != null && farther.LotAssessments.Count == 3, "reverse index while all frontages are outside the dirty region");
        book.Undo();
        Compare(book);
        var crossing = Road(book, new Point(65, -85), new Point(65, 85));
        Check(book.Commit(crossing), "crossing near the corner lot");
        Check(book.Lots.Assessment(1).Frontages.Single().Supports.All(x => x.HasContact) &&
            book.Lots.Assessment(2).Frontages.Single().Reference.RoadId != id,
            "both sides of the crossing retain the appropriate descendant");
        Compare(book);
        book.Undo();
        Compare(book);
        book.Redo();
        Compare(book);
    }

    static void Classification()
    {
        var book = City();
        var south = Road(book, new Point(20, 0), new Point(100, 0));
        Check(book.Commit(south), "classification road south");
        var west = Road(book, new Point(14, 6), new Point(14, 70));
        Check(book.Commit(west), "classification road west");
        long southId = south.After[0].Id, westId = west.After[0].Id;
        var boundary = Lot(20, 6, 40, 26);
        var corner = book.CreateLot(boundary,
            [new LotFrontage(0, 0, 20, southId), new LotFrontage(3, 0, 20, westId)], out var diagnostic);
        Check(book.Commit(corner), diagnostic.Refusal.ToString());
        var assessment = book.Lots.Assessment(1);
        Check(assessment.EdgeKinds.SequenceEqual(new[] { LotEdgeKind.Front, LotEdgeKind.Side, LotEdgeKind.Side, LotEdgeKind.Front }) &&
            PolygonOps.QuantizedArea(assessment.BuildableRegion) == 240.25, "corner lot has no rear edge");
        var loss = book.RemoveRoad(westId, out var error);
        Check(book.Commit(loss), error);
        var single = book.Lots.Assessment(1);
        Check(single.EdgeKinds.SequenceEqual(new[] { LotEdgeKind.Front, LotEdgeKind.Side, LotEdgeKind.Back, LotEdgeKind.Side }) &&
            PolygonOps.QuantizedArea(single.BuildableRegion) == 255, "reclassify after losing a second frontage");
        book.Undo();
        Check(Bytes(book.Lots.Assessment(1)).SequenceEqual(Bytes(assessment)), "undo restores both fronts and envelope");
        book.Redo();
        Check(Bytes(book.Lots.Assessment(1)).SequenceEqual(Bytes(single)), "redo restores one front and envelope");
        var candidate = book.CreateLot(Lot(50, 6, 70, 26), out _).Assessments.Single().After;
        Check(candidate.Candidates.Count > 0 && candidate.BuildableRegion == null && candidate.EdgeKinds.Count == 0,
            "candidate alone cannot generate setbacks or a buildable region");
        foreach (double length in new[] { 4.9999, 5, 5.0001 })
        {
            var result = book.CreateLot(Lot(50, 6, 70, 26),
                [new LotFrontage(0, 0, length, southId)], out _).Assessments.Single().After;
            Check((result.BuildableRegion != null) == (length >= 5) &&
                (result.State == LotAssessmentState.NoValidFrontage) == (length < 5), "exact minimum frontage");
        }
        Compare(book);
    }

    static void MixedEdits()
    {
        string[] kinds = ["create", "reshape", "vertex", "split", "merge", "delete", "road", "undo", "redo"];
        var successes = new int[kinds.Length];
        int compared = states, steps = 0, reopened = 0, equalAfterOpen = 0;
        for (int seed = 1; seed <= 12; seed++)
        {
            var rng = new Random(8500 + seed);
            var book = City();
            var road = Road(book, new Point(0, 0), new Point(1020, 0));
            Check(book.Commit(road), "mixed fixture road");
            long roadId = road.After[0].Id;
            for (int j = 0; j < 12; j++)
                Check(book.Commit(Create(j)), "mixed fixture lot");
            Compare(book);
            for (int i = 0; i < 180; i++)
            {
                var lots = book.Lots.All.ToArray();
                var pick = lots.Length == 0 ? null : lots[rng.Next(lots.Length)];
                var rectangles = lots.Where(l => Rectangle(l, out _, out _)).ToArray();
                int kind = rng.Next(kinds.Length);
                long before = book.Revision;
                LotChange proposal = null;
                switch (kind)
                {
                    case 0: proposal = Create(rng.Next(30)); break;
                    case 1 when pick != null:
                        Rectangle(pick, out var a, out var b);
                        proposal = book.ReshapeLot(pick.Id, Lot(a.X, a.Z, b.X, b.Z + .125), out _);
                        break;
                    case 2 when pick != null:
                        var p = pick.Boundary.Vertices[2];
                        proposal = book.MoveLotVertex(pick.Id, 2, new Point(p.X - .125, p.Z + .125), out _);
                        break;
                    case 3 when rectangles.Length != 0:
                        var original = rectangles[rng.Next(rectangles.Length)];
                        Rectangle(original, out var lo, out var hi);
                        double x = (lo.X + hi.X) / 2;
                        if (hi.X - lo.X >= 6)
                            proposal = book.SplitLot(original.Id, [Lot(lo.X, lo.Z, x, hi.Z), Lot(x, lo.Z, hi.X, hi.Z)], out _);
                        break;
                    case 4:
                        var pairs = (from left in rectangles from right in rectangles
                            let l = left.Boundary.Vertices let r = right.Boundary.Vertices
                            where l[1].X == r[0].X && l[0].Z == r[0].Z && l[2].Z == r[2].Z
                            select (left, right)).ToArray();
                        if (pairs.Length != 0)
                        {
                            var (left, right) = pairs[rng.Next(pairs.Length)];
                            Rectangle(left, out var min, out _);
                            Rectangle(right, out _, out var max);
                            proposal = book.MergeLots([left.Id, right.Id], Lot(min.X, min.Z, max.X, max.Z), out _);
                        }
                        break;
                    case 5 when pick != null: proposal = book.DeleteLot(pick.Id, out _); break;
                    case 6:
                        var move = book.MoveGroup([roadId], [], new Point(0, rng.Next(2) == 0 ? -.125 : .125), out _, out _);
                        if (move != null) Check(book.Commit(move), "mixed road edit");
                        break;
                    case 7: book.Undo(); break;
                    case 8: book.Redo(); break;
                }
                if (proposal != null) Check(book.Commit(proposal), "mixed lot command");
                if (book.Revision != before) successes[kind]++;
                Compare(book);
                if((i+1)%19==0)
                {
                    book=TerritorySnapshotChecks.RoundTrip(book,Catalog());
                    reopened++;
                    equalAfterOpen+=book.Lots.Count;
                    Compare(book);
                }
                steps++;
            }

            LotChange Create(int slot)
            {
                double x = 5 + 33 * slot;
                return book.CreateLot(Lot(x, 6.25, x + 25, 30), [new LotFrontage(0, 0, 25, roadId)], out _);
            }
        }
        Check(successes.All(n => n > 0), "mixed gate must apply every type of operation");
        Console.WriteLine($"U08.6 mixed: {steps} steps, {states - compared} byte-identical lot evaluations; " +
            $"{reopened} reopenings, {equalAfterOpen} unchanged evaluations across reopening; " +
            string.Join(", ", kinds.Zip(successes, (kind, count) => $"{kind}={count}")));

        static bool Rectangle(Lot lot, out Point min, out Point max)
        {
            var ring = lot.Boundary.Vertices;
            min = new Point(ring.Min(p => p.X), ring.Min(p => p.Z));
            max = new Point(ring.Max(p => p.X), ring.Max(p => p.Z));
            return ring.Count == 4 && ring[0].X == min.X && ring[0].Z == min.Z &&
                ring[1].X == max.X && ring[1].Z == min.Z && ring[2].X == max.X && ring[2].Z == max.Z &&
                ring[3].X == min.X && ring[3].Z == max.Z;
        }
    }
}

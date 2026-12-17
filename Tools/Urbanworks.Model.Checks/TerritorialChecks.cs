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

    static Sketchbook City() => new Sketchbook(new Dictionary<string, Band[]>
    {
        { Profile, new[]
            {
                new Band { kind = "Sidewalk", width = 2 },
                new Band { kind = "TravelLane", width = 8 },
                new Band { kind = "Sidewalk", width = 2 }
            }
        }
    });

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

    static byte[] Bytes(LotAssessment assessment)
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
        var change = book.MoveGroup(new[] { id }, Array.Empty<long>(), new Point(0, -2), out var error, out _);
        Check(change != null && change.LotAssessments.Count == 3 &&
            change.LotAssessments.All(x => x.After.State == LotAssessmentState.NoValidFrontage), error);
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
}

using System;
using System.Linq;
using Urbanworks.Application;
using Urbanworks.Domain;

static class NetworkDeltaChecks
{
    static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException("U08.4 · " + message);
    }

    static Sketchbook.Change Propose(Sketchbook book, Point start, Point end)
    {
        Require(Alignment.TryCreate(start, (start + end) * .5, end, 12, out var axis, out var error), error);
        var change = book.Propose("local-mao-dupla", axis, out error);
        Require(change != null, error);
        return change;
    }

    static void Splits(NetworkDelta delta, long source, double length)
    {
        var children = delta.Lineage.Values.Where(r => r.SourceRoadId == source).OrderBy(r => r.SourceStart).ToArray();
        Require(children.Length == 2 && children.All(r => r.Kind == RoadLineageKind.Split), "both children are Split");
        Require(children[0].RoadId == source, "the first child retains its source ID");
        Require(children[0].SourceStart == 0 && children[0].SourceEnd == children[1].SourceStart &&
            children[1].SourceEnd == length, "source interval is partitioned exactly");
    }

    public static void Run()
    {
        var book = new Sketchbook();
        var start = new Point(0, 0);
        var end = new Point(120, 0);
        var proposal = Propose(book, end, start);
        Require(proposal.Delta.Lineage.Values.Single().Kind == RoadLineageKind.New, "new road");
        Require(book.Commit(proposal), "commit new road");
        var original = book[0];
        var cut = book.Split(original.Id, new Point(90, 0), out var error);
        Require(cut != null, error);
        Splits(cut.Delta, original.Id, original.Path.Length);
        Require(Math.Abs(cut.Delta.Lineage[original.Id].SourceEnd - 30) < 1e-6, "reversed axis station");
        Require(book.Commit(cut), "commit split");
        var merge = book.Merge(cut.After[0].EndId, out error);
        Require(merge != null, error);
        Require(merge.Delta.Lineage[original.Id].Kind == RoadLineageKind.Merge &&
            merge.Delta.Replaced[cut.After[1].Id] == original.Id &&
            !merge.Delta.RemovedWithoutSuccessor.Any(), "merge records absorbed road");
        Require(book.Commit(merge), "commit merge");
        var remove = book.RemoveRoad(original.Id, out error);
        Require(remove != null, error);
        Require(remove.Delta.Removed.Single().Id == original.Id &&
            remove.Delta.RemovedWithoutSuccessor.Single() == original.Id, "removal has no heir");
        Require(book.Commit(remove), "commit removal");

        book = new Sketchbook();
        Require(book.Commit(Propose(book, start, end)), "first road before crossing");
        Require(book.Commit(Propose(book, new Point(0, 80), new Point(120, 80))), "second road before crossing");
        var crossing = Propose(book, new Point(60, -60), new Point(60, 140));
        Splits(crossing.Delta, book[0].Id, book[0].Path.Length);
        Splits(crossing.Delta, book[1].Id, book[1].Path.Length);
        Require(crossing.Delta.Lineage.Values.Count(r => r.Kind == RoadLineageKind.New) == 3,
            "all pieces of the incoming road are new");
        Require(crossing.Delta.ChangedJunctions.Count == 2 && crossing.Delta.DirtyRegion.Count > 0,
            "both crossing patches are in the dirty region");
        var bytes = book.Save();
        var roads = Enumerable.Range(0, book.Count).Select(i => book[i]).ToArray();
        Require(book.Split(book[0].Id, start, out _) == null && book.Save().SequenceEqual(bytes),
            "refused split does not mutate storage");
        Require(book.Commit(crossing) && !book.Save().SequenceEqual(bytes), "confirm the crossing");
        book.Undo();
        Require(Enumerable.Range(0, book.Count).Select(i => book[i]).SequenceEqual(roads) &&
            book.Layout.Groups.All(g => g.Count == 1), "undo restores roads and junction topology without rewinding IDs");
        Console.WriteLine("U08.4 · NetworkDelta: split including retained ID, reversed station, multiple crossings, merge, removal, and new road");
    }
}

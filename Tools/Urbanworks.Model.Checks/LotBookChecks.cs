using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Urbanworks.Application;
using Urbanworks.Domain;

// U08.3 · lots and shared history: lot commands, identities never reused, lineage of split and merge,
// exact Undo/Redo, and network Undo/Redo unchanged byte for byte when lot entries are interleaved.
static class LotBookChecks
{
    static void Check(bool passed,string name)
    {
        if(!passed)throw new Exception("U08.3 · "+name);
    }

    static Point P(double x,double z)=>new Point(x,z);
    static LotPolygon Poly(params Point[] ring)
    {
        Check(LotPolygon.TryCreate(ring,out var lot,out var fault,out _),"test polygon valid ("+fault+")");
        return lot;
    }
    static LotPolygon Rect(double x0,double z0,double x1,double z1)=>Poly(P(x0,z0),P(x1,z0),P(x1,z1),P(x0,z1));

    // Exact snapshot of the lot state: identifiers, counter and boundary bits.
    static string Lots(Sketchbook book)
    {
        var text=new StringBuilder();
        text.Append(book.Lots.NextLotId).Append('|');
        foreach(var lot in book.Lots.All)
        {
            text.Append(lot.Id).Append(':');
            foreach(var p in lot.Boundary.Vertices)
                text.Append(BitConverter.DoubleToInt64Bits(p.X)).Append(',').Append(BitConverter.DoubleToInt64Bits(p.Z)).Append(';');
            text.Append('|');
        }
        return text.ToString();
    }

    static void Commit(Sketchbook book,LotChange change,LotDiagnostic d,string name)=>
        Check(change!=null && book.Commit(change),name+" ("+d.Refusal+" "+d.Fault+")");

    static void AddRoad(Sketchbook book,Point a,Point b)
    {
        Check(Alignment.TryCreate(a,(a+b)*.5,b,12,out var path,out string error),error);
        var change=book.Propose("local-mao-dupla",path,out error);
        Check(book.Commit(change),"road: "+error);
    }

    public static void Run()
    {
        Commands();
        Interleaving();
        Console.WriteLine("U08.3 · lots: create, reshape, vertex move, delete, split and merge; identities never reused; lineage recorded; overlap and invalid edits refused; exact Undo/Redo; network UWR bytes unchanged under interleaved lot history");
    }

    static void Commands()
    {
        var book=new Sketchbook();
        Check(book.Lots.Count==0 && book.Lots.NextLotId==1,"empty territory");

        // Create: triangle, L-shaped and narrow lots get identities 1, 2, 3.
        Commit(book,book.CreateLot(Poly(P(0,0),P(30,0),P(10,25)),out var d),d,"create triangle");
        Commit(book,book.CreateLot(Poly(P(40,0),P(70,0),P(70,12),P(52,12),P(52,40),P(40,40)),out d),d,"create L");
        Commit(book,book.CreateLot(Rect(80,0,84.5,220),out d),d,"create narrow");
        Check(book.Lots.All.Select(l=>l.Id).SequenceEqual(new long[]{1,2,3}) && book.Lots.NextLotId==4,"identities 1..3");

        // Overlap is refused; touching is accepted.
        Check(book.CreateLot(Rect(20,0,45,5),out d)==null && d.Refusal==LotRefusal.Overlap,"overlapping lot refused");
        Commit(book,book.CreateLot(Rect(84.5,0,90,50),out d),d,"lot touching along an edge");
        Check(book.Lots.NextLotId==5,"refused proposals do not consume identities");

        // Vertex move: valid move keeps the identity; a self-intersecting move is refused with its fault.
        Check(book.Lots.TryGet(1,out var triangle),"lot 1");
        Commit(book,book.MoveLotVertex(1,2,P(12,26),out d),d,"move a vertex");
        Check(book.Lots.TryGet(1,out var moved) && moved.Id==1 && !ReferenceEquals(moved,triangle),"reshape keeps the identity");
        var bad=book.MoveLotVertex(2,3,P(75,-5),out d);
        Check(bad==null && d.Refusal==LotRefusal.InvalidBoundary && d.Fault==LotPolygonFault.SelfIntersection,"vertex move into self-intersection refused");
        Check(book.MoveLotVertex(1,2,P(41,5),out d)==null && d.Refusal==LotRefusal.Overlap,"vertex move into another lot refused");

        // Split: two pieces tiling the narrow lot become lots 5 and 6, lot 3 ends.
        var split=book.SplitLot(3,new[]{Rect(80,0,84.5,100),Rect(80,100,84.5,220)},out d);
        Commit(book,split,d,"split");
        Check(split.Predecessors.SequenceEqual(new long[]{3}) && split.Successors.SequenceEqual(new long[]{5,6}),"split lineage 3 → 5, 6");
        Check(!book.Lots.TryGet(3,out _),"split ends the old identity");
        Check(book.SplitLot(5,new[]{Rect(80,0,84.5,40),Rect(80,40,84.5,90)},out d)==null && d.Refusal==LotRefusal.PiecesDoNotMatch,"split with a gap refused");
        Check(book.SplitLot(5,new[]{Rect(80,0,84.5,60),Rect(80,40,84.5,100)},out d)==null && d.Refusal==LotRefusal.PiecesDoNotMatch,"split with overlapping pieces refused");

        // Merge: 5 and 6 back into one lot gets a new identity 7.
        var merge=book.MergeLots(new long[]{6,5},Rect(80,0,84.5,220),out d);
        Commit(book,merge,d,"merge");
        Check(merge.Predecessors.SequenceEqual(new long[]{5,6}) && merge.Successors.SequenceEqual(new long[]{7}),"merge lineage 5, 6 → 7");
        Check(book.MergeLots(new long[]{1,2},Rect(0,0,70,40),out d)==null && d.Refusal==LotRefusal.PiecesDoNotMatch,"merge with a mismatching boundary refused");

        // Delete ends identity 2.
        Commit(book,book.DeleteLot(2,out d),d,"delete");
        Check(!book.Lots.TryGet(2,out _),"lot 2 ended");
        var final=Lots(book);

        // Stale proposals are refused.
        var stale=book.CreateLot(Rect(200,0,210,10),out d);
        Commit(book,book.CreateLot(Rect(300,0,310,10),out d),d,"another lot");
        Check(!book.Commit(stale),"stale lot proposal refused");
        book.Undo();

        // Undo back to the start and Redo forward restore every state exactly.
        var states=new List<string>();
        while(book.CanUndo){states.Add(Lots(book));book.Undo();}
        Check(book.Lots.Count==0,"no lot after full undo");
        Check(book.Lots.NextLotId==9,"undo never returns identities");
        for(int i=states.Count-1;i>=0;i--){book.Redo();Check(Lots(book)==states[i],"redo restores state "+(states.Count-i));}
        // The counter advanced to 9 with the undone "another lot" entry; the lots themselves are the final ones.
        Check(Lots(book).Substring(Lots(book).IndexOf('|'))==final.Substring(final.IndexOf('|')),"redo returns to the final lots");
        Check(Lots(book).Contains("7:"),"redo returns the same identities");

        // A new command after Undo discards the branch and issues a fresh identity.
        book.Undo();
        Commit(book,book.CreateLot(Rect(400,0,410,10),out d),d,"new branch");
        Check(book.Lots.All.Last().Id==9 && book.Lots.NextLotId==10,"identities never reused after a discarded branch");
    }

    // Network-only replay versus the same network commands interleaved with lot commands and Undo/Redo:
    // the network UWR bytes and layout must match at every aligned point.
    static void Interleaving()
    {
        var plain=new Sketchbook();
        var mixed=new Sketchbook();
        var roads=new[]{(P(0,-60),P(0,200)),(P(-100,100),P(150,100)),(P(60,-60),P(60,200)),(P(-100,0),P(150,0))};
        // Keep the interleaving fixture clear of the 12 m rights of way and their corners.
        var lots=new[]{Rect(15,15,45,85),Rect(75,15,140,85),Rect(15,115,45,190),Rect(75,115,140,190)};
        void Same(string step)
        {
            Check(plain.Save().SequenceEqual(mixed.Save()),"UWR bytes "+step);
            Check(plain.Count==mixed.Count && plain.CanUndo==mixed.CanUndo,"network state "+step);
        }
        for(int i=0;i<roads.Length;i++)
        {
            AddRoad(plain,roads[i].Item1,roads[i].Item2);
            AddRoad(mixed,roads[i].Item1,roads[i].Item2);
            Check(mixed.Commit(mixed.CreateLot(lots[i],out _)),"lot "+i);
            Same("after road "+i);
        }
        // Undo the last lot: network untouched.
        string before=Lots(mixed);
        mixed.Undo();
        Same("lot undo");
        Check(mixed.Lots.Count==3,"lot undo removed one lot");
        // Undo the last road in both books (mixed: the next entry is the road).
        plain.Undo();mixed.Undo();Same("road undo");
        // Undo across a lot entry then a road entry, and redo everything back.
        mixed.Undo();Check(mixed.Lots.Count==2,"second lot undo");Same("second lot undo");
        plain.Undo();mixed.Undo();Same("second road undo");
        plain.Redo();mixed.Redo();Same("road redo");
        mixed.Redo();Same("lot redo");
        plain.Redo();mixed.Redo();Same("road redo 2");
        mixed.Redo();Same("lot redo 2");
        Check(Lots(mixed)==before,"lots restored after redo");
        Check(!plain.CanRedo && !mixed.CanRedo,"both at the end of history");
        // Reopening the network ignores lots (persistence is U08.6) and gives the same bytes.
        Check(Sketchbook.Open(mixed.Save()).Save().SequenceEqual(plain.Save()),"reopened network identical");
        // A pending network proposal becomes stale after a lot command, like after any other edit.
        Check(Alignment.TryCreate(P(-100,250),P(25,250),P(150,250),12,out var path,out _),"path");
        var pending=mixed.Propose("local-mao-dupla",path,out _);
        Check(pending!=null,"pending network proposal");
        Check(mixed.Commit(mixed.CreateLot(Rect(200,200,220,220),out _)),"lot in between");
        Check(!mixed.Commit(pending),"network proposal stale after a lot command");
    }
}

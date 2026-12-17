using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using Urbanworks.Application;
using Urbanworks.Domain;

static class TerritorySnapshotChecks
{
    const string Profile="local-mao-dupla";

    static void Check(bool ok,string message)
    {
        if(!ok)throw new InvalidOperationException("U08.6 · "+message);
    }

    static Dictionary<string,Band[]> Catalog()=>new()
    {
        {Profile,[new Band{kind="Sidewalk",width=2},new Band{kind="TravelLane",width=8},new Band{kind="Sidewalk",width=2}]}
    };

    static LotPolygon Rect(double x,double z,double right,double top)
    {
        Check(LotPolygon.TryCreate([new Point(x,z),new Point(right,z),new Point(right,top),new Point(x,top)],
            out var lot,out var fault,out _),fault.ToString());
        return lot;
    }

    static long Road(Sketchbook city,double start,double end,double z)
    {
        var a=new Point(start,z);var b=new Point(end,z);
        Check(Alignment.TryCreate(a,(a+b)*.5,b,12,out var axis,out var error),error);
        var change=city.Propose(Profile,axis,out error);
        Check(city.Commit(change),error);
        return change.After[0].Id;
    }

    internal static Sketchbook RoundTrip(Sketchbook city,IReadOnlyDictionary<string,Band[]> catalog=null)
    {
        var bytes=city.SaveTerritory();
        Check(bytes.SequenceEqual(city.SaveTerritory()),"independent writes deterministic");
        var loaded=Sketchbook.OpenTerritory(bytes,catalog);
        Check(bytes.SequenceEqual(loaded.SaveTerritory()),"whole UWS1 byte-equal after reopening");
        Check(city.Save().SequenceEqual(loaded.Save()) && loaded.Lots.Count==city.Lots.Count &&
            city.Lots.NextLotId==loaded.Lots.NextLotId && !loaded.CanUndo && !loaded.CanRedo,
            "network, identities, counters and empty session history");
        foreach(var lot in city.Lots.All)
        {
            Check(loaded.Lots.TryGet(lot.Id,out var decoded) &&
                lot.Boundary.Vertices.SequenceEqual(decoded.Boundary.Vertices),"lot boundary after reopening");
            Check(TerritorialChecks.Bytes(city.Lots.Assessment(lot.Id))
                .SequenceEqual(TerritorialChecks.Bytes(loaded.Lots.Assessment(lot.Id))),
                $"references and derived assessment at reopening for lot {lot.Id}");
        }
        return loaded;
    }

    internal static void Legacy(byte[] legacy,IReadOnlyDictionary<string,Band[]> catalog=null)
    {
        var reference=Sketchbook.Open(legacy,catalog);
        var loaded=Sketchbook.OpenTerritory(legacy,catalog);
        var territory=loaded.SaveTerritory();
        int bytes=(int)BinaryPrimitives.ReadUInt64LittleEndian(territory.AsSpan(28));
        var net=territory.AsSpan(84,bytes);
        Check(net.SequenceEqual(reference.Save()) && loaded.Lots.Count==0 &&
            loaded.Lots.NextLotId==1 && ((FlatTerrain)loaded.Terrain).Height==0,
            "legacy semantics, design grades and empty territory");
        if(legacy[3]=='1' || legacy[3]=='6')
            Check(net.SequenceEqual(legacy),"unchanged legacy NETW");
        RoundTrip(loaded,catalog);
        Console.WriteLine($"U08.6 legacy UWR{(char)legacy[3]}: NETW and default territory verified");
    }

    public static void Run()
    {
        FrontageRoundTrip();
        SplitAndAdmission();
        MergeFrontages();
        AtomicWrite();
        LotToolCommands();
        CompleteEditor();
    }

    static void CompleteEditor()
    {
        var catalog=Catalog();
        var city=new Sketchbook(catalog);
        var road=Road(city,0,160,0);
        var pending=city.PreviewLotRow(road,new Point(12,6),15,22,3,out var diagnostic);
        Check(pending!=null && city.Lots.Count==0 && pending.Added.Count==3 &&
            pending.Assessments.All(x=>x.After.State==LotAssessmentState.Valid),$"row proposal {diagnostic.Refusal}");
        Check(city.Commit(pending),"atomic row");
        Check(city.PreviewLotRow(road,new Point(12,6),15,22,3,out diagnostic)==null &&
            diagnostic.Refusal==LotRefusal.Overlap,"overlapping row rejected");
        var initial=city.SaveTerritory();
        Check(LotDefinition.TryCreate(LotType.Multifamily,LotLifecycle.BuiltLocked,14,.6,LotParking.Side,out var definition),
            "create definition");
        Check(city.DefineLot(1,definition,city.Revision-1,out diagnostic)==null &&
            diagnostic.Refusal==LotRefusal.StaleProposal,"definition revision");
        Check(city.Commit(city.DefineLot(1,definition,city.Revision,out diagnostic)),"lock build configuration");
        var snapshot=city.SaveTerritory();
        var loaded=RoundTrip(city,catalog);
        Check(loaded.Lots.TryGet(1,out var locked) && locked.Definition.Equals(definition),"locked definition round-trip");
        Check(loaded.DeleteLot(1,out diagnostic)==null && diagnostic.Refusal==LotRefusal.LockedLot,"locked delete");
        Check(LotDefinition.TryCreate(LotType.LocalRetail,LotLifecycle.PreConstruction,12,.4,LotParking.Rear,out var commercial),
            "create commercial definition");
        Check(loaded.PreviewPaintLots(commercial,null,1,out diagnostic)==null && diagnostic.Refusal==LotRefusal.LockedLot,
            "locked paint");
        Check(loaded.PreviewPaintLots(commercial,Rect(10,5,40,29),0,out diagnostic)==null &&
            diagnostic.Refusal==LotRefusal.LockedLot && loaded.SaveTerritory().SequenceEqual(snapshot),
            "mixed paint stroke with locked lot is atomic");
        var paint=loaded.PreviewPaintLots(commercial,Rect(35,5,75,29),0,out diagnostic);
        Check(paint!=null && paint.Added.Count==3 && loaded.SaveTerritory().SequenceEqual(snapshot),"paint preview with cut");
        Check(loaded.Commit(paint),"atomic paint");
        var painted=loaded.SaveTerritory();
        Check(loaded.Lots.All.Count(x=>x.Definition.Equals(commercial))==2,"one type per painted lot");
        RoundTrip(loaded,catalog);
        loaded.Undo();
        var restored=Change(snapshot,Offset(snapshot,2),LongBytes(loaded.Lots.NextLotId));
        Check(loaded.SaveTerritory().SequenceEqual(restored),"paint undo restores bytes except monotonic next lot ID");
        loaded.Redo();
        Check(loaded.SaveTerritory().SequenceEqual(painted),"paint redo bytes");
        city.Undo();
        Check(city.SaveTerritory().SequenceEqual(initial),"definition undo bytes");

        var one=new Sketchbook();
        Check(one.Commit(one.CreateLot(Rect(10,10,20,20),out _)),"unassigned source");
        var v3=one.SaveTerritory();
        var unsignedV2=v3[..^(ChecksumBytesForTest+1)];
        BinaryPrimitives.WriteUInt32LittleEndian(unsignedV2.AsSpan(64,4),2);
        long bytes=BinaryPrimitives.ReadInt64LittleEndian(unsignedV2.AsSpan(76,8));
        BinaryPrimitives.WriteInt64LittleEndian(unsignedV2.AsSpan(76,8),bytes-1);
        var v2=unsignedV2.Concat(SHA256.HashData(unsignedV2)).ToArray();
        var migrated=Sketchbook.OpenTerritory(v2);
        Check(migrated.Lots.All.Single().Definition.Type==LotType.Unassigned &&
            migrated.SaveTerritory().SequenceEqual(v3),"LOTS v2 migration preserves the unconfigured state");
        Console.WriteLine("M1.1 · row, locked configuration, v2 migration, v3 round-trip, atomic paint and undo/redo");
    }

    private const int ChecksumBytesForTest=32;

    static void LotToolCommands()
    {
        var catalog=Catalog();
        var city=new Sketchbook(catalog);
        long source=Road(city,0,100,0);
        var boundary=Rect(15,6,85,25);
        Check(city.TrySnapLotVertex(new Point(15,7),2,out var snapped,out long snapRoad,out double station) &&
            (snapped-new Point(15,6)).Length<1e-8 && snapRoad==source && Math.Abs(station-15)<1e-6,
            "U08.7 continuous sidewalk snap in metres");
        Check(city.TrySnapLotVertex(new Point(15,7),2,out _,out _,out _,out var anchors) &&
            anchors.LongEnough && (anchors.Start-new Point(0,6)).Length<1e-8 &&
            (anchors.End-new Point(100,6)).Length<1e-8 && Math.Abs(anchors.Length-100)<1e-6,
            "U08.7 contact publishes only the two curb extremes, with the applicable minimum");
        var snaps=new Dictionary<Point,long>{{new Point(15,6),source},{new Point(85,6),source}};
        var draw=city.PreviewDrawnLot(boundary,snaps,out var diagnostic);
        Check(draw!=null && city.Lots.Count==0 && draw.Assessments.Single().After.State==LotAssessmentState.Valid,
            "U08.7 preview draws a valid frontage without mutating the city");
        Check(city.Commit(draw) && city.PickLot(new Point(40,18))?.Id==1 && city.PickLot(new Point(4,18))==null,
            "U08.7 commit and hit testing");
        Check(city.LotAnchorOccupied(new Point(15,6),0) && !city.LotAnchorOccupied(new Point(15,6),1),
            "U08.7 occupied anchor excludes the lot being edited");
        Check(city.PreviewDrawnLot(Rect(20,9,40,19),new Dictionary<Point,long>(),out diagnostic)==null &&
            diagnostic.Refusal==LotRefusal.Overlap && diagnostic.OtherLotId==1,"U08.7 conflicting lot diagnostic");

        Check(city.Commit(city.RemoveRoad(source,out var reason)),reason);
        long added=Road(city,35,61,0);
        var found=city.Lots.Assessment(1).Candidates.Single(x=>x.RoadId==added);
        var before=city.SaveTerritory();
        Check(city.AcceptLotFrontage(1,found,city.Revision-1,out diagnostic)==null &&
            diagnostic.Refusal==LotRefusal.StaleFrontage && before.SequenceEqual(city.SaveTerritory()),
            "U08.7 stale candidate");
        var accept=city.AcceptLotFrontage(1,found,city.Revision,out diagnostic);
        Check(accept!=null && before.SequenceEqual(city.SaveTerritory()) && city.Commit(accept),"U08.7 explicit acceptance");
        var after=city.SaveTerritory();
        var front=city.Lots.Assessment(1).Frontages.Single();
        Check(front.Reference.RoadId==source && front.Reference.Start==0 && front.Reference.End==70 &&
            front.Lineage.Count==3 && front.Lineage[0].RoadId==source && front.Lineage[1].RoadId==added &&
            front.Lineage[1].Start==found.Start && front.Lineage[1].End==found.End && front.Lineage[2].RoadId==source,
            "U08.7 replaces only the chosen interval and preserves adjoining bindings");
        city.Undo();
        Check(before.SequenceEqual(city.SaveTerritory()),"U08.7 acceptance undo");
        city.Redo();
        Check(after.SequenceEqual(city.SaveTerritory()),"U08.7 acceptance redo");
        RoundTrip(city,catalog);

        int frontage=Offset(before,2)+12+16+16*boundary.Count;
        var ambiguous=Change(before,frontage+32+24,[1]);
        var loaded=Sketchbook.OpenTerritory(ambiguous,catalog);
        var assessment=loaded.Lots.Assessment(1);
        var unsupported=assessment.Candidates.Single(x=>x.RoadId==source);
        Check(loaded.AcceptLotFrontage(1,unsupported,loaded.Revision,out diagnostic)==null &&
            diagnostic.Refusal==LotRefusal.InvalidFrontage,"U08.7 ambiguity candidate with no contact refused");
        Check(loaded.Commit(loaded.AcceptLotFrontage(1,assessment.Candidates.Single(x=>x.RoadId==added),
            loaded.Revision,out diagnostic)),"U08.7 explicit resolution inside an ambiguous reference");
        var layers=loaded.Lots.Assessment(1).Frontages.Single().Lineage;
        Check(layers[0].Ambiguous && !layers[1].Ambiguous && layers[1].RoadId==added && layers[2].Ambiguous,
            "U08.7 unresolved sides preserved");
        RoundTrip(loaded,catalog);

        var emptyReference=new Sketchbook(catalog);
        long edge=Road(emptyReference,35,61,0);
        Check(emptyReference.Commit(emptyReference.CreateLot(boundary,out _)),"U08.7 unassigned lot");
        var newFront=emptyReference.Lots.Assessment(1).Candidates.Single(x=>x.RoadId==edge);
        Check(emptyReference.Commit(emptyReference.AcceptLotFrontage(1,newFront,emptyReference.Revision,out _)) &&
            emptyReference.Lots.Assessment(1).Frontages.Single().Reference.Start==newFront.Start,
            "U08.7 accepted candidate creates a bounded canonical frontage");
        RoundTrip(emptyReference,catalog);
        Console.WriteLine("U08.7 lot tool: snap, preview, overlap, stale reference, partial/ambiguous acceptance, undo/redo and byte-identical reopening");
    }

    static void MergeFrontages()
    {
        var catalog=Catalog();
        foreach(var (gap,editRoad) in new[]{(false,false),(true,false),(true,true)})
        {
            var city=new Sketchbook(catalog);
            long id=Road(city,0,120,0);
            var boundary=Rect(20,6,40,30);
            var create=city.CreateLot(boundary,[new LotFrontage(0,0,20,id)],out var diagnostic);
            Check(city.Commit(create),diagnostic.Refusal.ToString());
            double left=gap?29.9996:30.0008,right=gap?30.0004:30;
            var split=city.SplitLot(1,[Rect(20,6,left,30),Rect(right,6,40,30)],out diagnostic);
            Check(city.Commit(split),diagnostic.Refusal.ToString());
            long other=id;
            if(editRoad)
            {
                var roadSplit=city.Split(id,new Point(30,0),out var error);
                Check(city.Commit(roadSplit),error);
                other=roadSplit.After.Single(r=>r.Id!=id).Id;
                Check(city.Lots.Assessment(2).Frontages.Single().Lineage.Single().RoadId==id &&
                    city.Lots.Assessment(3).Frontages.Single().Lineage.Single().RoadId==other,
                    "the road edit gave only the second predecessor a different support");
            }
            var merge=city.MergeLots([2,3],boundary,out diagnostic);
            Check(city.Commit(merge),diagnostic.Refusal.ToString());
            var loaded=RoundTrip(city,catalog);
            var evaluation=loaded.Lots.Assessment(4);
            var frontage=evaluation.Frontages.Single();
            Check(frontage.Reference.Start==0 && frontage.Reference.End==20,"merged canonical interval");
            if(editRoad)
            {
                var uncertain=frontage.Lineage.Where(x=>x.Ambiguous).ToArray();
                Check(uncertain.Length==2 && uncertain[0].Start==left-20 && uncertain[0].End==right-20 &&
                    uncertain[0].Start==uncertain[1].Start && uncertain[0].End==uncertain[1].End &&
                    uncertain.Select(x=>x.RoadId).SequenceEqual(new[]{id,other}) &&
                    evaluation.Candidates.Any(x=>x.RoadId==id && x.Start==uncertain[0].Start && x.End==uncertain[0].End) &&
                    evaluation.Candidates.Any(x=>x.RoadId==other && x.Start==uncertain[1].Start && x.End==uncertain[1].End) &&
                    evaluation.State==LotAssessmentState.Inconclusive,"two ambiguous supports survive reopening");
                var undoBytes=city.SaveTerritory();
                city.Undo();city.Redo();
                Check(city.SaveTerritory().SequenceEqual(undoBytes),"undo/redo restores overlapping ambiguous bands");
            }
            else
            {
                Check(frontage.Lineage.Count==1 && frontage.Lineage[0].RoadId==id &&
                    !frontage.Lineage[0].Ambiguous,"compatible pieces coalesce to one binding");
            }
            Console.WriteLine($"U08.6 merge frontage: gap={gap}, road edit={editRoad}, {frontage.Lineage.Count} bindings, byte-identical");
        }

        // Within a single road ID a contact discrepancy still creates an
        // inconclusive band. The measured contact itself never enters LOTS.
        var bindings=typeof(Sketchbook).Assembly.GetType("Urbanworks.Application.FrontageBindings",true);
        var construct=typeof(FrontageSupport).GetConstructors(BindingFlags.Instance|BindingFlags.NonPublic).Single();
        var input=new List<FrontageSupport>
        {
            (FrontageSupport)construct.Invoke([0d,6d,1L,true,false]),
            (FrontageSupport)construct.Invoke([4d,10d,1L,false,false])
        };
        var spans=(IReadOnlyList<FrontageSupport>)bindings.GetMethod("Normalize",BindingFlags.Static|BindingFlags.NonPublic)
            .Invoke(null,[input]);
        Check(spans.Count==3 && spans[1].Start==4 && spans[1].End==6 && spans[1].Ambiguous &&
            spans[1].RoadId==1,"contact conflict on one road has one ambiguous binding");
    }

    static void FrontageRoundTrip()
    {
        var catalog=Catalog();
        var city=new Sketchbook(catalog);
        long road=Road(city,0,120,0);
        Legacy(city.Save(),catalog);
        var boundary=Rect(20,6,100,35);
        double length=boundary.EdgeLength(0);
        double acceptable=length;
        while(Math.BitIncrement(acceptable)-length<=1e-9)acceptable=Math.BitIncrement(acceptable);
        var normalized=city.CreateLot(boundary,[new LotFrontage(0,0,acceptable,road)],out var diagnostic);
        Check(normalized?.Assessments.Single().After.Frontages.Single().Reference.End==length,"normalization uses exact excess");
        Check(city.CreateLot(boundary,[new LotFrontage(0,0,Math.BitIncrement(acceptable),road)],out diagnostic)==null &&
            diagnostic.Refusal==LotRefusal.InvalidFrontage,"next representable excess is rejected");
        Check(city.CreateLot(boundary,[new LotFrontage(0,0,length,999)],out diagnostic)==null &&
            diagnostic.Refusal==LotRefusal.InvalidFrontage,"unissued road refused at source");
        Check(city.Commit(normalized),"create with normalized front");
        var split=city.Split(road,new Point(60,0),out var error);
        Check(city.Commit(split),error);
        var loaded=RoundTrip(city,catalog);
        var frontage=loaded.Lots.Assessment(1).Frontages.Single();
        Check(frontage.Reference.RoadId==road && frontage.Reference.End==80 &&
            frontage.Lineage.Count==2 && frontage.Lineage[0].End==frontage.Lineage[1].Start &&
            frontage.Lineage.Select(x=>x.RoadId).SequenceEqual(split.After.Select(x=>x.Id)),
            "independent directed expectation for the split lineage");
        var detached=split.After.Single(x=>x.Id!=road);
        long child=detached.Id;
        Check(city.Commit(city.RemoveRoad(child,out error)),error);
        loaded=RoundTrip(city,catalog);
        Check(loaded.Lots.Assessment(1).Frontages.Single().Supports.Any(x=>x.RoadId==child && !x.HasContact),
            "removed road keeps its lost subinterval");
        long replacement=Road(city,detached.Path.Start.X,detached.Path.End.X,0);
        loaded=RoundTrip(city,catalog);
        Check(loaded.Lots.Assessment(1).Candidates.Any(x=>x.RoadId==replacement) &&
            loaded.Lots.Assessment(1).Frontages.Single().Lineage.Any(x=>x.RoadId==child),
            "replacement remains candidate after reopening");
        Check(city.Commit(city.RemoveRoad(road,out error)),error);
        loaded=RoundTrip(city,catalog);
        Check(loaded.Lots.Assessment(1).State==LotAssessmentState.NoValidFrontage,"total loss reopens");

        var snapshot=city.SaveTerritory();
        int lots=Offset(snapshot,2);
        int front=lots+12+16+16*boundary.Count;
        int first=front+32;
        VerifyInvalid(snapshot,front+12,DoubleBytes(acceptable),"frente");
        VerifyInvalid(snapshot,front+20,LongBytes(999),"roadId");
        VerifyInvalid(snapshot,first+16,LongBytes(999),"roadId");
        VerifyInvalid(snapshot,first+24,[2],"vínculo");
        VerifyInvalid(snapshot,first+25,DoubleBytes(40.0001),"vínculo");
        VerifyInvalid(snapshot,front+28,[255,255,255,255],"contagem");
        VerifyInvalid(snapshot,64,[1,0,0,0],"versão 1");
        VerifyInvalid(snapshot,12,[0,0,0,0],"NETW");
        var ambiguous=Change(snapshot,first+24,[1]);
        var parsed=Sketchbook.OpenTerritory(ambiguous,catalog);
        Check(parsed.Lots.Assessment(1).State==LotAssessmentState.Inconclusive &&
            parsed.Lots.Assessment(1).Frontages.Single().Lineage[0].Ambiguous &&
            parsed.SaveTerritory().SequenceEqual(ambiguous),"ambiguous binding is authoritative");
        var broken=snapshot.ToArray();broken[lots]^=1;
        Reject(broken,"hash");
        Reject(snapshot[..^4],"hash");

        void VerifyInvalid(byte[] bytes,int at,byte[] value,string expected)=>Reject(Change(bytes,at,value),expected);
        void Reject(byte[] bytes,string expected)
        {
            try{Sketchbook.OpenTerritory(bytes,catalog);}
            catch(InvalidDataException e)
            {
                Check(e.Message.Contains(expected,StringComparison.OrdinalIgnoreCase),e.Message);
                return;
            }
            throw new InvalidOperationException("U08.6 · corrupt territory admitted");
        }
        Console.WriteLine("U08.6 frontages: split, partial/total loss, candidate, ambiguity and malformed sections");
    }

    static void SplitAndAdmission()
    {
        var city=new Sketchbook();
        var pristine=city.SaveTerritory();
        Check(city.Commit(city.CreateLot(Rect(0,0,20,10),out _)) &&
            city.Commit(city.CreateLot(Rect(20,0,30,10),out _)),"initial lots touching");
        var before=city.SaveTerritory();
        var protruding=Rect(10,0,20.001,10);
        var split=city.SplitLot(1,[Rect(0,0,10,10),protruding],out var diagnostic);
        Check(city.Commit(split),diagnostic.Refusal.ToString());
        double area=PolygonOps.QuantizedArea(PolygonOps.Intersection(PlanarRegion.Of(protruding),
            PlanarRegion.Of(Rect(20,0,30,10))));
        Check(area==.01 && area>.007 && area<.014001,"fixture exceeds the neighbour pair tolerance only");
        var reopened=RoundTrip(city);
        Check(reopened.Lots.NextLotId==5 && reopened.Lots.All.Select(x=>x.Id).SequenceEqual(new long[]{2,3,4}),
            "split near neighbour round-trips");
        foreach(var lot in city.Lots.All.ToArray())Check(city.Commit(city.DeleteLot(lot.Id,out _)),"retire lot");
        foreach(var (save,expected) in new[]{(pristine,1L),(city.SaveTerritory(),5L),(before,3L)})
        {
            var book=Sketchbook.OpenTerritory(save);
            Check(book.Lots.NextLotId==expected &&
                book.CreateLot(Rect(60,80,80,100),out _).Added.Single().Id==expected,"persisted and next issued IDs");
        }

        var catalog=Catalog();
        var roadCity=new Sketchbook(catalog);
        Road(roadCity,0,120,0);
        Check(roadCity.Commit(roadCity.CreateLot(Rect(20,6,30,35),out _)),"valid source territory");
        var safe=roadCity.SaveTerritory();
        int offset=Offset(safe,2)+12+12;
        var invasive=Change(Change(safe,offset+8,DoubleBytes(5.9)),offset+24,DoubleBytes(5.9));
        RejectInvasion(invasive);
        var flat=Change(safe,Offset(safe,1)+1,DoubleBytes(42));
        var restored=Sketchbook.OpenTerritory(flat,catalog);
        Check(((FlatTerrain)restored.Terrain).Height==42 && restored.Save().SequenceEqual(roadCity.Save()) &&
            restored.SaveTerritory().SequenceEqual(flat),"nonzero terrain leaves design grade unchanged");
        Check(Sketchbook.OpenTerritory(safe,catalog).Lots.Count==1,"corrected source admitted independently");
        Console.WriteLine("U08.6 admission: neighbour split .01 m² round-trip; invasion refused and corrected source admitted");

        void RejectInvasion(byte[] bytes)
        {
            try{Sketchbook.OpenTerritory(bytes,catalog);}
            catch(InvalidDataException e)
            {
                Check(e.Message.Contains("lote 1: invasão de 1 m² em"),e.Message);
                return;
            }
            throw new InvalidOperationException("U08.6 · invasive territory admitted");
        }
    }

    static void AtomicWrite()
    {
        string dir=Path.Combine(Path.GetTempPath(),"urbanworks-uws-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        string path=Path.Combine(dir,"test.uws");
        try
        {
            var city=new Sketchbook();
            city.WriteTerritory(path);
            var original=Sketchbook.ReadTerritoryFile(path);
            Check(city.Commit(city.CreateLot(Rect(0,0,20,20),out _)),"atomic replacement fixture");
            var interrupt=typeof(Sketchbook).GetMethod("WriteTerritory",BindingFlags.Instance|BindingFlags.NonPublic,
                null,[typeof(string),typeof(Action<string,string>)],null)
                .CreateDelegate<Action<Sketchbook,string,Action<string,string>>>();
            foreach(string phase in new[]{"create","write","flush","verify","replace"})
            {
                bool aborted=false;
                try
                {
                    interrupt(city,path,(step,_)=>{if(step==phase)throw new IOException("Simulated interruption");});
                }
                catch(IOException){aborted=true;}
                Check(aborted && original.SequenceEqual(File.ReadAllBytes(path)) && Directory.GetFiles(dir).Length==1,
                    "interruption at "+phase+" preserves the previous save");
            }
            bool corrupted=false;
            try
            {
                interrupt(city,path,(step,temp)=>{if(step=="verify")File.WriteAllBytes(temp,new byte[]{0});});
            }
            catch(InvalidDataException){corrupted=true;}
            Check(corrupted && original.SequenceEqual(File.ReadAllBytes(path)) && Directory.GetFiles(dir).Length==1,
                "temporary file is actually validated before replacement");
            using(var locked=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read))
            {
                bool refused=false;
                try{city.WriteTerritory(path);}catch(IOException){refused=true;}
                if(OperatingSystem.IsWindows())Check(refused && original.SequenceEqual(File.ReadAllBytes(path)),
                    "blocked replacement preserves prior bytes on Windows");
                Check(Directory.GetFiles(dir).Length==1,"temporary removed after replacement attempt");
            }
            city.WriteTerritory(path);
            Check(Sketchbook.ReadTerritoryFile(path).SequenceEqual(city.SaveTerritory()) &&
                Directory.GetFiles(dir).Length==1,"validated replacement");
        }
        finally
        {
            if(File.Exists(path))File.Delete(path);
            Directory.Delete(dir);
        }
        Console.WriteLine("U08.6 atomic: five simulated interruptions, corrupt temporary, locked and successful replacement");
    }

    static int Offset(byte[] bytes,int section)=>(int)BinaryPrimitives.ReadUInt64LittleEndian(bytes.AsSpan(20+24*section));
    static byte[] DoubleBytes(double value)=>LongBytes(BitConverter.DoubleToInt64Bits(value));
    static byte[] LongBytes(long value)
    {
        var bytes=new byte[8];
        BinaryPrimitives.WriteInt64LittleEndian(bytes,value);
        return bytes;
    }
    static byte[] Change(byte[] source,int at,byte[] value)
    {
        var changed=source.ToArray();
        value.CopyTo(changed,at);
        int end=changed.Length-32;
        SHA256.HashData(changed.AsSpan(0,end)).CopyTo(changed,end);
        return changed;
    }
}

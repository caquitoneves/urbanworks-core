using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Text.Json;
using Urbanworks.Application;
using Urbanworks.Domain;

internal static class JunctionChecks
{
    static void Assert(bool ok,string name)
    {
        if(!ok)throw new InvalidOperationException(name);
    }
    internal static void Run()
    {
        var dir=new DirectoryInfo(Environment.CurrentDirectory);
        while(dir!=null && !File.Exists(Path.Combine(dir.FullName,"packs/usa/roads.json")))dir=dir.Parent;
        using var data=JsonDocument.Parse(File.ReadAllText(Path.Combine(dir.FullName,"packs/usa/roads.json")));
        var catalog=data.RootElement.GetProperty("profiles").EnumerateArray().ToDictionary(
            p=>p.GetProperty("id").GetString(),p=>JsonSerializer.Deserialize<Band[]>(p.GetProperty("elements").GetRawText(),
            new JsonSerializerOptions{IncludeFields=true}));
        const string ave="avenida-canteiro",local="local-mao-dupla",collector="one-way-collector";
        Alignment PathOf(string id,Point a,Point b,Point? h=null)
        {
            Assert(Alignment.TryCreate(a,h??(a+b)*.5,b,catalog[id].Sum(x=>x.width),out var axis,out var error),error);
            return axis;
        }
        void Add(Sketchbook city,string id,double x,double z,double xx,double zz,Point? h=null)
        {
            var axis=PathOf(id,new Point(x,z),new Point(xx,zz),h);
            Assert(city.Commit(city.Propose(id,axis,out var error)),id+" "+error);
        }
        // Esquina: passeio nunca mais estreito que a menor largura das bocas, meio-fio
        // tangente aos braços nas duas pontas e sem quinas ao longo da concordância.
        string Quality(JunctionPatch patch,string name)
        {
            double Angle(Point a,Point b)=>Math.Abs(Math.Atan2(a.Left.Dot(b)*-1,a.Dot(b)))*180/Math.PI;
            double DistanceTo(Point p,Point[] line)
            {
                double best=double.MaxValue;
                for(int i=1;i<line.Length;i++)
                {
                    var d=line[i]-line[i-1];double len2=d.Dot(d);
                    double k=len2<1e-18?0:Math.Max(0,Math.Min(1,(p-line[i-1]).Dot(d)/len2));
                    best=Math.Min(best,(p-(line[i-1]+d*k)).Length);
                }
                return best;
            }
            int rounded=0;double worstWidth=double.MaxValue,worstTurn=0;
            foreach(var c in patch.Corners.Where(c=>c.Filleted))
            {
                rounded++;
                double need=Math.Min(c.WidthFrom,c.WidthTo);
                if(need>1e-9)
                    foreach(var (q,other) in c.Curb.Select(q=>(q,c.Back)).Concat(c.Back.Select(q=>(q,c.Curb))))
                    {
                        // Tolerância de corda do domínio: a borda é poligonal, o arco verdadeiro não.
                        double width=DistanceTo(q,other);
                        worstWidth=Math.Min(worstWidth,width/need);
                        Assert(width>need-Alignment.ChordTolerance,$"{name}: passeio estreito na esquina ({width:F3} m de {need:F3} m)");
                    }
                var first=c.Curb[1]-c.Curb[0];var last=c.Curb[c.Curb.Length-1]-c.Curb[c.Curb.Length-2];
                // O arco é discretizado a cada 7,5°: a primeira corda desvia até metade do passo.
                double ea=Angle(first,c.U*-1),eb=Angle(last,c.V);
                Assert(ea<4 && eb<4,$"{name}: meio-fio sem tangência na boca ({ea:F1}° e {eb:F1}°)");
                for(int i=2;i<c.Curb.Length;i++)
                {
                    var a=c.Curb[i-1]-c.Curb[i-2];var b=c.Curb[i]-c.Curb[i-1];
                    if(a.Length<1e-6 || b.Length<1e-6)continue;
                    worstTurn=Math.Max(worstTurn,Angle(a,b));
                }
                Assert(worstTurn<8,$"{name}: quina de {worstTurn:F1}° no meio-fio");
            }
            Assert(rounded>0,name+": nenhuma esquina concordada");
            return $"{rounded} esquinas concordadas, passeio ≥ {(worstWidth==double.MaxValue?1:worstWidth):P0} da menor largura, maior deflexão {worstTurn:F1}°";
        }

        void Check(Sketchbook city,string name,int degree)
        {
            var arms=city.Layout.Groups.Single(x=>x.Count==degree);
            var patch=arms[0].Patch;
            Assert(patch!=null && patch.Area>0 && patch.Contour.Count>degree*2,name);
            foreach(var arm in arms)
            {
                var bands=catalog[arm.Road.ProfileId];
                for(int i=0;i<bands.Length;i++)
                {
                    var faces=patch.Faces.Where(x=>x.RoadId==arm.Road.Id && x.BandIndex==i).ToArray();
                    Assert(faces.Length==2 && faces.All(x=>x.Kind==bands[i].kind),"Banda "+i);
                    var cut=faces[0];
                    var path=arm.Road.Path;
                    var row=JunctionLayout.Section(path,arm.Station);
                    var lateral=path.TangentAt(path.ParameterAtDistance(arm.Station)).Left;
                    double from=(row.left-cut.B.P).Dot(lateral);
                    double to=(row.left-cut.C.P).Dot(lateral);
                    Assert(Math.Abs(Math.Min(from,to)-bands.Take(i).Sum(b=>b.width))<1e-6 &&
                        Math.Abs(Math.Abs(to-from)-bands[i].width)<1e-6 && (from>to)==arm.Start,"Orientação "+i);
                }
            }
            Assert(patch.Faces.All(t=>(t.B.P-t.A.P).Left.Dot(t.C.P-t.A.P)>0),"Inversão");
            var bytes=city.Save();
            var copy=Sketchbook.Open(bytes,catalog);
            var restored=copy.Layout.Groups.Single(x=>x.Count==degree)[0].Patch;
            Assert(bytes.SequenceEqual(copy.Save()) && patch.Contour.SequenceEqual(restored.Contour),"Persistência");
            city.Undo();city.Redo();
            Assert(bytes.SequenceEqual(city.Save()),"Histórico");
            Console.WriteLine($"{name}: {degree} braços, {patch.Faces.Count} triângulos, {patch.Area:F2} m² · {Quality(patch,name)}");
        }

        var t=new Sketchbook(catalog);
        Add(t,ave,-100,0,100,0);Add(t,local,0,-100,0,0);
        Check(t,"T com canteiro e rua local",3);
        var x=new Sketchbook(catalog);
        Add(x,ave,-100,0,100,0);Add(x,collector,0,-100,0,100);
        Check(x,"X com coletora assimétrica",4);
        var y=new Sketchbook(catalog);
        Add(y,ave,-100,0,0,0);Add(y,local,0,0,65,85);Add(y,collector,80,-80,0,0);
        Check(y,"Três larguras",3);
        var curve=new Sketchbook(catalog);
        Add(curve,ave,-100,0,100,0,new Point(0,25));
        Add(curve,"bike-collector",0,12.5,0,-100,new Point(12,-40));
        Check(curve,"T curvo com ciclovia",3);
        var ll=new Sketchbook(catalog);
        Add(ll,local,-100,0,100,0);Add(ll,local,0,-100,0,100);
        Check(ll,"X rua local × rua local",4);
        var aa=new Sketchbook(catalog);
        Add(aa,ave,-100,0,100,0);Add(aa,ave,0,-100,0,100);
        Check(aa,"X avenida × avenida",4);
        var ob=new Sketchbook(catalog);
        Add(ob,ave,-100,0,100,0);Add(ob,collector,-50,-86.6,50,86.6);
        Check(ob,"X oblíquo 60° avenida × coletora",4);
        foreach(int deg in new[]{45,60,90,120,135})
        {
            var tt=new Sketchbook(catalog);
            double r=deg*Math.PI/180;
            Add(tt,ave,-100,0,100,0);Add(tt,local,0,0,100*Math.Cos(r),-100*Math.Sin(r));
            Check(tt,$"T a {deg}° avenida × rua local",3);
        }
        var invalid=new Sketchbook(catalog);
        Add(invalid,ave,-100,0,0,0);
        var before=invalid.Save();
        Assert(invalid.Propose(local,PathOf(local,new Point(0,0),new Point(100,0)),out var reason)==null &&
            reason.Contains("transição") && before.SequenceEqual(invalid.Save()),"Transição implícita");
        Console.WriteLine("Transição recusada sem mutação");
        for(int i=1;i<=30;i++)
        {
            Add(t,ave,-100,200*i,100,200*i);
            Add(t,local,0,200*i-100,0,200*i);
        }
        long node=t[0].EndId;
        var timings=new List<double>();
        for(int i=0;i<51;i++)
        {
            var timer=Stopwatch.StartNew();
            var move=t.Move(node,new Point(2+i*.01,1),out var error);
            Assert(move!=null && move.Rebuilt==1,error+" Recalcular somente a junção alterada");
            if(i>0)timings.Add(timer.Elapsed.TotalMilliseconds);
        }
        timings.Sort();
        Console.WriteLine("Nó compartilhado deslocado: "+Quality(t.Layout.Groups.Single(g=>g.Any(a=>a.Road==t[0])&&g.Count==3)[0].Patch,"Nó deslocado"));
        Console.WriteLine($"31 junções, 50 prévias, 1 reconstruída por operação. Mediana {timings[25]:F3} ms, p95 {timings[47]:F3} ms");
        Picking(catalog,Add);
        Reshaping(catalog,Add);
        Extending(catalog,Add);
    }

    // Prolongamentos virtuais: só pontas livres, no sentido de saída; o cruzamento
    // de dois prolongamentos tem precedência; uma ponta conectada deixa de ser referência.
    static void Extending(Dictionary<string,Band[]> catalog,Action<Sketchbook,string,double,double,double,double,Point?> add)
    {
        var city=new Sketchbook(catalog);
        add(city,"local-mao-dupla",0,0,100,0,null);
        add(city,"local-mao-dupla",200,50,200,150,null);
        Assert(city.Extensions().Count==4,"Quatro pontas livres");
        Assert(city.SnapToExtension(new Point(150,.8),2,out var ray) && !ray.Crossing &&
            Math.Abs(ray.Point.X-150)<1e-9 && Math.Abs(ray.Point.Z)<1e-9 && ray.First.Direction.X>.999,"Prolongamento do eixo");
        Assert(city.SnapToExtension(new Point(200.6,-.7),2,out var cross) && cross.Crossing &&
            (cross.Point-new Point(200,0)).Length<1e-9,"Cruzamento de prolongamentos");
        Assert(!city.SnapToExtension(new Point(150,30),2,out _),"Fora dos prolongamentos");
        Assert(!city.SnapToExtension(new Point(50,.5),2,out _),"Sem prolongamento sobre a própria via");
        Assert(city.FreeEnd(city[0].EndId,out var arrival) && arrival.X>.999,"Chegada tangente na ponta livre");
        // Continuidade: a nova via segue a tangente de chegada e a ponta deixa de ser livre.
        add(city,"local-mao-dupla",100,0,150,0,null);
        Assert(city.Degree(city[0].EndId)==2 && !city.FreeEnd(city[0].EndId,out _) && city.Extensions().Count==4,"Continuidade tangencial");
        Assert(city.SnapToExtension(new Point(199.5,1),2,out var after) && after.Crossing && (after.First.Origin.X==150 || after.Second.Origin.X==150),"Prolongamento da nova ponta");
        Console.WriteLine("Prolongamentos: eixo, cruzamento de dois prolongamentos, ponta conectada e continuidade tangencial.");
    }

    // Edição da curva: mesma via, mesmas pontas, prévia isolada, recusa sem mutação,
    // histórico por operação e persistência no UWR1 sem mudança de formato.
    static void Reshaping(Dictionary<string,Band[]> catalog,Action<Sketchbook,string,double,double,double,double,Point?> add)
    {
        var city=new Sketchbook(catalog);
        add(city,"local-mao-dupla",0,0,200,0,null);
        add(city,"local-mao-dupla",200,0,200,100,null);
        add(city,"local-mao-dupla",60,-40,140,-40,null);
        var road=city[0];
        var saved=city.Save();
        var change=city.Reshape(road.Id,new Point(100,30),out var error);
        Assert(change!=null && city.Save().AsSpan().SequenceEqual(saved),"Prévia de curva isolada: "+error);
        Assert(city.Commit(change),"Aplicar curva");
        var shaped=city.Road(road.Id);
        Assert(shaped.StartId==road.StartId && shaped.EndId==road.EndId && city.Degree(road.EndId)==2 &&
            shaped.Path.Start.X==0 && shaped.Path.End.X==200 && Math.Abs(shaped.Path.Control.Z-30)<1e-12,"Curva preserva pontas e IDs");
        var curved=city.Save();
        var reopened=Sketchbook.Open(curved,catalog);
        Assert(Math.Abs(reopened.Road(road.Id).Path.Control.Z-30)<1e-12 && reopened.Save().AsSpan().SequenceEqual(curved),"Curva no UWR1");
        Assert(city.Reshape(road.Id,new Point(100,-90),out error)==null && error=="A curva criaria outro cruzamento" &&
            city.Save().AsSpan().SequenceEqual(curved),"Curva recusada sem mutação");
        var straight=city.Straighten(road.Id,out error);
        Assert(straight!=null && city.Commit(straight) && JunctionLayout.Straight(city.Road(road.Id).Path),"Retificar: "+error);
        // Desfazer não devolve IDs ao contador: compara-se a rede, não o cabeçalho.
        string Roads(Sketchbook book)=>string.Join("|",Enumerable.Range(0,book.Count).Select(i=>book[i]).Select(r=>
            $"{r.Id}:{r.ProfileId}:{r.Path.Start.X},{r.Path.Start.Z}:{r.Path.Control.X},{r.Path.Control.Z}:{r.Path.End.X},{r.Path.End.Z}:{string.Join(",",r.NodeIds)}"));
        city.Undo();
        Assert(Roads(city)==Roads(Sketchbook.Open(curved,catalog)),"Desfazer retificação");
        city.Undo();
        Assert(Roads(city)==Roads(Sketchbook.Open(saved,catalog)),"Desfazer curva");
        city.Redo();city.Redo();
        Assert(JunctionLayout.Straight(city.Road(road.Id).Path),"Refazer");
        Console.WriteLine("Edição de curva: prévia isolada, pontas e IDs preservados, UWR1, recusa, desfazer e refazer.");
    }

    // Seleção contextual: nó > junção > seção da via, sobre o estado canônico.
    static void Picking(Dictionary<string,Band[]> catalog,Action<Sketchbook,string,double,double,double,double,Point?> add)
    {
        var city=new Sketchbook(catalog);
        add(city,"avenida-canteiro",-100,0,100,0,null);
        add(city,"local-mao-dupla",0,0,0,-250,null);
        var node=city.Pick(new Point(.2,-.1),.5);
        Assert(node.Kind==PickKind.Node && node.Arms==3,"Seleção do nó em T");
        long localId=-1;
        for(int i=0;i<city.Count;i++)if(city[i].ProfileId=="local-mao-dupla")localId=city[i].Id;
        var lane=city.Pick(new Point(1.5,-200),.5);
        Assert(lane.Kind==PickKind.Road && lane.RoadId==localId && lane.Span==2 && lane.BandKind=="TravelLane" &&
            Math.Abs(lane.Station-200)<1e-6 && Math.Abs(lane.Offset-1.5)<1e-6,"Seleção de faixa e segmento");
        Assert(city.Pick(new Point(-5,-200),.5).BandKind=="Sidewalk","Calçada da via local");
        Assert(city.Pick(new Point(60,1),.5).BandKind=="Median","Canteiro central");
        Assert(city.Pick(new Point(60,-9),.5).BandKind=="BikeLane","Ciclovia");
        Assert(city.Pick(new Point(60,-12),.5).BandKind=="Sidewalk","Calçada da avenida");
        Assert(city.Pick(new Point(60,40),.5).IsEmpty,"Fora da rede");
        var patch=city.Layout.Groups.Single(g=>g.Count==3)[0].Patch;
        var corner=patch.Corners[0];
        int mid=corner.Curb.Length/2;
        var sidewalk=city.Pick((corner.Curb[mid]+corner.Back[mid])*.5,.5);
        Assert(sidewalk.Kind==PickKind.Junction && sidewalk.BandKind=="Sidewalk" && sidewalk.Arms==3,"Calçada da esquina");
        var common=city.Pick(new Point(1.5,-2.5),.5);
        Assert(common.Kind==PickKind.Junction && common.BandKind=="TravelLane","Leito da junção");
        long revision=city.Revision;
        city.Undo();
        var after=city.Pick(new Point(1.5,-2.5),.5);
        Assert(after.Kind==PickKind.Road && after.Revision!=revision,"Seleção após desfazer");
        city.Redo();
        Assert(city.Pick(new Point(1.5,-2.5),.5).SameTarget(common),"Seleção após refazer");
        Console.WriteLine("Seleção contextual: nó, junção, esquina, faixa, segmento, desfazer e refazer.");
    }
}

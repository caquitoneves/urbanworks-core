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
        foreach(var entry in data.RootElement.GetProperty("profiles").EnumerateArray())
        {
            var id=entry.GetProperty("id").GetString();
            var bands=catalog[id];
            var total=entry.GetProperty("width").GetDouble();
            Assert(RoadSection.TryCreate(bands,total,out var section,out var why),id+" "+why);
            Assert(!RoadSection.TryCreate(bands,total+.25,out _,out _),"largura incompatível");
            foreach(double bend in new[]{0d,45d,-130d})
            {
                var path=PathOf(id,new Point(0,0),new Point(320,0),new Point(160,bend));
                var network=new Sketchbook(catalog);
                Assert(network.Commit(network.Propose(id,path,out var failure)),id+" "+failure);
                var cursor=section.Scan();
                double edge=0;
                while(cursor.MoveNext())
                {
                    Assert(cursor.From==edge && Math.Abs(cursor.To-edge-bands[cursor.Index].width)<1e-7,"intervalos "+id);
                    var mirror=section.Scan(true);
                    while(mirror.MoveNext() && mirror.Index!=cursor.Index){}
                    Assert(Math.Abs(mirror.From+cursor.To-total)<1e-7 && Math.Abs(mirror.To+cursor.From-total)<1e-7,"boca "+id);
                    foreach(double parameter in new[]{.15,.5,.85})
                    {
                        var p=path.At(parameter)+path.TangentAt(parameter).Left*((total-cursor.From-cursor.To)*.5);
                        var hit=network.Pick(p,.01);
                        Assert(hit.Kind==PickKind.Road && hit.Band==cursor.Index && hit.BandKind==bands[cursor.Index].kind,
                            $"seção {id} curva {bend} t={parameter} faixa {cursor.Index} obtida {hit.Band}");
                    }
                    edge=cursor.To;
                }
                Assert(edge==total,"limite externo");
            }
        }
        Console.WriteLine($"U04.1 · {catalog.Count} perfis em reta e duas curvas, seleção e bocas espelhadas");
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
        StageEChecks.Run(catalog,Add,t,x,y,curve,ob);
        void Transition(string source,string target,bool reverse=false,bool bend=false)
        {
            var city=new Sketchbook(catalog);
            Add(city,source,-150,0,0,0);
            var before=city.Save();
            var original=State(city);
            var end=new Point(150,bend?50:0);
            var origin=new Point(0,0);
            var path=PathOf(target,reverse?end:origin,reverse?origin:end,new Point(75,0));
            var change=city.Propose(target,path,out var why);
            Assert(change!=null && before.SequenceEqual(city.Save()),source+" → "+target+" "+why);
            Assert(city.Commit(change),"confirmar transição");
            var node=city[0].EndId;
            var taper=city.Layout.ArmsAt(node)[0].Patch;
            Assert(taper.IsTransition && taper.Area>0 && taper.Faces.All(f=>f.BandIndex>=0 &&
                catalog[city.Road(f.RoadId).ProfileId][f.BandIndex].kind==f.Kind),"origem das bandas");
            double half=city.Layout.Trim(city[0].Id,false);
            Assert(half==city.Layout.Trim(city[1].Id,!reverse),"recortes simétricos");
            if(!bend)Assert(Math.Abs(taper.Area-half*(city[0].Path.Width+path.Width))<1e-6,"área sem buracos");
            Assert(city.Pick(new Point(half*.5,0),.1).Kind==PickKind.Junction,"seleção na transição");
            var after=city.Save();
            var opened=Sketchbook.Open(after,catalog);
            Assert(opened.Layout.ArmsAt(node)[0].Patch.IsTransition && opened.Save().SequenceEqual(after),"persistência");
            city.Undo();Assert(original==State(city) && city.Layout.Trim(city[0].Id,false)==0,"desfazer transição");
            city.Redo();Assert(after.SequenceEqual(city.Save()),"refazer transição");
        }
        Transition(local,ave);
        Transition(ave,local,true);
        Transition(local,"bike-collector",false,true);
        Transition("four-lane-arterial",ave);
        Transition("one-way-collector","one-way-arterial");
        Transition("tree-lined-local","grand-boulevard");
        Console.WriteLine("U04.2 · transições de perfil, área, seleção, histórico e persistência");
        // Cena do ensaio em Play (três pares em X de -120 a 120). Com subida de 32 m, a local
        // termina em Z=-16 e sua borda (Z=-10) invade a avenida do par central (borda em Z=-13,6):
        // recusa espacial correta, sem mutação. Com subida de 16 m sobra folga e a cena é válida.
        SpatialDiagnostic? probeHit=null;
        string ProbeScene(double rise)
        {
            probeHit=null;
            var city=new Sketchbook(catalog);
            void Pair(string a,string b,double z,double up)
            {
                Add(city,a,-120,z,0,z);
                var path=PathOf(b,new Point(0,z),new Point(120,z+up),new Point(60,z));
                var before=city.Save();
                var change=city.Propose(b,path,out var why,out var diag);
                if(change==null)
                {
                    Assert(before.SequenceEqual(city.Save()),"recusa sem mutação");
                    probeHit=diag;
                    throw new OperationCanceledException(why);
                }
                Assert(city.Commit(change),b+" "+why);
            }
            Pair(local,ave,48,0);
            Pair("four-lane-arterial",ave,0,0);
            try{Pair("bike-collector",local,-48,rise);}
            catch(OperationCanceledException e){return e.Message+"|"+city.Count;}
            int transitions=0;
            foreach(var g in city.Layout.Groups)if(g.Count==2 && g[0].Patch!=null && g[0].Patch.IsTransition)transitions++;
            return "ok|"+city.Count+"|"+transitions;
        }
        var invalid=ProbeScene(32);
        Assert(invalid.StartsWith("As vias se sobrepõem") && invalid.EndsWith("|5") && probeHit.HasValue &&
            probeHit.Value.Kind==SpatialDiagnosticKind.FootprintOverlap,"Cena do ensaio: invasão da avenida recusada "+invalid);
        Console.WriteLine($"Cena do ensaio com subida de 32 m: recusa {probeHit.Value.Kind} entre as vias {probeHit.Value.FirstRoadId} e {probeHit.Value.SecondRoadId} em ({probeHit.Value.Location.X:F1}; {probeHit.Value.Location.Z:F1}), 5 trechos mantidos");
        var valid=ProbeScene(16);
        Assert(valid=="ok|6|3","Cena do ensaio afastada: seis trechos e três transições "+valid);
        Console.WriteLine("Cena do ensaio com subida de 16 m: 6 trechos e 3 transições");
        // Recusas específicas da transição, sempre sem mutação.
        string Refused(Action<Sketchbook> setup,string profile,Point from,Point to)
        {
            var city=new Sketchbook(catalog);
            setup(city);
            var before=city.Save();
            var change=city.Propose(profile,PathOf(profile,from,to),out var why,out var diag);
            Assert(change==null && before.SequenceEqual(city.Save()),"recusa sem mutação: "+profile+" "+why);
            return why+" ["+(diag.HasValue?diag.Value.Kind.ToString():"-")+"]";
        }
        string shortRun=Refused(c=>Add(c,local,-8,0,0,0),ave,new Point(0,0),new Point(150,0));
        Assert(shortRun.StartsWith("Espaço insuficiente para transição de perfil"),"Transição curta "+shortRun);
        string opposed=Refused(c=>Add(c,"one-way-collector",-150,0,0,0),"one-way-arterial",new Point(150,0),new Point(0,0));
        Assert(opposed.StartsWith("Sentidos incompatíveis para transição em linha"),"Mão única oposta "+opposed);
        // Vizinho fora da rua local e fora da avenida recortada, mas dentro do alargamento da transição.
        string neighbour=Refused(c=>{Add(c,local,-150,0,0,0);Add(c,local,-60,-18,10,-18);},ave,new Point(0,0),new Point(150,0));
        Assert(neighbour.StartsWith("A transição invade outra superfície") || neighbour.StartsWith("As vias se sobrepõem"),"Transição contra vizinho "+neighbour);
        var clear=new Sketchbook(catalog);
        Add(clear,local,-150,0,0,0);Add(clear,local,-60,-30,10,-30);Add(clear,ave,0,0,150,0);
        Assert(clear.Count==3,"Vizinho afastado aceito");
        Console.WriteLine("Recusas de transição: "+shortRun+" · "+opposed+" · "+neighbour);
        // Mudança de perfil de uma via existente cria a transição no nó em linha.
        var revise=new Sketchbook(catalog);
        Add(revise,local,-150,0,0,0);Add(revise,local,0,0,150,0);
        long joint=revise[0].EndId;
        Assert(revise.Layout.ArmsAt(joint)[0].Patch==null,"continuidade direta antes da troca");
        var plain=State(revise);var plainBytes=revise.Save();
        var swap=revise.ChangeProfile(revise[1].Id,ave,out var swapWhy);
        Assert(swap!=null && plainBytes.SequenceEqual(revise.Save()),"troca de perfil: prévia isolada "+swapWhy);
        Assert(revise.Commit(swap) && revise.Layout.ArmsAt(joint)[0].Patch.IsTransition,"troca de perfil cria transição");
        var swapped=revise.Save();
        Assert(Sketchbook.Open(swapped,catalog).Layout.ArmsAt(joint)[0].Patch.IsTransition,"troca de perfil: reabertura");
        revise.Undo();Assert(State(revise)==plain && revise.Layout.ArmsAt(joint)[0].Patch==null,"troca de perfil: desfazer");
        revise.Redo();Assert(swapped.SequenceEqual(revise.Save()),"troca de perfil: refazer");
        Console.WriteLine("Troca de perfil em via existente: transição criada, prévia isolada, UWR1, desfazer e refazer");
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
        Relating(catalog,Add);
        Cornering(catalog,Add);
        Guiding(catalog,Add);
        Diagnostics(catalog);
        Topology(catalog);
        Reversing(catalog);
    }

    // Estado completo e exato da rede (ordem, IDs, nós, geometria e greide em "R").
    static string State(Sketchbook book)
    {
        string P(Point q)=>q.X.ToString("R")+","+q.Z.ToString("R");
        return string.Join("\n",Enumerable.Range(0,book.Count).Select(i=>book[i]).Select(r=>
            $"{r.Id}|{r.ProfileId}|{r.Path.Width:R}|{P(r.Path.Start)}|{P(r.Path.Control)}|{P(r.Path.End)}|" +
            $"{r.Path.Grade.StartHeight:R},{r.Path.Grade.EndHeight:R},{r.Path.Grade.StartSlope:R},{r.Path.Grade.EndSlope:R}|" +
            $"{string.Join(",",r.NodeIds)}"));
    }

    // Maior afastamento entre a geometria original e a união das partes.
    static double Gap(Alignment original,params Alignment[] parts)
    {
        double worst=0;
        for(int i=0;i<=400;i++)
        {
            var q=original.At(i/400.0);
            worst=Math.Max(worst,parts.Min(x=>(x.At(x.Project(q))-q).Length));
        }
        foreach(var x in parts)
            for(int i=0;i<=200;i++)
            {
                var q=x.At(i/200.0);
                worst=Math.Max(worst,(original.At(original.Project(q))-q).Length);
            }
        return worst;
    }

    static void Topology(Dictionary<string,Band[]> catalog)
    {
        Alignment Make(string id,Point a,Point c,Point b)
        {
            Assert(Alignment.TryCreate(a,c,b,catalog[id].Sum(x=>x.width),out var path,out var e),e);
            return path;
        }
        void Put(Sketchbook book,string id,Point a,Point c,Point b)
            =>Assert(book.Commit(book.Propose(id,Make(id,a,c,b),out var e)),id+" "+e);
        const string local="local-mao-dupla";

        // 1. Reta de 300 m com ramal na ponta: divisão, desfazer, refazer, UWR1 e fusão.
        var city=new Sketchbook(catalog);
        Put(city,local,new Point(0,0),new Point(150,0),new Point(300,0));
        Put(city,local,new Point(300,0),new Point(300,50),new Point(300,100));
        var original=city[0];
        long branchNode=original.EndId;
        var before=State(city);var beforeBytes=city.Save();
        var allNodes=new HashSet<long>(Enumerable.Range(0,city.Count).SelectMany(i=>city[i].NodeIds));
        var allRoads=new HashSet<long>(Enumerable.Range(0,city.Count).Select(i=>city[i].Id));
        var split=city.Split(original.Id,new Point(150,.5),out var error);
        Assert(split!=null && city.Save().AsSpan().SequenceEqual(beforeBytes),"Divisão: prévia isolada "+error);
        Assert(city.Commit(split),"Divisão aplicada");
        var a=city.Road(original.Id);
        var b=city[city.Count-1];
        Assert(city.Count==3 && !allRoads.Contains(b.Id) && b.Id>allRoads.Max(),"Divisão: ID novo de via, sem reutilizar");
        long cut=a.EndId;
        Assert(cut==b.StartId && !allNodes.Contains(cut) && cut>allNodes.Max(),"Divisão: ID novo de nó");
        Assert(a.StartId==original.StartId && b.EndId==branchNode && city.Degree(branchNode)==2 && city.Degree(cut)==2,
            "Divisão: pontas, ramal e conectividade preservados");
        Assert(a.ProfileId==local && b.ProfileId==local && a.Path.Width==original.Path.Width && b.Path.Width==original.Path.Width,"Divisão: perfil preservado");
        double straightGap=Gap(original.Path,a.Path,b.Path);
        Assert(straightGap<1e-9 && Math.Abs(a.Path.Length+b.Path.Length-original.Path.Length)<1e-9,"Divisão: geometria da reta "+straightGap);
        Assert(city.Layout.Trim(a.Id,false)==0 && city.Layout.Trim(b.Id,true)==0,"Divisão: nó em linha sem recorte");
        // Via entre junções: atravessa o nó de divisão, para no ramal.
        Assert(city.Stretch(a.Id).Select(r=>r.Id).SequenceEqual(new[]{a.Id,b.Id}) &&
            city.Stretch(b.Id).Select(r=>r.Id).SequenceEqual(new[]{a.Id,b.Id}),"Trecho atravessa a continuidade e para na esquina em L");
        var afterSplit=State(city);var splitBytes=city.Save();
        Assert(State(Sketchbook.Open(splitBytes,catalog))==afterSplit && Sketchbook.Open(splitBytes,catalog).Save().AsSpan().SequenceEqual(splitBytes),"Divisão: UWR1");
        city.Undo();
        Assert(State(city)==before && city.Degree(cut)==0,"Divisão: desfazer restaura IDs e geometria");
        city.Redo();
        Assert(State(city)==afterSplit,"Divisão: refazer");
        var merge=city.Merge(cut,out error);
        Assert(merge!=null && city.Save().AsSpan().SequenceEqual(splitBytes),"Fusão: prévia isolada "+error);
        Assert(merge.Replaced.Count==1 && merge.Replaced[b.Id]==a.Id && merge.RemovedRoads.Single().Id==b.Id,"Fusão: substituição registrada");
        Assert(merge.RetiredNodes.Contains(cut),"Fusão: nó de divisão registrado como retirado");
        Assert(!split.RetiredNodes.Contains(original.StartId) && !split.RetiredNodes.Contains(branchNode),"Divisão: pontas nunca retiradas");
        Assert(city.Commit(merge),"Fusão aplicada");
        var m=city.Road(a.Id);
        Assert(city.Count==2 && city.Road(b.Id)==null && city.Successor(b.Id)==a.Id && city.Degree(cut)==0,"Fusão: ID sobrevivente determinístico");
        Assert(m.StartId==original.StartId && m.EndId==branchNode && city.Degree(branchNode)==2,"Fusão: conectividade");
        Assert(Gap(original.Path,m.Path)<1e-9 && (m.Path.Control-original.Path.Control).Length<1e-9,"Fusão: geometria original");
        var afterMerge=State(city);var mergeBytes=city.Save();
        Assert(State(Sketchbook.Open(mergeBytes,catalog))==afterMerge,"Fusão: UWR1");
        city.Undo();
        Assert(State(city)==afterSplit && city.Successor(b.Id)==b.Id && city.Degree(cut)==2,"Fusão: desfazer restaura ID removido, nó e referências");
        city.Redo();
        Assert(State(city)==afterMerge,"Fusão: refazer");
        city.Undo();city.Undo();
        Assert(State(city)==before,"Desfazer em cadeia até a rede original");
        Console.WriteLine($"Divisão e fusão em reta: afastamento {straightGap:E1} m, IDs novos {b.Id}/{cut}, sobrevivente {a.Id}");

        // 2. Divisão sobre passagem existente reaproveita o ID dessa passagem.
        var passage=original.NodeIds[1];
        var onNode=city.Split(original.Id,original.Position(1),out error);
        Assert(onNode!=null && city.Commit(onNode) && city.Road(original.Id).EndId==passage,"Divisão sobre passagem existente "+error);
        city.Undo();

        // 3. Bézier: subdivisão exata e reconstrução da alça na fusão.
        var curve=new Sketchbook(catalog);
        Put(curve,local,new Point(0,0),new Point(100,80),new Point(200,0));
        var arc=curve[0];
        var cs=curve.Split(arc.Id,arc.Path.At(.37),out error);
        Assert(cs!=null && curve.Commit(cs),"Divisão de curva "+error);
        var c1=curve.Road(arc.Id);var c2=curve[1];
        double curveGap=Gap(arc.Path,c1.Path,c2.Path);
        Assert(curveGap<1e-9 && (c1.Path.TangentAt(1)-c2.Path.TangentAt(0)).Length<1e-12,"Divisão de curva sem alteração "+curveGap);
        Assert(curve.Layout.Trim(c1.Id,false)==0,"Curva dividida sem recorte");
        var cm=curve.Merge(c1.EndId,out error);
        Assert(cm!=null && curve.Commit(cm) && (curve.Road(arc.Id).Path.Control-arc.Path.Control).Length<1e-7,"Fusão de curva reconstrói a alça "+error);
        Assert(Gap(arc.Path,curve.Road(arc.Id).Path)<1e-7,"Fusão de curva sem alteração");
        curve.Undo();curve.Undo();
        Assert(State(curve)==State(Sketchbook.Open(curve.Save(),catalog)) && curve.Count==1,"Curva: desfazer");
        Console.WriteLine($"Divisão e fusão em Bézier: afastamento {curveGap:E1} m, alça reconstruída");

        // 4. Recusas sem mutação, com diagnóstico.
        void Refuse(Sketchbook book,Func<Sketchbook.Change> attempt,string expected,string name)
        {
            var state=book.Save();
            var change=attempt();
            Assert(change==null && book.Save().AsSpan().SequenceEqual(state),name+": recusa sem mutação");
            Console.WriteLine($"  {name}: {expected}");
        }
        string why="";
        var kink=new Sketchbook(catalog);
        Put(kink,local,new Point(0,0),new Point(50,0),new Point(100,0));
        Put(kink,local,new Point(100,0),new Point(150,25),new Point(200,50));
        Refuse(kink,()=>kink.Merge(kink[0].EndId,out why),"ângulo","Fusão com ângulo");
        Assert(why=="Há um ângulo no nó. A fusão alteraria o traçado.",why);
        var g1=new Sketchbook(catalog);
        Put(g1,local,new Point(0,0),new Point(50,0),new Point(100,0));
        Put(g1,local,new Point(100,0),new Point(150,0),new Point(200,50));
        Refuse(g1,()=>g1.Merge(g1[0].EndId,out why),"duas curvas","Reta seguida de curva tangente");
        Assert(why.StartsWith("Os trechos não formam uma única curva"),why);
        var mixed=new Sketchbook(catalog);
        Put(mixed,local,new Point(0,0),new Point(50,0),new Point(100,0));
        Put(mixed,"tree-lined-local",new Point(100,0),new Point(125,40),new Point(150,80));
        Refuse(mixed,()=>mixed.Merge(mixed[0].EndId,out why),"perfis","Perfis diferentes");
        Assert(why=="Perfis diferentes. A fusão exige o mesmo perfil.",why);
        var opposed=new Sketchbook(catalog);
        Put(opposed,"one-way-collector",new Point(0,0),new Point(50,0),new Point(100,0));
        Put(opposed,"one-way-collector",new Point(100,100),new Point(100,50),new Point(100,0));
        Refuse(opposed,()=>opposed.Merge(opposed[0].EndId,out why),"perfil assimétrico","Fusão de perfil assimétrico em sentidos opostos");
        Assert(why.StartsWith("Perfil assimétrico ao espelhamento"),why);
        var tee=new Sketchbook(catalog);
        Put(tee,local,new Point(-100,0),new Point(0,0),new Point(100,0));
        Put(tee,local,new Point(0,0),new Point(0,-50),new Point(0,-100));
        var stem=Enumerable.Range(0,tee.Count).Select(i=>tee[i]).Single(r=>r.Path.End.Z<-99);
        long hub=stem.StartId;
        Assert(tee.Degree(hub)==3,"T montado");
        Refuse(tee,()=>tee.Merge(hub,out why),"ramificação","Ramificação");
        Assert(tee.Stretch(stem.Id).Count==1,"Trecho para na junção");
        Assert(why=="O nó tem ramificação. A fusão eliminaria uma conexão.",why);
        Refuse(tee,()=>tee.Merge(stem.EndId,out why),"ponta livre","Ponta livre");
        Refuse(tee,()=>tee.Split(stem.Id,new Point(0,-7),out why),"junção","Divisão junto à junção");
        Assert(why=="Ponto muito próximo de uma junção. Divida mais longe da esquina.",why);
        Refuse(tee,()=>tee.Split(stem.Id,new Point(.2,-99.6),out why),"ponta","Divisão junto à ponta");
        Refuse(tee,()=>tee.Split(stem.Id,new Point(40,-50),out why),"fora","Divisão fora da via");
        Console.WriteLine("Topologia: recusas com diagnóstico e sem mutação.");
    }

    static void Reversing(Dictionary<string,Band[]> catalog)
    {
        const string local="local-mao-dupla";
        Alignment Make(string id,Point a,Point c,Point b,VerticalProfile grade)
        {
            double width=catalog[id].Sum(x=>x.width);
            Assert(Alignment.TryCreate(a,c,b,width,grade,out var path,out var error),error);
            return path;
        }
        void Put(Sketchbook city,string id,Point a,Point c,Point b,VerticalProfile grade)
        {
            var path=Make(id,a,c,b,grade);
            Assert(city.Commit(city.Propose(id,path,out var error)),id+" "+error);
        }

        var city=new Sketchbook(catalog);
        Put(city,local,new Point(0,0),new Point(80,35),new Point(160,0),
            new VerticalProfile(4,17,.03,-.02));
        Put(city,local,new Point(0,-100),new Point(0,-50),new Point(0,0),
            new VerticalProfile(0,4,.04,.03));
        Put(city,local,new Point(160,0),new Point(160,50),new Point(160,100),
            new VerticalProfile(17,0,-.02,-.04));
        var original=city.Road(city[0].Id);
        var originalState=State(city);
        var originalBytes=city.Save();
        double trimStart=city.Layout.Trim(original.Id,true);
        double trimEnd=city.Layout.Trim(original.Id,false);
        var preview=city.Reverse(original.Id,out var error);
        Assert(preview!=null && city.Save().AsSpan().SequenceEqual(originalBytes),"Inversão: prévia isolada "+error);
        Assert(city.Commit(preview),"Inversão aplicada");
        var reversed=city.Road(original.Id);
        Assert(reversed.Id==original.Id && reversed.StartId==original.EndId && reversed.EndId==original.StartId &&
            reversed.NodeIds.SequenceEqual(original.NodeIds.Reverse()),"Inversão: identidade e nós em ordem inversa");
        Assert(reversed.Path.Start.Equals(original.Path.End) && reversed.Path.Control.Equals(original.Path.Control) &&
            reversed.Path.End.Equals(original.Path.Start) && reversed.Path.Width==original.Path.Width,
            "Inversão: eixo e alça");
        var originalGrade=original.Path.Grade;
        var reversedGrade=reversed.Path.Grade;
        Assert(reversedGrade.StartHeight==originalGrade.EndHeight && reversedGrade.EndHeight==originalGrade.StartHeight &&
            reversedGrade.StartSlope==-originalGrade.EndSlope && reversedGrade.EndSlope==-originalGrade.StartSlope,
            "Inversão: greide");
        for(int i=0;i<=200;i++)
        {
            double t=i/200.0;
            Assert((original.Path.At(1-t)-reversed.Path.At(t)).Length<1e-9,"Inversão: geometria em planta");
            double oldHeight=original.Path.HeightAt(original.Path.DistanceAt(1-t));
            double newHeight=reversed.Path.HeightAt(reversed.Path.DistanceAt(t));
            Assert(Math.Abs(oldHeight-newHeight)<1e-9,"Inversão: geometria vertical");
        }
        Assert(city.Layout.Trim(reversed.Id,false)==trimStart && city.Layout.Trim(reversed.Id,true)==trimEnd,
            "Inversão: recortes físicos idênticos");
        var reversedState=State(city);
        var reversedBytes=city.Save();
        var reopened=Sketchbook.Open(reversedBytes,catalog);
        Assert(State(reopened)==reversedState && reopened.Save().AsSpan().SequenceEqual(reversedBytes),"Inversão: UWR1");
        city.Undo();
        Assert(State(city)==originalState,"Inversão: Undo");
        city.Redo();
        Assert(State(city)==reversedState,"Inversão: Redo");
        var again=city.Reverse(original.Id,out error);
        Assert(again!=null && city.Commit(again) && State(city)==originalState,"Inversão dupla restaura o estado exato "+error);
        Assert(State(Sketchbook.Open(city.Save(),catalog))==originalState,"Inversão dupla no UWR1");

        var asymmetric=new Sketchbook(catalog);
        Put(asymmetric,"one-way-collector",new Point(0,0),new Point(40,0),new Point(80,0),new VerticalProfile(0,0,0,0));
        var asymmetricBytes=asymmetric.Save();
        Assert(asymmetric.Reverse(asymmetric[0].Id,out error)==null &&
            error.StartsWith("Perfil assimétrico ao espelhamento") &&
            asymmetric.Save().AsSpan().SequenceEqual(asymmetricBytes),"Perfil assimétrico recusado sem mutação");

        var merge=new Sketchbook(catalog);
        Put(merge,local,new Point(0,0),new Point(40,16),new Point(80,0),new VerticalProfile(0,0,0,0));
        var whole=merge[0];
        var split=merge.Split(whole.Id,whole.Path.At(.5),out error);
        Assert(split!=null && merge.Commit(split),"Fusão oposta: divisão inicial "+error);
        var first=merge.Road(whole.Id);
        var second=Enumerable.Range(0,merge.Count).Select(i=>merge[i]).Single(r=>r.Id!=whole.Id);
        var reverseSecond=merge.Reverse(second.Id,out error);
        Assert(reverseSecond!=null && merge.Commit(reverseSecond),"Fusão oposta: inverter a parte removida "+error);
        var beforeMerge=State(merge);
        var beforeMergeBytes=merge.Save();
        var combined=merge.Merge(first.EndId,out error);
        Assert(combined!=null && merge.Save().AsSpan().SequenceEqual(beforeMergeBytes),"Fusão oposta: prévia "+error);
        Assert(combined.Replaced.Count==1 && combined.Replaced[second.Id]==first.Id &&
            combined.RemovedRoads.Single().Id==second.Id,"Fusão oposta: IDs preservados");
        Assert(merge.Commit(combined),"Fusão de sentidos opostos "+error);
        var result=merge.Road(first.Id);
        Assert(merge.Count==1 && result.StartId==whole.StartId && result.EndId==whole.EndId &&
            Gap(whole.Path,result.Path)<1e-8 && (whole.Path.Control-result.Path.Control).Length<1e-8,
            "Fusão oposta: geometria exata");
        var mergedState=State(merge);
        Assert(State(Sketchbook.Open(merge.Save(),catalog))==mergedState,"Fusão oposta: UWR1");
        merge.Undo();
        Assert(State(merge)==beforeMerge,"Fusão oposta: Undo");
        merge.Redo();
        Assert(State(merge)==mergedState,"Fusão oposta: Redo");
        Console.WriteLine("Inversão: eixo, greide, recortes, IDs, UWR1, Undo/Redo, perfil assimétrico e fusão oposta simétrica.");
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

    // Alinhamento relacional entre pontas: frente a frente, lado a lado, prolongamento e
    // tangente da alça; cede a nós e eixos, nunca conecta e não muta a rede.
    static void Relating(Dictionary<string,Band[]> catalog,Action<Sketchbook,string,double,double,double,double,Point?> add)
    {
        const string local="local-mao-dupla";
        bool Near(Point a,Point b)=>(a-b).Length<1e-9;
        Alignment Path(Point a,Point h,Point b)
        {
            Assert(Alignment.TryCreate(a,h,b,12,out var axis,out var error),error);
            return axis;
        }
        bool Align(Sketchbook book,Point cursor,Point? approach,out EndAlignment hit,double tolerance=2,
            long moving=0,long anchor=0,IReadOnlyList<AlignmentGuide> guides=null,EndAlignmentKey previous=default)
            =>book.AlignEnd(new EndAlignmentQuery{Cursor=cursor,Tolerance=tolerance,Approach=approach,
                MovingNode=moving,AnchorNode=anchor,Guides=guides,Previous=previous},out hit);
        Sketchbook Base()
        {
            var book=new Sketchbook(catalog);
            add(book,local,0,0,100,0,null);
            add(book,local,200,150,200,50,null);
            return book;
        }

        var city=Base();
        long e1=city[0].EndId,s1=city[0].StartId,e2=city[1].EndId;
        var state=State(city);
        var bytes=city.Save();

        // Duas pontas livres alinháveis: chegada oposta ao sentido de saída.
        Assert(Align(city,new Point(160,.8),new Point(-1,.01),out var facing) && facing.First.Kind==EndRelationKind.Facing &&
            facing.First.Node==e1 && !facing.Crossing && Near(facing.Position,new Point(160,0)) &&
            Math.Abs(facing.Offset-.8)<1e-9,"Relação: pontas frente a frente");
        Assert(Align(city,new Point(160,.8),new Point(1,0),out var same) && same.First.Kind==EndRelationKind.Extension &&
            !same.Key.Equals(facing.Key),"Relação: mesmo sentido é prolongamento");
        Assert(Align(city,new Point(160,.8),new Point(-Math.Cos(Math.PI/6),Math.Sin(Math.PI/6)),out var oblique) &&
            oblique.First.Kind==EndRelationKind.Extension,"Relação: direção a 30° não é frente a frente");
        Assert(Align(city,new Point(160,.8),new Point(0,0),out var undefined) && undefined.First.Kind==EndRelationKind.Extension,
            "Relação: chegada degenerada sem direção");
        // Lado a lado só com direções paralelas.
        Assert(Align(city,new Point(100.7,-60),new Point(1,0),out var abeam) && abeam.First.Kind==EndRelationKind.Abeam &&
            abeam.First.Node==e1 && Near(abeam.Position,new Point(100,-60)),"Relação: pontas lado a lado");
        Assert(!Align(city,new Point(100.7,-60),new Point(1,1),out _),"Relação: direções incompatíveis");
        Assert(Align(city,new Point(100.7,-60),new Point(Math.Cos(.1),Math.Sin(.1)),out var tilted) &&
            tilted.First.Kind==EndRelationKind.Abeam,"Relação: tolerância angular de laboratório");
        // Mesma via, ausência de candidatos e limites espaciais.
        Assert(!Align(city,new Point(160,.8),null,out _,moving:s1),"Relação: ponta da mesma via");
        Assert(!Align(city,new Point(160,.8),new Point(-1,0),out _,anchor:e1),"Relação: ponta inicial do traçado");
        Assert(!Align(new Sketchbook(catalog),new Point(160,.8),null,out _),"Relação: rede vazia");
        Assert(!Align(city,new Point(500,500),null,out _),"Relação: sem candidatos");
        Assert(Align(city,new Point(255,.5),null,out var reach) && Near(reach.Position,new Point(255,0)) &&
            !Align(city,new Point(265,.5),null,out _),"Relação: alcance espacial");
        Assert(!Align(city,new Point(double.NaN,0),null,out _) && !Align(city,new Point(160,.8),null,out _,0) &&
            !Align(city,new Point(160,.8),null,out _,double.NaN),"Relação: entradas degeneradas");
        // Prioridade: nó e eixo existentes vencem; cruzamentos vencem linhas isoladas.
        Assert(!Align(city,new Point(100.5,.5),new Point(-1,0),out _) && city.SnapToRoad(new Point(100.5,.5),2,out _,0),
            "Relação: nó existente tem precedência");
        Assert(!Align(city,new Point(50,.5),new Point(1,0),out _) && city.SnapToRoad(new Point(50,.5),2,out _,0),
            "Relação: eixo existente tem precedência");
        Assert(Align(city,new Point(200.3,1.5),new Point(1,0),out var crossing) && crossing.Crossing && crossing.HasSecond &&
            Near(crossing.Position,new Point(200,0)),"Relação: cruzamento antes da linha isolada");
        var guides=AlignmentGuides.Lines(new Point(160,-100),new Point(1,0));
        Assert(Align(city,new Point(160.5,.8),new Point(-1,0),out var guided,guides:guides) && guided.HasGuide &&
            guided.Guide.Angle==90 && Near(guided.Position,new Point(160,0)) && guided.First.Kind==EndRelationKind.Facing,
            "Relação: cruzamento com guia angular");
        // Mudança de direção: a mesma posição muda de relação conforme a chegada.
        Assert(Align(city,new Point(160,.8),new Point(-1,0),out var back) && back.Key.Equals(facing.Key) &&
            Align(city,new Point(160,.8),new Point(1,0),out var forth) && forth.Key.Equals(same.Key),"Relação: mudança de direção");
        Assert(State(city)==state && city.Save().AsSpan().SequenceEqual(bytes),"Relação: consulta sem mutação");

        // Ponta já conectada deixa de ser referência.
        var joined=Base();
        add(joined,local,100,0,100,-100,null);
        // A ponta conectada não serve de referência; resta o eixo para trás da ponta livre oposta (180°).
        Assert(joined.Degree(joined[0].EndId)==2 && Align(joined,new Point(160,.8),new Point(-1,0),out var behind) &&
            behind.First.Node==joined[0].StartId && behind.First.Kind==EndRelationKind.Rearward &&
            !joined.AlignEnd(new EndAlignmentQuery{Cursor=new Point(160,.8),Tolerance=2,Approach=new Point(-1,0),
                ExtensionsOnly=true},out _),"Relação: ponta conectada");

        // Referências concorrentes, desempate determinístico, histerese e deduplicação.
        var rival=new Sketchbook(catalog);
        add(rival,local,0,0,100,0,null);
        add(rival,local,0,40,100,40,null);
        long low=Math.Min(rival[0].EndId,rival[1].EndId),near0=rival[0].EndId,near40=rival[1].EndId;
        Assert(Align(rival,new Point(160,20),null,out var tie,25) && tie.First.Node==low &&
            Align(rival,new Point(160,20),null,out var again,25) && again.Key.Equals(tie.Key) && Near(again.Position,tie.Position),
            "Relação: desempate determinístico");
        Assert(Align(rival,new Point(160,1),null,out var held,22) && held.First.Node==near0,"Relação: referência mais próxima");
        Assert(Align(rival,new Point(160,21),null,out var fresh,22) && fresh.First.Node==near40,"Relação: sem histerese");
        Assert(Align(rival,new Point(160,21),null,out var kept,22,previous:held.Key) && kept.First.Node==near0,
            "Relação: histerese mantém a sugestão");
        Assert(Align(rival,new Point(160,34),null,out var released,22,previous:held.Key) && released.First.Node==near40,
            "Relação: histerese limitada");
        Assert(Align(rival,new Point(100.7,80),new Point(1,0),out var merged) && merged.First.Kind==EndRelationKind.Abeam &&
            merged.First.Node==low && !merged.Crossing && Near(merged.Position,new Point(100,80)),"Relação: deduplicação");

        // Reta: aceitar a sugestão confirma só a geometria; a ponta continua livre.
        var from=new Point(300,.4);
        Assert(Align(city,new Point(160,.8),new Point(160,.8)-from,out var target),"Reta: sugestão");
        var draft=city.Propose(local,Path(from,(from+target.Position)*.5,target.Position),out var error);
        Assert(draft!=null && State(city)==state && city.Save().AsSpan().SequenceEqual(bytes),"Reta: prévia sem mutação "+error);
        Assert(State(city)==state,"Reta: cancelamento");
        Assert(city.Commit(draft) && city.Count==3 && Near(city[2].Path.End,new Point(160,0)) &&
            city.Degree(e1)==1 && city.Degree(city[2].EndId)==1 && city[2].EndId>e2,"Reta: confirmação sem conexão automática");
        var drawn=State(city);
        Assert(State(Sketchbook.Open(city.Save(),catalog))==drawn,"Reta: UWR1");
        city.Undo();
        Assert(State(city)==state,"Reta: Undo");
        city.Redo();
        Assert(State(city)==drawn,"Reta: Redo");

        // Bézier: a tangente local na ponta (End-Control) coincide com o eixo da referência.
        var curved=Base();
        var control=new Point(260,0);
        Assert(Align(curved,new Point(160,.8),new Point(160,.8)-control,out var bend) && bend.First.Kind==EndRelationKind.Facing,
            "Bézier: sugestão");
        var arc=Path(new Point(260,60),control,bend.Position);
        Assert(Math.Abs(arc.TangentAt(1).Dot(bend.First.Exit)+1)<1e-12 && curved.Propose(local,arc,out error)!=null,
            "Bézier: tangente local frente a frente "+error);
        Assert(curved.AlignHandle(new Point(260.6,30),2,new Point(260,60),null,0,null,default,out var drafted) &&
            drafted.First.Kind==EndRelationKind.TangentParallel && drafted.First.Anchor==1 &&
            Near(drafted.Position,new Point(260,30)),"Bézier: alça do traçado");

        // Ajuste de alça: tangente na ponta final paralela à ponta livre vizinha.
        var shape=new Sketchbook(catalog);
        add(shape,local,0,200,100,200,null);
        add(shape,local,150,320,150,260,null);
        var road=shape[0];
        var shapeState=State(shape);
        var shapeBytes=shape.Save();
        Assert(shape.AlignHandle(new Point(100.6,120),2,road.Path.Start,road.Path.End,road.Id,null,default,out var grip) &&
            grip.First.Kind==EndRelationKind.TangentParallel && grip.First.Anchor==2 && grip.First.Node==shape[1].EndId &&
            Near(grip.Position,new Point(100,120)),"Alça: tangente paralela");
        var reshape=shape.Reshape(road.Id,grip.Position,out error);
        Assert(reshape!=null && State(shape)==shapeState && shape.Save().AsSpan().SequenceEqual(shapeBytes),"Alça: prévia "+error);
        Assert(shape.Commit(reshape),"Alça: confirmação");
        var bent=shape.Road(road.Id);
        Assert(bent.StartId==road.StartId && bent.EndId==road.EndId &&
            Math.Abs(bent.Path.TangentAt(1).X)<1e-12 && shape.Degree(road.EndId)==1,"Alça: IDs e tangente local");
        var shaped=State(shape);
        Assert(State(Sketchbook.Open(shape.Save(),catalog))==shaped,"Alça: UWR1");
        shape.Undo();
        Assert(State(shape)==shapeState,"Alça: Undo");
        shape.Redo();
        Assert(State(shape)==shaped,"Alça: Redo");
        var axis=new Sketchbook(catalog);
        add(axis,local,0,200,100,200,null);
        add(axis,local,100,320,100,260,null);
        Assert(axis.AlignHandle(new Point(100.6,120),2,axis[0].Path.Start,axis[0].Path.End,axis[0].Id,null,default,out var onAxis) &&
            onAxis.First.Kind==EndRelationKind.TangentContinuous,"Alça: tangente no eixo da ponta");
        Assert(!axis.AlignHandle(new Point(100.6,120),2,new Point(double.NaN,0),null,0,null,default,out _),"Alça: entrada degenerada");

        // Movimentação de ponta: chegada local da via, referência de outra via, sem fusão.
        var moving=Base();
        var moveState=State(moving);
        var moveBytes=moving.Save();
        var cursor=new Point(199.4,20);
        Assert(moving.ArrivalAt(e1,cursor,out var arrival) && Near(arrival,cursor),"Movimento: chegada da reta");
        Assert(Align(moving,cursor,arrival,out var slide,moving:e1) && slide.First.Node==e2 &&
            slide.First.Kind==EndRelationKind.Extension && Near(slide.Position,new Point(200,20)),"Movimento: sugestão");
        var move=moving.Move(e1,slide.Position,out error,out _);
        Assert(move!=null && State(moving)==moveState && moving.Save().AsSpan().SequenceEqual(moveBytes),"Movimento: prévia "+error);
        Assert(moving.Commit(move) && Near(moving[0].Path.End,new Point(200,20)) && moving[0].EndId==e1 &&
            moving.Degree(e1)==1 && moving.Degree(e2)==1,"Movimento: confirmação sem conexão");
        var moved=State(moving);
        Assert(State(Sketchbook.Open(moving.Save(),catalog))==moved,"Movimento: UWR1");
        moving.Undo();
        Assert(State(moving)==moveState,"Movimento: Undo");
        moving.Redo();
        Assert(State(moving)==moved,"Movimento: Redo");
        Assert(!moving.ArrivalAt(999,cursor,out _) && !joined.ArrivalAt(joined[0].EndId,cursor,out _),"Movimento: chegada indefinida");
        // Tangente local de uma curva arrastada: o controle é preservado.
        var bow=new Sketchbook(catalog);
        add(bow,local,0,400,100,400,new Point(50,450));
        var tip=new Point(110,380);
        Assert(bow.ArrivalAt(bow[0].EndId,tip,out var bowArrival),"Movimento: chegada da curva");
        var bowMove=bow.Move(bow[0].EndId,tip,out error,out _);
        Assert(bowMove!=null && (bowMove.After[0].Path.TangentAt(1)-bowArrival*(1/bowArrival.Length)).Length<1e-12,
            "Movimento: tangente local da curva "+error);
        Console.WriteLine("Alinhamento relacional: frente a frente, lado a lado, prolongamento, alça Bézier, prioridade, histerese, sem conexão automática, UWR1, Undo/Redo.");
    }

    // Etapa C.1: projeções de pontas livres, canto a 90°, alinhamento múltiplo e fechamento ortogonal.
    static void Cornering(Dictionary<string,Band[]> catalog,Action<Sketchbook,string,double,double,double,double,Point?> add)
    {
        const string local="local-mao-dupla";
        bool Near(Point a,Point b,double e=1e-9)=>(a-b).Length<e;
        double Cross(Point a,Point b)=>a.X*b.Z-a.Z*b.X;
        bool OnLine(Point p,Point origin,Point direction)=>Math.Abs(Cross(p-origin,direction))<1e-9;
        Point Turn(Point p,double degrees)
        {
            double r=degrees*Math.PI/180;
            return new Point(p.X*Math.Cos(r)-p.Z*Math.Sin(r),p.X*Math.Sin(r)+p.Z*Math.Cos(r));
        }
        Alignment Path(Point a,Point h,Point b)
        {
            Assert(Alignment.TryCreate(a,h,b,12,out var axis,out var error),error);
            return axis;
        }
        void Road(Sketchbook book,Point a,Point b,Point? h=null)=>add(book,local,a.X,a.Z,b.X,b.Z,h);
        bool Project(Sketchbook book,Point cursor,Point? approach,out EndAlignment hit,double tolerance=2,
            IReadOnlyList<AlignmentGuide> guides=null,EndAlignmentKey previous=default,long anchor=0,long moving=0)
            =>book.AlignEnd(new EndAlignmentQuery{Cursor=cursor,Tolerance=tolerance,Approach=approach,AnchorNode=anchor,
                MovingNode=moving,Guides=guides,Previous=previous},out hit);
        // O mesmo encadeamento do cliente: linhas de construção da âncora e chegada da âncora até o cursor.
        bool Corner(Sketchbook book,Point anchor,Point? incoming,Point cursor,out EndAlignment hit,
            EndAlignmentKey previous=default,long anchorNode=0)
        {
            var lines=AlignmentGuides.Construction(AlignmentGuides.Nearby(book,cursor,120,3),anchor,incoming);
            return Project(book,cursor,cursor-anchor,out hit,2,lines,previous,anchorNode);
        }

        // Projeções: perpendicular (90°/270°) e longitudinal (0°/180°) relativas à tangente local.
        var single=new Sketchbook(catalog);
        Road(single,new Point(0,0),new Point(100,0));
        long tail=single[0].EndId;
        var singleState=State(single);
        Assert(Project(single,new Point(100.5,50),new Point(0,1),out var perpendicular) &&
            perpendicular.First.Kind==EndRelationKind.Perpendicular && perpendicular.First.Node==tail && !perpendicular.Crossing &&
            Near(perpendicular.Position,new Point(100,50)) &&
            Math.Abs(perpendicular.First.Direction.Dot(single[0].Path.TangentAt(1)))<1e-12,"Projeção: perpendicular");
        Assert(Project(single,new Point(100.5,-50),new Point(0,-1),out var opposite) && Near(opposite.Position,new Point(100,-50)) &&
            opposite.Key.Equals(perpendicular.Key),"Projeção: perpendicular nos dois lados");
        Assert(!Project(single,new Point(100.5,50),new Point(1,1),out _) && !Project(single,new Point(100.5,50),null,out _) &&
            !Project(single,new Point(100.5,50),new Point(double.NaN,1),out _),"Projeção: chegada incompatível ou indefinida só cruza");
        Assert(Project(single,new Point(100.5,159),new Point(0,1),out _) && !Project(single,new Point(100.5,170),new Point(0,1),out _),
            "Projeção: distância máxima");
        Assert(!Project(single,new Point(100.5,50),new Point(0,1),out _,double.PositiveInfinity) &&
            !Project(single,new Point(double.NaN,50),new Point(0,1),out _),"Projeção: casos degenerados");
        Assert(State(single)==singleState,"Projeção: consulta sem mutação");

        var hooked=new Sketchbook(catalog);
        Road(hooked,new Point(0,0),new Point(100,0));
        Road(hooked,new Point(0,0),new Point(0,-80));
        Assert(Project(hooked,new Point(-30,.5),new Point(-1,0),out var rear) && rear.First.Kind==EndRelationKind.Rearward &&
            rear.First.Node==hooked[0].EndId && Near(rear.Position,new Point(-30,0)),"Projeção: eixo longitudinal para trás");
        Assert(!Project(hooked,new Point(50,.5),new Point(-1,0),out _) && hooked.SnapToRoad(new Point(50,.5),2,out _,0) &&
            !hooked.SnapToExtension(new Point(-30,.5),2,out _),"Projeção: para trás não cobre a própria via nem os prolongamentos");

        var reversed=new Sketchbook(catalog);
        Road(reversed,new Point(100,0),new Point(0,0));
        Assert(Project(reversed,new Point(100.5,50),new Point(0,1),out var flipped) && Near(flipped.Position,perpendicular.Position) &&
            flipped.First.Node==reversed[0].StartId,"Projeção: sentido de traçado invertido");

        var turned=new Sketchbook(catalog);
        var pivotOrigin=new Point(300,200);
        Road(turned,pivotOrigin,pivotOrigin+Turn(new Point(100,0),30));
        var turnedTip=turned[0].Path.End+Turn(new Point(0,50),30);
        Assert(Project(turned,turnedTip+Turn(new Point(.5,0),30),Turn(new Point(0,1),30),out var rotated) &&
            Near(rotated.Position,turnedTip) && rotated.First.Kind==EndRelationKind.Perpendicular,"Projeção: via rotacionada");

        var arcBook=new Sketchbook(catalog);
        Road(arcBook,new Point(0,300),new Point(100,300),new Point(50,340));
        var bow=arcBook[0].Path;
        var endNormal=bow.TangentAt(1).Left;
        Assert(Project(arcBook,bow.End+endNormal*40+bow.TangentAt(1)*.5,endNormal,out var bend) &&
            Math.Abs(bend.First.Direction.Dot(bow.TangentAt(1)))<1e-12 && OnLine(bend.Position,bow.End,endNormal) &&
            bend.First.Node==arcBook[0].EndId,"Projeção: tangente Bézier na ponta final");
        var startNormal=bow.TangentAt(0).Left;
        Assert(Project(arcBook,bow.Start+startNormal*40-bow.TangentAt(0)*.5,startNormal,out var bendStart) &&
            Math.Abs(bendStart.First.Direction.Dot(bow.TangentAt(0)))<1e-12 && OnLine(bendStart.Position,bow.Start,startNormal) &&
            bendStart.First.Node==arcBook[0].StartId,"Projeção: tangente Bézier na ponta inicial");

        var chain=new Sketchbook(catalog);
        Road(chain,new Point(0,0),new Point(100,0));
        Road(chain,new Point(100,0),new Point(100,60));
        Assert(Project(chain,new Point(100.5,-50),new Point(0,-1),out var hinge) && hinge.First.Node!=chain[0].EndId &&
            hinge.First.Node==chain[1].EndId && hinge.First.Kind==EndRelationKind.Rearward,"Projeção: ponta conectada não projeta");

        // Canto a 90° no cenário em U: a interseção deslizante do pé da referência não marca o canto.
        var u=new Sketchbook(catalog);
        Road(u,new Point(0,0),new Point(100,0));
        Road(u,new Point(100,0),new Point(100,60));
        long uA=u[0].StartId,uC=u[1].EndId;
        var uAnchor=new Point(100,60);
        var uCursor=new Point(.6,60.5);
        var sliding=AlignmentGuides.Intersections(AlignmentGuides.ReferenceLines(AlignmentGuides.Nearby(u,uCursor,120,3)),uCursor,2);
        Assert(sliding.Count>0 && sliding[0].Sliding && !Near(sliding[0].Position,new Point(0,60),1e-3),
            "Canto: interseção anterior desliza com o cursor");
        Assert(Corner(u,uAnchor,new Point(0,1),uCursor,out var uHit,anchorNode:uC) && uHit.Square && uHit.HasGuide &&
            uHit.First.Node==uA && Near(uHit.Position,new Point(0,60)) && Near(uHit.Guide.Origin,uAnchor) &&
            EndAlignment.Precedes(uHit,sliding[0],uCursor,default) && !EndAlignment.Precedes(perpendicular,sliding[0],uCursor,default),
            "Canto: cenário em U");
        var fixedLines=AlignmentGuides.Lines(new Point(.6,0),new Point(1,0));
        fixedLines.AddRange(AlignmentGuides.Lines(new Point(-50,60.5),new Point(1,0)));
        var fixedHit=AlignmentGuides.Intersections(fixedLines,uCursor,2);
        Assert(fixedHit.Count>0 && !fixedHit[0].Sliding && Near(fixedHit[0].Position,uCursor) &&
            !EndAlignment.Precedes(uHit,fixedHit[0],uCursor,default) && EndAlignment.Precedes(uHit,fixedHit[0],uCursor,uHit.Key),
            "Canto: interseção fixa mais próxima e estabilidade");
        var vertical=AlignmentGuides.Lines(uAnchor,new Point(0,1)).Where(g=>g.Angle==0).ToList();
        Assert(Project(u,uCursor,uCursor-uAnchor,out var parallelOnly,guides:vertical,anchor:uC) && !parallelOnly.Crossing &&
            Near(parallelOnly.Position,new Point(0,60.5)),"Canto: paralelas sem interseção");
        var coincident=AlignmentGuides.Lines(new Point(0,30),new Point(0,1)).Where(g=>g.Angle==0).ToList();
        Assert(Project(u,uCursor,uCursor-uAnchor,out var overlap,guides:coincident,anchor:uC) && !overlap.Crossing &&
            Near(overlap.Position,new Point(0,60.5)),"Canto: linhas coincidentes");
        Assert(!Corner(u,uAnchor,new Point(0,1),new Point(5.6,64.5),out var wide,anchorNode:uC) || !wide.Crossing,
            "Canto: fora da tolerância");
        Assert(!Corner(u,uAnchor,new Point(0,1),new Point(40,60.5),out _,anchorNode:uC),"Canto: desenho livre sem encaixe");
        Assert(!Corner(u,uAnchor,new Point(0,1),new Point(.5,.5),out _,anchorNode:uC) &&
            !Corner(u,uAnchor,new Point(0,1),new Point(50,.5),out _,anchorNode:uC),"Canto: nó e eixo existentes têm precedência");
        var loop=new Sketchbook(catalog);
        Road(loop,new Point(0,0),new Point(100,0));
        Road(loop,new Point(100,0),new Point(100,60));
        Road(loop,new Point(100,60),new Point(0,60));
        Road(loop,new Point(0,60),new Point(0,0));
        Assert(!Project(loop,new Point(-30,30.5),new Point(-1,0),out _) && !Project(loop,new Point(50,90),new Point(0,1),out _),
            "Canto: sem referência compatível");

        // Referências concorrentes: o canto da ponta A e o cruzamento do prolongamento de outra ponta.
        var rival=new Sketchbook(catalog);
        Road(rival,new Point(0,0),new Point(100,0));
        Road(rival,new Point(100,0),new Point(100,60));
        Road(rival,new Point(1.5,-100),new Point(1.5,-40));
        long rivalA=rival[0].StartId,rivalC=rival[1].EndId,rivalE=rival[2].EndId;
        var up=new Point(0,1);
        Assert(Corner(rival,uAnchor,up,new Point(.6,60.5),out var nearA,anchorNode:rivalC) && nearA.First.Node==rivalA &&
            Near(nearA.Position,new Point(0,60)),"Múltiplo: referência mais próxima");
        Assert(Corner(rival,uAnchor,up,new Point(1,60.5),out var nearE,anchorNode:rivalC) && nearE.First.Node==rivalE &&
            nearE.First.Kind==EndRelationKind.Extension && nearE.Square && Near(nearE.Position,new Point(1.5,60)),
            "Múltiplo: cruzamento concorrente com prolongamento");
        Assert(Corner(rival,uAnchor,up,new Point(1,60.5),out var keptA,nearA.Key,rivalC) && keptA.Key.Equals(nearA.Key),
            "Múltiplo: histerese");
        Assert(Corner(rival,uAnchor,up,new Point(2.4,60.3),out var freed,nearA.Key,rivalC) && freed.First.Node==rivalE,
            "Múltiplo: histerese limitada");
        Assert(Corner(rival,uAnchor,up,new Point(.75,60),out var tie1,anchorNode:rivalC) &&
            Corner(rival,uAnchor,up,new Point(.75,60),out var tie2,anchorNode:rivalC) && tie1.Key.Equals(tie2.Key) &&
            Near(tie1.Position,tie2.Position),"Múltiplo: desempate determinístico");

        // Fechamento ortogonal: canto, confirmação sem conexão, fechamento no nó A, UWR1, Undo/Redo.
        void Close(string name,Point origin,double degrees,bool mirror,double width,double height)
        {
            var book=new Sketchbook(catalog);
            Point P(double x,double z)=>origin+Turn(new Point(x,mirror?-z:z),degrees);
            var a=P(0,0);var b=P(width,0);var c=P(width,height);var d=P(0,height);
            Road(book,a,b);
            Road(book,b,c);
            long nodeA=book[0].StartId,nodeB=book[0].EndId,nodeC=book[1].EndId;
            var incoming=(c-b)*(1/(c-b).Length);
            var before=State(book);
            var bytes=book.Save();
            var cursor=P(.6,height+.5);
            Assert(Corner(book,c,incoming,cursor,out var hit,anchorNode:nodeC) && hit.Square && hit.HasGuide &&
                hit.First.Node==nodeA && hit.First.Kind==EndRelationKind.Abeam && Near(hit.Position,d) && Near(hit.Guide.Origin,c),
                name+": canto a 90°");
            var crossings=AlignmentGuides.Intersections(AlignmentGuides.ReferenceLines(AlignmentGuides.Nearby(book,cursor,120,3)),cursor,2);
            Assert(crossings.All(x=>EndAlignment.Precedes(hit,x,cursor,default)),name+": canto vence interseção deslizante");
            var draft=book.Propose(local,Path(c,(c+hit.Position)*.5,hit.Position),out var error);
            Assert(draft!=null && State(book)==before && book.Save().AsSpan().SequenceEqual(bytes),name+": prévia sem mutação "+error);
            Assert(book.Commit(draft) && book.Degree(nodeA)==1 && book.Degree(nodeC)==2,name+": confirmação sem conexão automática");
            long nodeD=book[2].EndId;
            Assert(nodeD>Math.Max(nodeA,Math.Max(nodeB,nodeC)),name+": ID novo");
            var closing=book.Propose(local,Path(hit.Position,(hit.Position+a)*.5,a),out error);
            Assert(closing!=null && book.Commit(closing),name+": fechamento "+error);
            Assert(book.Count==4 && new[]{nodeA,nodeB,nodeC,nodeD}.All(n=>book.Degree(n)==2),name+": quadra fechada");
            Assert(Math.Abs(book[2].Path.TangentAt(1).Dot(book[3].Path.TangentAt(0)))<1e-9 &&
                Math.Abs(book[3].Path.TangentAt(1).Dot(book[0].Path.TangentAt(0)))<1e-9,name+": cantos ortogonais");
            var closed=State(book);
            Assert(State(Sketchbook.Open(book.Save(),catalog))==closed,name+": UWR1");
            book.Undo();book.Undo();
            Assert(State(book)==before,name+": Undo");
            book.Redo();book.Redo();
            Assert(State(book)==closed,name+": Redo");
        }
        Close("Retângulo",new Point(0,0),0,false,100,60);
        Close("Quadrado",new Point(0,0),0,false,80,80);
        Close("U invertido",new Point(0,0),0,true,100,60);
        Close("Cadeia rotacionada",new Point(500,300),30,false,120,45);
        Close("Cadeia oblíqua",new Point(-400,250),-37,true,70,140);

        // Cadeia sem ângulo reto em B: o canto usa a guia paralela à via de baixo, a partir de C.
        var slant=new Sketchbook(catalog);
        Road(slant,new Point(0,0),new Point(100,0));
        Road(slant,new Point(100,0),new Point(130,60));
        var slantC=new Point(130,60);
        Assert(Corner(slant,slantC,(slantC-new Point(100,0))*(1/(slantC-new Point(100,0)).Length),new Point(.6,60.5),
            out var slantHit,anchorNode:slant[1].EndId) && slantHit.Square && Near(slantHit.Position,new Point(0,60)) &&
            slantHit.First.Node==slant[0].StartId,"Canto: cadeia sem ângulo reto");

        // Fechamento com uma Bézier: a tangente efetiva na ponta final (End-Control) cruza a perpendicular.
        var bez=new Sketchbook(catalog);
        Road(bez,new Point(0,0),new Point(100,0));
        Road(bez,new Point(100,0),new Point(100,80));
        var knot=new Point(40,60);
        var bezCursor=new Point(.6,60.4);
        var bezLines=AlignmentGuides.Construction(AlignmentGuides.Nearby(bez,bezCursor,120,3),knot,up);
        Assert(Project(bez,bezCursor,bezCursor-knot,out var bezHit,guides:bezLines,anchor:bez[1].EndId) && bezHit.Square &&
            Near(bezHit.Position,new Point(0,60)),"Bézier: canto com a tangente local da ponta final");
        var closingArc=Path(new Point(100,80),knot,bezHit.Position);
        Assert(Math.Abs(closingArc.TangentAt(1).Dot(new Point(-1,0))-1)<1e-12 && Near(closingArc.End,new Point(0,60)),
            "Bézier: tangente efetiva no canto");
        var bezState=State(bez);
        var bezDraft=bez.Propose(local,closingArc,out var bezError);
        Assert(bezDraft!=null && State(bez)==bezState && bez.Commit(bezDraft) && bez.Degree(bez[0].StartId)==1,
            "Bézier: fechamento com curva "+bezError);

        // Alça: a tangente na ponta final paralela à referência cruza uma guia a 45° da ponta inicial.
        var shape=new Sketchbook(catalog);
        Road(shape,new Point(0,200),new Point(100,200));
        Road(shape,new Point(150,320),new Point(150,260));
        var shapePath=shape[0].Path;
        var shapeState=State(shape);
        Assert(shape.AlignHandle(new Point(100.4,299.7),2,shapePath.Start,shapePath.End,shape[0].Id,
            AlignmentGuides.Lines(shapePath.Start,new Point(1,0)),default,out var grip) && grip.HasGuide && grip.First.Anchor==2 &&
            Near(grip.Position,new Point(100,300)),"Alça: cruzamento com guia");
        var reshape=shape.Reshape(shape[0].Id,grip.Position,out var shapeError);
        Assert(reshape!=null && State(shape)==shapeState && shape.Commit(reshape) &&
            Math.Abs(shape[0].Path.TangentAt(1).X)<1e-12,"Alça: prévia e tangente local "+shapeError);

        // Arraste: a linha de construção parte da ponta fixa da via (pivô) com a chegada da via vizinha.
        var drag=new Sketchbook(catalog);
        Road(drag,new Point(0,0),new Point(100,0));
        Road(drag,new Point(100,0),new Point(100,60));
        Road(drag,new Point(100,60),new Point(3,62));
        long loose=drag[2].EndId,dragA=drag[0].StartId;
        Assert(drag.Pivot(loose,out var pivot,out var pivotArrival) && Near(pivot,uAnchor) && pivotArrival.HasValue &&
            Near(pivotArrival.Value,up,1e-12) && !drag.Pivot(drag[0].EndId,out _,out _) &&
            arcBook.Pivot(arcBook[0].EndId,out var arcPivot,out var arcArrival) && Near(arcPivot,bow.Control) && !arcArrival.HasValue,
            "Arraste: ponta fixa e chegada vizinha");
        var dragCursor=new Point(.5,60.4);
        var dragRefs=AlignmentGuides.Nearby(drag,dragCursor,120,3);
        var dragLines=AlignmentGuides.Construction(dragRefs,new Point(3,62),null);
        dragLines.AddRange(AlignmentGuides.Construction(dragRefs,pivot,pivotArrival));
        Assert(drag.ArrivalAt(loose,dragCursor,out var dragApproach),"Arraste: chegada");
        Assert(Project(drag,dragCursor,dragApproach,out var dragHit,guides:dragLines,moving:loose) && dragHit.Square &&
            dragHit.First.Node==dragA && Near(dragHit.Position,new Point(0,60)) && Near(dragHit.Guide.Origin,pivot),
            "Arraste: canto a 90°");
        var dragState=State(drag);
        var dragMove=drag.Move(loose,dragHit.Position,out var dragError,out _);
        Assert(dragMove!=null && State(drag)==dragState,"Arraste: prévia sem mutação "+dragError);
        Assert(drag.Commit(dragMove) && drag[2].EndId==loose && Near(drag[2].Path.End,new Point(0,60)) && drag.Degree(dragA)==1 &&
            Math.Abs(drag[2].Path.TangentAt(1).Dot(drag[1].Path.TangentAt(1)))<1e-9,"Arraste: confirmação, ID e ortogonalidade");
        var dragged=State(drag);
        Assert(State(Sketchbook.Open(drag.Save(),catalog))==dragged,"Arraste: UWR1");
        drag.Undo();
        Assert(State(drag)==dragState,"Arraste: Undo");
        drag.Redo();
        Assert(State(drag)==dragged,"Arraste: Redo");
        Console.WriteLine("Inteligência geométrica: projeções 0°/90°/180°/270°, canto a 90°, referências concorrentes, histerese, "+
            "quadras (retângulo, quadrado, U invertido, rotacionada, oblíqua, Bézier), alça, arraste, UWR1, Undo/Redo.");
    }

    static void Guiding(Dictionary<string,Band[]> catalog,Action<Sketchbook,string,double,double,double,double,Point?> add)
    {
        var directions=AlignmentGuides.Lines(new Point(0,0),new Point(1,0));
        Assert(directions.Count==4 && directions[1].Angle==0 &&
            (directions[1].Direction-new Point(1,0)).Length<1e-8 &&
            Math.Abs(directions[2].Direction.X-Math.Sqrt(.5))<1e-8 &&
            Math.Abs(directions[3].Direction.Z-1)<1e-8,"Direções base de 45° e 90°");

        var nearby=new Sketchbook(catalog);
        for(int i=0;i<4;i++)add(nearby,"local-mao-dupla",-100,40*i,100,40*i,null);
        var references=AlignmentGuides.Nearby(nearby,new Point(0,5),120,3);
        Assert(references.Count==3 && Math.Abs(references[0].Distance-5)<1e-8 &&
            Math.Abs(references[1].Distance-35)<1e-8 && Math.Abs(references[2].Distance-75)<1e-8,
            "Referências locais limitadas e ordenadas por distância");
        var far=new Sketchbook(catalog);
        add(far,"local-mao-dupla",-100,140,100,140,null);
        Assert(AlignmentGuides.Nearby(far,new Point(0,0),120,3).Count==0,
            "Referências fora do raio local ficam ocultas");

        var crossing=new Sketchbook(catalog);
        add(crossing,"local-mao-dupla",-100,0,100,0,null);
        add(crossing,"local-mao-dupla",0,-100,0,100,null);
        references=AlignmentGuides.Nearby(crossing,new Point(5,5),120,3);
        Assert(references.Count==2,"Segmentos colineares compartilham uma referência");
        var guides=AlignmentGuides.ReferenceLines(references);
        var intersections=AlignmentGuides.Intersections(guides,new Point(5,5),10);
        Assert(intersections.Any(x=>(x.Position-new Point(0,0)).Length<1e-8),
            "Interseção das guias locais");
        Assert(AlignmentGuides.Intersections(AlignmentGuides.ReferenceLines(references.GetRange(0,1)),
            new Point(5,5),10).Count==0,"Uma referência não cria interseção global");
        Console.WriteLine("Alinhamento global: três referências próximas, deduplicação de eixos e interseções de guias.");
    }

    static void Diagnostics(Dictionary<string,Band[]> catalog)
    {
        const string local="local-mao-dupla";
        Alignment Make(string id,Point a,Point c,Point b,VerticalProfile grade=default)
        {
            Assert(Alignment.TryCreate(a,c,b,catalog[id].Sum(x=>x.width),grade,out var path,out var error),error);
            return path;
        }
        void Put(Sketchbook book,string id,Point a,Point c,Point b)
            =>Assert(book.Commit(book.Propose(id,Make(id,a,c,b),out var error)),id+" "+error);
        void Rejected(Sketchbook book,string id,Alignment path,SpatialDiagnosticKind kind,string name)
        {
            var before=book.Save();
            var change=book.Propose(id,path,out var error,out var diagnostic);
            Assert(change==null && diagnostic.HasValue && diagnostic.Value.Kind==kind &&
                diagnostic.Value.Location.Finite && before.SequenceEqual(book.Save()),name+"; "+error);
        }

        var overlap=new Sketchbook(catalog);
        Put(overlap,local,new Point(-100,0),new Point(0,0),new Point(100,0));
        var close=Make(local,new Point(-100,1),new Point(0,1),new Point(100,1));
        Rejected(overlap,local,close,SpatialDiagnosticKind.FootprintOverlap,"Sobreposição localizada");

        var grade=new Sketchbook(catalog);
        Put(grade,local,new Point(-100,0),new Point(0,0),new Point(100,0));
        var elevated=Make(local,new Point(0,-100),new Point(0,0),new Point(0,100),
            new VerticalProfile(2,2,0,0));
        Rejected(grade,local,elevated,SpatialDiagnosticKind.GradeConflict,"Conflito de nível localizado");

        var transition=new Sketchbook(catalog);
        Put(transition,"avenida-canteiro",new Point(-100,0),new Point(-50,0),new Point(0,0));
        const string single="one-way-collector";
        var continuation=Make(single,new Point(0,0),new Point(50,0),new Point(100,0));
        Rejected(transition,single,continuation,SpatialDiagnosticKind.ProfileDiscontinuity,"Sentidos incompatíveis");
        Rejected(transition,local,Make(local,new Point(0,0),new Point(3,0),new Point(6,0)),
            SpatialDiagnosticKind.JunctionSpacing,"Transição sem espaço");
        Put(transition,local,new Point(0,0),new Point(50,0),new Point(100,0));
        Rejected(transition,"alley",Make("alley",new Point(2,10),new Point(17,10),new Point(32,10)),
            SpatialDiagnosticKind.FootprintOverlap,"Invasão da transição");

        var spacing=new Sketchbook(catalog);
        Put(spacing,local,new Point(-100,0),new Point(0,0),new Point(100,0));
        var shortBranch=Make(local,new Point(0,0),new Point(0,.5),new Point(0,1));
        Rejected(spacing,local,shortBranch,SpatialDiagnosticKind.JunctionSpacing,
            "Espaçamento insuficiente localizado");

        var minimum=new Sketchbook(catalog);
        Put(minimum,local,new Point(-100,0),new Point(0,0),new Point(100,0));
        Put(minimum,local,new Point(0,0),new Point(0,8.5),new Point(0,17));
        Put(minimum,local,new Point(-100,17),new Point(0,17),new Point(100,17));
        Assert(minimum.Count>=3,"Junctions at 17 m accepted");

        var crossing=new Sketchbook(catalog);
        Put(crossing,local,new Point(-100,0),new Point(-25,0),new Point(50,0));
        Put(crossing,local,new Point(100,-100),new Point(100,0),new Point(100,100));
        var before=crossing.Save();
        var moved=crossing.Move(crossing[1].StartId,new Point(0,-100),out var moveError,out var moveDiagnostic);
        Assert(moved==null && moveDiagnostic.HasValue &&
            moveDiagnostic.Value.Kind==SpatialDiagnosticKind.UnintendedCrossing &&
            Math.Abs(moveDiagnostic.Value.Location.Z)<1e-6 && before.SequenceEqual(crossing.Save()),
            "Movimento mostra cruzamento não intencional sem mutação; mudança="+(moved!=null)+
            ", diagnóstico="+(moveDiagnostic.HasValue?moveDiagnostic.Value.Kind.ToString():"nenhum")+
            ", erro="+moveError);
        Console.WriteLine("Diagnósticos espaciais: sobreposição, nível, perfil, espaçamento e cruzamento localizados; sem mutação.");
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
        var local3=city.Road(localId);
        Assert(city.Pick(local3.Position(1),.5).Kind==PickKind.Road,"Passagem interna não é selecionável como nó");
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

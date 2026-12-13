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
            Console.WriteLine($"{name}: {degree} braços, {patch.Faces.Count} triângulos, {patch.Area:F2} m²");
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
        Console.WriteLine($"31 junções, 50 prévias, 1 reconstruída por operação. Mediana {timings[25]:F3} ms, p95 {timings[47]:F3} ms");
    }
}

using System;
using System.Linq;
using System.Collections.Generic;
using Urbanworks.Domain;
using Urbanworks.Application;

static class StageEChecks
{
    static void Test(bool ok,string name)
    {
        if(!ok)throw new Exception("E · "+name);
    }

    static string Inspect(JunctionLayout layout,int expected)
    {
        var signature=new List<string>();
        foreach(var pair in layout.Nodes.OrderBy(p=>p.Key))
        foreach(var arm in pair.Value.OrderBy(a=>a.Road.Id))
        {
            var road=arm.Road;var path=road.Path;
            var walk=layout.Crossing(road.Id,arm.Start);
            if(walk==null)continue;
            Test(pair.Value.Count>=3 && walk.NodeId==pair.Key && walk.RoadId==road.Id,"propriedade");
            Test(walk.From>=layout.Trim(road.Id,true) && walk.To<=path.Length-layout.Trim(road.Id,false),"recorte");
            Test(Math.Abs((walk.RightLanding-walk.LeftLanding).Dot(walk.Along))<1e-7,"normal");
            Test(walk.Stripes.Count>=2 && Math.Abs(walk.To-walk.From-layout.Rules.Depth)<1e-8,"profundidade");
            double previous=-10;
            foreach(var stripe in walk.Stripes)
            {
                Test(stripe.From-previous>=layout.Rules.Gap-1e-8 && Math.Abs(stripe.To-stripe.From-layout.Rules.Stripe)<1e-8,"espaçamento");
                Test(!walk.Landings.Any(side=>stripe.From<side.To && stripe.To>side.From),"passeio ou refúgio");
                previous=stripe.To;
            }
            var rows=new List<(Point left,Point right,double distance)>();
            layout.Sections(road,rows);
            for(int i=1;i<rows.Count;i++)
            {
                var a=rows[i-1];var b=rows[i];
                Test(b.distance>a.distance && (b.left-a.left).Left.Dot(a.right-a.left)<0 &&
                    (b.right-b.left).Left.Dot(a.right-b.left)<0,"triângulos orientados");
            }
            signature.Add($"{pair.Key}/{road.Id}/{walk.From:R}/{walk.To:R}/{walk.LeftLanding.X:R}/{walk.LeftLanding.Z:R}/{walk.Stripes.Count}");
        }
        Test(signature.Count==expected,"travessias "+signature.Count+" de "+expected);
        return string.Join("|",signature);
    }

    internal static void Run(Dictionary<string,Band[]> catalog,Action<Sketchbook,string,double,double,double,double,Point?> add,
        Sketchbook tee,Sketchbook x,Sketchbook y,Sketchbook arc,Sketchbook ob)
    {
        const string local="local-mao-dupla";
        Inspect(tee.Layout,3);Inspect(x.Layout,4);Inspect(y.Layout,3);Inspect(ob.Layout,4);
        CircleChecks.Run(catalog,add,tee,x,y,ob);
        var curved=Inspect(arc.Layout,3);
        long curve=arc.Pick(new Point(6,-45),1).RoadId;
        Test(arc.Commit(arc.Reshape(curve,new Point(-5,-45),out var why)) && Inspect(arc.Layout,3)!=curved,"editar curva "+why);
        arc.Undo();
        var t=new Sketchbook(catalog);
        add(t,local,-100,0,100,0,null);add(t,local,0,-100,0,0,null);
        var original=Inspect(t.Layout,3);
        long node=t.Pick(default,1).NodeId;
        long arm=t.Pick(new Point(0,-55),1).RoadId;
        var initial=t.Save();
        var widen=t.ChangeProfile(arm,"avenida-canteiro",out why);
        Test(widen!=null && Inspect(widen.PreviewLayout,3)!=original && initial.SequenceEqual(t.Save()),"prévia de largura "+why);
        Test(t.Commit(widen),"confirmar largura");
        var wide=Inspect(t.Layout,3);
        Test(wide==Inspect(Sketchbook.Open(t.Save(),catalog).Layout,3),"UWR1");
        Test(t.Commit(t.Move(node,new Point(9,7),out why)),"mover T "+why);
        var moved=Inspect(t.Layout,3);
        Test(moved!=wide,"reposicionar travessias");
        t.Undo();Test(Inspect(t.Layout,3)==wide,"desfazer movimento");
        t.Redo();Test(Inspect(t.Layout,3)==moved,"refazer movimento");
        t.Undo();
        Test(t.Commit(t.RemoveRoad(arm,out why)),"remover braço "+why);
        Inspect(t.Layout,0);
        t.Undo();Test(Inspect(t.Layout,3)==wide,"reconstruir");
        t.Redo();Inspect(t.Layout,0);
        add(t,local,0,-100,0,0,null);
        Test(t.Pick(new Point(0,-55),1).RoadId!=arm,"não reutilizar ID");
        Inspect(t.Layout,3);
        var five=new Sketchbook(catalog);
        for(int i=0;i<5;i++)add(five,local,0,0,100*Math.Cos(i*Math.PI*.4),100*Math.Sin(i*Math.PI*.4),null);
        Inspect(five.Layout,5);
        var city=new Sketchbook(catalog);
        add(city,local,-100,0,100,0,null);add(city,local,0,-100,0,100,null);
        var before=Inspect(city.Layout,4);
        var saved=city.Save();
        long center=city.Pick(default,1).NodeId;
        var group=new[]{city[0].Id,city[1].Id};
        var delta=new Point(6,7);
        var change=city.MoveGroup(group,new[]{center},delta,out why,out _);
        Test(change!=null && change.After.Count==4 && saved.SequenceEqual(city.Save()),"grupo descartável "+why);
        Test(city.Commit(change),"grupo");
        Test(city.TryNode(center,out var at) && (at-delta).Length<1e-8,"nó compartilhado uma vez");
        var after=Inspect(city.Layout,4);
        city.Undo();Test(Inspect(city.Layout,4)==before,"desfazer grupo");
        city.Redo();Test(Inspect(city.Layout,4)==after,"refazer grupo");
        saved=city.Save();
        Test(city.MoveGroup(Array.Empty<long>(),new[]{center},city[0].Path.Start-at,out _,out _)==null &&
            saved.SequenceEqual(city.Save()),"recusa atômica");
        var custom=Sketchbook.Open(saved,catalog,new CrosswalkProfile(depth:300));
        Inspect(custom.Layout,0);
        Test(custom.Layout.Status(city[0].Id,false)==CrossingStatus.TooShort,"espaço insuficiente");
        var noWalk=new Sketchbook(catalog);
        add(noWalk,local,-100,0,100,0,null);add(noWalk,"alley",0,-100,0,0,null);
        Inspect(noWalk.Layout,2);
        var both=new Sketchbook(catalog);
        add(both,local,-100,0,100,0,null);
        add(both,local,-25,-100,-25,0,null);
        add(both,local,25,-100,25,0,null);
        Inspect(both.Layout,6);
        var link=both.Pick(default,1).RoadId;
        Test(both.Layout.Crossing(link,true).To<both.Layout.Crossing(link,false).From,"duas travessias no mesmo eixo");
        var smooth=new Sketchbook(catalog);
        add(smooth,local,-80,40,0,0,new Point(-40,0));
        add(smooth,local,0,0,96,40,new Point(38,2));
        var q=new SpatialQuery{Gesture=SpatialGesture.Reshape,Cursor=new Point(41,1),Finish=new Point(96,40),
            Road=smooth[1].Id,Radius=4,Enabled=true};
        var snap=new SpatialInteraction().Resolve(smooth,q,p=>2*(p-q.Cursor).Length);
        Test(snap.Match==SpatialMatch.Curvature && (snap.Position-new Point(40,0)).Length<1e-6,"sugestão G2 "+snap.Match);
        Test(smooth.Commit(smooth.Reshape(q.Road,snap.Position,out why)) &&
            smooth.Continuity(smooth[1].StartId,q.Road,smooth[1].Path,true)=="G2","confirmar G2");
        q.Finish=new Point(80,40);
        var tie=new SpatialInteraction().Resolve(smooth,q,p=>2*(p-q.Cursor).Length);
        Test(tie.Match==SpatialMatch.Intersection && (tie.Position-new Point(40,0)).Length<1e-6,"interseção prevalece");
        var g=smooth[1];
        Test(smooth.Continuity(g.StartId,g.Id,g.Path,true)=="G2","grau da junção");
        Test(smooth.Commit(smooth.Reshape(g.Id,new Point(33,0),out why)) &&
            smooth.Continuity(g.StartId,g.Id,smooth[1].Path,true)=="G1","só direção");
        Test(smooth.Commit(smooth.Reshape(g.Id,new Point(33,9),out why)) &&
            smooth.Continuity(g.StartId,g.Id,smooth[1].Path,true)=="G0","só posição");
        Console.WriteLine("Etapa E · curvas, grupos, malha, travessias e persistência verificadas");
    }
}

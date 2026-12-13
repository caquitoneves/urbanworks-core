using System;
using System.Collections.Generic;
using System.Linq;
using Urbanworks.Domain;
using Urbanworks.Application;

static class CircleChecks
{
    static void Check(bool ok,string name)
    {
        if(!ok)throw new Exception("Rotatória · "+name);
    }
    public static void Run(Dictionary<string,Band[]> catalog,Action<Sketchbook,string,double,double,double,double,Point?> add,
        params Sketchbook[] examples)
    {
        const string local="local-mao-dupla";
        // Uma única rotatória por fixture. UWR2 termina nos parâmetros, UWR3
        // acrescenta o centro e UWR4 acrescenta a máscara. Tabela viária comum.
        byte[] Legacy(Sketchbook city,char version,byte mask=255)
        {
            var g=city.Layout.Rings.Values.Single().Graph;
            var bytes=city.Save();
            int length=bytes.Length-32-12-16*g.Nodes.Count-24*g.Arcs.Count-16*g.Ports.Count;
            if(version=='2')length-=16;
            if(version=='4')bytes[length++]=mask;
            bytes[3]=(byte)version;
            using var sha=System.Security.Cryptography.SHA256.Create();
            return bytes.Take(length).Concat(sha.ComputeHash(bytes,0,length)).ToArray();
        }
        void Verify(Sketchbook book,double radius,int lanes)
        {
            var city=Sketchbook.Open(book.Save(),catalog);
            var id=city.Pick(default,1).NodeId;
            var ring=new Roundabout(radius,lanes,3.5);
            var old=city.Save();
            var p=city.EditRing(id,default,ring,null,null,out string why);
            Check(p!=null,"prévia "+city.Count+" braços R"+radius+" "+why);
            Check(old.SequenceEqual(city.Save()),"descarte");
            var patch=p.PreviewLayout.ArmsAt(id)[0].Patch;
            double area=0;
            for(int i=0;i<patch.Contour.Count;i++)
            {
                var a=patch.Contour[i];var b=patch.Contour[(i+1)%patch.Contour.Count];
                area+=a.Left.Dot(b)*.5;
            }
            Check(patch.OpenArea>0 && Math.Abs(area-patch.Area-patch.OpenArea)<.00001,"área fechada "+area+" / "+patch.Area);
            foreach(var arm in p.PreviewLayout.ArmsAt(id))
            {
                var cut=JunctionLayout.Section(arm.Road.Path,arm.Station);
                Check(Math.Abs((cut.left-cut.right).Length-arm.Road.Path.Width)<1e-8,"largura");
            }
            for(int i=0;i<360;i++)
            {
                var center=new Point(-17,82);
                var inner=ring.At(center,i*.01,ring.Inner);var outer=ring.At(center,i*.01,ring.Outer);
                Check(Math.Abs((outer-inner).Length-lanes*3.5)<1e-8 && Math.Abs((inner-center).Length-ring.Inner)<1e-8,"raios");
            }
            Check(city.Commit(p),"confirmar");
            var bytes=city.Save();
            Check(bytes[3]=='5' && Sketchbook.Open(bytes,catalog).Save().SequenceEqual(bytes),"reabrir");
            var v2=Sketchbook.Open(Legacy(city,'2'),catalog);
            Check(v2.Layout.CircleAt(id).Graph.Ports.Count==city.Degree(id),"migrar UWR2");
            city.Undo();Check(city.Layout.Rings.Count==0 && city.Save().Skip(20).SkipLast(32).SequenceEqual(old.Skip(20).SkipLast(32)),"undo");
            city.Redo();Check(city.Save().SequenceEqual(bytes),"redo");
            Check(city.EditRing(id,default,new Roundabout(2,3),null,null,out _)==null,"ilha inválida");
            Check(city.EditRing(id,default,new Roundabout(120),null,null,out _)==null,"acesso curto");
            Check(city.Commit(city.EditRing(id,default,null,null,null,out _)) && city.Save()[3]=='1',"restaurar UWR1");
        }
        foreach(var book in examples)Verify(book,30,2);
        var island=new Sketchbook(catalog);
        var center0=new Point(31,24);
        var spec=new Roundabout(21);
        var alone=island.EditRing(0,center0,spec,null,null,out var reason);
        Check(alone!=null && island.Layout.Rings.Count==0 && island.Commit(alone),"anel livre "+reason);
        long key=island.Layout.Isolated.Keys.Single();
        Check(island.Layout.RingPatch(key).Faces.All(face=>(face.A.P-center0).Length>=spec.Inner-1e-6 &&
            (face.B.P-center0).Length>=spec.Inner-1e-6 && (face.C.P-center0).Length>=spec.Inner-1e-6),"centro sem preenchimento");
        Check(island.Save()[3]=='5' && Sketchbook.Open(island.Save(),catalog).Save().SequenceEqual(island.Save()),"UWR3");
        var v3=Sketchbook.Open(Legacy(island,'3'),catalog);
        Check(v3.Layout.CircleAt(key).Graph.Nodes.Count==8 && (v3.Layout.CircleAt(key).Center.Value-center0).Length<1e-8,"migrar UWR3");
        island.Undo();Check(island.Layout.Rings.Count==0,"desfazer anel");island.Redo();
        Check(island.EditRing(0,center0+new Point(24,0),spec,null,null,out _)==null,"anéis sobrepostos");
        foreach(double a in new[]{.37,2.23,4.74})
        {
            var tip=spec.At(center0,a,110);
            Check(island.RimAt(spec.At(center0,a,spec.Outer+.1),.5,out var edge)==key,"borda");
            Check(Alignment.TryCreate(edge,(edge+tip)*.5,tip,12,out var axis,out _),"eixo");
            Check(island.Commit(island.FromRim(key,local,axis,true,out reason,out _)),"acesso livre "+reason);
            Check(island.Degree(key)==island.Count && island[island.Count-1].StartId==key,"identidade");
            Check(Sketchbook.Open(island.Save(),catalog).Degree(key)==island.Count,"reabrir acessos");
        }
        island.Undo();island.Undo();island.Undo();
        Check(island.Layout.Isolated.ContainsKey(key),"restaurar anel livre");
        island.Redo();Check(island.Degree(key)==1,"refazer primeiro braço");
        foreach(byte mask in new byte[]{238,254})
        {
            var migrated=Sketchbook.Open(Legacy(island,'4',mask),catalog);
            var ring=migrated.Layout.CircleAt(key);
            Check(!ring.Present(0) && ring.Graph.Ports.Count==1 && ring.Radius==spec.Radius && ring.Width==spec.Width,"migrar UWR4");
            Check(Sketchbook.Open(migrated.Save(),catalog).Save().SequenceEqual(migrated.Save()),"UWR4 para UWR5");
        }
        var partialCity=Sketchbook.Open(island.Save(),catalog);
        Point AtArc(int slot)=>spec.At(center0,slot*Roundabout.Step,spec.Radius);
        long Arc(int slot)=>partialCity.Layout.CircleAt(key).Graph.ArcAt(slot*Roundabout.Step);
        var pick=partialCity.Pick(AtArc(3),1);
        Check(pick.Kind==PickKind.Arc && pick.NodeId==key && pick.ArcId==Arc(3),"identidade do arco");
        Check(partialCity.Commit(partialCity.RemoveArcs(new[]{(key,Arc(3))},out reason)),"abrir arco "+reason);
        Check(partialCity.Pick(AtArc(3),1).IsEmpty && partialCity.Pick(AtArc(2),1).ArcId==Arc(2),"abertura e vizinho");
        Check(partialCity.RimAt(AtArc(3),6,out _)==0 && partialCity.Degree(key)==1,"sem encaixe no vazio");
        var oneCut=partialCity.Save();
        Check(oneCut[3]=='5' && Sketchbook.Open(oneCut,catalog).Save().SequenceEqual(oneCut),"UWR4");
        Check(partialCity.Commit(partialCity.RemoveArcs(new[]{(key,Arc(1)),(key,Arc(6))},out reason)),"corte múltiplo "+reason);
        var multiple=partialCity.Save();
        partialCity.Undo();Check(partialCity.Save().SequenceEqual(oneCut),"undo arcos");
        partialCity.Redo();Check(partialCity.Save().SequenceEqual(multiple),"redo arcos");
        Check(partialCity.Commit(partialCity.RemoveArcs(new[]{(key,Arc(0))},out reason)) && partialCity.Degree(key)==1,"braço preservado "+reason);
        var cutGraph=partialCity.Layout.CircleAt(key).Graph;
        long port=partialCity.TopologicalEndpoint(partialCity[0],true);
        Check(cutGraph.Ports[partialCity[0].Id]==port && !partialCity.Neighbors(key).Any() &&
            partialCity.Neighbors(port).Count()==2,"adjacência sem atalho pelo centro");
        var lastLink=cutGraph.Arcs.Values.Single(a=>a.From==port || a.To==port);
        Check(partialCity.RemoveArcs(new[]{(key,lastLink.Id)},out reason)==null && reason.Contains("acesso"),"bloquear isolamento");
        var arcs=new Sketchbook(catalog);
        Check(arcs.Commit(arcs.EditRing(0,center0,spec,null,null,out _)),"segundo anel livre");
        long tag=arcs.Layout.Isolated.Keys.Single();
        var seed=arcs.Layout.CircleAt(tag).Graph;
        Check(seed.Nodes.Count==8 && seed.Arcs.Count==8,"ciclo inicial");
        foreach(var n in seed.Nodes)
        {
            var hit=arcs.Pick(spec.At(center0,n.Value,spec.Outer),.1);
            Check(hit.Kind==PickKind.PerimeterNode && hit.NodeId==n.Key && hit.Arms==2,"nó individual");
        }
        foreach(var a in seed.Arcs.Values)
            Check(arcs.Pick(spec.At(center0,a.Start+a.Sweep*.5,spec.Radius),.1).ArcId==a.Id,"arco individual");
        var point=spec.At(center0,.23,spec.Radius);
        Check(arcs.Commit(arcs.SplitArc(tag,seed.ArcAt(.23),point,out reason)),"divisão "+reason);
        var splitGraph=arcs.Layout.CircleAt(tag).Graph;
        Check(splitGraph.Nodes.Count==9 && splitGraph.Arcs.Count==9 && seed.Arcs.Keys.All(splitGraph.Arcs.ContainsKey),"IDs da divisão");
        arcs.Undo();Check(arcs.Layout.CircleAt(tag).Graph==seed,"undo divisão");
        arcs.Redo();Check(arcs.Layout.CircleAt(tag).Graph==splitGraph,"redo divisão");arcs.Undo();
        Check(arcs.Commit(arcs.RemoveArcs(new[]{(tag,seed.ArcAt(0)),(tag,seed.ArcAt(Math.PI))},out _)),"arcos opostos");
        foreach(var face in arcs.Layout.RingPatch(tag).Faces)
        {
            var d=(face.A.P+face.B.P+face.C.P)*(1d/3)-center0;
            Check(arcs.Layout.CircleAt(tag).Present(Math.Atan2(d.Z,d.X)),"nenhuma face nas aberturas");
        }
        var restored=Sketchbook.Open(arcs.Save(),catalog);
        Check(arcs.Commit(arcs.RemoveArcs(arcs.Layout.CircleAt(tag).Graph.Arcs.Keys.Select(a=>(tag,a)),out reason)) &&
            arcs.Layout.Rings.Count==0,"último arco livre");
        arcs.Undo();Check(arcs.Layout.CircleAt(tag).Graph.Arcs.Count==6,"restaurar componentes");
        Check(restored.Layout.Isolated.ContainsKey(tag) && !restored.Layout.CircleAt(tag).Present(0) && !restored.Layout.CircleAt(tag).Present(Math.PI),"dois arcos isolados");
        var edge2=spec.At(center0,Math.PI/2,spec.Outer);
        var far2=spec.At(center0,Math.PI/2,120);
        Check(Alignment.TryCreate(edge2,(edge2+far2)*.5,far2,12,out var path2,out _),"eixo no arco");
        Check(restored.Commit(restored.FromRim(tag,local,path2,true,out reason,out _)) &&
            !restored.Layout.CircleAt(tag).Present(0) && !restored.Layout.CircleAt(tag).Present(Math.PI),"conectar sem fechar "+reason);
        var reverse=Sketchbook.Open(island.Save(),catalog);
        var outlying=spec.At(center0,3.2,120);
        var target=spec.At(center0,3.2,spec.Outer);
        Check(Alignment.TryCreate(outlying,(outlying+target)*.5,target,12,out var inward,out _),"traçado de chegada");
        Check(reverse.Commit(reverse.FromRim(key,local,inward,false,out reason,out _)) && reverse[1].EndId==key,"chegada "+reason);
        var onRoad=new Sketchbook(catalog);
        add(onRoad,local,-90,0,90,0,null);
        Check(onRoad.Commit(onRoad.EditRing(0,default,spec,null,null,out reason)) && onRoad.Count==2,"dividir via "+reason);
        onRoad.Undo();Check(onRoad.Count==1 && onRoad.Layout.Rings.Count==0,"desfazer divisão");
        var eight=new Sketchbook(catalog);
        for(int i=0;i<8;i++)add(eight,local,0,0,110*Math.Cos(i*Math.PI/4),110*Math.Sin(i*Math.PI/4),null);
        Verify(eight,26,1);
        Check(eight.EditRing(eight[0].StartId,default,new Roundabout(8),null,null,out _)==null,"sobreposição");
        var curved=new Sketchbook(catalog);
        add(curved,local,-110,0,0,0,null);add(curved,local,0,0,110,0,null);
        add(curved,local,0,0,0,110,new Point(4,55));
        Verify(curved,17,1);
        var blocked=new Sketchbook(catalog);
        add(blocked,local,-110,0,110,0,null);add(blocked,local,0,-110,0,0,null);
        add(blocked,local,-14,23,14,23,null);
        var junction=blocked.Pick(default,1).NodeId;
        Check(blocked.EditRing(junction,default,new Roundabout(19),null,null,out _)==null,"rua dentro do anel");
        Check(blocked.EditRing(junction,default,new Roundabout(12),null,null,out var whyClear)!=null,"rua fora do anel "+whyClear);
        var free=new Sketchbook(catalog);
        add(free,local,-110,0,-44,0,null);add(free,local,45,0,110,0,null);add(free,local,0,110,0,43,null);
        long[] tips={free[0].EndId,free[1].StartId,free[2].EndId};
        Check(free.Commit(free.EditRing(0,default,new Roundabout(18),tips,null,out var msg)),"pontas livres "+msg);
        var node=free[0].EndId;
        Check(free.Commit(free.EditRing(node,default,new Roundabout(19),null,
            new Dictionary<long,double>{{free[1].Id,.05}},out msg)),"ajuste de acesso "+msg);
        var saved=free.Save();
        var reopened=Sketchbook.Open(saved,catalog);
        Check(reopened.Layout.CircleAt(node).Radius==19 && reopened.Pick(default,1).NodeId==node,"seleção e raio");
        Check(reopened.Commit(reopened.Move(node,new Point(1,1),out msg)) && reopened.Layout.CircleAt(node).Radius==19,"mover centro "+msg);
        reopened.Undo();Check(saved.Skip(20).SkipLast(32).SequenceEqual(reopened.Save().Skip(20).SkipLast(32)),"repor centro");
        free.Undo();free.Undo();Check(free.Degree(tips[0])==1 && free.Layout.Rings.Count==0,"restaurar pontas");
        Console.WriteLine("Rotatórias · geometria, acessos e persistência verificados");
    }
}

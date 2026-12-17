using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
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
        bool checkedTerritorialUwr2=false;
        // Uma única rotatória por fixture. UWR2 termina nos parâmetros, UWR3
        // acrescenta o centro e UWR4 acrescenta a máscara. Tabela viária comum.
        byte[] Legacy(Sketchbook city,char version,byte mask=255)
        {
            var g=city.Layout.Rings.Values.Single().Graph;
            var bytes=city.Save();
            using(var input=new MemoryStream(bytes))
            using(var r=new BinaryReader(input,Encoding.UTF8,true))
            {
                r.ReadInt32();r.ReadInt64();r.ReadInt64();
                int roads=r.ReadInt32();
                for(int i=0;i<roads;i++)
                {
                    r.ReadInt64();r.ReadString();r.ReadDouble();
                    r.ReadDouble();r.ReadDouble();r.ReadDouble();r.ReadDouble();r.ReadDouble();r.ReadDouble();
                    r.ReadDouble();r.ReadDouble();r.ReadDouble();r.ReadDouble();
                    int nodes=r.ReadInt32();
                    for(int k=0;k<nodes;k++)r.ReadInt64();
                }
                r.ReadInt32();r.ReadInt64();r.ReadDouble();r.ReadInt32();r.ReadDouble();
                long start=input.Position;
                r.ReadString();
                r.ReadDouble();
                long end=input.Position;
                bytes=bytes.Take((int)start).Concat(bytes.Skip((int)end)).ToArray();
            }
            bytes[3]=(byte)'5';
            using(var legacySha=System.Security.Cryptography.SHA256.Create())
                legacySha.ComputeHash(bytes,0,bytes.Length-32).CopyTo(bytes,bytes.Length-32);
            if(version=='5')return bytes;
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
            Check(bytes[3]=='6' && Sketchbook.Open(bytes,catalog).Save().SequenceEqual(bytes),"reabrir");
            var v2=Sketchbook.Open(Legacy(city,'2'),catalog);
            Check(v2.Layout.CircleAt(id).Graph.Ports.Count==city.Degree(id),"migrar UWR2");
            if(!checkedTerritorialUwr2)
            {
                TerritorySnapshotChecks.Legacy(Legacy(city,'2'),catalog);
                checkedTerritorialUwr2=true;
            }
            city.Undo();Check(city.Layout.Rings.Count==0 && city.Save().Skip(20).SkipLast(32).SequenceEqual(old.Skip(20).SkipLast(32)),"undo");
            city.Redo();Check(city.Save().SequenceEqual(bytes),"redo");
            Check(city.EditRing(id,default,new Roundabout(2,3),null,null,out _)==null,"ilha inválida");
            Check(city.EditRing(id,default,new Roundabout(120),null,null,out _)==null,"acesso curto");
            Check(city.Commit(city.EditRing(id,default,null,null,null,out _)) && city.Save()[3]=='1',"restaurar UWR1");
        }
        foreach(var book in examples)Verify(book,30,2);
        var star=new Sketchbook(catalog);
        var circle=new Roundabout(42);
        var center=new Point(-12,8);
        Check(star.Commit(star.EditRing(0,center,circle,null,null,out var problem)),"estrela "+problem);
        long ringId=star.Layout.Rings.Keys.Single();
        var interaction=new SpatialInteraction();
        Point Polar(double degrees,double distance)=>circle.At(center,degrees*Math.PI/180,distance);
        SpatialResult Query(double degrees,SpatialGesture gesture=SpatialGesture.First,bool enabled=true)
        {
            var raw=Polar(degrees,circle.Outer+.03);
            return interaction.Resolve(star,new SpatialQuery{Cursor=raw,Enabled=enabled,Radius=3,Gesture=gesture},
                p=>(p-raw).Length*4);
        }
        foreach(int angle in new[]{45,90,135})
            Check(Query(angle+.6).RimDegrees==angle,"sugestão "+angle);
        Check(Query(49.5).RimDegrees==null && Query(48.9).RimDegrees==45 && Query(49.8).RimDegrees==45 &&
            Query(50.1).RimDegrees==null && Query(45,enabled:false).RingId==0,"histerese");
        Check(Query(22.5,SpatialGesture.MoveNode).RimNode!=0,"prioridade do nó");
        foreach(int angle in new[]{0,180,90,45,225,270,135,315})
        {
            var hit=Query(angle+.65);
            var edge=Polar(angle,circle.Outer);
            Check(hit.RingId==ringId && hit.ArcId!=0 && hit.RimDegrees.HasValue && (hit.Position-edge).Length<1e-7,"estrela "+angle);
            var axis=star.DrawingDirection(hit.Position).Value;
            var far=Polar(angle,170);
            var raw=far+axis.Left*.12;
            var guide=interaction.Resolve(star,new SpatialQuery{Gesture=SpatialGesture.Line,Anchor=edge,Incoming=axis,
                Cursor=raw,Enabled=true,Radius=3},p=>(p-raw).Length*4);
            Check((guide.Position-far).Length<1e-6,"saída radial "+angle+" "+guide.Match);
            Check(Alignment.TryCreate(edge,(edge+far)*.5,far,12,out var alignment,out _),"eixo radial");
            var before=star.Layout.CircleAt(ringId).Graph;
            var proposal=star.FromRim(ringId,local,alignment,true,out problem,out _);
            Check(proposal!=null && star.Layout.CircleAt(ringId).Graph==before && star.Commit(proposal),"acesso "+angle+" "+problem);
            var result=star.Layout.CircleAt(ringId);
            Check(result.Radius==42 && result.Graph.Arcs.Count==8+star.Count && result.Graph.Ports.Count==star.Count,"ciclo");
            star.Undo();Check(star.Layout.CircleAt(ringId).Graph==before,"undo contato");
            star.Redo();Check(star.Layout.CircleAt(ringId).Graph==result.Graph,"redo contato");
            if(star.Count==6)Check(Sketchbook.Open(star.Save(),catalog).Layout.CircleAt(ringId).Graph.Ports.Count==6,"seis ruas");
        }
        var starRing=star.Layout.CircleAt(ringId);
        var portNode=starRing.Graph.Ports.Values.First();
        var portAngle=starRing.Graph.Nodes[portNode];
        var portPosition=starRing.At(center,portAngle,starRing.Radius);
        var portDirection=star.DrawingDirection(portPosition);
        Check(portDirection.HasValue &&
            (portDirection.Value-new Point(Math.Cos(portAngle),Math.Sin(portAngle))).Length<1e-8,
            "direção radial na centerline");
        var nodeHit=interaction.Resolve(star,new SpatialQuery{Gesture=SpatialGesture.First,
            Cursor=portPosition,Enabled=true,Radius=3},p=>(p-portPosition).Length*4);
        Check(nodeHit.RimNode==portNode && (nodeHit.Position-portPosition).Length<1e-8,
            "encaixe na centerline");
        var guideBook=new Sketchbook(catalog);
        var guideSpec=new Roundabout(42);
        Check(guideBook.Commit(guideBook.EditRing(0,center,guideSpec,null,null,out problem)),
            "anel para alinhamento longo "+problem);
        long guideRing=guideBook.Layout.Isolated.Keys.Single();
        var guideEdge=guideSpec.At(center,0,guideSpec.Outer);
        var guideFar=guideSpec.At(center,0,170);
        Check(Alignment.TryCreate(guideEdge,(guideEdge+guideFar)*.5,guideFar,12,out var guidePath,out _),
            "eixo para alinhamento longo");
        Check(guideBook.Commit(guideBook.FromRim(guideRing,local,guidePath,true,out problem,out _)),
            "acesso para alinhamento longo "+problem);
        var guideCircle=guideBook.Layout.CircleAt(guideRing);
        var guideNode=guideCircle.Graph.Ports.Values.Single();
        var guideAngle=guideCircle.Graph.Nodes[guideNode];
        var guidePosition=guideCircle.At(center,guideAngle,guideCircle.Radius);
        var guideDirection=guideBook.DrawingDirection(guidePosition).Value;
        var longInteraction=new SpatialInteraction();
        Point LongHit(double angle,double distance)
        {
            var radial=guideDirection*Math.Cos(angle)+guideDirection.Left*Math.Sin(angle);
            var perpendicular=guideDirection*-Math.Sin(angle)+guideDirection.Left*Math.Cos(angle);
            var target=guidePosition+radial*distance;
            var raw=target+perpendicular*2;
            var hit=longInteraction.Resolve(guideBook,new SpatialQuery{Gesture=SpatialGesture.Line,
                Anchor=guidePosition,Incoming=guideDirection,Cursor=raw,Enabled=true,Radius=3},
                p=>(p-raw).Length*4);
            Check(hit.Guide.HasValue && hit.Guide.Value.Angle==(angle==Math.PI*.5?90:45),
                "guia longa "+angle);
            Check((hit.Position-target).Length<1e-6,"posição longa "+angle);
            return hit.Position;
        }
        LongHit(Math.PI*.5,170);
        longInteraction.Reset();
        LongHit(Math.PI*.25,170);
        var mixed=new Sketchbook(catalog);
        Check(mixed.Commit(mixed.EditRing(0,center,circle,null,null,out problem)),"assimétrica");
        long mixedId=mixed.Layout.Rings.Keys.Single();
        foreach(double angle in new[]{13d,116d,229d})
        {
            string profile=angle==116?"avenida-canteiro":local;
            var edge=Polar(angle,circle.Outer);
            var far=Polar(angle,185);
            var handle=(edge+far)*.5+(angle==229?new Point(-4,4):default);
            Check(Alignment.TryCreate(edge,handle,far,catalog[profile].Sum(b=>b.width),out var path,out _),"eixo misto");
            Check(mixed.Commit(mixed.FromRim(mixedId,profile,path,true,out problem,out _)),"perfil "+problem);
            var road=mixed[mixed.Count-1];
            Check(mixed.TryNode(mixed.TopologicalEndpoint(road,true),out var topological) &&
                (topological-Polar(angle,circle.Radius)).Length<1e-6 &&
                mixed.RimAt(edge,1e-6,out var contact)==mixedId &&
                (contact-edge).Length<1e-6 && road.ProfileId==profile,"contato exato");
            if(angle==13)
            {
                var cursor=Polar(58.8,circle.Outer);
                var hit=interaction.Resolve(mixed,new SpatialQuery{Gesture=SpatialGesture.First,Cursor=cursor,Radius=3,Enabled=true},
                    p=>(p-cursor).Length*4);
                Check(hit.RimDegrees==45 && (hit.Position-Polar(58,circle.Outer)).Length<1e-7,"45° relativos");
            }
        }
        var curvedAccess=mixed[2];
        Check(mixed.Commit(mixed.Reshape(curvedAccess.Id,curvedAccess.Path.Control+new Point(1,2),out problem)),"alça "+problem);
        Check(Sketchbook.Open(mixed.Save(),catalog).Save().SequenceEqual(mixed.Save()),"reabrir alça");
        var tangentBook=new Sketchbook(catalog);
        Check(tangentBook.Commit(tangentBook.EditRing(0,center,circle,null,null,out problem)),"tangente");
        var anchor=Polar(19,circle.Outer);
        var direction=tangentBook.DrawingDirection(anchor).Value;
        var near=anchor+direction.Left*60+direction*.2;
        var tangent=interaction.Resolve(tangentBook,new SpatialQuery{Anchor=anchor,Cursor=near,Gesture=SpatialGesture.CurveControl,
            Incoming=direction,Radius=3,Enabled=true},p=>(p-near).Length*4);
        Check(tangent.Guide?.Angle==90 && Math.Abs((tangent.Position-anchor).Dot(direction))<1e-7,"tangente da borda");
        var moving=new Sketchbook(catalog);
        add(moving,local,80,0,180,0,null);
        Check(moving.Commit(moving.EditRing(0,default,circle,null,null,out problem)),"mover para borda");
        Check(moving.Commit(moving.Move(moving[0].StartId,new Point(circle.Outer,0),out problem)) &&
            moving.Degree(moving.TopologicalEndpoint(moving[0],true))==3,"mover ponta "+problem);
        var island=new Sketchbook(catalog);
        var center0=new Point(31,24);
        var spec=new Roundabout(21);
        string reason;
        Check(Roundabout.TryFromProfile(local,catalog[local],20,out var localRing,out reason),
            "adaptar perfil local "+reason);
        Check(localRing.ProfileId==local && localRing.Lanes==2 &&
            Math.Abs(localRing.LaneWidth-3)<1e-8,"perfil local");
        var profileCity=new Sketchbook(catalog);
        Check(profileCity.Commit(profileCity.EditRing(0,center0,localRing,null,null,out reason)),
            "criar perfil local "+reason);
        long profileRing=profileCity.Layout.Isolated.Keys.Single();
        var localPatch=profileCity.Layout.RingPatch(profileRing);
        Check(localPatch.Faces.Any(f=>f.Kind=="Curb") && localPatch.Faces.Any(f=>f.Kind=="Sidewalk"),
            "meio-fio e calçada local");
        var profileBytes=profileCity.Save();
        Check(profileBytes[3]=='6' && Sketchbook.Open(profileBytes,catalog).Layout.CircleAt(profileRing).ProfileId==local,
            "persistir perfil");
        Check(Roundabout.TryFromProfile("avenida-canteiro",catalog["avenida-canteiro"],20,
            out var avenueRing,out reason),"adaptar avenida "+reason);
        Check(profileCity.Commit(profileCity.EditRing(profileRing,center0,avenueRing,null,null,out reason)),
            "trocar perfil "+reason);
        Check(profileCity.Layout.CircleAt(profileRing).ProfileId=="avenida-canteiro" &&
            profileCity.Layout.CircleAt(profileRing).Lanes==5,"perfil após construção");
        var noWalk=new Sketchbook(catalog);
        Check(Roundabout.TryFromProfile("alley",catalog["alley"],20,out var alleyRing,out reason),
            "adaptar perfil sem calçada "+reason);
        Check(alleyRing.SidewalkWidth==0 && alleyRing.CurbWidth>.35,"calçada zero");
        Check(noWalk.Commit(noWalk.EditRing(0,center0,alleyRing,null,null,out reason)),
            "criar perfil sem calçada "+reason);
        long alleyId=noWalk.Layout.Isolated.Keys.Single();
        var alleyPatch=noWalk.Layout.RingPatch(alleyId);
        Check(alleyPatch.Faces.Any(f=>f.Kind=="Curb") && !alleyPatch.Faces.Any(f=>f.Kind=="Sidewalk"),
            "meio-fio sem calçada");
        // O ponto recebido pelo editor é o gizmo no eixo, não a boca no recorte.
        foreach(bool outgoing in new[]{true,false})
        {
            var wide=new Sketchbook(catalog);
            Check(wide.Commit(wide.EditRing(0,center0,avenueRing,null,null,out reason)),"anel avenida "+reason);
            long owner=wide.Layout.Isolated.Keys.Single();
            var original=wide.Layout.CircleAt(owner).Graph;
            var n=original.Nodes.First();
            var cursor=avenueRing.At(center0,n.Value,avenueRing.Radius);
            var hit=interaction.Resolve(wide,new SpatialQuery{Gesture=SpatialGesture.First,Cursor=cursor,Enabled=true,Radius=3},
                p=>(p-cursor).Length*6);
            Check(hit.RimNode==n.Key && wide.RimAt(hit.Position,1e-6,out _)==owner,"centro reconhecido no clique");
            var far=avenueRing.At(center0,n.Value,135);
            Check(Alignment.TryCreate(outgoing?cursor:far,(cursor+far)*.5,outgoing?far:cursor,27.2,out var path,out _),"eixo de avenida");
            var attach=wide.FromRim(owner,"avenida-canteiro",path,outgoing,out reason,out _);
            Check(wide.Commit(attach) && wide.TopologicalEndpoint(wide[0],outgoing)==n.Key &&
                wide.Layout.CircleAt(owner).Graph.Nodes.Count==8,"avenida no nó existente "+reason);
            Check(wide.Layout.RingPatch(owner).Faces.Any(face=>face.Kind=="Curb" &&
                (face.A.P-center0).Length<avenueRing.Inner+.001 &&
                (face.B.P-center0).Dot(cursor-center0)>avenueRing.Inner*avenueRing.Radius*.99),"guia interna junto à boca");
            Check(Sketchbook.Open(wide.Save(),catalog).TopologicalEndpoint(wide[0],outgoing)==n.Key,"vínculo da avenida");
            wide.Undo();Check(wide.Count==0 && wide.Layout.CircleAt(owner).Graph==original,"undo da avenida");
            wide.Redo();Check(wide.Count==1,"redo da avenida");
        }
        var alone=island.EditRing(0,center0,spec,null,null,out reason);
        Check(alone!=null && island.Layout.Rings.Count==0 && island.Commit(alone),"anel livre "+reason);
        long key=island.Layout.Isolated.Keys.Single();
        Check(island.Layout.RingPatch(key).Faces.All(face=>(face.A.P-center0).Length>=spec.Inner-spec.CurbWidth-1e-6 &&
            (face.B.P-center0).Length>=spec.Inner-spec.CurbWidth-1e-6 &&
            (face.C.P-center0).Length>=spec.Inner-spec.CurbWidth-1e-6),"centro sem preenchimento");
        Check(island.Save()[3]=='6' && Sketchbook.Open(island.Save(),catalog).Save().SequenceEqual(island.Save()),"UWR6");
        foreach(char version in "3456")
            TerritorySnapshotChecks.Legacy(version=='6'?island.Save():Legacy(island,version),catalog);
        var firstAccess=new Sketchbook(catalog);
        var radius20=new Roundabout(20);
        Check(firstAccess.Commit(firstAccess.EditRing(0,center0,radius20,null,null,out reason)),"anel R20 "+reason);
        long firstRing=firstAccess.Layout.Isolated.Keys.Single();
        var firstEdge=radius20.At(center0,Math.PI*.25,radius20.Outer);
        var firstFar=radius20.At(center0,Math.PI*.25,67);
        Check(Alignment.TryCreate(firstEdge,(firstEdge+firstFar)*.5,firstFar,12,out var firstPath,out _),"eixo R20");
        Check(firstAccess.Commit(firstAccess.FromRim(firstRing,local,firstPath,true,out reason,out _)),
            "primeiro acesso R20 "+reason);
        Check(firstAccess.Degree(firstRing)==1,"grau R20");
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
        Check(oneCut[3]=='6' && Sketchbook.Open(oneCut,catalog).Save().SequenceEqual(oneCut),"UWR6");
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
            var position=spec.At(center0,n.Value,spec.Radius);
            var hit=arcs.Pick(position,.1);
            Check(hit.Kind==PickKind.PerimeterNode && hit.NodeId==n.Key && hit.Arms==2,"nó individual");
            Check(arcs.TryNode(n.Key,out var nodePosition) && (nodePosition-position).Length<1e-8,"nó na centerline");
        }
        foreach(var a in seed.Arcs.Values)
            Check(arcs.Pick(spec.At(center0,a.Start+a.Sweep*.5,spec.Radius),.1).ArcId==a.Id,"arco individual");
        var malformed=arcs.Save();
        // UWR5 sem vias, 24 bytes de cabeçalho, 4 de contagem, 44 do anel e 4 de nós.
        Array.Copy(malformed,76,malformed,92,8);
        using(var sha=System.Security.Cryptography.SHA256.Create())
            sha.ComputeHash(malformed,0,malformed.Length-32).CopyTo(malformed,malformed.Length-32);
        bool rejected=false;
        try{Sketchbook.Open(malformed,catalog);}catch(System.IO.InvalidDataException){rejected=true;}
        Check(rejected,"ID de perímetro duplicado com checksum válido");
        var point=spec.At(center0,.23,spec.Radius);
        Check(arcs.Commit(arcs.SplitArc(tag,seed.ArcAt(.23),point,out reason)),"divisão "+reason);
        var splitGraph=arcs.Layout.CircleAt(tag).Graph;
        Check(splitGraph.Nodes.Count==9 && splitGraph.Arcs.Count==9 && seed.Arcs.Keys.All(splitGraph.Arcs.ContainsKey),"IDs da divisão");
        arcs.Undo();Check(arcs.Layout.CircleAt(tag).Graph==seed,"undo divisão");
        arcs.Redo();Check(arcs.Layout.CircleAt(tag).Graph==splitGraph,"redo divisão");arcs.Undo();
        var branch=Sketchbook.Open(arcs.Save(),catalog);
        Check(branch.Commit(branch.SplitArc(tag,seed.ArcAt(.23),point,out reason)) &&
            branch.Layout.CircleAt(tag).Graph.NodeAt(.23,1e-8)>splitGraph.Arcs.Keys.Max(),"não reciclar ID após undo");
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

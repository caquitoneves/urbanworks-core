using System;
using System.Linq;
using Urbanworks.Domain;
using Urbanworks.Application;

static class SpatialChecks
{
    static void Check(bool passed,string name)
    {
        if(!passed)throw new Exception("Etapa D · "+name);
    }

    static void Add(Sketchbook book,Point a,Point b,Point? control=null)
    {
        Check(Alignment.TryCreate(a,control??(a+b)*.5,b,12,out var path,out string error),error);
        var change=book.Propose("local-mao-dupla",path,out error);
        Check(book.Commit(change),error);
    }

    static void AngularSnaps()
    {
        var city=new Sketchbook();
        var tool=new SpatialInteraction();
        var q=new SpatialQuery{Gesture=SpatialGesture.Line,Enabled=true,Radius=2.8};
        SpatialResult Snap(double x,double z)
        {
            q.Cursor=new Point(x,z);
            return tool.Resolve(city,q,p=>(p-q.Cursor).Length*5);
        }
        var diagonal=Snap(100,104);
        Check(Math.Abs(diagonal.Position.X-diagonal.Position.Z)<1e-8,"45° em linha longa");
        Check(Snap(100,107).Guide.HasValue && !Snap(100,111).Guide.HasValue,"reter e liberar 45°");
        var normal=Snap(3,100);
        Check(Math.Abs(normal.Position.X)<1e-8,"90° em linha longa");
        Add(city,new Point(0,0),new Point(100,0));
        q.Anchor=new Point(52,30);
        Check(Snap(52,1).Match==SpatialMatch.Angle90,"90° ao lado do ponto médio");
        Check(Snap(82,1).Match==SpatialMatch.Angle45,"45° na chegada");
        Check(Snap(50,1).Match==SpatialMatch.Midpoint,"preservar ponto médio mais próximo");
        q.Enabled=false;
        Check(Snap(52,1).Match==SpatialMatch.Free,"ímã desligado no eixo");
        city=new Sketchbook();
        Add(city,new Point(-160,-120),new Point(160,120));
        q.Enabled=true;q.Anchor=default;q.Incoming=city.DrawingDirection(q.Anchor);
        Check(q.Incoming.HasValue,"reter eixo oblíquo de partida");
        var u=q.Incoming.Value;
        var end=u.Left*155+u*2;
        Check(Math.Abs(Snap(end.X,end.Z).Position.Dot(u))<1e-7,"90° além do raio de busca");
        var diag=(u+u.Left)*140+u*2;
        Check(Math.Abs(Snap(diag.X,diag.Z).Position.Dot(u-u.Left))<1e-7,"45° oblíquo");
        Check(Snap(5,100).Match==SpatialMatch.Free,"liberar ao sair da guia oblíqua");
        city=new Sketchbook();
        Add(city,new Point(-100,0),new Point(100,0),new Point(0,60));
        var arc=city[0].Path;
        q.Anchor=arc.At(.35);q.Incoming=city.DrawingDirection(q.Anchor);
        var tangent=arc.TangentAt(.35);
        Check(q.Incoming.HasValue && (q.Incoming.Value-tangent).Length<1e-6,"tangente no primeiro clique");
        var target=q.Anchor+tangent.Left*150+tangent*2;
        var hit=Snap(target.X,target.Z);
        Check(Math.Abs((hit.Position-q.Anchor).Dot(tangent))<1e-6,"90° saindo de curva");
        Add(city,q.Anchor,hit.Position);
        Check(city.Degree(city.Pick(q.Anchor,1).NodeId)==3,"confirmar T na curva");
    }

    static void CurveAngles()
    {
        var city=new Sketchbook();
        var tool=new SpatialInteraction();
        var q=new SpatialQuery{Enabled=true,Radius=2.8,Incoming=new Point(.8,.6)};
        SpatialResult At(Point p)
        {
            q.Cursor=p;
            return tool.Resolve(city,q,x=>(p-x).Length*5);
        }
        foreach(var gesture in new[]{SpatialGesture.CurveControl,SpatialGesture.CurveEnd})
        {
            q.Gesture=gesture;
            foreach(int angle in new[]{45,90,135,180,-45,-90,-135})
            {
                var a=angle*Math.PI/180;
                var u=q.Incoming.Value;
                var v=u*Math.Cos(a)+u.Left*Math.Sin(a);
                foreach(double miss in new[]{3.2,4.8,-4.8,3.2})
                    Check((At(v*100+v.Left*miss).Position-v*100).Length<1e-7,"Bézier "+gesture+" "+angle);
                Check(At(v*100+v.Left*7).Match==SpatialMatch.Free,"soltar ângulo");
            }
        }
        Add(city,default,new Point(230,30),new Point(80,60));
        var arc=city[0];
        q.Gesture=SpatialGesture.Reshape;q.Incoming=null;q.Road=arc.Id;q.Finish=arc.Path.End;
        foreach(bool start in new[]{true,false})
        {
            var origin=start?arc.Path.Start:arc.Path.End;
            var u=arc.Path.TangentAt(start?0:1).Left;
            var hit=At(origin+u*90+u.Left*3);
            Check(Math.Abs((hit.Position-origin).Dot(u.Left))<1e-6,"tangente local da alça");
        }
        q.Road=0;q.Gesture=SpatialGesture.CurveControl;q.Anchor=new Point(0,-60);q.Finish=null;
        Check(At(new Point(1,0)).Match==SpatialMatch.Node,"nó antes de ângulo");
        Check(At(arc.Path.At(.3)).Match==SpatialMatch.Axis,"eixo antes de ângulo");
        q.Enabled=false;
        Check(At(default).Match==SpatialMatch.Free,"Bézier livre");
    }

    public static void Run()
    {
        var book=new Sketchbook();
        var tool=new SpatialInteraction();
        var q=new SpatialQuery{Enabled=true,Gesture=SpatialGesture.Line,Radius=8};
        SpatialResult At(double x,double z)
        {
            q.Cursor=new Point(x,z);
            return tool.Resolve(book,q,p=>2*(p-q.Cursor).Length);
        }
        static bool Near(SpatialResult hit,double x,double z)=>(hit.Position-new Point(x,z)).Length<1e-6;
        Check(Near(At(50,2.3),50,0) && Near(At(50,3.2),50,0),"reter direção");
        Check(Near(At(50,5),50,5),"liberar direção");
        Check(Near(At(0,0),0,0),"vetor nulo");
        Add(book,default,new Point(100,0));
        q.Gesture=SpatialGesture.First;
        Check(At(1,1).Match==SpatialMatch.Node && At(49,1).Match==SpatialMatch.Midpoint,"nó e ponto médio");
        q.Gesture=SpatialGesture.Line;q.Anchor=new Point(70,20);
        Check(At(69,1).Match==SpatialMatch.Angle90 && At(89,1).Match==SpatialMatch.Angle45,"projeções no eixo");
        q.Road=book[0].Id;
        q.StartNode=book[0].EndId;
        q.Incoming=new Point(-1,0);
        var worldGuide=At(90,0);
        Check(worldGuide.Match==SpatialMatch.Direction && worldGuide.Guide?.Angle==45 &&
            (worldGuide.Guide.Value.Direction-new Point(Math.Sqrt(.5),-Math.Sqrt(.5))).Length<1e-6,
            "guia mundial de 45° com chegada oposta");
        q.Incoming=new Point(1,0);
        q.Road=0;
        q.StartNode=0;
        q.Road=book[0].Id;
        var firstGuide=At(89,1);
        Check(firstGuide.Match==SpatialMatch.Direction && firstGuide.Guide?.Angle==45 &&
            At(90,0).Match==SpatialMatch.Direction && At(90,0).Guide?.Angle==45,
            "reter guia diagonal ao alinhar");
        q.Road=0;
        Add(book,new Point(100,0),new Point(100,70));
        q.Anchor=new Point(100,70);q.StartNode=book[1].EndId;q.Incoming=new Point(0,1);
        var initial=book.Save();
        var corner=At(1,69);
        Check(Near(corner,0,70) && (corner.Relation?.Square==true || corner.Intersection.HasValue),"fechar canto fixo");
        Check(Near(At(-1,71),0,70) && initial.SequenceEqual(book.Save()),"prévia sem mutação");
        var guideLines=AlignmentGuides.Lines(new Point(-100,0),new Point(1,0));
        guideLines.AddRange(AlignmentGuides.Lines(new Point(0,-100),new Point(0,1)));
        var guideHits=AlignmentGuides.Intersections(guideLines,new Point(0,0),120);
        Check(guideHits.Any(h=>(h.Position-new Point(0,0)).Length<1e-6),
            "interseção de guias longa");
        q.Enabled=false;
        Check(Near(At(1,69),1,69),"ímã desligado");
        q.Enabled=true;
        Add(book,q.Anchor,corner.Position);
        q.Anchor=corner.Position;q.StartNode=book[2].EndId;
        var close=At(.5,.5);
        Check(close.Match==SpatialMatch.Node,"prioridade de nó");
        Add(book,q.Anchor,close.Position);
        Check(At(0,35).Match==SpatialMatch.Midpoint,"nova via na janela");
        book.Undo();
        Check(At(0,35).Match!=SpatialMatch.Midpoint,"invalidar janela");
        book.Redo();
        Check(At(0,35).Match==SpatialMatch.Midpoint,"refazer fechamento");
        book=new Sketchbook();
        Add(book,new Point(-100,0),default);
        q=new SpatialQuery{Gesture=SpatialGesture.CurveControl,Enabled=true,Radius=6,Incoming=new Point(1,0),StartNode=book[0].EndId};
        var alignment=At(40,1);
        Check(Near(alignment,40,0),"continuidade na criação");
        q.Gesture=SpatialGesture.CurveEnd;q.Anchor=alignment.Position;
        var end=At(80,70);
        Add(book,default,end.Position,alignment.Position);
        Add(book,end.Position,new Point(80,160));
        q=new SpatialQuery{Gesture=SpatialGesture.Reshape,Anchor=default,Finish=end.Position,Road=book[1].Id,Enabled=true,Radius=6};
        var control=At(79,1);
        Check(Near(control,80,0),"interseção das duas tangentes");
        initial=book.Save();
        var reshape=book.Reshape(q.Road,control.Position,out var reason);
        Check(reshape!=null && initial.SequenceEqual(book.Save()),"prévia da alça "+reason);
        tool.Reset();
        Check(book.Commit(reshape) && (book[1].Path.TangentAt(1)-new Point(0,1)).Length<1e-6,"confirmar tangência");
        book.Undo();
        Check((book[1].Path.TangentAt(0)-new Point(1,0)).Length<1e-6,"desfazer alça");
        q=new SpatialQuery{Gesture=SpatialGesture.MoveNode,Moving=book[2].EndId,Enabled=true,Radius=6};
        var target=At(80,190);
        initial=book.Save();
        var move=book.Move(q.Moving,target.Position,out reason);
        tool.Reset();
        Check(move!=null && initial.SequenceEqual(book.Save()),"descartar movimento "+reason);
        Check(book.Commit(book.Move(q.Moving,target.Position,out reason)),"confirmar movimento "+reason);
        Check(book[2].Path.End.Z==target.Position.Z,"posição confirmada");
        book=new Sketchbook();
        Add(book,new Point(-100,60),default,new Point(-40,0));
        var arc=book[0].Path;
        var foot=arc.At(.28);
        var cursor=foot+arc.TangentAt(.28).Left*1.5;
        q=new SpatialQuery{Gesture=SpatialGesture.First,Enabled=true,Radius=5};
        var projected=At(cursor.X,cursor.Z);
        Check(projected.Match==SpatialMatch.Axis && (projected.Position-foot).Length<.001,"projeção na Bézier");
        q.Gesture=SpatialGesture.CurveControl;q.StartNode=book[0].EndId;q.Incoming=arc.TangentAt(1);
        var next=At(42,1);
        Check(next.Match==SpatialMatch.Tangent && Near(next,42,0),"tangente herdada de uma curva");
        Add(book,default,new Point(95,55),next.Position);
        Check((book[1].Path.TangentAt(0)-arc.TangentAt(1)).Length<1e-8,"continuidade entre curvas");
        q.Gesture=SpatialGesture.First;
        Check(At(1200,1100).Match==SpatialMatch.Free && At(0,0).Match==SpatialMatch.Node,"recentrar janela");
        AngularSnaps();
        CurveAngles();
        // Pre-filter of NewContact: the control-point boxes must never reject a pair whose axes
        // cross or touch under the same tolerances used by NewContact (1e-6 m).
        {
            var random=new Random(4521);
            Point P(double s)=>new Point((random.NextDouble()-.5)*s,(random.NextDouble()-.5)*s);
            static bool Touches(Alignment source,Alignment target)
            {
                foreach(var p in new[]{source.Start,source.End})
                {
                    double t=target.Project(p);
                    if(t>1e-8 && t<1-1e-8 && (target.At(t)-p).Length<1e-6)return true;
                }
                return false;
            }
            int pairs=0,contacts=0,rejected=0;
            for(int i=0;i<4000;i++)
            {
                var a0=P(400);
                if(!Alignment.TryCreate(a0,a0+P(160),a0+P(320),8,out var first,out _))continue;
                Point b0=i%4==0?first.At(.05+.9*random.NextDouble()):i%4==1?a0+P(40):P(1200);
                if(!Alignment.TryCreate(b0,b0+P(160),b0+P(320),8,out var second,out _))continue;
                bool contact=first.Crossings(second).Any() || Touches(first,second) || Touches(second,first);
                bool meet=first.HullBoxesMeet(second,1e-3);
                Check(!contact || meet,"contact pre-filter must be conservative (pair "+i+")");
                pairs++; if(contact)contacts++; if(!meet)rejected++;
            }
            Check(contacts>0 && rejected>0,"contact pre-filter exercised both ways");
            // Edge cases with straight axes (control point at the midpoint, degenerate box height).
            Alignment Line(Point a,Point b){Check(Alignment.TryCreate(a,(a+b)*.5,b,8,out var path,out _),"edge-case axis");return path;}
            var baseLine=Line(new Point(0,0),new Point(100,0));
            Check(baseLine.HullBoxesMeet(Line(new Point(0,.0005),new Point(100,.0005)),1e-3),"gap below the margin keeps the pair");
            Check(!baseLine.HullBoxesMeet(Line(new Point(0,.002),new Point(100,.002)),1e-3),"gap above the margin discards the pair");
            Check(baseLine.HullBoxesMeet(Line(new Point(100,0),new Point(200,0)),0),"touching boxes meet even with zero margin");
            Check(!baseLine.HullBoxesMeet(Line(new Point(100.000001,0),new Point(200,0)),0),"separate boxes with zero margin do not meet");
            var tee=Line(new Point(50,0),new Point(50,80));
            Check(Touches(tee,baseLine) && baseLine.HullBoxesMeet(tee,1e-3),"T contact (end on the other axis) is kept");
            var cross=Line(new Point(50,-40),new Point(50,40));
            Check(baseLine.Crossings(cross).Any() && baseLine.HullBoxesMeet(cross,1e-3),"X crossing is kept");
            Console.WriteLine($"Contact pre-filter · {pairs} pairs, {contacts} with contact, {rejected} discarded by the box, no contact discarded; edge cases (margin, touching boxes, T, X) verified");
        }
        Console.WriteLine("Etapa D · interação espacial integrada verificada");
    }
}

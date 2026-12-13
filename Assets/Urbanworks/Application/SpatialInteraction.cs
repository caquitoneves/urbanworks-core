using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public enum SpatialGesture { First, Line, CurveControl, CurveEnd, MoveNode, Reshape }
    public enum SpatialMatch { Free, Node, Passage, Axis, Midpoint, Angle45, Angle90, Intersection, Relation, Direction, Tangent, Curvature, Symmetry }

    public struct SpatialQuery
    {
        public SpatialGesture Gesture;
        public Point Cursor,Anchor;
        public Point? Incoming,Finish;
        public long Road,Moving,StartNode;
        public double Radius;
        public bool Enabled;
    }

    public struct SpatialResult
    {
        public Point Position;
        public SpatialMatch Match;
        public long Road;
        public long RingId,RimNode,ArcId;
        public int? RimDegrees;
        public Point? RimReference;
        public EndAlignment? Relation;
        public AlignmentGuideIntersection? Intersection;
        public AlignmentGuide? Guide;
        public Point? Axis,Foot;
    }

    // Uma instância por ferramenta. A métrica de distância vem da vista.
    // Sem escrita na rede, mesmo durante a retenção da referência.
    public sealed class SpatialInteraction
    {
        private Sketchbook owner;
        private long revision;
        private SpatialQuery last;
        private SpatialResult previous;
        public void Reset(){owner=null;previous=default;}

        public SpatialResult Resolve(Sketchbook book,SpatialQuery q,Func<Point,double> pixels)
        {
            if(book==null || pixels==null)throw new ArgumentNullException();
            if(!q.Cursor.Finite || !q.Anchor.Finite || !Point.IsFinite(q.Radius) || q.Radius<=0 || !q.Enabled)
            {Reset();return new SpatialResult{Position=q.Cursor};}
            if(owner!=book || revision!=book.Revision || last.Gesture!=q.Gesture || last.Moving!=q.Moving ||
               last.Road!=q.Road || (q.Anchor-last.Anchor).Length>1e-8)Reset();
            owner=book;revision=book.Revision;last=q;
            previous=Choose(book,q,pixels);
            return previous;
        }

        // Refina a posição ao longo do eixo circular. A guia jamais desloca
        // o contato para fora da pista ou para uma abertura.
        private SpatialResult Rim(Sketchbook book,SpatialQuery q,Func<Point,double> pixels)
        {
            var best=default(SpatialResult);
            double score=double.PositiveInfinity;
            foreach(var pair in book.RingsNear(q.Cursor,q.Radius*1.5))
            {
                var ring=pair.Value;
                var center=ring.Center.Value;
                var offset=q.Cursor-center;
                bool held=previous.RingId==pair.Key;
                double limit=held?21:14;
                if(offset.Length<1e-7)continue;
                bool nearOuter=Math.Abs(offset.Length-ring.Outer)<=q.Radius*limit/14;
                var axis=center+offset*(ring.Outer/offset.Length);
                var g=ring.Graph;
                long node=0;
                double nearest=double.PositiveInfinity;
                foreach(var n in g.Nodes)
                {
                    var pos=ring.At(center,n.Value,ring.Radius);
                    double d=pixels(pos);
                    if(d>(held && previous.RimNode==n.Key?19:12) || d>=nearest ||
                       (pos-q.Cursor).Length>q.Radius*1.5 || g.Incidence(n.Key)==0)continue;
                    node=n.Key;nearest=d;axis=pos;
                }
                double angle=Math.Atan2(offset.Z,offset.X);
                if(node==0 && (!nearOuter || !ring.Present(angle) || pixels(axis)>limit))continue;
                double cost=pixels(axis)-(node!=0?100:0);
                if(cost>=score)continue;
                score=cost;
                var hit=new SpatialResult{Position=axis,RingId=pair.Key,RimNode=node,
                    Match=node!=0?SpatialMatch.Node:SpatialMatch.Axis};
                double bestGuide=double.PositiveInfinity;
                void Reference(Point direction,bool radialOnly=false)
                {
                    foreach(var guide in AlignmentGuides.Lines(center,direction))
                    {
                        if(radialOnly && guide.Angle!=0)continue;
                        var ray=guide.Direction;
                        if(offset.Dot(ray)<0)ray=ray*-1;
                        var target=center+ray*ring.Outer;
                        bool keep=held && previous.RimDegrees.HasValue && (target-previous.Position).Length<1e-6;
                        double diff=Math.Abs(Math.Atan2(offset.Left.Dot(ray),offset.Dot(ray)));
                        if(diff>(keep?5:4)*Math.PI/180 || pixels(target)>(keep?28:22) ||
                           node!=0 && (target-axis).Length>1e-6 || !ring.Present(Math.Atan2(ray.Z,ray.X)))continue;
                        int degrees=(int)Math.Round(Math.Abs(Math.Atan2(direction.Left.Dot(ray),direction.Dot(ray)))*180/Math.PI);
                        double rank=diff*180/Math.PI-(keep?2:0)+degrees*1e-8;
                        if(rank>=bestGuide)continue;
                        bestGuide=rank;
                        hit.Position=node==0?target:axis;
                        hit.RimDegrees=degrees;
                        hit.RimReference=direction;
                    }
                }
                foreach(var port in g.Ports)
                {
                    double a=g.Nodes[port.Value];
                    Reference(new Point(Math.Cos(a),Math.Sin(a)));
                    var road=book.Road(port.Key);
                    if(road!=null)Reference(road.Outward(pair.Key));
                }
                // Ao chegar, a reta parte da âncora e a tangente Bézier
                // parte do controle. Só uma aproximação radial usa esta guia.
                if(q.Gesture==SpatialGesture.Line || q.Gesture==SpatialGesture.CurveEnd)
                {
                    var arrival=q.Anchor-center;
                    if(arrival.Length>ring.Outer && arrival.Dot(offset)>0)
                        Reference(arrival*(1/arrival.Length),true);
                }
                if(g.Ports.Count==0)Reference(new Point(1,0));
                if(node==0)
                {
                    var d=hit.Position-center;
                    hit.RimNode=g.NodeAt(Math.Atan2(d.Z,d.X),1e-6/ring.Radius);
                    if(hit.RimNode==0)hit.ArcId=g.ArcAt(Math.Atan2(d.Z,d.X));
                    else hit.Match=SpatialMatch.Node;
                }
                best=hit;
            }
            return best;
        }

        private SpatialResult Choose(Sketchbook book,SpatialQuery q,Func<Point,double> pixels)
        {
            Point raw=q.Cursor;
            var free=new SpatialResult{Position=raw};
            bool first=q.Gesture==SpatialGesture.First;
            bool handle=q.Gesture==SpatialGesture.Reshape || q.Gesture==SpatialGesture.CurveControl;
            long endpoint=book.NearestEndpoint(raw,0,q.Radius,out var node,q.Moving);
            if(endpoint!=0 && book.Layout.CircleAt(endpoint)==null && pixels(node)<=16)
                return new SpatialResult{Position=node,Match=SpatialMatch.Node};
            var rim=handle?default:Rim(book,q,pixels);
            if(rim.RimNode!=0)return rim;
            var road=book.FindAxis(raw,q.Radius,false,out var axis,q.Moving,q.Road);
            if(rim.RingId!=0 && (road==null || pixels(axis)>16 || pixels(rim.Position)<=pixels(axis)))return rim;
            if(road!=null && pixels(axis)<=16)
            {
                var direct=new SpatialResult{Position=axis,Road=road.Id,Match=SpatialMatch.Axis};
                if(handle || q.Moving!=0)return direct;
                var path=road.Path;
                double best=12;
                void Offer(Point p,SpatialMatch match)
                {
                    double distance=pixels(p);
                    // No mesmo eixo, o alvo mais próximo vence. Preservar o ponto
                    // intermediário quando ele coincide com o encaixe angular.
                    if(distance>best || (distance==best && direct.Match!=SpatialMatch.Axis))return;
                    best=distance;direct.Position=p;direct.Match=match;
                }
                if(Math.Abs(path.HeightAt(path.Length*.5))<1e-6)
                    Offer(path.At(path.ParameterAtDistance(path.Length*.5)),SpatialMatch.Midpoint);
                for(int i=1;i<road.NodeIds.Count-1;i++)
                    if(Math.Abs(road.Elevation(i))<1e-6)Offer(road.Position(i),SpatialMatch.Passage);
                if((q.Gesture==SpatialGesture.Line || q.Gesture==SpatialGesture.CurveEnd) && JunctionLayout.Straight(path))
                {
                    var u=path.TangentAt(0);
                    var relative=q.Anchor-path.Start;
                    double s=relative.Dot(u),h=Math.Abs(relative.Dot(u.Left));
                    void Angle(double station,SpatialMatch kind)
                    {
                        if(station>0 && station<path.Length && Math.Abs(path.HeightAt(station))<1e-6)
                            Offer(path.Start+u*station,kind);
                    }
                    if(h>.001)
                    {
                        Angle(s-h,SpatialMatch.Angle45);Angle(s+h,SpatialMatch.Angle45);
                        Angle(s,SpatialMatch.Angle90);
                    }
                }
                return direct;
            }

            var refs=AlignmentGuides.Nearby(book,raw,120,3,q.Road);
            var lines=first?new List<AlignmentGuide>():AlignmentGuides.Construction(refs,q.Anchor,q.Incoming);
            int worldGuides=lines.Count;
            if(!first && q.Gesture==SpatialGesture.Line)
                lines.AddRange(AlignmentGuides.Lines(q.Anchor,new Point(1,0)));
            if(q.Finish.HasValue)lines.AddRange(AlignmentGuides.Lines(refs,q.Finish.Value));
            // Uma guia de continuidade deve sair da ponta compartilhada no sentido correto.
            int ordinary=lines.Count;
            if(q.Gesture==SpatialGesture.Reshape && book.Road(q.Road) is PhysicalRoad edited)
            {
                void Continue(long id,Point origin)
                {
                    if(!book.Continuation(id,q.Road,out var tangent))return;
                    if((raw-origin).Dot(tangent)>1e-6)lines.Add(new AlignmentGuide(q.Road,origin,tangent,0));
                }
                Continue(edited.StartId,edited.Path.Start);
                Continue(edited.EndId,edited.Path.End);
            }
            var crossing=lines;
            if(q.Moving!=0 && book.Pivot(q.Moving,out var pivot,out var arrival))
            {
                crossing=new List<AlignmentGuide>(lines);
                crossing.AddRange(AlignmentGuides.Construction(refs,pivot,arrival));
            }
            var prior=previous.Relation?.Key??default;
            EndAlignment hit;
            bool related;
            if(handle)related=book.AlignHandle(raw,q.Radius,q.Anchor,q.Finish,q.Road,crossing,prior,out hit);
            else
            {
                Point? approach=null;
                if(q.Moving!=0){if(book.ArrivalAt(q.Moving,raw,out var dir))approach=dir;}
                else if(!first && (raw-q.Anchor).Length>.001)approach=raw-q.Anchor;
                related=book.AlignEnd(new EndAlignmentQuery{Cursor=raw,Tolerance=q.Radius,MovingNode=q.Moving,
                    AnchorNode=q.StartNode,Guides=crossing,Approach=approach,Previous=prior},out hit);
            }
            if(related && pixels(hit.Position)>(hit.Key.Equals(prior)?21:16))related=false;
            bool retainedGuide=false;
            if(related && previous.Guide is AlignmentGuide previousGuide &&
                previous.Match==SpatialMatch.Direction)
            {
                var offset=raw-previousGuide.Origin;
                retainedGuide=offset.Length>.001 &&
                    Math.Abs(offset.Dot(previousGuide.Direction.Left))<=
                    offset.Length*Math.Sin(5*Math.PI/180);
            }
            if(retainedGuide)related=false;
            AlignmentGuideIntersection? bestHit=null;
            double score=double.PositiveInfinity;
            void Compare(List<AlignmentGuide> set)
            {
                foreach(var x in AlignmentGuides.Intersections(set,raw,120))
                {
                    if(handle && ((x.Position-q.Anchor).Length<1e-6 ||
                        (q.Finish.HasValue && (x.Position-q.Finish.Value).Length<1e-6)))continue;
                    bool retained=previous.Intersection.HasValue && (previous.Position-x.Position).Length<1e-6;
                    double d=pixels(x.Position);
                    if(d>(retained?16:12))continue;
                    d+=(x.Sliding?32:0)-(retained?3:0);
                    if(d>=score)continue;
                    score=d;bestHit=x;
                }
            }
            Compare(AlignmentGuides.ReferenceLines(refs));
            if(q.Finish.HasValue)Compare(lines);
            if(bestHit.HasValue && !(related && EndAlignment.Precedes(hit,bestHit.Value,raw,prior)))
                return new SpatialResult{Position=bestHit.Value.Position,Intersection=bestHit,Match=SpatialMatch.Intersection};
            if(related)return new SpatialResult{Position=hit.Position,Relation=hit,Match=SpatialMatch.Relation};

            if(q.Gesture==SpatialGesture.Reshape && q.Finish.HasValue && book.Road(q.Road) is PhysicalRoad arc)
            {
                // Com a tangente u fixada, k(0) = cross(u, fim-início)/(2*d²).
                // As duas pontas são avaliadas no sentido que entra no trecho editado.
                double cost=double.PositiveInfinity;
                void Smooth(long node,Point origin,Point other)
                {
                    if(!book.Continuation(node,q.Road,out var u,out var k) || Math.Abs(k)<1e-9)return;
                    double square=u.Left.Dot(other-origin)/(2*k);
                    if(square<=1e-8 || !Point.IsFinite(square))return;
                    var p=origin+u*Math.Sqrt(square);
                    double d=pixels(p);
                    bool retained=previous.Match==SpatialMatch.Curvature && (previous.Position-p).Length<1e-6;
                    if(d>(retained?15:10) || d>=cost || (other-p).Length<1e-5)return;
                    cost=d;
                    free=new SpatialResult{Position=p,Match=SpatialMatch.Curvature,
                        Guide=new AlignmentGuide(q.Road,origin,u,0),Axis=u};
                }
                Smooth(arc.StartId,q.Anchor,q.Finish.Value);
                Smooth(arc.EndId,q.Finish.Value,q.Anchor);
                if(free.Guide.HasValue)return free;
                if(ordinary==lines.Count)
                {
                    var chord=q.Finish.Value-q.Anchor;
                    var mid=(q.Anchor+q.Finish.Value)*.5;
                    var normal=chord.Left*(1/chord.Length);
                    var p=mid+normal*(raw-mid).Dot(normal);
                    if(pixels(p)<=(previous.Match==SpatialMatch.Symmetry?10:6) && pixels(mid)>12)
                        return new SpatialResult{Position=p,Match=SpatialMatch.Symmetry,
                            Guide=new AlignmentGuide(q.Road,mid,normal,90),Axis=chord};
                }
            }
            int fixedGuides=lines.Count;
            Point startAxis=default,endAxis=default;
            int second=lines.Count;
            if(q.Gesture==SpatialGesture.Reshape && book.Road(q.Road) is PhysicalRoad shape)
            {
                // Os vetores apontam das pontas para a alça, no sentido do gesto.
                if(!book.Continuation(shape.StartId,q.Road,out startAxis))startAxis=shape.Path.TangentAt(0);
                if(!book.Continuation(shape.EndId,q.Road,out endAxis))endAxis=shape.Path.TangentAt(1)*-1;
                lines.AddRange(AlignmentGuides.Lines(shape.Path.Start,startAxis));
                second=lines.Count;
                lines.AddRange(AlignmentGuides.Lines(shape.Path.End,endAxis));
            }
            bool bezier=handle || q.Gesture==SpatialGesture.CurveEnd;
            score=double.PositiveInfinity;
            for(int i=0;i<lines.Count;i++)
            {
                var line=lines[i];
                Point offset=raw-line.Origin;
                bool retained=previous.Guide is AlignmentGuide g && g.RoadId==line.RoadId &&
                    (line.Origin-g.Origin).Length<1e-6 && Math.Abs(line.Direction.Dot(g.Direction))>.99999;
                // Em retas longas, poucos graus já deslocam a ponta por muitos pixels.
                bool angular=bezier || (q.Gesture==SpatialGesture.Line && (line.Angle==45 || line.Angle==90));
                int degrees=angular?(retained?5:4):(retained?4:3);
                if(offset.Length<.001 || Math.Abs(offset.Dot(line.Direction.Left))>
                    offset.Length*Math.Sin(degrees*Math.PI/180))continue;
                var p=line.Origin+line.Direction*offset.Dot(line.Direction);
                double d=pixels(p);
                if(d>(angular?(retained?28:22):(retained?16:12)))continue;
                Point reference=q.Incoming??new Point(1,0);
                Point? foot=null;
                double priority=2;
                foreach(var r in refs)
                    if(r.RoadId==line.RoadId)
                    {reference=r.Direction;foot=r.Foot;priority=r.Distance/120;break;}
                if(i>=fixedGuides)reference=i<second?startAxis:endAxis;
                bool tangent=(i>=ordinary && i<fixedGuides) || (q.Gesture==SpatialGesture.CurveControl && q.Incoming.HasValue &&
                    line.RoadId==0 && line.Angle==0 && offset.Dot(line.Direction)>0);
                if(angular && line.RoadId==0 && q.Incoming.HasValue)priority=-3;
                if(i>=worldGuides && line.Angle==45)priority=-4;
                if(tangent){reference=line.Direction;priority=-3;}
                if(bezier && !tangent)priority+=line.RoadId!=0 && line.Angle==0?0:32;
                d+=priority-(retained?2:0);
                if(d>=score)continue;
                score=d;
                free=new SpatialResult{Position=p,Guide=line,Axis=reference,Foot=foot,
                    Match=tangent?SpatialMatch.Tangent:SpatialMatch.Direction};
            }
            return free;
        }
    }

    public sealed partial class Sketchbook
    {
        // Fixar a referência no primeiro clique, inclusive no interior de uma
        // curva. A tangente sob a ponta móvel pode ser totalmente diferente.
        public Point? DrawingDirection(Point anchor)
        {
            foreach(var pair in Layout.Rings)
                foreach(var ringNode in pair.Value.Graph.Nodes)
                {
                    var point=pair.Value.At(pair.Value.Center.Value,ringNode.Value,pair.Value.Radius);
                    if((point-anchor).Length<1e-6)
                    {
                        var radial=point-pair.Value.Center.Value;
                        return radial*(1/radial.Length);
                    }
                }
            long ring=RimAt(anchor,1e-6,out _);
            if(ring!=0)
            {
                var radial=anchor-Layout.CircleAt(ring).Center.Value;
                return radial*(1/radial.Length);
            }
            long node=NearestEndpoint(anchor,0,1e-6,out _);
            if(node!=0 && FreeEnd(node,out var incoming))return incoming;
            var axis=FindAxis(anchor,1e-6,false,out _);
            return axis?.Path.TangentAt(axis.Path.Project(anchor));
        }

        public string Continuity(long node,long road,Alignment candidate,bool start)
        {
            if(!Continuation(node,road,out var u,out var k))return "";
            var v=candidate.TangentAt(start?0:1)*(start?1:-1);
            if((v-u).Length>1e-6)return "G0";
            double actual=start?candidate.SignedCurvature(0):-candidate.SignedCurvature(1);
            return Math.Abs(actual-k)<1e-8?"G2":"G1";
        }

        internal bool Continuation(long node,long road,out Point tangent)
            =>Continuation(node,road,out tangent,out _);

        internal bool Continuation(long node,long road,out Point tangent,out double curvature)
        {
            curvature=0;
            tangent=default;
            if(Layout.CircleAt(node)!=null || !ends.TryGetValue(node,out var joint) || joint.Arms.Count!=2 || !joint.Arms.Contains(road))return false;
            foreach(var id in joint.Arms)
                if(id!=road)
                {
                    var neighbor=roads[slots[id]];
                    tangent=neighbor.Outward(node)*-1;
                    curvature=node==neighbor.EndId?neighbor.Path.SignedCurvature(1):-neighbor.Path.SignedCurvature(0);
                    return true;
                }
            return false;
        }
    }
}

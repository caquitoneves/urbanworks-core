using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public enum SpatialGesture { First, Line, CurveControl, CurveEnd, MoveNode, Reshape }
    public enum SpatialMatch { Free, Node, Passage, Axis, Midpoint, Angle45, Angle90, Intersection, Relation, Direction, Tangent }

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

        private SpatialResult Choose(Sketchbook book,SpatialQuery q,Func<Point,double> pixels)
        {
            Point raw=q.Cursor;
            var free=new SpatialResult{Position=raw};
            bool first=q.Gesture==SpatialGesture.First;
            bool handle=q.Gesture==SpatialGesture.Reshape || q.Gesture==SpatialGesture.CurveControl;
            if(book.NearestEndpoint(raw,0,q.Radius,out var node,q.Moving)!=0 && pixels(node)<=16)
                return new SpatialResult{Position=node,Match=SpatialMatch.Node};
            var road=book.FindAxis(raw,q.Radius,false,out var axis,q.Moving,q.Road);
            if(road!=null && pixels(axis)<=16)
            {
                var direct=new SpatialResult{Position=axis,Road=road.Id,Match=SpatialMatch.Axis};
                if(handle || q.Moving!=0)return direct;
                var path=road.Path;
                double best=12;
                void Offer(Point p,SpatialMatch match)
                {
                    double distance=pixels(p);
                    if(distance>best)return;
                    best=distance;direct.Position=p;direct.Match=match;
                }
                if(Math.Abs(path.HeightAt(path.Length*.5))<1e-6)
                    Offer(path.At(path.ParameterAtDistance(path.Length*.5)),SpatialMatch.Midpoint);
                for(int i=1;i<road.NodeIds.Count-1;i++)
                    if(Math.Abs(road.Elevation(i))<1e-6)Offer(road.Position(i),SpatialMatch.Passage);
                if(direct.Match==SpatialMatch.Axis && q.Gesture==SpatialGesture.Line && JunctionLayout.Straight(path))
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

            score=double.PositiveInfinity;
            for(int i=0;i<lines.Count;i++)
            {
                var line=lines[i];
                Point offset=raw-line.Origin;
                bool retained=previous.Guide is AlignmentGuide g && g.RoadId==line.RoadId &&
                    (line.Origin-g.Origin).Length<1e-6 && Math.Abs(line.Direction.Dot(g.Direction))>.99999;
                if(offset.Length<.001 || Math.Abs(offset.Dot(line.Direction.Left))>
                    offset.Length*Math.Sin((retained?4:3)*Math.PI/180))continue;
                var p=line.Origin+line.Direction*offset.Dot(line.Direction);
                double d=pixels(p);
                if(d>(retained?16:12))continue;
                Point reference=q.Incoming??new Point(1,0);
                Point? foot=null;
                double priority=2;
                foreach(var r in refs)
                    if(r.RoadId==line.RoadId)
                    {reference=r.Direction;foot=r.Foot;priority=r.Distance/120;break;}
                bool tangent=i>=ordinary || (q.Gesture==SpatialGesture.CurveControl && q.Incoming.HasValue &&
                    line.RoadId==0 && line.Angle==0 && offset.Dot(line.Direction)>0);
                if(tangent){reference=line.Direction;priority=-3;}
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
        internal bool Continuation(long node,long road,out Point tangent)
        {
            tangent=default;
            if(!ends.TryGetValue(node,out var joint) || joint.Arms.Count!=2 || !joint.Arms.Contains(road))return false;
            foreach(var id in joint.Arms)
                if(id!=road){tangent=roads[slots[id]].Outward(node)*-1;return true;}
            return false;
        }
    }
}

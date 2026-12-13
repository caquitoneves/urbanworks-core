using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public readonly struct AlignmentReference
    {
        public readonly long RoadId;
        public readonly Point Foot, Direction;
        public readonly double Distance;
        // Pé interno à via: acompanha o cursor, então suas guias não marcam um ponto fixo.
        public readonly bool Sliding;

        internal AlignmentReference(long roadId,Point foot,Point direction,double distance,bool sliding=false)
        {RoadId=roadId;Foot=foot;Direction=direction;Distance=distance;Sliding=sliding;}
    }

    public readonly struct AlignmentGuide
    {
        public readonly long RoadId;
        public readonly Point Origin, Direction;
        public readonly int Angle;
        public readonly bool Sliding;

        internal AlignmentGuide(long roadId,Point origin,Point direction,int angle,bool sliding=false)
        {RoadId=roadId;Origin=origin;Direction=direction;Angle=angle;Sliding=sliding;}
    }

    public readonly struct AlignmentGuideIntersection
    {
        public readonly Point Position;
        public readonly AlignmentGuide First, Second;
        // Interseção que se move com o cursor; um cruzamento fixo é preferível a ela.
        public bool Sliding=>First.Sliding || Second.Sliding;

        internal AlignmentGuideIntersection(Point position,AlignmentGuide first,AlignmentGuide second)
        {Position=position;First=first;Second=second;}
    }

    public static class AlignmentGuides
    {
        private static readonly int[] Angles={-45,0,45,90};

        public static List<AlignmentReference> Nearby(
            Sketchbook book,Point cursor,double radius,int maximum=3,long excludedRoad=0)
        {
            if(book==null)throw new ArgumentNullException(nameof(book));
            if(!cursor.Finite)throw new ArgumentOutOfRangeException(nameof(cursor));
            if(!Point.IsFinite(radius) || radius<=0)throw new ArgumentOutOfRangeException(nameof(radius));
            if(maximum<=0)throw new ArgumentOutOfRangeException(nameof(maximum));

            var candidates=new List<AlignmentReference>();
            var nearby=book.RoadsNear(cursor,radius);
            for(int i=0;i<nearby.Count;i++)
            {
                var road=nearby[i];
                if(road.Id==excludedRoad)continue;
                var path=road.Path;
                if(!MayBeNear(path,cursor,radius))continue;
                double t=path.Project(cursor);
                double station=path.DistanceAt(t);
                if(book.InsideRingTrim(road,station) || Math.Abs(path.HeightAt(station))>1e-6)continue;
                var foot=path.At(t);
                double distance=(cursor-foot).Length;
                if(distance>radius)continue;
                candidates.Add(new AlignmentReference(road.Id,foot,path.TangentAt(t),distance,t>1e-9 && t<1-1e-9));
            }
            candidates.Sort((a,b)=>
            {
                int distance=a.Distance.CompareTo(b.Distance);
                return distance!=0?distance:a.RoadId.CompareTo(b.RoadId);
            });

            var result=new List<AlignmentReference>(Math.Min(maximum,candidates.Count));
            foreach(var candidate in candidates)
            {
                bool duplicate=false;
                foreach(var prior in result)
                    if(SameLine(candidate,prior)){duplicate=true;break;}
                if(duplicate)continue;
                result.Add(candidate);
                if(result.Count==maximum)break;
            }
            return result;
        }

        public static List<AlignmentGuide> Lines(IReadOnlyList<AlignmentReference> references,Point origin)
        {
            if(references==null)throw new ArgumentNullException(nameof(references));
            if(!origin.Finite)throw new ArgumentOutOfRangeException(nameof(origin));
            var lines=new List<AlignmentGuide>(references.Count*Angles.Length);
            for(int i=0;i<references.Count;i++)
                foreach(int angle in Angles)
                    lines.Add(new AlignmentGuide(references[i].RoadId,origin,
                        Rotate(references[i].Direction,angle),Math.Abs(angle)));
            return lines;
        }

        public static List<AlignmentGuide> Lines(Point origin,Point direction,long roadId=0)
        {
            if(!origin.Finite)throw new ArgumentOutOfRangeException(nameof(origin));
            if(!direction.Finite || direction.Length<1e-9)throw new ArgumentOutOfRangeException(nameof(direction));
            direction=direction*(1/direction.Length);
            var lines=new List<AlignmentGuide>(Angles.Length);
            foreach(int angle in Angles)
                lines.Add(new AlignmentGuide(roadId,origin,Rotate(direction,angle),Math.Abs(angle)));
            return lines;
        }

        // Linhas de construção a partir da âncora do traçado: tangente de chegada, direções das
        // referências próximas e, sem chegada, o eixo X do mundo.
        public static List<AlignmentGuide> Construction(IReadOnlyList<AlignmentReference> references,Point anchor,Point? incoming)
        {
            if(references==null)throw new ArgumentNullException(nameof(references));
            bool arrival=incoming.HasValue && incoming.Value.Finite && incoming.Value.Length>=1e-9;
            var lines=new List<AlignmentGuide>();
            if(arrival)lines.AddRange(Lines(anchor,incoming.Value));
            lines.AddRange(Lines(references,anchor));
            if(!arrival)lines.AddRange(Lines(anchor,new Point(1,0)));
            return lines;
        }

        public static List<AlignmentGuide> ReferenceLines(IReadOnlyList<AlignmentReference> references)
        {
            if(references==null)throw new ArgumentNullException(nameof(references));
            var lines=new List<AlignmentGuide>(references.Count*Angles.Length);
            for(int i=0;i<references.Count;i++)
                foreach(int angle in Angles)
                    lines.Add(new AlignmentGuide(references[i].RoadId,references[i].Foot,
                        Rotate(references[i].Direction,angle),Math.Abs(angle),references[i].Sliding));
            return lines;
        }

        public static List<AlignmentGuideIntersection> Intersections(
            IReadOnlyList<AlignmentGuide> lines,Point cursor,double radius)
        {
            if(lines==null)throw new ArgumentNullException(nameof(lines));
            if(!cursor.Finite)throw new ArgumentOutOfRangeException(nameof(cursor));
            if(!Point.IsFinite(radius) || radius<=0)throw new ArgumentOutOfRangeException(nameof(radius));

            var result=new List<AlignmentGuideIntersection>();
            for(int i=0;i<lines.Count;i++)
                for(int j=i+1;j<lines.Count;j++)
                {
                    var first=lines[i];var second=lines[j];
                    if(first.RoadId==second.RoadId && (first.Origin-second.Origin).Length<1e-8)continue;
                    double determinant=Cross(first.Direction,second.Direction);
                    if(Math.Abs(determinant)<1e-8)continue;
                    var delta=second.Origin-first.Origin;
                    double t=Cross(delta,second.Direction)/determinant;
                    var point=first.Origin+first.Direction*t;
                    if(!point.Finite || (point-cursor).Length>radius)continue;
                    var hit=new AlignmentGuideIntersection(point,first,second);
                    int index=0;
                    while(index<result.Count && (result[index].Position-point).Length>=1e-6)index++;
                    if(index==result.Count)result.Add(hit);
                    else if(result[index].Sliding && !hit.Sliding)result[index]=hit;
                }
            result.Sort((a,b)=>
            {
                int distance=(a.Position-cursor).Length.CompareTo((b.Position-cursor).Length);
                if(distance!=0)return distance;
                int first=a.First.RoadId.CompareTo(b.First.RoadId);
                return first!=0?first:a.Second.RoadId.CompareTo(b.Second.RoadId);
            });
            return result;
        }

        private static bool SameLine(AlignmentReference a,AlignmentReference b)
        {
            if(Math.Abs(Cross(a.Direction,b.Direction))>1e-8)return false;
            return Math.Abs((b.Foot-a.Foot).Dot(a.Direction.Left))<1e-6;
        }

        internal static bool MayBeNear(Alignment path,Point cursor,double radius)
        {
            double minX=Math.Min(path.Start.X,Math.Min(path.Control.X,path.End.X));
            double maxX=Math.Max(path.Start.X,Math.Max(path.Control.X,path.End.X));
            double minZ=Math.Min(path.Start.Z,Math.Min(path.Control.Z,path.End.Z));
            double maxZ=Math.Max(path.Start.Z,Math.Max(path.Control.Z,path.End.Z));
            return cursor.X>=minX-radius && cursor.X<=maxX+radius &&
                cursor.Z>=minZ-radius && cursor.Z<=maxZ+radius;
        }

        private static Point Rotate(Point direction,double degrees)
        {
            double radians=degrees*Math.PI/180;
            return direction*Math.Cos(radians)+direction.Left*Math.Sin(radians);
        }

        private static double Cross(Point a,Point b)=>a.X*b.Z-a.Z*b.X;
    }
}

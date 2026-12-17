using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public sealed partial class Sketchbook
    {
        public LotChange PreviewLotRow(long roadId,Point curb,double frontage,double depth,int count,out LotDiagnostic diagnostic)
        {
            diagnostic=new LotDiagnostic(LotRefusal.InvalidFrontage,0,roadId);
            var road=Road(roadId);
            if(road==null || !curb.Finite || !Point.IsFinite(frontage) || !Point.IsFinite(depth) ||
                frontage<LotNetworkGeometry.MinimumFrontage+.01 || depth<=0 || count<1 || count>64)return null;
            var rows=new List<(Point left,Point right,double distance)>();
            Layout.Sections(road,rows);
            if(rows.Count<2)return null;
            var left=new List<Point>(rows.Count);
            var right=new List<Point>(rows.Count);
            foreach(var row in rows){left.Add(row.left);right.Add(row.right);}
            var leftPick=ProjectOnSidewalk(left,curb);
            var rightPick=ProjectOnSidewalk(right,curb);
            bool onLeft=leftPick.Error<=rightPick.Error;
            if(!Layout.HasOuterSidewalk(roadId,onLeft))return null;
            var pick=onLeft?leftPick:rightPick;
            if(pick.Error>1e-8 || pick.Segment<1)return null;
            var side=onLeft?left:right;
            var cumulative=new double[side.Count];
            for(int i=1;i<side.Count;i++)cumulative[i]=cumulative[i-1]+(side[i]-side[i-1]).Length;
            double origin=cumulative[pick.Segment-1]+(pick.Point-side[pick.Segment-1]).Length;
            double limit=cumulative[cumulative.Length-1];
            if(origin+count*frontage>limit+.00001)return null;

            var network=new LotNetworkGeometry(roads,Layout);
            var evaluator=new LotRevalidator(network,setbacks);
            var added=new Lot[count];
            var changes=new LotAssessmentChange[count];
            var prior=new List<PlanarRegion>();
            long next=Lots.NextLotId;
            for(int i=0;i<count;i++)
            {
                double start=origin+i*frontage, end=Math.Min(limit,origin+(i+1)*frontage);
                var a=At(start);
                var b=At(end);
                var front=SidewalkChords(roadId,a.Point,b.Point,.10)??new List<Point>{a.Point,b.Point};
                var polygon=new List<Point>(front)
                {
                    b.Point+Outward(b.Segment)*depth,
                    a.Point+Outward(a.Segment)*depth
                };
                if(!LotPolygon.TryCreate(polygon,out var boundary,out var fault,out _))
                {diagnostic=new LotDiagnostic(LotRefusal.InvalidBoundary,fault:fault);return null;}
                if(Overlaps(boundary,null,out diagnostic))return null;
                var region=PlanarRegion.Of(boundary);
                foreach(var other in prior)
                    if(PolygonOps.OverlapExceeds(region,other,LotToleranceRate*Perimeter(boundary)))
                    {diagnostic=new LotDiagnostic(LotRefusal.Overlap);return null;}
                prior.Add(region);
                var lot=new Lot(next++,boundary);
                var references=new List<LotFrontage>();
                for(int edge=0;edge<boundary.Count;edge++)
                    if(ContainsChord(front,boundary.Vertices[edge],boundary.Vertices[(edge+1)%boundary.Count]))
                        references.Add(new LotFrontage(edge,0,boundary.EdgeLength(edge),roadId));
                var assessment=evaluator.Evaluate(lot,references:references);
                if(assessment.State==LotAssessmentState.Invalid)
                {diagnostic=new LotDiagnostic(LotRefusal.RoadIntrusion,lot.Id,area:assessment.IntrusionArea,location:assessment.IntrusionLocation);return null;}
                if(assessment.State!=LotAssessmentState.Valid)
                {diagnostic=new LotDiagnostic(LotRefusal.InvalidFrontage,lot.Id,roadId);return null;}
                added[i]=lot;
                changes[i]=new LotAssessmentChange(null,assessment);
            }
            diagnostic=default;
            return new LotChange(this,LotChangeKind.Create,Array.Empty<Lot>(),added,next,Array.AsReadOnly(changes));

            (Point Point,int Segment) At(double station)
            {
                int i=1;
                while(i<cumulative.Length-1 && cumulative[i]<station)i++;
                var span=side[i]-side[i-1];
                double length=cumulative[i]-cumulative[i-1];
                return (length==0?side[i]:side[i-1]+span*((station-cumulative[i-1])/length),i);
            }

            Point Outward(int i)
            {
                var edge=side[i]-side[i-1];
                var outward=(onLeft?left[i]-right[i]:right[i]-left[i]);
                if(edge.Length>0)
                {
                    var perpendicular=edge.Left*(1/edge.Length);
                    if(perpendicular.Dot(outward)<0)perpendicular*= -1;
                    return perpendicular;
                }
                return outward.Length==0?default:outward*(1/outward.Length);
            }
        }
    }
}

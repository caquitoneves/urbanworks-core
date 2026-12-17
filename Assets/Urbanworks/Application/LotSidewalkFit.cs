using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public sealed partial class Sketchbook
    {
        // The chord stays comfortably inside the existing contact band. The standard
        // lot admission still checks the full road and junction surfaces.
        private const double SidewalkChordError = .12;

        public LotChange PreviewFitLotFrontage(long lotId,int edge,long roadId,long revision,out LotDiagnostic diagnostic)
        {
            if(revision!=Revision)
            {
                diagnostic=new LotDiagnostic(LotRefusal.StaleProposal,lotId);
                return null;
            }
            if(!Lots.TryGet(lotId,out var lot))
            {
                diagnostic=new LotDiagnostic(LotRefusal.UnknownLot,lotId);
                return null;
            }
            if(lot.Definition.IsLocked)
            {
                diagnostic=new LotDiagnostic(LotRefusal.LockedLot,lotId);
                return null;
            }
            var current=Lots.Assessment(lotId);
            diagnostic=new LotDiagnostic(LotRefusal.InvalidFrontage,lotId,roadId);
            if(edge<0 || edge>=lot.Boundary.Count || current==null)return null;
            bool supported=false;
            foreach(var frontage in current.Frontages)
                foreach(var binding in frontage.Lineage)
                    if(frontage.Reference.EdgeIndex==edge)
                    {
                        if(binding.RoadId!=roadId || binding.Ambiguous)return null;
                        supported=true;
                    }
                    else if((frontage.Reference.EdgeIndex==(edge+1)%lot.Boundary.Count ||
                        (frontage.Reference.EdgeIndex+1)%lot.Boundary.Count==edge) &&
                        frontage.Reference.RoadId!=0)return null;
            if(!supported)return null;

            var a=lot.Boundary.Vertices[edge];
            var b=lot.Boundary.Vertices[(edge+1)%lot.Boundary.Count];
            var fit=SidewalkChords(roadId,a,b);
            if(fit==null)return null;
            var vertices=new List<Point>();
            for(int i=0;i<lot.Boundary.Count;i++)
                if(i==edge)vertices.AddRange(fit);
                else if(i!=(edge+1)%lot.Boundary.Count)vertices.Add(lot.Boundary.Vertices[i]);
            if(!LotPolygon.TryCreate(vertices,out var boundary,out var fault,out _))
            {
                diagnostic=new LotDiagnostic(LotRefusal.InvalidBoundary,lotId,fault:fault);
                return null;
            }
            if(Overlaps(boundary,new[]{lotId},out diagnostic))return null;
            var next=new Lot(lotId,boundary,lot.Definition);
            var bindings=new List<AssessedFrontage>();
            foreach(var inherited in RemapFrontages(new[]{lot},next,null,false))
            {
                int i=inherited.Reference.EdgeIndex;
                if(!ContainsChord(fit,boundary.Vertices[i],boundary.Vertices[(i+1)%boundary.Count]))
                    bindings.Add(inherited);
            }
            for(int i=0;i<boundary.Count;i++)
            {
                var start=boundary.Vertices[i];
                var end=boundary.Vertices[(i+1)%boundary.Count];
                if(!ContainsChord(fit,start,end))continue;
                var reference=new LotFrontage(i,0,boundary.EdgeLength(i),roadId);
                var lineage=Array.AsReadOnly(new[]{new FrontageSupport(0,reference.End,roadId)});
                bindings.Add(new AssessedFrontage(reference,lineage,lineage));
            }
            bindings.Sort((x,y)=>x.Reference.EdgeIndex!=y.Reference.EdgeIndex ?
                x.Reference.EdgeIndex.CompareTo(y.Reference.EdgeIndex) : x.Reference.Start.CompareTo(y.Reference.Start));
            var proposal=AssessLots(LotChangeKind.Reshape,new[]{lot},new[]{next},Lots.NextLotId,out diagnostic,approved:bindings);
            if(proposal!=null && proposal.Assessments[0].After.State==LotAssessmentState.NoValidFrontage)
            {
                diagnostic=new LotDiagnostic(LotRefusal.InvalidFrontage,lotId,roadId);
                return null;
            }
            return proposal;
        }

        private static bool ContainsChord(List<Point> points,Point a,Point b)
        {
            for(int i=1;i<points.Count;i++)
                if((points[i-1].Equals(a) && points[i].Equals(b)) ||
                    (points[i-1].Equals(b) && points[i].Equals(a)))return true;
            return false;
        }

        public IReadOnlyList<Point> PreviewSidewalkEdge(long roadId,Point a,Point b)
        {
            var fit=SidewalkChords(roadId,a,b,.10);
            return fit!=null && (fit[0]-a).Length<=1e-6 && (fit[fit.Count-1]-b).Length<=1e-6 ?
                fit.AsReadOnly() : Array.Empty<Point>();
        }

        private List<Point> SidewalkChords(long roadId,Point a,Point b,double chordError=SidewalkChordError)
        {
            var road=Road(roadId);
            if(road==null)return null;
            var rows=new List<(Point left,Point right,double distance)>();
            Layout.Sections(road,rows);
            if(rows.Count<3)return null;
            double reach=LotNetworkGeometry.Contact;
            var best=reach*reach*2;
            List<Point> trace=null;
            foreach(bool left in new[]{true,false})
            {
                if(!Layout.HasOuterSidewalk(roadId,left))continue;
                var edge=new List<Point>(rows.Count);
                foreach(var row in rows)edge.Add(left?row.left:row.right);
                var first=ProjectOnSidewalk(edge,a);
                var last=ProjectOnSidewalk(edge,b);
                if(first.Error>reach*reach || last.Error>reach*reach ||
                    first.Error+last.Error>=best || first.Segment==last.Segment)continue;
                best=first.Error+last.Error;
                bool reverse=first.Segment>last.Segment;
                if(reverse)(first,last)=(last,first);
                trace=new List<Point>{first.Point};
                for(int i=first.Segment;i<last.Segment;i++)
                    if((edge[i]-trace[trace.Count-1]).Length>LotPolygon.MinEdgeLength)trace.Add(edge[i]);
                if((last.Point-trace[trace.Count-1]).Length>LotPolygon.MinEdgeLength)trace.Add(last.Point);
                if(reverse)trace.Reverse();
            }
            if(trace==null)return null;
            var result=new List<Point>{trace[0]};
            int index=0,end=trace.Count-1;
            while(index<end)
            {
                int chosen=-1;
                for(int j=index+1;j<=end;j++)
                {
                    var chord=trace[j]-trace[index];
                    double length=chord.Length;
                    if(length<LotNetworkGeometry.MinimumFrontage)continue;
                    if(j!=end && (trace[end]-trace[j]).Length<LotNetworkGeometry.MinimumFrontage)continue;
                    var normal=chord.Left*(1/length);
                    bool within=true;
                    for(int k=index+1;k<j;k++)
                        if(Math.Abs((trace[k]-trace[index]).Dot(normal))>chordError){within=false;break;}
                    if(!within)break;
                    chosen=j;
                }
                if(chosen<0)return null;
                result.Add(trace[chosen]);
                index=chosen;
            }
            return result.Count>2?result:null;
        }

        private static (Point Point,int Segment,double Error) ProjectOnSidewalk(List<Point> edge,Point cursor)
        {
            var best=(Point:cursor,Segment:0,Error:double.PositiveInfinity);
            for(int i=1;i<edge.Count;i++)
            {
                var vector=edge[i]-edge[i-1];
                double square=vector.Dot(vector);
                if(square==0)continue;
                double t=Math.Max(0,Math.Min(1,(cursor-edge[i-1]).Dot(vector)/square));
                var point=edge[i-1]+vector*t;
                var delta=cursor-point;
                double error=delta.Dot(delta);
                if(error<best.Error)best=(point,i,error);
            }
            return best;
        }
    }
}

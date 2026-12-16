using System;
using System.Collections.Generic;
using Arm=Urbanworks.Domain.JunctionLayout.Arm;

namespace Urbanworks.Domain
{
    public sealed partial class JunctionPatch
    {
        public bool IsTransition {get;private set;}

        // Faixa pareada da transição: a banda de origem em cada via, ou -1 quando a
        // banda nasce ou some ali. Dado derivado só para a sinalização (U04.3a).
        public sealed class TransitionStrip
        {
            public readonly string Kind;
            public readonly int BandA,BandB;
            internal TransitionStrip(string kind,int bandA,int bandB){Kind=kind;BandA=bandA;BandB=bandB;}
        }
        // Linha transversal amostrada. Edges[k] é a divisa entre as faixas k-1 e k;
        // Edges[0] e Edges[n] são as bordas. Station é a estaca na via RoadId.
        public sealed class TransitionRow
        {
            public readonly long RoadId;
            public readonly double Station,Height;
            public readonly Point[] Edges;
            internal TransitionRow(long road,double station,double height,Point[] edges)
            {RoadId=road;Station=station;Height=height;Edges=edges;}
        }
        private readonly List<TransitionStrip> strips=new List<TransitionStrip>();
        private readonly List<TransitionRow> rows=new List<TransitionRow>();
        public IReadOnlyList<TransitionStrip> Strips=>strips;
        // Da ponta distante da via RoadA até a ponta distante da via RoadB, passando pelo nó.
        public IReadOnlyList<TransitionRow> Rows=>rows;
        public long RoadA {get;private set;}
        public long RoadB {get;private set;}
        private Arm transitionA,transitionB;
        private double transitionHalf;

        internal double SignedStation(TransitionRow row)
        {
            var arm=row.RoadId==RoadA?transitionA:transitionB;
            double distance=arm.Start?row.Station:arm.Road.Path.Length-row.Station;
            return arm==transitionA?-distance:distance;
        }

        // Avalia a mesma seção usada para gerar as faces, sem incluir novas linhas na malha.
        internal Point StrokeCenterAt(int boundary,StrokeGroup group,int stroke,double signedStation)
        {
            var a=transitionA;var b=transitionB;
            var arm=signedStation<=0?a:b;
            var path=arm.Road.Path;
            double distance=Math.Abs(signedStation);
            double station=arm.Start?distance:path.Length-distance;
            double t=path.ParameterAtDistance(station);
            var axis=path.At(t);
            var normal=path.TangentAt(t).Left*((arm==a?arm.Start:!arm.Start)?-1:1);
            double u=.5+signedStation/(2*transitionHalf);
            double mix=u*u*(3-2*u),before=1-mix;
            double offset=a.Section.Width*.5*before+b.Section.Width*.5*mix;
            double Width(int i)
            {
                var band=strips[i];
                return (band.BandA<0?0:a.Bands[band.BandA].width)*before+
                    (band.BandB<0?0:b.Bands[band.BandB].width)*mix;
            }
            for(int i=0;i<boundary;i++)offset-=Width(i);
            var extent=group.Extent(stroke,Width(boundary-1),Width(boundary));
            return axis+normal*(offset-(extent.From+extent.To)*.5);
        }

        // Read both mouths in the same direction of travel, without changing
        // the profile index used by picking or the orientation of the road.
        private readonly struct Strip
        {
            public readonly int Index,Flow;
            public readonly string Kind;
            public readonly double Width;
            public Strip(RoadSection.Cursor c,bool reverse)
            {
                Index=c.Index;Kind=c.Element.kind;Width=c.To-c.From;
                int sign=c.Element.direction=="Forward"?1:c.Element.direction=="Backward"?-1:0;
                Flow=reverse?-sign:sign;
            }
        }

        private static Strip[] Oriented(Arm arm,bool reverse,out int directions)
        {
            var result=new Strip[arm.Bands.Length];
            directions=0;
            var scan=arm.Section.Scan(reverse);
            for(int i=0;scan.MoveNext();i++)
            {
                var strip=new Strip(scan,reverse);
                result[i]=strip;
                if(strip.Kind=="TravelLane")directions|=strip.Flow>0?1:strip.Flow<0?2:4;
            }
            return result;
        }

        // Ordered matching. Unmatched bands taper to zero between their
        // neighbours. Opposite traffic streams may never be paired.
        private static List<(Strip a,Strip b)> Match(Strip[] a,Strip[] b)
        {
            int Weight(int i,int j)
            {
                if(a[i].Kind!=b[j].Kind || a[i].Flow!=b[j].Flow)return 0;
                if(a[i].Kind=="Sidewalk" && (i==0)!=(j==0))return 0;
                return a[i].Kind=="TravelLane"?100:1;
            }
            int m=a.Length,n=b.Length;
            var score=new int[m+1,n+1];
            for(int i=m-1;i>=0;i--)
                for(int j=n-1;j>=0;j--)
                    score[i,j]=Math.Max(Math.Max(score[i+1,j],score[i,j+1]),Weight(i,j)+score[i+1,j+1]);

            var strips=new List<(Strip,Strip)>();
            int x=0,y=0;
            while(x<m || y<n)
            {
                if(x<m && y<n && Weight(x,y)>0 && score[x,y]==Weight(x,y)+score[x+1,y+1])
                    strips.Add((a[x++],b[y++]));
                else if(y==n || (x<m && score[x+1,y]>=score[x,y+1]))
                    strips.Add((a[x++],default));
                else strips.Add((default,b[y++]));
            }
            return strips;
        }

        internal static bool Transition(Arm a,Arm b,out JunctionPatch patch,out SpatialDiagnosticKind failure)
        {
            patch=new JunctionPatch{IsTransition=true};
            failure=SpatialDiagnosticKind.ProfileDiscontinuity;
            // Stable even when the angle sort wraps at +/- pi.
            if(a.Road.Id>b.Road.Id)(a,b)=(b,a);
            var left=Oriented(a,a.Start,out int incoming);
            var right=Oriented(b,!b.Start,out int outgoing);
            if(incoming==0 || incoming!=outgoing)return false;
            var strips=Match(left,right);
            patch.RoadA=a.Road.Id;patch.RoadB=b.Road.Id;
            foreach(var pair in strips)
                patch.strips.Add(new TransitionStrip(pair.a.Kind??pair.b.Kind,pair.a.Kind!=null?pair.a.Index:-1,pair.b.Kind!=null?pair.b.Index:-1));
            double delta=(b.Section.Width-a.Section.Width)*.5;
            double shift=Math.Abs(delta);
            foreach(var pair in strips)
            {
                delta+=pair.a.Width-pair.b.Width;
                shift=Math.Max(shift,Math.Abs(delta));
            }

            // Lab proportions, not a regional traffic standard. Smoothstep
            // peaks at 1.5 times the average rate of lateral change.
            double half=Math.Max(6,3*shift);
            failure=SpatialDiagnosticKind.JunctionSpacing;
            if(Math.Min(a.Road.Path.Length,b.Road.Path.Length)<=half+.001)return false;
            a.Trim=b.Trim=half;
            failure=SpatialDiagnosticKind.InvalidJunction;
            var surface=patch;
            surface.transitionA=a;surface.transitionB=b;surface.transitionHalf=half;
            var opposite=new List<Point>();
            var previous=new Vertex[strips.Count+1];
            var current=new Vertex[strips.Count+1];
            void Row(Arm arm,double distance,bool first)
            {
                var path=arm.Road.Path;
                double station=arm.Start?distance:path.Length-distance;
                double t=path.ParameterAtDistance(station);
                var axis=path.At(t);
                var normal=path.TangentAt(t).Left*((arm==a?arm.Start:!arm.Start)?-1:1);
                double height=path.HeightAt(station);
                double u=.5+(arm==a?-1:1)*distance/(2*half);
                double mix=u*u*(3-2*u);
                double offset=a.Section.Width*.5*(1-mix)+b.Section.Width*.5*mix;
                current[0]=new Vertex(axis+normal*offset,height);
                for(int i=0;i<strips.Count;i++)
                {
                    var pair=strips[i];
                    offset-=pair.a.Width*(1-mix)+pair.b.Width*mix;
                    current[i+1]=new Vertex(axis+normal*offset,height);
                    if(first)continue;
                    bool useA=pair.b.Kind==null || (pair.a.Kind!=null && arm==a);
                    var strip=useA?pair.a:pair.b;
                    long id=useA?a.Road.Id:b.Road.Id;
                    surface.Triangle(previous[i],previous[i+1],current[i],strip.Kind,id,strip.Index);
                    surface.Triangle(current[i],previous[i+1],current[i+1],strip.Kind,id,strip.Index);
                }
                var edges=new Point[strips.Count+1];
                for(int i=0;i<=strips.Count;i++)edges[i]=current[i].P;
                surface.rows.Add(new TransitionRow(arm.Road.Id,station,height,edges));
                surface.contour.Add(current[strips.Count].P);
                opposite.Add(current[0].P);
                (current,previous)=(previous,current);
            }

            // Sample by arc length, preserving the alignment tessellation on bends.
            void Half(Arm arm,bool entering)
            {
                var path=arm.Road.Path;
                var samples=new SortedSet<double>();
                int steps=Math.Max(8,(int)Math.Ceiling(half/2));
                for(int i=0;i<=steps;i++)samples.Add(half*i/steps);
                foreach(double station in path.Distances)
                {
                    double distance=arm.Start?station:path.Length-station;
                    if(distance>0 && distance<half)samples.Add(entering?half-distance:distance);
                }
                double last=-1;
                foreach(double s in samples)
                {
                    if(s-last<1e-6 || (s<half && half-s<1e-6))continue;
                    last=s;
                    if(entering || s>0)Row(arm,entering?half-s:s,entering && s==0);
                }
            }
            Half(a,true);Half(b,false);
            opposite.Reverse();
            patch.contour.AddRange(opposite);
            return patch.ValidContour(a.Origin);
        }
    }
}

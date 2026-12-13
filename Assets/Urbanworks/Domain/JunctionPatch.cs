using System;
using System.Collections.Generic;
using Arm=Urbanworks.Domain.JunctionLayout.Arm;

namespace Urbanworks.Domain
{
    [Serializable]
    public sealed class Band
    {
        public string kind="",direction="";
        public double width;
    }

    // O setor de entrada mantém as bandas do perfil até a boca interna.
    // O espaço comum não estabelece movimentos nem travessias operacionais.
    public sealed class JunctionPatch
    {
        public readonly struct Vertex
        {
            public readonly Point P;
            public readonly double Height;
            public Vertex(Point p,double height){P=p;Height=height;}
        }
        public readonly struct Face
        {
            public readonly Vertex A,B,C;
            public readonly string Kind;
            public readonly long RoadId;
            public readonly int BandIndex;
            public Face(Vertex a,Vertex b,Vertex c,string kind,long road,int index)
            {A=a;B=b;C=c;Kind=kind;RoadId=road;BandIndex=index;}
        }
        private readonly List<Face> faces=new List<Face>();
        private readonly List<Point> contour=new List<Point>();
        public IReadOnlyList<Face> Faces=>faces;
        public IReadOnlyList<Point> Contour=>contour;
        public double Area {get;private set;}
        private Vertex center;
        private bool inverted;
        private static double Cross(Point a,Point b)=>a.Left.Dot(b);

        private void Triangle(Vertex a,Vertex b,Vertex c,string kind="TravelLane",long road=0,int index=-1)
        {
            double twice=Cross(b.P-a.P,c.P-a.P);
            if(twice< -1e-8 || !Point.IsFinite(twice))inverted=true;
            if(twice<=1e-10)return;
            Area+=twice*.5;
            faces.Add(new Face(a,b,c,kind,road,index));
        }

        private readonly struct Side
        {
            public readonly Vertex Inner,Outer;
            public Side(Vertex inside,Vertex outside){Inner=inside;Outer=outside;}
        }

        private static Vertex At(Arm arm,double station,double offset)
        {
            var path=arm.Road.Path;
            var cut=JunctionLayout.Section(path,station);
            double t=offset/path.Width;
            var p=arm.Start?cut.right+(cut.left-cut.right)*t:cut.left+(cut.right-cut.left)*t;
            return new Vertex(p,path.HeightAt(station));
        }

        private (Side right,Side left,Point first,Point last) Mouth(Arm arm,Band[] bands)
        {
            var road=arm.Road;
            double outer=arm.Station;
            double inner=outer+(arm.Start?-1:1)*Math.Min(.65,arm.Trim*.35);
            var a=At(arm,inner,0);var b=At(arm,outer,0);
            var first=b.P;
            var right=new Side(a,a);var left=right;
            double offset=0;
            for(int i=0;i<bands.Length;i++)
            {
                int index=arm.Start?bands.Length-1-i:i;
                var band=bands[index];
                offset+=band.width;
                var c=At(arm,outer,offset);var d=At(arm,inner,offset);
                Triangle(a,b,c,band.kind,road.Id,index);
                Triangle(a,c,d,band.kind,road.Id,index);
                if(i==0 && band.kind=="Sidewalk")right=new Side(d,a);
                else if(i==bands.Length-1 && band.kind=="Sidewalk")left=new Side(a,d);
                else Triangle(center,a,d);
                if(i==bands.Length-1 && band.kind!="Sidewalk")left=new Side(d,d);
                a=d;b=c;
            }
            return (right,left,first,b.P);
        }

        private void Corner(Arm a,Arm b,Side from,Side to)
        {
            var prior=from;
            void Join(Side next)
            {
                Triangle(center,prior.Inner,next.Inner);
                Triangle(prior.Inner,prior.Outer,next.Outer,"Sidewalk");
                Triangle(prior.Inner,next.Outer,next.Inner,"Sidewalk");
                contour.Add(next.Outer.P);
                prior=next;
            }
            var u=a.Road.Outward(a.Start?a.Road.StartId:a.Road.EndId);
            var v=b.Road.Outward(b.Start?b.Road.StartId:b.Road.EndId);
            double gap=a.GapTo(b);
            if(gap>Math.PI+1e-7)
            {
                // Acima de 180 graus, contornar o lado externo sem ponta de mitra.
                int steps=(int)Math.Ceiling((gap-Math.PI)*12/Math.PI);
                double ra=(from.Outer.P-from.Inner.P).Length;
                double rb=(to.Outer.P-to.Inner.P).Length;
                for(int k=0;k<=steps;k++)
                {
                    double t=(double)k/steps;
                    double angle=a.Angle+Math.PI*.5+(gap-Math.PI)*t;
                    var dir=new Point(Math.Cos(angle),Math.Sin(angle));
                    double radius=Math.Min(a.Road.Path.Width,b.Road.Path.Width)*.5;
                    var p=center.P+dir*radius;
                    Join(new Side(new Vertex(p-dir*Math.Min(radius*.9,ra*(1-t)+rb*t),center.Height),
                        new Vertex(p,center.Height)));
                }
            }
            else if(gap<Math.PI-1e-7)
            {
                // As tangentes vêm das bocas após o recorte, inclusive em curvas.
                Point Direction(Arm arm)
                {
                    var path=arm.Road.Path;
                    double station=arm.Station+(arm.Start?-1:1)*Math.Min(.65,arm.Trim*.35);
                    return path.TangentAt(path.ParameterAtDistance(station))*(arm.Start?1:-1);
                }
                u=Direction(a);v=Direction(b);
                double det=Cross(u,v);
                for(int i=1;i<15;i++)
                {
                    double t=i/15d,s=1-t;
                    Vertex Round(Vertex x,Vertex y)
                    {
                        var delta=x.P-y.P;
                        double cap=delta.Length*.68;
                        double da=det>1e-5?Cross(delta,v)/det:0;
                        double db=det>1e-5?Cross(delta,u)/det:0;
                        var c1=x.P-u*Math.Min(cap,Math.Max(0,da)*.58);
                        var c2=y.P-v*Math.Min(cap,Math.Max(0,db)*.58);
                        var p=x.P*(s*s*s)+c1*(3*s*s*t)+c2*(3*s*t*t)+y.P*(t*t*t);
                        return new Vertex(p,x.Height*s+y.Height*t);
                    }
                    Join(new Side(Round(from.Inner,to.Inner),Round(from.Outer,to.Outer)));
                }

            }
            Join(to);
        }

        internal static bool Build(List<Arm> arms,out JunctionPatch patch)
        {
            patch=new JunctionPatch();
            var first=arms[0];
            patch.center=new Vertex(first.Origin,first.Start?first.Road.Path.Grade.StartHeight:first.Road.Path.Grade.EndHeight);
            var mouths=new (Side right,Side left,Point first,Point last)[arms.Count];
            for(int i=0;i<arms.Count;i++)mouths[i]=patch.Mouth(arms[i],arms[i].Bands);
            for(int i=0;i<arms.Count;i++)
            {
                int j=(i+1)%arms.Count;
                patch.contour.Add(mouths[i].first);
                patch.contour.Add(mouths[i].last);
                patch.contour.Add(mouths[i].left.Outer.P);
                patch.Corner(arms[i],arms[j],mouths[i].left,mouths[j].right);
            }
            double area=0;
            var ring=patch.contour;
            for(int i=0;i<ring.Count;i++)
            {
                Point p=ring[i],q=ring[(i+1)%ring.Count];
                area+=Cross(p-first.Origin,q-first.Origin)*.5;
                for(int j=i+2;j<ring.Count;j++)
                {
                    Point r=ring[j],s=ring[(j+1)%ring.Count];
                    if(Cross(q-p,r-p)*Cross(q-p,s-p)<-1e-10 &&
                       Cross(s-r,p-r)*Cross(s-r,q-r)<-1e-10)return false;
                }
            }
            return !patch.inverted && area>0 && Math.Abs(area-patch.Area)<1e-7*Math.Max(1,area);
        }
    }
}

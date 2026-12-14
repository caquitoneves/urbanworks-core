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
    public sealed partial class JunctionPatch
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
        // Amostras de cada esquina, só para inspeção: meio-fio e borda externa do passeio,
        // larguras dos passeios nas duas bocas e direções dos braços após o recorte.
        public sealed class CornerSample
        {
            public readonly Point[] Curb,Back;
            public readonly double WidthFrom,WidthTo;
            public readonly Point U,V;
            public readonly bool Filleted;
            internal CornerSample(Point[] curb,Point[] back,double wa,double wb,Point u,Point v,bool filleted)
            {Curb=curb;Back=back;WidthFrom=wa;WidthTo=wb;U=u;V=v;Filleted=filleted;}
        }
        private readonly List<CornerSample> corners=new List<CornerSample>();
        public IReadOnlyList<CornerSample> Corners=>corners;
        private readonly List<Face> faces=new List<Face>();
        private readonly List<Point> contour=new List<Point>();
        public IReadOnlyList<Face> Faces=>faces;
        public IReadOnlyList<Point> Contour=>contour;
        public double Area {get;private set;}
        private Vertex center;
        private bool inverted;
        private static double Cross(Point a,Point b)=>a.Left.Dot(b);

        private void Triangle(Vertex a,Vertex b,Vertex c,string kind="TravelLane",long road=0,int index=-1,bool countArea=true)
        {
            double twice=Cross(b.P-a.P,c.P-a.P);
            if(twice< -1e-8 || !Point.IsFinite(twice))inverted=true;
            if(twice<=1e-10)return;
            if(countArea)Area+=twice*.5;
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

        private (Side right,Side left,Point first,Point last) Mouth(Arm arm,Band[] bands,bool radial=false)
        {
            var road=arm.Road;
            double outer=arm.Station;
            double inner=outer+(arm.Start?-1:1)*Math.Min(.65,arm.Trim*.35);
            var a=At(arm,inner,0);var b=At(arm,outer,0);
            var first=b.P;
            var right=new Side(a,a);var left=right;
            var slice=arm.Section.Scan(arm.Start);
            for(int i=0;slice.MoveNext();i++)
            {
                int index=slice.Index;
                var band=slice.Element;
                double offset=slice.To;
                var c=At(arm,outer,offset);var d=At(arm,inner,offset);
                Triangle(a,b,c,band.kind,road.Id,index);
                Triangle(a,c,d,band.kind,road.Id,index);
                if(i==0 && band.kind=="Sidewalk")right=new Side(d,a);
                else if(i==bands.Length-1 && band.kind=="Sidewalk")left=new Side(a,d);
                else if(!radial)Triangle(center,a,d);
                if(i==bands.Length-1 && band.kind!="Sidewalk")left=new Side(d,d);
                a=d;b=c;
            }
            return (right,left,first,b.P);
        }

        private void Corner(Arm a,Arm b,Side from,Side to)
        {
            var prior=from;
            var trace=new List<Side>{from};
            bool filleted=false;
            void Join(Side next)
            {
                trace.Add(next);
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
                if(Fillet(from,to,u,v,out var sides))
                {
                    filleted=true;
                    for(int i=1;i<sides.Count-1;i++)Join(sides[i]);
                    Join(to);
                    Record();
                    return;
                }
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
            Record();

            void Record()
            {
                var curb=new Point[trace.Count];var back=new Point[trace.Count];
                for(int i=0;i<trace.Count;i++){curb[i]=trace[i].Inner.P;back[i]=trace[i].Outer.P;}
                corners.Add(new CornerSample(curb,back,(from.Outer.P-from.Inner.P).Length,(to.Outer.P-to.Inner.P).Length,u,v,filleted));
            }
        }

        // Esquina como concordância circular tangente às bordas prolongadas das bocas.
        // O meio-fio usa o maior raio cujos pontos de tangência cabem entre o encontro das
        // linhas e as bocas: o raio sai do espaço do recorte, não de uma norma. A borda
        // externa do passeio é a concordância das bordas externas com o raio do meio-fio
        // menos a largura do passeio: com larguras iguais as duas curvas são concêntricas e
        // a largura fica constante; com larguras diferentes a transição é suave e nunca
        // estreita abaixo da menor. Raio nulo deixa a quina do lote, como numa esquina real.
        private static bool Fillet(Side from,Side to,Point u,Point v,out List<Side> sides)
        {
            sides=null;
            double det=Cross(u,v);
            double cos=Math.Max(-1,Math.Min(1,u.Dot(v)));
            double phi=Math.Acos(cos);
            if(Math.Abs(det)<1e-6 || phi<1e-3 || phi>Math.PI-1e-3)return false;
            double half=Math.Tan(phi*.5);
            var bisector=u+v;
            if(bisector.Length<1e-9)return false;
            bisector=bisector*(1/bisector.Length);

            // Linhas pelas bocas na direção dos braços: encontro e distâncias até as bocas.
            bool Corner(Point a,Point b,out Point vertex,out double la,out double lb)
            {
                var delta=a-b;
                la=Cross(delta,v)/det;
                lb=Cross(delta,u)/det;
                vertex=a-u*la;
                return la>1e-6 && lb>1e-6 && Point.IsFinite(la) && Point.IsFinite(lb);
            }
            if(!Corner(from.Inner.P,to.Inner.P,out var x,out double la,out double lb))return false;
            double radius=Math.Min(la,lb)*half;
            double wa=(from.Outer.P-from.Inner.P).Length,wb=(to.Outer.P-to.Inner.P).Length;
            var curb=Round(from.Inner.P,to.Inner.P,x,radius);
            List<Point> back;
            if(wa<1e-9 && wb<1e-9)back=curb;
            else
            {
                if(!Corner(from.Outer.P,to.Outer.P,out var xo,out double lao,out double lbo))return false;
                // Na ponta sem passeio, parear as duas bordas pelo mesmo parâmetro.
                // O deslocamento transversal converge a zero sem inverter o leque central.
                if(wa<1e-9 || wb<1e-9)
                {
                    sides=new List<Side>{from};
                    double span=Math.Max((from.Inner.P-to.Inner.P).Length,(from.Outer.P-to.Outer.P).Length);
                    int steps=Math.Min(96,Math.Max(16,(int)Math.Ceiling(Math.Sqrt(span/Alignment.ChordTolerance))));
                    for(int i=1;i<steps;i++)
                    {
                        double t=(double)i/steps,s=1-t;
                        Vertex Blend(Vertex a,Point corner,Vertex b)=>
                            new Vertex(a.P*(s*s)+corner*(2*t*s)+b.P*(t*t),a.Height*s+b.Height*t);
                        sides.Add(new Side(Blend(from.Inner,x,to.Inner),Blend(from.Outer,xo,to.Outer)));
                    }
                    sides.Add(to);
                    return true;
                }

                // A borda externa é a concordância das bordas externas. Com larguras iguais, o raio do
                // meio-fio menos a largura a deixa concêntrica e o passeio fica constante. Com larguras
                // diferentes, procura-se entre os dois concêntricos (pela maior e pela menor largura) o
                // raio que deixa o passeio mais largo no ponto mais estreito. Uma quina viva no lado de
                // dentro de um meio-fio de raio grande estrangularia o passeio, por isso o raio externo
                // nunca é reduzido abaixo do concêntrico pela maior largura.
                double available=Math.Min(lao,lbo)*half;
                double low=Math.Min(Math.Max(0,radius-Math.Max(wa,wb)),available);
                double high=Math.Min(Math.Max(0,radius-Math.Min(wa,wb)),available);
                double Clearance(List<Point> line)=>Math.Min(Gap(curb,line),Gap(line,curb));
                // Passada grossa e refinamento em torno do melhor raio: 16 avaliações no máximo.
                back=null;double best=double.MinValue,chosen=low;
                void Try(double r)
                {
                    var candidate=Round(from.Outer.P,to.Outer.P,xo,r);
                    double clearance=Clearance(candidate);
                    if(clearance>best+1e-9){best=clearance;back=candidate;chosen=r;}
                }
                if(high-low<=1e-6)Try(low);
                else
                {
                    double step=(high-low)/7;
                    for(int k=0;k<8;k++)Try(low+step*k);
                    double from0=Math.Max(low,chosen-step),to0=Math.Min(high,chosen+step);
                    for(int k=1;k<=8;k++)Try(from0+(to0-from0)*k/9);
                }
            }

            // Menor distância de qualquer vértice de uma poligonal até a outra.
            static double Gap(List<Point> from,List<Point> line)
            {
                double worst=double.MaxValue;
                foreach(var q in from)
                {
                    double best=double.MaxValue;
                    for(int i=1;i<line.Count;i++)
                    {
                        var d=line[i]-line[i-1];double len2=d.Dot(d);
                        double k=len2<1e-18?0:Math.Max(0,Math.Min(1,(q-line[i-1]).Dot(d)/len2));
                        best=Math.Min(best,(q-(line[i-1]+d*k)).Length);
                    }
                    worst=Math.Min(worst,best);
                }
                return worst;
            }

            List<Point> Round(Point start,Point end,Point vertex,double r)
            {
                var line=new List<Point>{start};
                double tangent=r/half;
                var ta=vertex+u*tangent;var tb=vertex+v*tangent;
                if(r<1e-6){line.Add(vertex);line.Add(end);return line;}
                if((ta-start).Length>1e-6)line.Add(ta);
                var c=vertex+bisector*(r/Math.Sin(phi*.5));
                var p0=ta-c;var p1=tb-c;
                double sweep=Math.Atan2(Cross(p0,p1),p0.Dot(p1));
                // Mesma tolerância de corda do eixo: a flecha de cada corda não passa de 2,5 cm.
                double step=2*Math.Acos(Math.Max(-1,1-Math.Min(1,Alignment.ChordTolerance/r)));
                int steps=Math.Min(96,Math.Max(4,(int)Math.Ceiling(Math.Abs(sweep)/Math.Min(Math.PI/24,step))));
                for(int k=1;k<steps;k++)
                {
                    double angle=sweep*k/steps;
                    double cs=Math.Cos(angle),sn=Math.Sin(angle);
                    line.Add(c+new Point(p0.X*cs-p0.Z*sn,p0.X*sn+p0.Z*cs));
                }
                line.Add(tb);
                if((end-tb).Length>1e-6)line.Add(end);
                return line;
            }

            // Amostras pareadas pela mesma fração de comprimento, preservando os vértices
            // exatos das duas curvas (inclusive a quina do lote).
            List<double> Fractions(List<Point> line,out double total)
            {
                var f=new List<double>{0};
                total=0;
                for(int i=1;i<line.Count;i++){total+=(line[i]-line[i-1]).Length;f.Add(total);}
                for(int i=0;i<f.Count;i++)f[i]=total>1e-12?f[i]/total:(double)i/Math.Max(1,f.Count-1);
                return f;
            }
            Point Sample(List<Point> line,List<double> f,double t)
            {
                for(int i=1;i<line.Count;i++)
                    if(t<=f[i]+1e-12)
                    {
                        double span=f[i]-f[i-1];
                        double k=span>1e-12?(t-f[i-1])/span:0;
                        return line[i-1]+(line[i]-line[i-1])*k;
                    }
                return line[line.Count-1];
            }
            var fc=Fractions(curb,out _);var fb=Fractions(back,out _);
            var stations=new SortedSet<double>(fc);
            stations.UnionWith(fb);
            sides=new List<Side>();
            double prior=-1;
            foreach(double t in stations)
            {
                if(t-prior<1e-6)continue;
                prior=t;
                double h0=from.Inner.Height*(1-t)+to.Inner.Height*t;
                double h1=from.Outer.Height*(1-t)+to.Outer.Height*t;
                sides.Add(new Side(new Vertex(Sample(curb,fc,t),h0),new Vertex(Sample(back,fb,t),h1)));
            }
            return sides.Count>=2;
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
            return patch.ValidContour(first.Origin);
        }

        private bool ValidContour(Point origin)
        {
            double area=0;
            var ring=contour;
            for(int i=0;i<ring.Count;i++)
            {
                Point p=ring[i],q=ring[(i+1)%ring.Count];
                area+=Cross(p-origin,q-origin)*.5;
                for(int j=i+2;j<ring.Count;j++)
                {
                    Point r=ring[j],s=ring[(j+1)%ring.Count];
                    if(Cross(q-p,r-p)*Cross(q-p,s-p)<-1e-10 &&
                       Cross(s-r,p-r)*Cross(s-r,q-r)<-1e-10)return false;
                }
            }
            return !inverted && area>0 && Math.Abs(area-Area)<1e-7*Math.Max(1,area);
        }
    }
}

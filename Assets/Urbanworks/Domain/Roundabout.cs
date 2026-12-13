using System;
using System.Collections.Generic;
using Arm=Urbanworks.Domain.JunctionLayout.Arm;

namespace Urbanworks.Domain
{
    // A referência é o meio da pista. O centro pertence ao nó físico.
    public sealed class Roundabout
    {
        public readonly double Radius,LaneWidth;
        public readonly int Lanes;
        public readonly string ProfileId;
        public readonly double SidewalkWidth,CurbWidth;
        public RingGraph Graph {get;private set;}
        public Roundabout WithGraph(RingGraph graph)=>new Roundabout(Radius,Lanes,LaneWidth,ProfileId,SidewalkWidth,CurbWidth){Center=Center,Graph=graph};
        public Roundabout WithProfile(string profileId)=>new Roundabout(Radius,Lanes,LaneWidth,profileId,SidewalkWidth,CurbWidth){Center=Center,Graph=Graph};
        public Roundabout WithSidewalk(double sidewalkWidth)=>new Roundabout(Radius,Lanes,LaneWidth,ProfileId,sidewalkWidth,CurbWidth){Center=Center,Graph=Graph};
        public const double Step=Math.PI/4;
        public bool Present(double angle)=>Graph==null ||
            Graph.ArcAt(angle)!=0 || Graph.Incidence(Graph.NodeAt(angle,1e-9))>0;
        public Point? Center {get;private set;}
        public Roundabout Located(Point center)=>new Roundabout(Radius,Lanes,LaneWidth,ProfileId,SidewalkWidth,CurbWidth){Center=center,Graph=Graph};
        public double Width=>Lanes*LaneWidth;
        public double TotalWidth=>Width+SidewalkWidth+CurbWidth*2;
        public double Inner=>Radius-Width*.5;
        public double Outer=>Radius+Width*.5;
        public bool Valid=>Point.IsFinite(Radius+LaneWidth+SidewalkWidth+CurbWidth) && Lanes>=1 && Lanes<=8 &&
            LaneWidth>.2 && SidewalkWidth>=0 && CurbWidth>.2 && CurbWidth<1 &&
            Inner>.5 && Outer<=10000;
        public Roundabout(double radius,int lanes=1,double laneWidth=4,string profileId=null,
            double sidewalkWidth=0,double curbWidth=.4)
        {Radius=radius;Lanes=lanes;LaneWidth=laneWidth;ProfileId=profileId;
            SidewalkWidth=sidewalkWidth;CurbWidth=curbWidth;}

        public static bool TryFromProfile(string profileId,IReadOnlyList<Band> bands,double radius,
            out Roundabout ring,out string error)
        {
            ring=null;error="Perfil viário inválido.";
            if(string.IsNullOrWhiteSpace(profileId) || bands==null || bands.Count==0 ||
                !Point.IsFinite(radius) || radius<=0)return false;
            int lanes=0;double width=0,sidewalk=0;
            foreach(var band in bands)
            {
                if(band==null || !Point.IsFinite(band.width) || band.width<=0)return false;
                if(band.kind=="Barrier"){error="Escolha um perfil sem barreira central.";return false;}
                if(band.kind=="TravelLane" || band.kind=="BusLane" || band.kind=="TurnLane" ||
                   band.kind=="BikeLane")
                {lanes++;width+=band.width;}
                else if(band.kind=="Sidewalk")sidewalk=Math.Max(sidewalk,band.width);
            }
            if(lanes==0){error="Perfil sem faixa de circulação.";return false;}
            if(lanes>8){error="Perfil excede o limite de oito faixas da rotatória.";return false;}
            ring=new Roundabout(radius,lanes,width/lanes,profileId,sidewalk);
            if(!ring.Valid){error="Perfil incompatível com o raio da rotatória.";return false;}
            error="";return true;
        }

        public static string LegacyProfileId(int lanes,double laneWidth)=>
            "legacy-"+lanes+"-"+laneWidth.ToString("0.######",System.Globalization.CultureInfo.InvariantCulture);
        public static bool IsLegacyProfileId(string profileId)=>
            !string.IsNullOrEmpty(profileId) && profileId.StartsWith("legacy-",StringComparison.Ordinal);
        public Point At(Point center,double angle,double radius)=>
            center+new Point(Math.Cos(angle),Math.Sin(angle))*radius;
    }

    public sealed partial class JunctionPatch
    {
        public double OpenArea {get;private set;}

        private sealed class Entry
        {
            public int Mouth;
            public Point First,Last;
            public double Right,Left,WalkRight,WalkLeft;
            public readonly List<Side> Edges=new List<Side>();
        }

        internal static bool Circle(List<Arm> arms,Roundabout ring,out JunctionPatch patch,out string error)
        {
            var surface=new JunctionPatch();
            patch=surface;
            error="Aumente o raio ou reduza a largura da pista circular.";
            if(!ring.Valid || !ring.Center.HasValue)return false;
            var origin=ring.Center.Value;
            surface.center=new Vertex(origin,0);
            const double turn=2*Math.PI;
            double maxStep=2*Math.Acos(1-Alignment.ChordTolerance/(ring.Outer+10));
            var entries=new List<Entry>();
            double Angle(Point p)=>Math.Atan2(p.Z-origin.Z,p.X-origin.X);
            Vertex Polar(double a,double r)=>new Vertex(ring.At(origin,a,r),0);
            foreach(var arm in arms)
            {
                var path=arm.Road.Path;
                var grade=path.Grade;
                error="Rotatória disponível apenas em vias no plano de referência.";
                if(grade.StartHeight!=0 || grade.EndHeight!=0 || grade.StartSlope!=0 || grade.EndSlope!=0)return false;
                var bands=arm.Bands;
                double walk=0;
                foreach(var band in bands)
                {
                    if(band.kind=="Barrier"){error="Escolha uma via sem barreira central.";return false;}
                    if(band.kind=="Sidewalk")walk=Math.Max(walk,band.width);
                }
                // O passeio da aproximação converge para a seção do anel no
                // fim da concordância. A boca continua com o perfil original.
                double finish=ring.SidewalkWidth+ring.CurbWidth;
                double fillet=Math.Max(walk,finish)+2;
                double reach=ring.Outer+fillet+path.Width*.3+1;
                error="Acesso curto. Reduza o raio ou afaste a próxima junção.";
                if(path.Length<=reach+.01)return false;
                arm.Trim=reach;
                var mouth=surface.Mouth(arm,bands,true);
                double station=arm.Station+(arm.Start?-.65:.65);
                var u=path.TangentAt(path.ParameterAtDistance(station))*(arm.Start?1:-1);
                var entry=new Entry{First=mouth.first,Last=mouth.last};
                // Centro do arco de concordância: interseção da paralela ao
                // meio-fio com o círculo externo dilatado pelo raio do arco.
                bool Edge(Side side,int sign)
                {
                    var n=u.Left*sign;
                    var offset=side.Inner.P-origin+n*fillet;
                    double h=offset.Dot(n),distance=ring.Outer+fillet;
                    if(h<=0 || h>=distance)return false;
                    double run=offset.Dot(u)-Math.Sqrt(distance*distance-h*h);
                    if(run<=0)return false;
                    var c=origin+offset-u*run;
                    var radial=(c-origin)*(1/distance);
                    double az=Angle(c);
                    double width=(side.Outer.P-side.Inner.P).Length;
                    if(sign<0){entry.Right=az;entry.WalkRight=finish;}
                    else {entry.Left=az;entry.WalkLeft=finish;}
                    var start=radial*-1;
                    double sweep=Math.Atan2(Cross(start,n*-1),start.Dot(n*-1));
                    int steps=Math.Max(4,(int)Math.Ceiling(Math.Abs(sweep)/Math.Min(.12,maxStep)));
                    if(sign>0)entry.Edges.Add(side);
                    for(int j=0;j<=steps;j++)
                    {
                        double angle=sweep*(sign<0?j:steps-j)/steps;
                        var v=start*Math.Cos(angle)+start.Left*Math.Sin(angle);
                        double w=finish+(width-finish)*(sign<0?j:steps-j)/steps;
                        entry.Edges.Add(new Side(new Vertex(c+v*fillet,0),new Vertex(c+v*(fillet-w),0)));
                    }
                    if(sign<0)entry.Edges.Add(side);
                    return true;
                }
                error="Acesso incompatível. Aumente o raio ou suavize a curva de chegada.";
                if(!Edge(mouth.right,-1))return false;
                entry.Mouth=entry.Edges.Count;
                if(!Edge(mouth.left,1))return false;
                entries.Add(entry);
            }
            entries.Sort((a,b)=>a.Right.CompareTo(b.Right));
            void Quad(Vertex a,Vertex b,Vertex c,Vertex d,string kind)
            {
                surface.Triangle(a,b,c,kind);surface.Triangle(a,c,d,kind);
            }
            void QuadVisual(Vertex a,Vertex b,Vertex c,Vertex d,string kind)
            {
                surface.Triangle(a,b,c,kind,0,-1,false);
                surface.Triangle(a,c,d,kind,0,-1,false);
            }
            double uncovered=0;
            void Slice(double a,double b,Side p,Side q,bool approach=false)
            {
                // O recorte ocorre no raio exato do limite, mesmo se a amostragem
                // adaptativa da concordância não contiver esse ângulo.
                double cut=ring.Graph?.Boundary(a)??(Math.Floor(a/Roundabout.Step+.5+1e-10)+.5)*Roundabout.Step;
                if(cut<b-1e-10)
                {
                    var ray=new Point(Math.Cos(cut),Math.Sin(cut));
                    Vertex Intersect(Vertex x,Vertex y)
                    {
                        var edge=y.P-x.P;
                        double det=Cross(ray,edge);
                        double t=Math.Abs(det)<1e-12?(cut-a)/(b-a):Cross(ray,origin-x.P)/det;
                        return new Vertex(x.P+edge*Math.Clamp(t,0,1),0);
                    }
                    var mid=approach?new Side(Intersect(p.Inner,q.Inner),Intersect(p.Outer,q.Outer)):
                        new Side(Polar(cut,ring.Outer),Polar(cut,(p.Outer.P-origin).Length+
                            ((q.Outer.P-origin).Length-(p.Outer.P-origin).Length)*(cut-a)/(b-a)));
                    Slice(a,cut,p,mid,approach);Slice(cut,b,mid,q,approach);
                    return;
                }
                bool present=ring.Present((a+b)*.5);
                surface.contour.Add(p.Outer.P);
                if(!present)
                {
                    // O acesso conserva sua boca até o limite externo do anel.
                    if(approach)
                    {
                        uncovered+=.5*ring.Outer*ring.Outer*Math.Sin(b-a);
                        Quad(Polar(a,ring.Outer),p.Inner,q.Inner,Polar(b,ring.Outer),"TravelLane");
                        Quad(p.Inner,p.Outer,q.Outer,q.Inner,"Sidewalk");
                    }
                    else uncovered+=.5*Cross(p.Outer.P-origin,q.Outer.P-origin);
                    return;
                }
                double radius=ring.Inner;
                uncovered+=.5*ring.Inner*ring.Inner*Math.Sin(b-a);
                void BandTo(double next,string kind)
                {
                    Quad(Polar(a,radius),Polar(a,next),Polar(b,next),Polar(b,radius),kind);
                    radius=next;
                }
                for(int lane=1;lane<ring.Lanes;lane++)
                {
                    double mark=ring.Inner+lane*ring.LaneWidth;
                    BandTo(mark-.055,"TravelLane");BandTo(mark+.055,"LaneMark");
                }
                BandTo(ring.Outer,"TravelLane");
                double curb=ring.CurbWidth;
                void CurbBand(double inner,double outer)
                {
                    Vertex Raised(double angle,double r)=>new Vertex(ring.At(origin,angle,r),.12);
                    QuadVisual(Raised(a,inner),Raised(a,outer),Raised(b,outer),Raised(b,inner),"Curb");
                }
                CurbBand(ring.Inner-curb,ring.Inner);
                if(!approach)
                {
                    // A superfície elevada também participa da área e da validação.
                    CurbBand(ring.Outer,ring.Outer+curb);
                    if(ring.SidewalkWidth>0)
                    {
                        double sidewalk=ring.Outer+curb+ring.SidewalkWidth;
                        Vertex Raised(double angle,double r)=>new Vertex(ring.At(origin,angle,r),.12);
                        QuadVisual(Raised(a,ring.Outer+curb),Raised(a,sidewalk),
                            Raised(b,sidewalk),Raised(b,ring.Outer+curb),"Sidewalk");
                    }
                }
                if(approach)
                {
                    Quad(Polar(a,ring.Outer),p.Inner,q.Inner,Polar(b,ring.Outer),"TravelLane");
                    Quad(p.Inner,p.Outer,q.Outer,q.Inner,"Sidewalk");
                }
                else
                {
                    // Contabilizar a área em planta uma só vez sem emitir faces coplanares.
                    surface.Area+=.5*(Cross(p.Outer.P-origin,q.Outer.P-origin)-ring.Outer*ring.Outer*Math.Sin(b-a));
                }
            }
            if(entries.Count==0)
            {
                int steps=(int)Math.Ceiling(turn/maxStep);
                Side EdgeAt(double angle)=>new Side(Polar(angle,ring.Outer),Polar(angle,ring.Outer+ring.CurbWidth+ring.SidewalkWidth));
                for(int i=0;i<steps;i++)
                {
                    double a=i*turn/steps,b=(i+1)*turn/steps;
                    Slice(a,b,EdgeAt(a),EdgeAt(b));
                }
            }
            for(int i=0;i<entries.Count;i++)
            {
                var e=entries[i];var next=entries[(i+1)%entries.Count];
                double a=e.Right,b=e.Left<a?e.Left+turn:e.Left;
                double end=next.Right+(i==entries.Count-1?turn:0);
                error="Acessos próximos demais. Aumente o raio ou separe as entradas.";
                if(end-b<1e-5)return false;
                var prior=e.Edges[0];
                for(int j=1;j<e.Edges.Count;j++)
                {
                    int seam=surface.contour.Count;
                    var to=e.Edges[j];
                    double angle=Angle(to.Inner.P);
                    if(angle<e.Right-1e-8)angle+=turn;
                    if(angle<=a || angle>b+1e-7){error="Suavize a curva de acesso.";return false;}
                    int count=(int)Math.Ceiling((angle-a)/maxStep);
                    var from=prior;double first=a;
                    for(int k=1;k<=count;k++)
                    {
                        double t=(double)k/count;
                        Vertex Lerp(Vertex x,Vertex y)=>new Vertex(x.P+(y.P-x.P)*t,0);
                        var s=new Side(Lerp(from.Inner,to.Inner),Lerp(from.Outer,to.Outer));
                        double f=k==count?angle:Angle(s.Inner.P);
                        if(f<first-1e-8)f+=turn;
                        Slice(a,f,prior,s,true);prior=s;a=f;
                    }
                    if(j==e.Mouth)
                    {
                        surface.contour.RemoveRange(seam+1,surface.contour.Count-seam-1);
                        surface.contour.Add(e.First);surface.contour.Add(e.Last);
                    }
                }
                int steps=(int)Math.Ceiling((end-b)/maxStep);
                for(int k=1;k<=steps;k++)
                {
                    double t=(double)k/steps,f=b+(end-b)*t;
                    var s=new Side(Polar(f,ring.Outer),Polar(f,ring.Outer+e.WalkLeft*(1-t)+next.WalkRight*t));
                    Slice(a,f,prior,s);prior=s;a=f;
                }
            }
            double area=0;
            for(int i=0;i<surface.contour.Count;i++)
                area+=Cross(surface.contour[i]-origin,surface.contour[(i+1)%surface.contour.Count]-origin)*.5;
            surface.OpenArea=uncovered;
            if(surface.inverted || Math.Abs(area-surface.Area-uncovered)>1e-7*Math.Max(area,1)){error="Transição invertida. Altere o raio ou o ângulo dos braços.";return false;}
            error="";return true;
        }
    }
}

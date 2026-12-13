using System;
using System.Collections.Generic;

namespace Urbanworks.Domain
{
    // Coordenadas locais em metros. A altura e a projeção de tela ficam fora desta curva em planta.
    public readonly struct Point
    {
        public readonly double X, Z;
        public Point(double x, double z) { X=x; Z=z; }
        public static Point operator +(Point a, Point b) => new Point(a.X+b.X,a.Z+b.Z);
        public static Point operator -(Point a, Point b) => new Point(a.X-b.X,a.Z-b.Z);
        public static Point operator *(Point a, double k) => new Point(a.X*k,a.Z*k);
        public double Dot(Point b) => X*b.X+Z*b.Z;
        public double Length => Math.Sqrt(Dot(this));
        public Point Left => new Point(-Z,X);
        public static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);
        public bool Finite => Point.IsFinite(X) && Point.IsFinite(Z);
    }

    // Bézier quadrática de três cliques. A flecha máxima de cada subarco é
    // limitada por |A - 2B + C| / 4; cada bisseção reduz o limite por quatro.
    public sealed partial class Alignment
    {
        public Point Start { get; }
        public Point Control { get; }
        public Point End { get; }
        public double Width { get; }
        public double Length { get; }
        public IReadOnlyList<Point> Axis { get; }
        public IReadOnlyList<Point> LeftEdge { get; }
        public IReadOnlyList<Point> RightEdge { get; }

        public IReadOnlyList<double> Distances { get; }
        public IReadOnlyList<Span> Spans { get; }
        public double MinimumRadius { get; }
        public VerticalProfile Grade { get; }
        public const double ChordTolerance = .025;
        public const double MaxSpanLength = 100;
        private const int MaxSamples = 8193;
        private readonly double[] parameters;

        public Point TangentAt(double t)
        {
            var d=Derivative(t);
            return d*(1/d.Length);
        }

        public double SignedCurvature(double t)
        {
            var v=Derivative(t);
            return v.Left.Dot((End-Control*2+Start)*2)/(v.Dot(v)*v.Length);
        }

        public double HeightAt(double distance) => Grade.Height(distance,Length);

        // Os limites são parâmetros da mesma curva. A continuidade de tangente
        // independe da quantidade de amostras que o cliente usa para desenhar.
        public readonly struct Span
        {
            public readonly double From, To, Length;
            internal Span(double from,double to,double length)
            { From=from; To=to; Length=length; }
        }

        public Point At(double t)
        {
            double s=1-t;
            return Start*(s*s)+Control*(2*s*t)+End*(t*t);
        }

        private Point Derivative(double t) => ((Control-Start)*(1-t)+(End-Control)*t)*2;

        // Gauss-Legendre de cinco pontos por intervalo da amostragem adaptativa.
        private double Arc(double a,double b)
        {
            double m=(a+b)*.5, h=(b-a)*.5;
            double Pair(double x) => Derivative(m-h*x).Length+Derivative(m+h*x).Length;
            return h*(.5688888888888889*Derivative(m).Length+
                .4786286704993665*Pair(.5384693101056831)+
                .2369268850561891*Pair(.906179845938664));
        }

        public double ParameterAtDistance(double distance)
        {
            if(!Point.IsFinite(distance))throw new ArgumentOutOfRangeException(nameof(distance));
            if(distance<=0)return 0;
            if(distance>=Length)return 1;
            int low=0,high=Distances.Count-1;
            while(high-low>1)
            {
                int mid=(low+high)/2;
                if(Distances[mid]<=distance)low=mid;
                else high=mid;
            }
            double origin=parameters[low], a=origin, b=parameters[high];
            for(int i=0;i<36;i++)
            {
                double t=(a+b)*.5;
                if(Distances[low]+Arc(origin,t)<distance)a=t;
                else b=t;
            }
            return (a+b)*.5;
        }

        private Alignment(Point a, Point b, Point c, double width, double curvature,
            VerticalProfile grade, List<double> samples)
        {
            Start=a; Control=b; End=c; Width=width; Grade=grade;
            MinimumRadius=curvature==0?double.PositiveInfinity:1/curvature;
            parameters=samples.ToArray();
            var axis=new Point[samples.Count];
            var left=new Point[samples.Count];
            var right=new Point[samples.Count];
            var distances=new double[samples.Count];
            for(int i=0;i<samples.Count;i++)
            {
                double t=samples[i];
                axis[i]=At(t);
                var offset=TangentAt(t).Left*(width*.5);
                left[i]=axis[i]+offset;
                right[i]=axis[i]-offset;
                if(i>0)distances[i]=distances[i-1]+Arc(samples[i-1],t);
            }
            Axis=Array.AsReadOnly(axis);
            LeftEdge=Array.AsReadOnly(left);
            RightEdge=Array.AsReadOnly(right);
            Distances=Array.AsReadOnly(distances);
            Length=distances[distances.Length-1];
            int count=Math.Max(1,(int)Math.Ceiling((Length-1e-8)/MaxSpanLength));
            var spans=new Span[count];

            double previous=0;
            for(int i=0;i<count;i++)
            {
                double next=i==count-1?1:ParameterAtDistance((i+1)*Length/count);
                spans[i]=new Span(previous,next,Length/count);
                previous=next;
            }
            Spans=Array.AsReadOnly(spans);
        }

        public static bool TryCreate(Point a, Point b, Point c, double width, out Alignment result, out string reason)
            => TryCreate(a,b,c,width,default,out result,out reason);

        public static bool TryCreate(Point a,Point b,Point c,double width,VerticalProfile grade,
            out Alignment result,out string reason)
        {
            result=null;
            reason="Coordenadas ou largura inválidas";
            if(!a.Finite || !b.Finite || !c.Finite || !Point.IsFinite(width) || width<=0) return false;
            var u=b-a;
            var delta=(c-b)-u;
            double d2=delta.Dot(delta);
            if(!Point.IsFinite(d2)) return false;
            // Mínimo analítico da velocidade, inclusive quando a tangente inverte no interior.
            double t=d2==0 ? 0 : Math.Max(0,Math.Min(1,-u.Dot(delta)/d2));
            double speed=(u+delta*t).Length;
            if(!Point.IsFinite(speed) || speed<1e-6 || (c-a).Length<1e-6)
            {
                reason="Afaste os pontos ou reposicione a alça";
                return false;
            }
            double cross=Math.Abs(u.X*delta.Z-u.Z*delta.X);
            double curvature=cross/(2*speed*speed*speed);
            if(!Point.IsFinite(curvature) || curvature*width*.5>=1)
            {
                reason="A borda interna se dobra. Abra a curva";
                return false;
            }
            double upper=u.Length+(c-b).Length;
            if(!Point.IsFinite(upper) || upper>409600)
            {
                reason="Traçado fora da extensão deste laboratório";
                return false;
            }

            // Para a interpolação linear, erro <= max |f''| * dt² / 8.
            // A normal unitária tem |N''| <= 3 |delta|² / min|u+t*delta|².
            // Limitamos também a variação vertical usando a corda como limite
            // inferior de comprimento e o polígono de controle como superior.
            double lower=(c-a).Length;
            double slopeBound=Math.Max(grade.MaxAbsSlope(lower),grade.MaxAbsSlope(upper));
            double secondBound=Math.Max(grade.MaxSecondDerivative(lower)*lower,
                grade.MaxSecondDerivative(upper)*upper)/lower;
            var samples=new List<double>{0};
            bool Refine(double lo,double hi,int depth)
            {
                if(samples.Count>=MaxSamples)return false;
                double closest=Math.Max(lo,Math.Min(hi,t));
                var v=u+delta*closest;
                double normalBound=cross==0?0:3*d2/v.Dot(v);
                double planar=2*delta.Length+width*.5*normalBound;
                double vmax=2*Math.Max((u+delta*lo).Length,(u+delta*hi).Length);
                double vertical=secondBound*vmax*vmax+slopeBound*2*delta.Length;
                double dt=hi-lo;
                if((planar+vertical)*dt*dt<=8*ChordTolerance)
                {
                    samples.Add(hi);
                    return true;
                }
                if(depth>=24)return false;
                double mid=(lo+hi)*.5;
                return Refine(lo,mid,depth+1) && Refine(mid,hi,depth+1);
            }
            if(!Refine(0,1,0))
            {
                reason="Extensão excede a precisão desta prévia";
                return false;
            }
            result=new Alignment(a,b,c,width,curvature,grade,samples);

            reason=string.Empty;
            return true;
        }
    }
}

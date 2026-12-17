using System;
using System.Numerics;

namespace Urbanworks.Domain
{
    // Exact geometric predicates on double coordinates. A fast floating-point evaluation is trusted
    // only when its magnitude exceeds a forward error bound; otherwise the sign is recomputed exactly
    // with integers, so the predicates never contradict each other on near-degenerate input.
    internal static class ExactPredicates
    {
        // Bound for a 2x2 determinant of differences, after Shewchuk's ccwerrboundA = (3 + 16 eps) eps.
        private const double OrientationBound=3.3306690738754716e-16;
        private const double DotBound=3.3306690738754716e-16;

        // Sign of the cross product (b - a) x (c - a): +1 counter-clockwise, -1 clockwise, 0 collinear.
        public static int Orientation(Point a,Point b,Point c)
        {
            double left=(b.X-a.X)*(c.Z-a.Z),right=(b.Z-a.Z)*(c.X-a.X);
            double det=left-right;
            double bound=OrientationBound*(Math.Abs(left)+Math.Abs(right));
            if(det>bound)return 1;
            if(-det>bound)return -1;
            var s=Scale(a.X,a.Z,b.X,b.Z,c.X,c.Z);
            return ((s[2]-s[0])*(s[5]-s[1])-(s[3]-s[1])*(s[4]-s[0])).Sign;
        }

        // Sign of the dot product (p - o) . (q - o).
        public static int DotSign(Point o,Point p,Point q)
        {
            double x=(p.X-o.X)*(q.X-o.X),z=(p.Z-o.Z)*(q.Z-o.Z);
            double dot=x+z;
            double bound=DotBound*(Math.Abs(x)+Math.Abs(z));
            if(dot>bound)return 1;
            if(-dot>bound)return -1;
            var s=Scale(o.X,o.Z,p.X,p.Z,q.X,q.Z);
            return ((s[2]-s[0])*(s[4]-s[0])+(s[3]-s[1])*(s[5]-s[1])).Sign;
        }

        // Closed segments a-b and c-d share at least one point (touching included).
        public static bool SegmentsMeet(Point a,Point b,Point c,Point d)
        {
            int o1=Orientation(a,b,c),o2=Orientation(a,b,d),o3=Orientation(c,d,a),o4=Orientation(c,d,b);
            if(o1*o2<0 && o3*o4<0)return true; // proper crossing
            return (o1==0 && Within(a,b,c)) || (o2==0 && Within(a,b,d)) ||
                   (o3==0 && Within(c,d,a)) || (o4==0 && Within(c,d,b));
        }

        // p, known to be collinear with a-b, lies on the closed segment (exact comparisons of doubles).
        private static bool Within(Point a,Point b,Point p)=>
            p.X>=Math.Min(a.X,b.X) && p.X<=Math.Max(a.X,b.X) && p.Z>=Math.Min(a.Z,b.Z) && p.Z<=Math.Max(a.Z,b.Z);

        // Every finite double is m * 2^e with integer m; all values are brought to the smallest exponent.
        private static BigInteger[] Scale(params double[] values)
        {
            var mantissas=new long[values.Length];
            var exponents=new int[values.Length];
            int lowest=int.MaxValue;
            for(int i=0;i<values.Length;i++)
            {
                if(!Point.IsFinite(values[i]))throw new ArgumentOutOfRangeException(nameof(values));
                long bits=BitConverter.DoubleToInt64Bits(values[i]);
                int exponent=(int)((bits>>52)&0x7FF);
                long mantissa=bits&0xFFFFFFFFFFFFFL;
                if(exponent==0)exponent=1;else mantissa|=1L<<52;
                if(bits<0)mantissa=-mantissa;
                mantissas[i]=mantissa;
                exponents[i]=exponent-1075;
                if(mantissa!=0)lowest=Math.Min(lowest,exponents[i]);
            }
            if(lowest==int.MaxValue)lowest=0;
            var scaled=new BigInteger[values.Length];
            for(int i=0;i<values.Length;i++)
                scaled[i]=mantissas[i]==0?BigInteger.Zero:new BigInteger(mantissas[i])<<(exponents[i]-lowest);
            return scaled;
        }
    }
}

using System;

namespace Urbanworks.Domain
{
    // Greide em metros sobre a distância horizontal acumulada. As inclinações
    // são razões adimensionais (0,05 significa 5%). O perfil padrão é plano.
    public readonly struct VerticalProfile
    {
        public readonly double StartHeight, EndHeight, StartSlope, EndSlope;

        public VerticalProfile(double startHeight, double endHeight, double startSlope, double endSlope)
        {
            if (!Point.IsFinite(startHeight) || !Point.IsFinite(endHeight) ||
                !Point.IsFinite(startSlope) || !Point.IsFinite(endSlope))
                throw new ArgumentException("Perfil vertical não finito.");
            StartHeight=startHeight;
            EndHeight=endHeight;
            StartSlope=startSlope;
            EndSlope=endSlope;
        }

        // Hermite cúbica: preserva altura e rampa de entrada e saída.
        private void Coefficients(double length, out double a, out double b)
        {
            if (!(length>0) || !Point.IsFinite(length)) throw new ArgumentOutOfRangeException(nameof(length));
            double mean=(EndHeight-StartHeight)/length;
            a=StartSlope+EndSlope-2*mean;
            b=3*mean-2*StartSlope-EndSlope;
        }

        public double Height(double station, double length)
        {
            Coefficients(length,out var a,out var b);
            if (station<=0) return StartHeight;
            if (station>=length) return EndHeight;
            double u=station/length;
            return StartHeight+station*(StartSlope+u*(b+a*u));
        }

        public double Slope(double station,double length)
        {
            Coefficients(length,out var a,out var b);
            if (station<=0) return StartSlope;
            if (station>=length) return EndSlope;
            double u=station/length;
            return StartSlope+u*(2*b+3*a*u);
        }

        public double MaxAbsSlope(double length)
        {
            Coefficients(length,out var a,out var b);
            double peak=Math.Max(Math.Abs(StartSlope),Math.Abs(EndSlope));
            if(a==0)return peak;
            double u=-b/(3*a);
            return u>0 && u<1 ? Math.Max(peak,Math.Abs(Slope(u*length,length))) : peak;
        }

        internal double MaxSecondDerivative(double length)
        {
            Coefficients(length,out var a,out var b);
            return Math.Max(Math.Abs(2*b),Math.Abs(2*b+6*a))/length;
        }
    }
}

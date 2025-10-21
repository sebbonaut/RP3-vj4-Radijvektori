using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Radijvektori
{
    internal /*ref*/ /* readonly */ struct Radijvektor : INorma
    {
        public /* readonly */ double X, Y, Z;
        public override string ToString()
            => "(" + X + ", " + Y + ", " + Z + ")";
        public Radijvektor(double x, double y = 0,
            double z = 0)
        {
            X = x; 
            Y = y; 
            Z = z;
        }
        public Radijvektor() : this(1) { }
        public static Radijvektor operator +(Radijvektor a, Radijvektor b)
            => new Radijvektor(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static Radijvektor operator *(double k, Radijvektor a)
        => new Radijvektor(k * a.X, k * a.Y, k * a.Z);
        public static Radijvektor operator -(Radijvektor a, Radijvektor b)
            => a + (-1) * b;
        public readonly double Duljina()
        {
            // NE: X = 4;
            return Math.Sqrt(X * X + Y * Y + Z * Z);
        }
        public double Norma => Duljina();
        public void Normiraj()
        {
            double n = Norma;
            if(n != 0)
            {
                X /= n;
                Y /= n;
                Z /= n;
            }
        }
    }
    // NE: internal struct Tocka : Radijvektor { }

    internal interface INorma
    {
        double Norma { get; }
        void Normiraj();
    }
}

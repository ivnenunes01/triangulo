using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TRIANGULO
{
    public class TrianguloAt
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }

        public double Perimetro()
        {
            return A + B + C / 2;
        }

        public double Area()

        {
            double P = Perimetro();
            return Math.Sqrt(P*(P-A)*(P-B)*(P-C));
        }

    }
}
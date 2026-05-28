using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mandelbrot_Set
{
    class M
    {
        public static double T(double p, double t, double r) => (p * r + t);
        
        public static int M3(int iterations, int compValue, double x, double y)
        {
            var z = new Complex(x, y);
            var c = new Complex(x, y);
            var i = 0;
            while (i < iterations && z.Module() < compValue)
            {
                z = z * z + c;
                i += 1;
            }
            return i;
        }

    }
}

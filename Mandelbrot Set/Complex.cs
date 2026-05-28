using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mandelbrot_Set
{
    public readonly struct Complex
    {

        private readonly double r;
        private readonly double i;

        public Complex(double r, double i)
        {
            this.r = r;
            this.i = i;
        }
        public static Complex operator +(Complex a, Complex b) => new Complex(a.r + b.r, a.i + b.i);
        public static Complex operator *(Complex a, Complex b) => new Complex(a.r * b.r - a.i * b.i, 2 * a.r * a.i);

        public double Module()
        {
            return Math.Sqrt(r * r + i * i);
        }
    }
}

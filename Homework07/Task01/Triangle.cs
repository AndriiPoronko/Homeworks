using System;
using System.Collections.Generic;
using System.Text;

namespace TriangleApp
{
    public class Triangle
    {
        private double a;
        private double b;
        private double c;

        public Triangle()
        {
            a = 3;
            b = 4;
            c = 5;
        }

        public Triangle(double a, double b, double c)
        {
            if (a <= 0 || b <= 0 || c <= 0 || a + b <= c || a + c <= b || b + c <= a)
            {
                throw new ArgumentException("З такими сторонами трикутник не існує.");
            }

            this.a = a;
            this.b = b;
            this.c = c;
        }

        public double GetPerimeter()
        {
            return a + b + c;
        }

        public double GetArea()
        {
            double p = GetPerimeter() / 2.0;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }

        public void PrintSides()
        {
            Console.WriteLine($"Сторони трикутника: a = {a}, b = {b}, c = {c}");
        }
    }
}

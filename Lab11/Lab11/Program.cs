//вариант 4 средний
using System;

namespace RectangleApp
{
    class Rectangle
    {
        public double A { get; set; }
        public double B { get; set; }

        public Rectangle(double a, double b)
        {
            A = a;
            B = b;
        }

        public virtual double Perimeter()
        {
            return 2 * (A + B);
        }

        public virtual double Area()
        {
            return A * B;
        }

        public virtual void DoubleSize()
        {
            A *= 2;
            B *= 2;
        }

        public string Info()
        {
            return $"Стороны: a = {A}, b = {B}\n" +
                   $"Периметр: {Perimeter():F2}\n" +
                   $"Площадь: {Area():F2}";
        }
    }

    class RoundedRectangle : Rectangle
    {
        public double R { get; set; }

        public RoundedRectangle(double a, double b, double r) : base(a, b)
        {
            R = r;
        }

        public override double Perimeter()
        {
            double p = base.Perimeter();
            return p - 8 * R + 2 * Math.PI * R;
        }

        public override double Area()
        {
            double S = base.Area();
            return S - 4 * R * R + Math.PI * R * R;
        }

        public override void DoubleSize()
        {
            base.DoubleSize();
            R *= 2;
        }

        public new string Info()
        {
            return $"Стороны: a = {A}, b = {B}\n" +
                   $"Радиус скругления: r = {R}\n" +
                   $"Периметр: {Perimeter():F2}\n" +
                   $"Площадь: {Area():F2}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Rectangle rect = new Rectangle(10, 6);
            RoundedRectangle roundedRect = new RoundedRectangle(10, 6, 1);

            Console.WriteLine("===== Обычный прямоугольник =====");
            Console.WriteLine(rect.Info());

            Console.WriteLine("\n===== Прямоугольник со скруглёнными углами =====");
            Console.WriteLine(roundedRect.Info());

            rect.DoubleSize();
            roundedRect.DoubleSize();

            Console.WriteLine("\n===== После увеличения в 2 раза =====\n");

            Console.WriteLine("----- Обычный прямоугольник -----");
            Console.WriteLine(rect.Info());

            Console.WriteLine("\n----- Прямоугольник со скруглёнными углами -----");
            Console.WriteLine(roundedRect.Info());

            Console.ReadKey();
        }
    }
}
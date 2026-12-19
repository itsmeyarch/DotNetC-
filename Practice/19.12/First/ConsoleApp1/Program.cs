using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Point<T>
    {
        public T x;
        public T y;

        public Point(T x, T y)
        {
            this.x = x;
            this.y = y;
        }

        public override string ToString()
        {
            return $"({x}; {y})";
        }
    }

    public class Line<T>
    {
        public Point<T> p1;
        public Point<T> p2;

        public Line(Point<T> p1, Point<T> p2)
        {
            this.p1 = p1;
            this.p2 = p2;
        }

        public Line(T x1, T y1, T x2, T y2)
        {
            p1 = new Point<T>(x1, y1);
            p2 = new Point<T>(x2, y2);
        }

        public override string ToString()
        {
            return $"Line: {p1} - {p2}";
        }
    }

    class Program
    {
        static void Main()
        {
            Point<double> a = new Point<double>(1, 2);
            Point<double> b = new Point<double>(4, 6);

            Line<double> line1 = new Line<double>(a, b);
            Line<double> line2 = new Line<double>(0, 0, 5, 5);

            Console.WriteLine(line1.ToString());
            Console.WriteLine(line2.ToString());
        }
    }
}

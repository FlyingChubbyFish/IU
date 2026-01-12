using System;
using System.Collections.Generic;
using System.Text;

namespace IU
{
    public struct Point
    {
        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }

        public double X { get; set; }

        public double Y { get; set; }

        public static Point operator +(Point p, Vector v)
            => new Point(p.X + v.X, p.Y + v.Y);

        public static Point operator -(Point p, Vector v)
            => new Point(p.X - v.X, p.Y - v.Y);

        public static Vector operator -(Point a, Point b)
            => new Vector(a.X - b.X, a.Y - b.Y);

        public double DistanceTo(Point other)
        {
            double dx = X - other.X;
            double dy = Y - other.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }


        public Point Translate(Vector offset)
            => this + offset;

        public Point RotateAround(Point center, double radian)
        {
            Vector v = this - center;
            v = v.Rotate(radian);
            return center + v;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace IU
{
    public struct Vector
    {
        public Vector(double x, double y)
        {
            X = x; Y = y;
        }

        public double X { get; set; }

        public double Y { get; set; }

        public static Vector Zero { get; }

        public static Vector UnitX { get; }

        public static Vector UnitY { get; }

        public static Vector Unit(double angle)
        {
            return new Vector(Math.Cos(angle), Math.Sin(angle));
        }

        public static double operator *(Vector a, Vector b)
        {
            return a.X * b.X + a.Y * b.Y;
        }

        public static Vector operator *(double a, Vector b)
        {
            return new Vector(a * b.X, a * b.Y);
        }

        public static Vector operator +(Vector a, Vector b)
        {
            return new Vector(a.X + b.X, a.Y + b.Y);
        }

        public static Vector operator -(Vector a, Vector b)
        {
            return new Vector(a.X - b.X, a.Y - b.Y);
        }

        public double Magnitude
            => Math.Sqrt(X * X + Y * Y);

        public double Angle
            => Math.Atan2(Y, X);

        public Vector Normalized
        {
            get
            {
                double m = Magnitude;
                return m == 0 ? Zero : new Vector(X / m, Y / m);
            }
        }

        public static double Dot(Vector a, Vector b)
        => a.X * b.X + a.Y * b.Y;

        public static double Cross(Vector a, Vector b)
            => a.X * b.Y - a.Y * b.X;

        public static Vector Hadamard(Vector a, Vector b)
            => new Vector(a.X * b.X, a.Y * b.Y);

        public double AngleTo(Vector other)
        {
            double dot = Dot(this, other);
            double cross = Cross(this, other);
            return Math.Atan2(cross, dot);
        }

        public Vector Rotate(double radian)
        {
            double cos = Math.Cos(radian);
            double sin = Math.Sin(radian);
            return new Vector(
                X * cos - Y * sin,
                X * sin + Y * cos
            );
        }
    }
}

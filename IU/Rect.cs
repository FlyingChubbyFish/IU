using System;
using System.Collections.Generic;
using System.Text;

namespace IU
{
    public struct Rect
    {
        public Rect(double x, double y, double width, double height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public Rect(Point location, double width, double height)
        {
            X = location.X;
            Y = location.Y;
            Width = width;
            Height = height;
        }

        public Rect(Point from, Point to)
        {
            X = from.X;
            Y = from.Y;
            Width = to.X - from.X;
            Height = to.Y - to.Y;
        }

        public double X { get; set; }

        public double Y { get; set; }

        public double Width { get; set; }

        public double Height { get; set; }

        public Size Size => new Size(Width, Height);

        public Point From => new Point(X, Y);

        public Point To => new Point(X + Width, Y + Height);

        public static bool operator ==(Rect left, Rect right)
        {
            return left.X == right.X &&
                left.Y == right.Y &&
                left.Width == right.Width &&
                left.Height == right.Height;
        }

        public static bool operator !=(Rect left, Rect right)
        {
            return left.X != right.X ||
                left.Y != right.Y ||
                left.Width != right.Width ||
                left.Height != right.Height;
        }
    }
}

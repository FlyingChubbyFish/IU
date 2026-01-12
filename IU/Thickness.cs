using System;
using System.Collections.Generic;
using System.Text;

namespace IU
{
    public struct Thickness
    {
        static Thickness()
        {
            Zero = new Thickness(0);
        }

        public Thickness(double uniformLength)
        {
            Left = uniformLength;
            Top = uniformLength;
            Right = uniformLength;
            Bottom = uniformLength;
        }

        public Thickness(double left, double top, double right, double bottom)
        {
            Left = left;
            Top = top;
            Right = right;
            Bottom = bottom;
        }

        public Thickness(double horizontal, double vertical)
        {
            Left = horizontal;
            Top = vertical;
            Right = horizontal;
            Bottom = vertical;
        }

        public double Left { get; set; }

        public double Top { get; set; }

        public double Right { get; set; }

        public double Bottom { get; set; }

        public double Horizontal => Left + Right;

        public double Vertical => Top + Bottom;

        public static Thickness Zero { get; }

        public bool IsUniform => Left == Top && Top == Right && Right == Bottom;
    }
}

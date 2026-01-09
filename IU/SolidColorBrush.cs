using System;
using System.Collections.Generic;
using System.Text;

namespace IU
{
    public class SolidColorBrush : Brush
    {
        public SolidColorBrush()
        {
            Color = Colors.Black;
        }

        public SolidColorBrush(Color color)
        {
            Color = color;
        }

        public override BrushKind Kind => BrushKind.Solid;

        public Color Color { get; set; }
    }
}

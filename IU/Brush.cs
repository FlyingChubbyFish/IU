using System;
using System.Collections.Generic;
using System.Text;

namespace IU
{
    public abstract class Brush
    {
        public abstract BrushKind Kind { get; }

        public double Opacity { get; init; } = 1.0;

        public Transform? Transform { get; init; }

        public Relativity MappingMode { get; init;  }
    }
}

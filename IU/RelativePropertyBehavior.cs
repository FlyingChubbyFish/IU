using System;
using System.Collections.Generic;
using System.Text;

namespace IU
{
    [Flags]
    public enum RelativePropertyBehavior
    {
        Independent = 0b0,
        Inherited = 0b1,
    }
}

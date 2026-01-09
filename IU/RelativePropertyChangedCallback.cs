using System;
using System.Collections.Generic;
using System.Text;

namespace IU
{
    public delegate void RelativePropertyChangedCallback<T>(
    RelativeObject target,
    T oldValue,
    T newValue,
    RelativePropertyChangeSource source);
}

using System;
using System.Collections.Generic;
using System.Text;

namespace IU
{
    public class Preset
    {
        private readonly Dictionary<RelativeProperty, object?> _values = new();

        public IEnumerable<RelativeProperty> Properties => _values.Keys;

        public Preset Set<T>(RelativeProperty<T> property, T value)
        {
            _values[property] = value;
            return this;
        }

        internal bool TryGetValue(RelativeProperty property, out object? value)
            => _values.TryGetValue(property, out value);

    }
}

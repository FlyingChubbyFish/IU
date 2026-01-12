using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace IU
{
    public abstract class RelativeObject
    {
        private readonly Dictionary<RelativeProperty, object?> _localValues = new();
        private readonly Dictionary<RelativeProperty, object?> _effectiveValues = new();

        private bool TryGetPresetValue(RelativeProperty property, out object? value)
        {
            var preset = _preset;

            if (preset != null && preset.TryGetValue(property, out value))
                return true;

            value = null;
            return false;
        }

        public static readonly RelativeProperty<Preset?> PresetProperty = RelativeProperty<Preset?>.Register(
        new RelativePropertyMetadata<Preset?>(null, RelativePropertyBehavior.Inherited, (obj, oldPreset, newPreset, source) =>
            {
                obj.OnPresetChanged(oldPreset, newPreset, source);
            }));

        public RelativeObject? Parent { get; set; }

        private Preset? _preset; // 非 RelativeProperty

        public Preset? Preset
        {
            get => _preset;
            set
            {
                InvalidatePresetValues(_preset, value);
                _preset = value;
            }
        }

        protected void SetValue<T>(RelativeProperty<T> property, T value)
        {
            var oldValue = GetValue(property);

            _localValues[property] = value;
            _effectiveValues.Remove(property);

            var newValue = GetValue(property);

            if (!Equals(oldValue, newValue))
            {
                property.RaiseChanged(this, oldValue, newValue, RelativePropertyChangeSource.Local);

                NotifyInheritedChange(property, oldValue, newValue);
            }
        }

        protected virtual void OnPresetChanged(Preset? oldPreset, Preset? newPreset, RelativePropertyChangeSource source)
        {
            InvalidatePresetValues(oldPreset, newPreset);
        }

        protected void InvalidatePresetValues(Preset? oldPreset, Preset? newPreset)
        {
            var affected = new HashSet<RelativeProperty>();

            if (oldPreset != null)
                foreach (var p in oldPreset.Properties)
                    affected.Add(p);

            if (newPreset != null)
                foreach (var p in newPreset.Properties)
                    affected.Add(p);

            foreach (var property in affected)
            {
                var oldValue = _effectiveValues.TryGetValue(property, out var ov)
                    ? ov
                    : GetValueDynamic(property, oldPreset);

                _effectiveValues.Remove(property);

                var newValue = GetValueDynamic(property, newPreset);

                if (!Equals(oldValue, newValue))
                {
                    property.RaiseChanged(this, oldValue, newValue, RelativePropertyChangeSource.Local);

                    NotifyInheritedChange(property, oldValue, newValue);
                }
            }
        }


        protected T GetValue<T>(RelativeProperty<T> property)
        {
            if (_effectiveValues.TryGetValue(property, out var cached))
                return (T)cached!;

            T value;

            if (_localValues.TryGetValue(property, out var local))
            {
                value = (T)local!;
            }
            else if (TryGetPresetValue(property, out var presetValue))
            {
                value = (T)presetValue!;
            }
            else if (property.Behavior.HasFlag(RelativePropertyBehavior.Inherited)
                     && Parent != null)
            {
                value = Parent.GetValue(property);
            }
            else
            {
                value = (T)property.DefaultValueObject!;
            }

            _effectiveValues[property] = value!;
            return value;
        }

        // 仅用于内部值比较，不得缓存、不得触发副作用
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private object? GetValueDynamic(RelativeProperty property, Preset? overridePreset = null)
        {
            if (_localValues.TryGetValue(property, out var local))
                return local;

            var preset = overridePreset ?? GetValue(PresetProperty);

            if (preset != null && preset.TryGetValue(property, out var presetValue))
                return presetValue;

            if (property.Behavior.HasFlag(RelativePropertyBehavior.Inherited)
                && Parent != null)
            {
                return Parent.GetValueDynamic(property, overridePreset);
            }

            return property.DefaultValueObject;
        }

        protected virtual IEnumerable<RelativeObject> GetChildren() => Array.Empty<RelativeObject>();

        private void NotifyInheritedChange(RelativeProperty property, object? oldValue, object? newValue)
        {
            if (!property.Behavior.HasFlag(RelativePropertyBehavior.Inherited))
                return;

            foreach (var child in GetChildren())
            {
                if (child._localValues.ContainsKey(property))
                    continue;

                child._effectiveValues.Remove(property);

                property.RaiseChanged(child, oldValue, newValue, RelativePropertyChangeSource.Inherited);

                child.NotifyInheritedChange(property, oldValue, newValue);
            }
        }
    }
}

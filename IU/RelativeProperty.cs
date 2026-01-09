using System;
using System.Collections.Generic;
using System.Text;

namespace IU
{
    public abstract class RelativeProperty
    {
        internal abstract object? DefaultValueObject { get; }
        internal abstract RelativePropertyBehavior Behavior { get; }
        internal abstract void RaiseChanged(
            RelativeObject target,
            object? oldValue,
            object? newValue,
            RelativePropertyChangeSource source);
    }

    public sealed class RelativeProperty<T> : RelativeProperty
    {
        public RelativePropertyMetadata<T> Metadata { get; }

        private RelativeProperty(RelativePropertyMetadata<T> metadata)
        {
            Metadata = metadata;
        }

        public static RelativeProperty<T> Register(
            RelativePropertyMetadata<T> metadata)
        {
            return new RelativeProperty<T>(metadata);
        }

        public static RelativeProperty<T> Register(
            T defaultValue,
            RelativePropertyBehavior behavior = RelativePropertyBehavior.Independent,
            RelativePropertyChangedCallback<T>? propertyChangedCallback = null)
        {
            return new RelativeProperty<T>(new RelativePropertyMetadata<T>(defaultValue, behavior, propertyChangedCallback));
        }

        public static RelativeProperty<T> RegisterAttached(
            T defaultValue,
            Type ownerType,
            RelativePropertyBehavior behavior = RelativePropertyBehavior.Independent,
            RelativePropertyChangedCallback<T>? propertyChangedCallback = null)
        {
            // 这里的 metadata 可以扩展一个 OwnerType 字段，用于标记附加属性归属
            var metadata = new RelativePropertyMetadata<T>(defaultValue, ownerType, behavior, propertyChangedCallback);
            return new RelativeProperty<T>(metadata);
        }

        internal override object? DefaultValueObject => Metadata.DefaultValue;
        internal override RelativePropertyBehavior Behavior => Metadata.Behavior;

        internal override void RaiseChanged(
        RelativeObject target,
        object? oldValue,
        object? newValue,
        RelativePropertyChangeSource source)
        {
            Metadata.PropertyChangedCallback?.Invoke(
                target,
                (T)oldValue!,
                (T)newValue!,
                source);
        }
    }

}

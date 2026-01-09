using System;
using System.Collections.Generic;
using System.Text;

namespace IU
{
    public sealed class RelativePropertyMetadata<T>
    {
        public T DefaultValue { get; }
        public RelativePropertyBehavior Behavior { get; }
        public RelativePropertyChangedCallback<T>? PropertyChangedCallback { get; }

        public Type? OwnerType { get; } 
        public bool IsAttached { get; }

        public RelativePropertyMetadata(
            T defaultValue,
            RelativePropertyBehavior behavior = RelativePropertyBehavior.Independent,
            RelativePropertyChangedCallback<T>? propertyChangedCallback = null)
        {
            DefaultValue = defaultValue;
            Behavior = behavior;
            PropertyChangedCallback = propertyChangedCallback;
        }

        public RelativePropertyMetadata(
            T defaultValue,
            Type? ownerType,
            RelativePropertyBehavior behavior = RelativePropertyBehavior.Independent,
            RelativePropertyChangedCallback<T>? propertyChangedCallback = null)
        {
            DefaultValue = defaultValue;
            Behavior = behavior;
            OwnerType = ownerType;
            PropertyChangedCallback = propertyChangedCallback;
        }

        public RelativePropertyMetadata(
            T defaultValue,
            Type? ownerType,
            bool isAttached = true,
            RelativePropertyBehavior behavior = RelativePropertyBehavior.Independent,
            RelativePropertyChangedCallback<T>? propertyChangedCallback = null)
        {
            DefaultValue = defaultValue;
            Behavior = behavior;
            OwnerType = ownerType;
            IsAttached = isAttached;
            PropertyChangedCallback = propertyChangedCallback;
        }
    }
}

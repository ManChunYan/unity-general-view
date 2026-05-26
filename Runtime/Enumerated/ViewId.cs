using System;
using UnityEngine;

namespace general.view
{
    [Serializable]
    public struct ViewId : IEquatable<ViewId>
    {
        [SerializeField]
        private string value;

        public string Value => value;

        public bool IsEmpty => string.IsNullOrEmpty(value);

        public ViewId(string value)
        {
            this.value = value;
        }

        public bool Equals(ViewId other)
        {
            return string.Equals(value, other.value, StringComparison.Ordinal);
        }

        public override bool Equals(object obj)
        {
            return obj is ViewId other && Equals(other);
        }

        public override int GetHashCode()
        {
            return value == null ? 0 : StringComparer.Ordinal.GetHashCode(value);
        }

        public override string ToString()
        {
            return value ?? string.Empty;
        }

        public static bool operator ==(ViewId left, ViewId right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(ViewId left, ViewId right)
        {
            return !left.Equals(right);
        }

        public static implicit operator ViewId(string value)
        {
            return new ViewId(value);
        }

        public static implicit operator string(ViewId viewId)
        {
            return viewId.Value;
        }
    }
}

using UnityEngine;

namespace CodeBase.Domain.Match3.Models
{
    public struct M3Shape
    {
        public int type;
        public Color color;

        public static bool operator==(M3Shape s1, M3Shape s2) => s1.color.Equals(s2.color);
        public static bool operator !=(M3Shape s1, M3Shape s2) => !(s1 == s2);

        public override bool Equals(object obj) =>
            obj is M3Shape other && color.Equals(other.color) && type.Equals(other.type);

        public override int GetHashCode() => color.GetHashCode() ^ type.GetHashCode();
    }
}
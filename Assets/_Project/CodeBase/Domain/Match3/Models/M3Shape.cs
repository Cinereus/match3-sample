using UnityEngine;

namespace CodeBase.Domain.Match3.Models
{
    public struct M3Shape
    {
        public int type;
        public Color color;

        public static bool operator==(M3Shape s1, M3Shape s2) => s1.color.Equals(s2.color);
        public static bool operator !=(M3Shape s1, M3Shape s2) => !(s1 == s2);
    }
}
using System.Numerics;

namespace Herdsman.Core
{
    /// <summary>An axis-aligned rectangle in world units, such as the field or the pen.</summary>
    public readonly struct Area
    {
        public Vector2 Min { get; }
        public Vector2 Max { get; }

        public Area(Vector2 min, Vector2 max)
        {
            Min = min;
            Max = max;
        }

        /// <summary>True when the point is inside the area or on its edge.</summary>
        public bool Contains(Vector2 point) =>
            point.X >= Min.X && point.X <= Max.X && point.Y >= Min.Y && point.Y <= Max.Y;
    }
}

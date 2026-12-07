using System.Numerics;

namespace Herdsman.Core
{
    /// <summary>The herdsman. Views read him; only <see cref="Level"/> moves him.</summary>
    public sealed class Hero
    {
        public Vector2 Position { get; internal set; }

        /// <summary>Where he is walking to, or null when he has arrived.</summary>
        public Vector2? Destination { get; internal set; }

        public bool IsMoving => Destination.HasValue;

        internal Hero(Vector2 position)
        {
            Position = position;
        }
    }
}

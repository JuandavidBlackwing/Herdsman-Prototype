using System.Numerics;

namespace Herdsman.Core
{
    /// <summary>One animal on the field. Views read it; only <see cref="Level"/> changes it.</summary>
    public sealed class Animal
    {
        public Vector2 Position { get; internal set; }
        public AnimalState State { get; internal set; }

        internal Animal(Vector2 position)
        {
            Position = position;
            State = AnimalState.Idle;
        }
    }
}

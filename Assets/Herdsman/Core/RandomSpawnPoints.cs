using System;
using System.Numerics;

namespace Herdsman.Core
{
    /// <summary>R2: random points inside the field, never inside the pen.</summary>
    public sealed class RandomSpawnPoints : ISpawnPoints
    {
        private readonly Random _random;

        public RandomSpawnPoints(Random random)
        {
            _random = random;
        }

        public Vector2 Next(LevelLayout layout) => throw new NotImplementedException();
    }
}

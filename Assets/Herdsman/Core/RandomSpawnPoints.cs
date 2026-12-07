using System;
using System.Numerics;

namespace Herdsman.Core
{
    /// <summary>R2: random points inside the field, never inside the pen.</summary>
    public sealed class RandomSpawnPoints : ISpawnPoints
    {
        // A pen that covers almost the whole field would make this search slow or endless: fail loudly instead
        private const int MaxAttempts = 1000;

        private readonly Random _random;

        public RandomSpawnPoints(Random random)
        {
            _random = random;
        }

        public Vector2 Next(LevelLayout layout)
        {
            var field = layout.Field;
            for (var attempt = 0; attempt < MaxAttempts; attempt++)
            {
                var point = new Vector2(
                    Lerp(field.Min.X, field.Max.X, (float)_random.NextDouble()),
                    Lerp(field.Min.Y, field.Max.Y, (float)_random.NextDouble()));

                if (!layout.Pen.Contains(point))
                    return point;
            }

            throw new InvalidOperationException("No spawn point found outside the pen: it covers too much of the field");
        }

        private static float Lerp(float from, float to, float t) => from + (to - from) * t;
    }
}

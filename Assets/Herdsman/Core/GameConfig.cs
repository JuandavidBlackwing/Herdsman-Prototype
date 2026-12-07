using System;

namespace Herdsman.Core
{
    /// <summary>
    /// The tunable values of a level (CLAUDE.md, Game rules). Immutable: a level reads it, never changes it.
    /// </summary>
    public sealed class GameConfig
    {
        /// <summary>N: the most animals that can follow the hero at once.</summary>
        public int MaxFollowers { get; }

        /// <summary>S: points per animal delivered to the pen.</summary>
        public int PointsPerAnimal { get; }

        /// <summary>T: how long a level lasts, in seconds.</summary>
        public float LevelDurationSeconds { get; }

        /// <summary>R: distance at which an idle animal notices the hero, in world units.</summary>
        public float RecruitRadius { get; }

        /// <summary>Hero walking speed, in world units per second.</summary>
        public float HeroSpeed { get; }

        /// <summary>Follower walking speed, in world units per second.</summary>
        public float FollowerSpeed { get; }

        public GameConfig(
            int maxFollowers,
            int pointsPerAnimal,
            float levelDurationSeconds,
            float recruitRadius,
            float heroSpeed,
            float followerSpeed)
        {
            MaxFollowers = RequireAtLeast(maxFollowers, 1, nameof(maxFollowers));
            PointsPerAnimal = RequireAtLeast(pointsPerAnimal, 1, nameof(pointsPerAnimal));
            LevelDurationSeconds = RequirePositive(levelDurationSeconds, nameof(levelDurationSeconds));
            RecruitRadius = RequirePositive(recruitRadius, nameof(recruitRadius));
            HeroSpeed = RequirePositive(heroSpeed, nameof(heroSpeed));
            FollowerSpeed = RequirePositive(followerSpeed, nameof(followerSpeed));
        }

        /// <summary>
        /// The brief's defaults: N = 5, S = 1, T = 30 s. Radius and speeds are starting points to tune.
        /// </summary>
        public static GameConfig Default => new GameConfig(
            maxFollowers: 5,
            pointsPerAnimal: 1,
            levelDurationSeconds: 30f,
            recruitRadius: 1.5f,
            heroSpeed: 4f,
            followerSpeed: 4.5f);

        private static int RequireAtLeast(int value, int min, string name)
        {
            if (value < min)
                throw new ArgumentOutOfRangeException(name, value, $"must be at least {min}");
            return value;
        }

        private static float RequirePositive(float value, string name)
        {
            // Written so NaN fails too: every comparison with NaN is false
            if (!(value > 0f) || float.IsInfinity(value))
                throw new ArgumentOutOfRangeException(name, value, "must be a positive, finite number");
            return value;
        }
    }
}

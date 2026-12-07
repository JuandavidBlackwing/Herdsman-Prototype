using System.Numerics;
using Herdsman.Core;

namespace Herdsman.Core.Tests
{
    /// <summary>
    /// A level for tests. The field is 20 x 12 around the origin, the pen sits on its right side, the hero
    /// starts in the middle, and the animals go exactly where the test says.
    /// </summary>
    public static class TestLevels
    {
        public static readonly Area Field = new Area(new Vector2(-10f, -6f), new Vector2(10f, 6f));
        public static readonly Area Pen = new Area(new Vector2(6f, -2f), new Vector2(9f, 2f));
        public static readonly Vector2 HeroStart = Vector2.Zero;
        public static readonly Vector2 InsidePen = new Vector2(7.5f, 0f);

        /// <summary>Within the default recruit radius (1.5) of the hero's start.</summary>
        public static readonly Vector2 NextToHero = new Vector2(1f, 0f);

        /// <summary>On the field, well out of the default recruit radius and off the path to the pen.</summary>
        public static readonly Vector2 FarAway = new Vector2(-8f, 5f);

        public static Level Create(GameConfig config = null, params Vector2[] animals)
        {
            var layout = new LevelLayout(Field, Pen, HeroStart, animals.Length);
            return new Level(config ?? GameConfig.Default, layout, new ScriptedSpawnPoints(animals));
        }

        public static GameConfig Config(int maxFollowers = 5, int pointsPerAnimal = 1, float levelDuration = 30f)
        {
            var d = GameConfig.Default;
            return new GameConfig(maxFollowers, pointsPerAnimal, levelDuration, d.RecruitRadius, d.HeroSpeed,
                d.FollowerSpeed);
        }

        /// <summary>Ticks the level in small steps, like frames.</summary>
        public static void Run(this Level level, float seconds, float step = 1f / 30f)
        {
            for (var t = 0f; t < seconds; t += step)
                level.Tick(step);
        }
    }
}

using System;
using System.Linq;
using Herdsman.Core;
using NUnit.Framework;

namespace Herdsman.Core.Tests
{
    /// <summary>R1, R2: animals appear inside the field, never in the pen, and wait.</summary>
    public class SpawnTests
    {
        [Test]
        public void RandomSpawnPoints_AreInsideTheFieldAndOutsideThePen([Range(0, 19)] int seed)
        {
            var layout = new LevelLayout(TestLevels.Field, TestLevels.Pen, TestLevels.HeroStart, animalCount: 50);
            var spawnPoints = new RandomSpawnPoints(new Random(seed));

            for (var i = 0; i < 50; i++)
            {
                var point = spawnPoints.Next(layout);
                Assert.That(TestLevels.Field.Contains(point), Is.True, $"outside the field: {point}");
                Assert.That(TestLevels.Pen.Contains(point), Is.False, $"inside the pen: {point}");
            }
        }

        [Test]
        public void RandomSpawnPoints_WithTheSameSeed_AreTheSame()
        {
            var layout = new LevelLayout(TestLevels.Field, TestLevels.Pen, TestLevels.HeroStart, animalCount: 5);
            var first = new RandomSpawnPoints(new Random(7));
            var second = new RandomSpawnPoints(new Random(7));

            for (var i = 0; i < 5; i++)
                Assert.That(second.Next(layout), Is.EqualTo(first.Next(layout)));
        }

        [Test]
        public void NewLevel_SpawnsTheLayoutsAnimals_AtTheirSpawnPoints()
        {
            var level = TestLevels.Create(null, TestLevels.NextToHero, TestLevels.FarAway);

            Assert.That(level.Animals.Select(a => a.Position),
                Is.EqualTo(new[] { TestLevels.NextToHero, TestLevels.FarAway }));
        }

        [Test]
        public void NewLevel_AnimalsWaitIdle()
        {
            var level = TestLevels.Create(null, TestLevels.FarAway, TestLevels.FarAway);

            Assert.That(level.Animals.Select(a => a.State), Is.All.EqualTo(AnimalState.Idle));
        }

        [Test]
        public void IdleAnimals_DoNotMove()
        {
            var level = TestLevels.Create(null, TestLevels.FarAway);

            level.Run(seconds: 2f);

            Assert.That(level.Animals[0].Position, Is.EqualTo(TestLevels.FarAway));
        }
    }
}

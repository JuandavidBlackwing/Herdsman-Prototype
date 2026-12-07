using System.Linq;
using Herdsman.Core;
using NUnit.Framework;

namespace Herdsman.Core.Tests
{
    /// <summary>R8: restart gives a fresh level.</summary>
    public class RestartTests
    {
        private Level PlayedToTheEnd()
        {
            var level = TestLevels.Create(TestLevels.Config(levelDuration: 5f),
                TestLevels.NextToHero, TestLevels.FarAway);
            level.Tick(0.1f);
            level.MoveHeroTo(TestLevels.InsidePen);
            level.Run(seconds: 6f);
            Assume.That(level.Score, Is.GreaterThan(0));
            Assume.That(level.IsOver, Is.True);
            return level;
        }

        [Test]
        public void Restart_ResetsScoreAndClock()
        {
            var level = PlayedToTheEnd();

            level.Restart();

            Assert.That(level.Score, Is.EqualTo(0));
            Assert.That(level.TimeLeft, Is.EqualTo(5f));
            Assert.That(level.IsOver, Is.False);
        }

        [Test]
        public void Restart_PutsTheHeroBackAtTheStart()
        {
            var level = PlayedToTheEnd();

            level.Restart();

            Assert.That(level.Hero.Position, Is.EqualTo(TestLevels.HeroStart));
            Assert.That(level.Hero.IsMoving, Is.False);
            Assert.That(level.FollowerCount, Is.EqualTo(0));
        }

        [Test]
        public void Restart_SpawnsAFullSetOfIdleAnimals()
        {
            var level = PlayedToTheEnd();

            level.Restart();

            Assert.That(level.Animals, Has.Count.EqualTo(2));
            Assert.That(level.Animals.Select(a => a.State), Is.All.EqualTo(AnimalState.Idle));
        }

        [Test]
        public void Restart_ThenPlay_Works()
        {
            var level = PlayedToTheEnd();
            level.Restart();

            level.Tick(0.1f);

            Assert.That(level.FollowerCount, Is.EqualTo(1));
        }
    }
}

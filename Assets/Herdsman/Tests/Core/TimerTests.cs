using System.Numerics;
using NUnit.Framework;

namespace Herdsman.Core.Tests
{
    /// <summary>R7: a countdown of T seconds; at zero, play stops.</summary>
    public class TimerTests
    {
        [Test]
        public void NewLevel_HasTheWholeDuration()
        {
            var level = TestLevels.Create(TestLevels.Config(levelDuration: 30f));

            Assert.That(level.TimeLeft, Is.EqualTo(30f));
            Assert.That(level.IsOver, Is.False);
        }

        [Test]
        public void Tick_CountsDown()
        {
            var level = TestLevels.Create(TestLevels.Config(levelDuration: 30f));

            level.Tick(1.5f);

            Assert.That(level.TimeLeft, Is.EqualTo(28.5f).Within(1e-4f));
            Assert.That(level.IsOver, Is.False);
        }

        [Test]
        public void WhenTimeRunsOut_TheLevelIsOver_AndTimeStaysAtZero()
        {
            var level = TestLevels.Create(TestLevels.Config(levelDuration: 2f));

            level.Tick(2.5f);

            Assert.That(level.IsOver, Is.True);
            Assert.That(level.TimeLeft, Is.EqualTo(0f));
        }

        [Test]
        public void AfterTheEnd_TheHeroIgnoresInput()
        {
            var level = TestLevels.Create(TestLevels.Config(levelDuration: 1f));
            level.Tick(1f);

            level.MoveHeroTo(new Vector2(-8f, 0f));
            level.Run(seconds: 1f);

            Assert.That(level.Hero.Position, Is.EqualTo(TestLevels.HeroStart));
            Assert.That(level.Hero.IsMoving, Is.False);
        }

        [Test]
        public void AfterTheEnd_NothingMoves()
        {
            var level = TestLevels.Create(TestLevels.Config(levelDuration: 0.5f), TestLevels.NextToHero);
            level.MoveHeroTo(new Vector2(-8f, 0f));
            level.Tick(0.5f);   // one tick: frames of 1/30 s don't add up to exactly 0.5 in floating point
            Assume.That(level.IsOver, Is.True);
            var heroAtTheEnd = level.Hero.Position;
            var animalAtTheEnd = level.Animals[0].Position;

            level.Run(seconds: 1f);

            Assert.That(level.Hero.Position, Is.EqualTo(heroAtTheEnd));
            Assert.That(level.Animals[0].Position, Is.EqualTo(animalAtTheEnd));
        }

        [Test]
        public void FollowersNotDelivered_ScoreNothing()
        {
            var level = TestLevels.Create(TestLevels.Config(levelDuration: 1f), TestLevels.NextToHero);

            level.Run(seconds: 2f);

            Assert.That(level.Score, Is.EqualTo(0));
        }
    }
}

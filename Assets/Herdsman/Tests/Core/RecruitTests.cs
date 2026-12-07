using System.Linq;
using System.Numerics;
using Herdsman.Core;
using NUnit.Framework;

namespace Herdsman.Core.Tests
{
    /// <summary>R4, R5: idle animals near the hero follow him, up to N.</summary>
    public class RecruitTests
    {
        [Test]
        public void IdleAnimal_WithinRadius_StartsFollowing()
        {
            var level = TestLevels.Create(null, TestLevels.NextToHero);

            level.Tick(0.1f);

            Assert.That(level.Animals[0].State, Is.EqualTo(AnimalState.Following));
            Assert.That(level.FollowerCount, Is.EqualTo(1));
        }

        [Test]
        public void IdleAnimal_OutOfRadius_StaysIdle()
        {
            var level = TestLevels.Create(null, TestLevels.FarAway);

            level.Tick(0.1f);

            Assert.That(level.Animals[0].State, Is.EqualTo(AnimalState.Idle));
            Assert.That(level.FollowerCount, Is.EqualTo(0));
        }

        [Test]
        public void HeroWalkingUpToAnAnimal_RecruitsIt()
        {
            var level = TestLevels.Create(null, new Vector2(-5f, 0f));

            level.MoveHeroTo(new Vector2(-4f, 0f));
            level.Run(seconds: 2f);

            Assert.That(level.Animals[0].State, Is.EqualTo(AnimalState.Following));
        }

        [Test]
        public void Followers_WalkAfterTheHero()
        {
            var level = TestLevels.Create(null, TestLevels.NextToHero);
            level.Tick(0.1f);

            level.MoveHeroTo(new Vector2(-8f, 0f));
            level.Run(seconds: 3f);

            Assert.That(level.Animals[0].Position.X, Is.LessThan(-4f), "the follower stayed behind");
        }

        [Test]
        public void WithNFollowers_MoreAnimalsInRadius_StayIdle()
        {
            var config = TestLevels.Config(maxFollowers: 2);
            var level = TestLevels.Create(config,
                new Vector2(1f, 0f), new Vector2(0f, 1f), new Vector2(-1f, 0f));

            level.Tick(0.1f);

            Assert.That(level.FollowerCount, Is.EqualTo(2));
            Assert.That(level.Animals.Count(a => a.State == AnimalState.Idle), Is.EqualTo(1));
        }

        [Test]
        public void WithNFollowers_AnAnimalReachedLater_StaysIdle()
        {
            var config = TestLevels.Config(maxFollowers: 1);
            var level = TestLevels.Create(config, TestLevels.NextToHero, new Vector2(-5f, 0f));
            level.Tick(0.1f);

            level.MoveHeroTo(new Vector2(-5f, 0f));
            level.Run(seconds: 3f);

            Assert.That(level.Animals[1].State, Is.EqualTo(AnimalState.Idle));
            Assert.That(level.FollowerCount, Is.EqualTo(1));
        }
    }
}

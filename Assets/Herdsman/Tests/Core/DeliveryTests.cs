using System.Numerics;
using Herdsman.Core;
using NUnit.Framework;

namespace Herdsman.Core.Tests
{
    /// <summary>R6: entering the pen delivers the whole group for S points each.</summary>
    public class DeliveryTests
    {
        [Test]
        public void HeroEntersThePen_FollowersAreRemoved_AndScoreSPointsEach()
        {
            var config = TestLevels.Config(pointsPerAnimal: 3);
            var level = TestLevels.Create(config,
                TestLevels.NextToHero, new Vector2(0f, 1f), TestLevels.FarAway);
            level.Tick(0.1f);

            level.MoveHeroTo(TestLevels.InsidePen);
            level.Run(seconds: 4f);

            Assert.That(level.Score, Is.EqualTo(6));
            Assert.That(level.FollowerCount, Is.EqualTo(0));
            Assert.That(level.Animals, Has.Count.EqualTo(1), "only the far animal should be left");
            Assert.That(level.Animals[0].Position, Is.EqualTo(TestLevels.FarAway));
        }

        [Test]
        public void HeroEntersThePen_WithNoFollowers_ScoresNothing()
        {
            var level = TestLevels.Create(null, TestLevels.FarAway);

            level.MoveHeroTo(TestLevels.InsidePen);
            level.Run(seconds: 4f);

            Assert.That(level.Score, Is.EqualTo(0));
            Assert.That(level.Animals, Has.Count.EqualTo(1));
        }

        [Test]
        public void AfterDelivery_RecruitingStartsAgain()
        {
            var config = TestLevels.Config(maxFollowers: 1);
            var nearThePen = new Vector2(4f, 4f);
            var level = TestLevels.Create(config, TestLevels.NextToHero, nearThePen);
            level.Tick(0.1f);

            level.MoveHeroTo(TestLevels.InsidePen);
            level.Run(seconds: 4f);
            level.MoveHeroTo(nearThePen);
            level.Run(seconds: 4f);

            Assert.That(level.Animals, Has.Count.EqualTo(1));
            Assert.That(level.Animals[0].State, Is.EqualTo(AnimalState.Following));
        }
    }
}

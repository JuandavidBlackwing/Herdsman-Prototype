using System;
using Herdsman.Core;
using NUnit.Framework;

namespace Herdsman.Core.Tests
{
    public class GameConfigTests
    {
        [Test]
        public void Default_MatchesTheBrief()
        {
            var config = GameConfig.Default;

            Assert.That(config.MaxFollowers, Is.EqualTo(5), "N");
            Assert.That(config.PointsPerAnimal, Is.EqualTo(1), "S");
            Assert.That(config.LevelDurationSeconds, Is.EqualTo(30f), "T");
        }

        [Test]
        public void Default_HasPositiveRadiusAndSpeeds()
        {
            var config = GameConfig.Default;

            Assert.That(config.RecruitRadius, Is.GreaterThan(0f));
            Assert.That(config.HeroSpeed, Is.GreaterThan(0f));
            Assert.That(config.FollowerSpeed, Is.GreaterThan(0f));
        }

        [TestCase(0, 1, 30f, 1f, 1f, 1f, "maxFollowers")]
        [TestCase(5, 0, 30f, 1f, 1f, 1f, "pointsPerAnimal")]
        [TestCase(5, 1, 0f, 1f, 1f, 1f, "levelDurationSeconds")]
        [TestCase(5, 1, 30f, -1f, 1f, 1f, "recruitRadius")]
        [TestCase(5, 1, 30f, 1f, float.NaN, 1f, "heroSpeed")]
        [TestCase(5, 1, 30f, 1f, 1f, float.PositiveInfinity, "followerSpeed")]
        public void Constructor_RejectsInvalidValues(
            int maxFollowers, int points, float duration, float radius, float heroSpeed, float followerSpeed,
            string expectedParameter)
        {
            var error = Assert.Throws<ArgumentOutOfRangeException>(
                () => new GameConfig(maxFollowers, points, duration, radius, heroSpeed, followerSpeed));

            Assert.That(error.ParamName, Is.EqualTo(expectedParameter));
        }
    }
}

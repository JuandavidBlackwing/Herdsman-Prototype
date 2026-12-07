using System.Numerics;
using NUnit.Framework;

namespace Herdsman.Core.Tests
{
    /// <summary>R3: a click sets the hero's destination, and a new click replaces it.</summary>
    public class HeroMovementTests
    {
        private const float Tolerance = 1e-4f;

        [Test]
        public void NewLevel_HeroStandsAtTheStart()
        {
            var level = TestLevels.Create();

            Assert.That(level.Hero.Position, Is.EqualTo(TestLevels.HeroStart));
            Assert.That(level.Hero.IsMoving, Is.False);
        }

        [Test]
        public void MoveHeroTo_WalksTowardTheDestination_AtHeroSpeed()
        {
            var level = TestLevels.Create();   // hero speed 4

            level.MoveHeroTo(new Vector2(-8f, 0f));
            level.Tick(0.5f);

            AssertNear(level.Hero.Position, new Vector2(-2f, 0f));
            Assert.That(level.Hero.IsMoving, Is.True);
        }

        [Test]
        public void MoveHeroTo_StopsExactlyOnTheDestination()
        {
            var level = TestLevels.Create();

            level.MoveHeroTo(new Vector2(1f, 1f));
            level.Tick(5f);

            AssertNear(level.Hero.Position, new Vector2(1f, 1f));
            Assert.That(level.Hero.IsMoving, Is.False);
        }

        [Test]
        public void MoveHeroTo_WhileWalking_ReplacesTheDestinationAtOnce()
        {
            var level = TestLevels.Create();

            level.MoveHeroTo(new Vector2(-8f, 0f));
            level.Tick(0.25f);                      // at (-1, 0)
            level.MoveHeroTo(new Vector2(-1f, 4f));
            level.Tick(0.25f);                      // straight up toward the new destination

            AssertNear(level.Hero.Position, new Vector2(-1f, 1f));
        }

        private static void AssertNear(Vector2 actual, Vector2 expected) =>
            Assert.That(Vector2.Distance(actual, expected), Is.LessThan(Tolerance),
                $"expected {expected}, was {actual}");
    }
}

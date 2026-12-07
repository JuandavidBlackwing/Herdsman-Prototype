using System.Numerics;
using Herdsman.Core;
using NUnit.Framework;

namespace Herdsman.Core.Tests
{
    public class AreaTests
    {
        private static readonly Area Square = new Area(new Vector2(0f, 0f), new Vector2(2f, 2f));

        [Test]
        public void Contains_PointInside() => Assert.That(Square.Contains(new Vector2(1f, 1f)), Is.True);

        [Test]
        public void Contains_PointOnTheEdge() => Assert.That(Square.Contains(new Vector2(2f, 0f)), Is.True);

        [TestCase(-0.1f, 1f)]
        [TestCase(2.1f, 1f)]
        [TestCase(1f, -0.1f)]
        [TestCase(1f, 2.1f)]
        public void Contains_PointOutside(float x, float y) =>
            Assert.That(Square.Contains(new Vector2(x, y)), Is.False);
    }
}

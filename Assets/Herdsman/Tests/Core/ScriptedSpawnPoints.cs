using System.Collections.Generic;
using System.Numerics;
using Herdsman.Core;

namespace Herdsman.Core.Tests
{
    /// <summary>Spawn points chosen by the test, handed out in order and repeated from the start when used up.</summary>
    public sealed class ScriptedSpawnPoints : ISpawnPoints
    {
        private readonly IReadOnlyList<Vector2> _points;
        private int _next;

        public ScriptedSpawnPoints(params Vector2[] points)
        {
            _points = points;
        }

        public Vector2 Next(LevelLayout layout) => _points[_next++ % _points.Count];
    }
}

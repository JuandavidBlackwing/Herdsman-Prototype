using System;
using System.Collections.Generic;
using System.Numerics;

namespace Herdsman.Core
{
    /// <summary>
    /// One level of the game (D7): owns the hero, the animals, the score and the clock, and advances them in
    /// a fixed order on every <see cref="Tick"/>. Views read its state; input reaches it as commands.
    /// </summary>
    public sealed class Level
    {
        private readonly GameConfig _config;
        private readonly LevelLayout _layout;
        private readonly ISpawnPoints _spawnPoints;

        public Hero Hero { get; }
        public IReadOnlyList<Animal> Animals => throw new NotImplementedException();
        public int Score => throw new NotImplementedException();
        public int FollowerCount => throw new NotImplementedException();
        public float TimeLeft => throw new NotImplementedException();
        public bool IsOver => throw new NotImplementedException();

        public Level(GameConfig config, LevelLayout layout, ISpawnPoints spawnPoints)
        {
            _config = config;
            _layout = layout;
            _spawnPoints = spawnPoints;
            Hero = new Hero(layout.HeroStart);
        }

        /// <summary>R3: walk to this point, replacing any destination he had.</summary>
        public void MoveHeroTo(Vector2 destination) => throw new NotImplementedException();

        /// <summary>Advances the level by <paramref name="deltaTime"/> seconds.</summary>
        public void Tick(float deltaTime) => throw new NotImplementedException();

        /// <summary>R8: starts the level again from scratch.</summary>
        public void Restart() => throw new NotImplementedException();
    }
}

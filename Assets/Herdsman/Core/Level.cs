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
        // How close a follower walks up to the hero before it stops. How followers arrange themselves is
        // still an open question (CLAUDE.md): this is the simplest rule that keeps them off the hero.
        private const float FollowGap = 0.75f;

        private readonly GameConfig _config;
        private readonly LevelLayout _layout;
        private readonly ISpawnPoints _spawnPoints;
        private readonly List<Animal> _animals = new List<Animal>();

        public Hero Hero { get; }
        public IReadOnlyList<Animal> Animals => _animals;
        public int Score { get; private set; }
        public float TimeLeft { get; private set; }
        public bool IsOver { get; private set; }

        public int FollowerCount
        {
            get
            {
                var count = 0;
                foreach (var animal in _animals)
                {
                    if (animal.State == AnimalState.Following)
                        count++;
                }
                return count;
            }
        }

        public Level(GameConfig config, LevelLayout layout, ISpawnPoints spawnPoints)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _layout = layout ?? throw new ArgumentNullException(nameof(layout));
            _spawnPoints = spawnPoints ?? throw new ArgumentNullException(nameof(spawnPoints));
            Hero = new Hero(layout.HeroStart);
            Start();
        }

        /// <summary>R3: walk to this point, replacing any destination he had. Ignored once the level is over.</summary>
        public void MoveHeroTo(Vector2 destination)
        {
            if (IsOver)
                return;

            Hero.Destination = destination == Hero.Position ? (Vector2?)null : destination;
        }

        /// <summary>
        /// Advances the level by <paramref name="deltaTime"/> seconds, always in this order: the hero walks,
        /// followers walk after him, nearby animals join, the pen takes the group, then the clock runs.
        /// </summary>
        public void Tick(float deltaTime)
        {
            if (IsOver || deltaTime <= 0f)
                return;

            MoveHero(deltaTime);
            MoveFollowers(deltaTime);
            Recruit();
            Deliver();
            CountDown(deltaTime);
        }

        /// <summary>R8: starts the level again from scratch.</summary>
        public void Restart() => Start();

        private void Start()
        {
            Score = 0;
            TimeLeft = _config.LevelDurationSeconds;
            IsOver = false;
            Hero.Position = _layout.HeroStart;
            Hero.Destination = null;

            _animals.Clear();
            for (var i = 0; i < _layout.AnimalCount; i++)
                _animals.Add(new Animal(_spawnPoints.Next(_layout)));
        }

        // R3
        private void MoveHero(float deltaTime)
        {
            if (Hero.Destination is Vector2 destination)
            {
                Hero.Position = StepTowards(Hero.Position, destination, _config.HeroSpeed * deltaTime,
                    stopShort: 0f, out var arrived);
                if (arrived)
                    Hero.Destination = null;
            }
        }

        // R4: followers walk after the hero
        private void MoveFollowers(float deltaTime)
        {
            var step = _config.FollowerSpeed * deltaTime;
            foreach (var animal in _animals)
            {
                if (animal.State == AnimalState.Following)
                    animal.Position = StepTowards(animal.Position, Hero.Position, step, FollowGap, out _);
            }
        }

        // R4, R5
        private void Recruit()
        {
            var followers = FollowerCount;
            foreach (var animal in _animals)
            {
                if (followers >= _config.MaxFollowers)
                    return;

                if (animal.State == AnimalState.Idle &&
                    Vector2.Distance(animal.Position, Hero.Position) <= _config.RecruitRadius)
                {
                    animal.State = AnimalState.Following;
                    followers++;
                }
            }
        }

        // R6
        private void Deliver()
        {
            if (!_layout.Pen.Contains(Hero.Position))
                return;

            var delivered = _animals.RemoveAll(a => a.State == AnimalState.Following);
            Score += delivered * _config.PointsPerAnimal;
        }

        // R7. Runs after Deliver, so a delivery in the frame time runs out still counts. That same-frame
        // tie is an open question in CLAUDE.md: moving this call first would make it not count.
        private void CountDown(float deltaTime)
        {
            TimeLeft = Math.Max(0f, TimeLeft - deltaTime);
            if (TimeLeft > 0f)
                return;

            IsOver = true;
            Hero.Destination = null;
        }

        /// <summary>
        /// Moves <paramref name="from"/> up to <paramref name="maxStep"/> towards <paramref name="to"/>, stopping
        /// <paramref name="stopShort"/> away from it. <paramref name="arrived"/> is true once it is there.
        /// </summary>
        private static Vector2 StepTowards(Vector2 from, Vector2 to, float maxStep, float stopShort, out bool arrived)
        {
            var offset = to - from;
            var distance = offset.Length();
            var remaining = distance - stopShort;

            if (remaining <= maxStep)
            {
                arrived = true;
                return remaining <= 0f ? from : from + offset / distance * remaining;
            }

            arrived = false;
            return from + offset / distance * maxStep;
        }
    }
}

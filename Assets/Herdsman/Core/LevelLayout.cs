using System.Numerics;

namespace Herdsman.Core
{
    /// <summary>Where things are in a level: the field, the pen, the hero's start and how many animals spawn.</summary>
    public sealed class LevelLayout
    {
        /// <summary>R1: where animals spawn.</summary>
        public Area Field { get; }

        /// <summary>R1, R6: entering it delivers the group.</summary>
        public Area Pen { get; }

        public Vector2 HeroStart { get; }

        public int AnimalCount { get; }

        public LevelLayout(Area field, Area pen, Vector2 heroStart, int animalCount)
        {
            Field = field;
            Pen = pen;
            HeroStart = heroStart;
            AnimalCount = animalCount;
        }
    }
}

using System.Numerics;

namespace Herdsman.Core
{
    /// <summary>Picks where each animal appears (R2). Random in the game, scripted in tests.</summary>
    public interface ISpawnPoints
    {
        Vector2 Next(LevelLayout layout);
    }
}

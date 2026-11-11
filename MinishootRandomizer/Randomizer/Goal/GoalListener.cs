using System.Collections.Generic;

namespace MinishootRandomizer;

public class GoalListener
{
    private static readonly Dictionary<string, Goals> _goalBossIdentifiers = new()
    {
        { "Dungeon5 167 Boss4 T3 S3", Goals.Dungeon5 },
        { "Snow 003 BossTrueLast T3 S3", Goals.Snow }
    };

    private readonly IRandomizerEngine _randomizerEngine;

    public GoalListener(IRandomizerEngine randomizerEngine)
    {
        _randomizerEngine = randomizerEngine;
    }

    public void OnItemCollected(Item item)
    {
        if (!_randomizerEngine.IsRandomized())
        {
            return;
        }

        CompletionGoals completionGoals = _randomizerEngine.GetSetting<CompletionGoals>();
        if (item.Identifier == Item.GoldenCrystalHeart && completionGoals.Goal == Goals.SpiritTower)
        {
            WorldState.Set(Item.GoldenCrystalHeart, true);
            _randomizerEngine.CompleteGoal(Goals.SpiritTower);
        }
    }

    public void OnBossBeaten(string bossIdentifier)
    {
        if (!_randomizerEngine.IsRandomized())
        {
            return;
        }

        if (_goalBossIdentifiers.TryGetValue(bossIdentifier, out Goals goal))
        {
            _randomizerEngine.CompleteGoal(goal);
        }
    }
}

using System;

namespace MinishootRandomizer;

public class WorldStateProgressionStorage : IProgressionStorage
{
    private IItemCounter _itemCounter;

    public WorldStateProgressionStorage(IItemCounter itemCounter)
    {
        _itemCounter = itemCounter;
    }

    public bool IsLocationChecked(Location location)
    {
        return WorldState.Get(location.Identifier);
    }

    public void SetLocationChecked(Location location, bool isChecked = true)
    {
        WorldState.Set(location.Identifier, isChecked);
        if (isChecked)
        {
            _itemCounter.Increment();
        }
    }

    public bool IsGoalCompleted(Goals goal)
    {
        return goal switch
        {
            Goals.Dungeon5 => WorldState.Get("Dungeon5 167 Boss4 T3 S3"),
            Goals.Snow => WorldState.Get("Snow 003 BossTrueLast T3 S3"),
            Goals.SpiritTower => WorldState.Get(Item.GoldenCrystalHeart),
            _ => throw new NotImplementedException($"Goal {goal} is not supported by WorldStateProgressionStorage!")
        };
    }

    public int GetLocationCheckedCount()
    {
        return _itemCounter.GetCount();
    }

    public bool IsEventCompleted(Event eventToCheck)
    {
        string eventName = eventToCheck.Identifier;
        return eventName switch
        {
            // @TODO: replace with proper WorldState values
            "Abyss Tower cleared" => WorldState.Get("Dungeon5 167 Boss4 T3 S3"),
            "Beach boss beaten" => WorldState.Get("Dungeon5 167 Boss4 T3 S3"),
            "Crystal Grove Temple boss beaten" => WorldState.Get("Dungeon5 167 Boss4 T3 S3"),
            "Crystal Grove Tower cleared" => WorldState.Get("Dungeon5 167 Boss4 T3 S3"),
            "Desert boss beaten" => WorldState.Get("Dungeon5 167 Boss4 T3 S3"),
            "Desert Temple boss beaten" => WorldState.Get("Dungeon5 167 Boss4 T3 S3"),
            "Dungeon 5 dark spirits beaten" => WorldState.Get("Dungeon5 167 Boss4 T3 S3"),
            "Forest boss beaten" => WorldState.Get("Dungeon5 167 Boss4 T3 S3"),
            "Sewers boss beaten" => WorldState.Get("Dungeon5 167 Boss4 T3 S3"),
            "Sunken Temple boss beaten" => WorldState.Get("Dungeon5 167 Boss4 T3 S3"),
            "Swamp Tower cleared" => WorldState.Get("Dungeon5 167 Boss4 T3 S3"),
            _ => throw new ArgumentException($"Unknown {eventName} event to check completion!")
        };
    }
}

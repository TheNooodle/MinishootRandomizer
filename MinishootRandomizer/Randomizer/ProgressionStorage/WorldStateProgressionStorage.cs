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
        return WorldState.Get(eventToCheck.Identifier);
    }

    public void MemorizeEvent(Event eventToMemorize)
    {
        WorldState.Set($"KnownEvent {eventToMemorize.Identifier}", true);
    }

    public bool IsEventKnown(Event eventToCheck)
    {
        return WorldState.Get($"KnownEvent {eventToCheck.Identifier}");
    }
}

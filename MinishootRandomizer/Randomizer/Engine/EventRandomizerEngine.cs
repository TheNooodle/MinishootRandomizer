using System.Collections.Generic;

namespace MinishootRandomizer;

public class EventRandomizerEngine : IRandomizerEngine
{
    private readonly IRandomizerEngine _innerEngine;

    public delegate void GoalCompletedHandler(Goals goal);
    public event GoalCompletedHandler GoalCompleted;

    public delegate void EventMemorizedHandler(Event bounty);
    public event EventMemorizedHandler EventMemorized;

    public EventRandomizerEngine(IRandomizerEngine innerEngine)
    {
        _innerEngine = innerEngine;
    }

    public T GetSetting<T>() where T : ISetting
    {
        return _innerEngine.GetSetting<T>();
    }

    public List<LocationPool> GetLocationPools()
    {
        return _innerEngine.GetLocationPools();
    }

    public List<ISetting> GetSettings()
    {
        return _innerEngine.GetSettings();
    }

    public List<Location> GetRandomizedLocations()
    {
        return _innerEngine.GetRandomizedLocations();
    }

    public Item PeekLocation(Location location)
    {
        return _innerEngine.PeekLocation(location);
    }

    public Item CheckLocation(Location location)
    {
        return _innerEngine.CheckLocation(location);
    }

    public bool IsLocationChecked(Location location)
    {
        return _innerEngine.IsLocationChecked(location);
    }

    public void CompleteGoal(Goals goal)
    {
        _innerEngine.CompleteGoal(goal);
        GoalCompleted?.Invoke(goal);
    }

    public bool IsGoalCompleted(Goals goal)
    {
        return _innerEngine.IsGoalCompleted(goal);
    }

    public Event GetBounty(Merchants merchant)
    {
        return _innerEngine.GetBounty(merchant);
    }

    public bool IsEventCompleted(Event eventToCheck)
    {
        return _innerEngine.IsEventCompleted(eventToCheck);
    }

    public void MemorizeEvent(Event bounty)
    {
        _innerEngine.MemorizeEvent(bounty);
        EventMemorized?.Invoke(bounty);
    }

    public bool IsEventKnown(Event bounty)
    {
        return _innerEngine.IsEventKnown(bounty);
    }

    public bool IsRandomized()
    {
        return _innerEngine.IsRandomized();
    }

    public void SetContext(RandomizerContext context)
    {
        _innerEngine.SetContext(context);
    }

    public void Initialize()
    {
        _innerEngine.Initialize();
    }

    public void Dispose()
    {
        _innerEngine.Dispose();
    }
}

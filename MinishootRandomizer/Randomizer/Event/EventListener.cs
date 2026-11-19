using System.Collections.Generic;

namespace MinishootRandomizer;

public class EventListener
{
    // Maps an event to the WorldState flags (encounter or boss identifiers) that must all be
    // set by the game for the event to be considered completed.
    private static readonly Dictionary<string, string[]> _eventWorldStateFlags = new()
    {
        { Event.AbyssTowerCleared, new[] { "TowerEncounterClose6" } },
        { Event.BeachBossBeaten, new[] { "Overworld 414 Miniboss Sheller T3 S3" } },
        { Event.CrystalGroveTempleBossBeaten, new[] { "Temple1 075 Miniboss ScarabA T1 S3" } },
        { Event.CrystalGroveTowerCleared, new[] { "TowerEncounterClose4" } },
        { Event.DesertBossBeaten, new[] { "Overworld 074 Miniboss Snaker T1 S3" } },
        { Event.DesertTempleBossBeaten, new[] { "Temple2 169 Miniboss ScarabB T1 S3" } },
        { Event.Dungeon1BossBeaten, new[] { "Dungeon1 092 Boss1 T1 S3" } },
        { Event.Dungeon2BossBeaten, new[] { "Dungeon2 209 Boss2 T1 S3" } },
        { Event.Dungeon3BossBeaten, new[] { "Dungeon3 085 Boss3 T3 S3" } },
        { Event.Dungeon5DarkSpiritsBeaten, new[] { "Dungeon5 066 Miniboss Darker T3 S3", "Dungeon5 067 Miniboss Darker T3 S3" } },
        { Event.ForestBossBeaten, new[] { "Overworld 410 Miniboss Busher T1 S3" } },
        { Event.SewersBossBeaten, new[] { "Cave 328 Miniboss Blober T3 S3" } },
        { Event.SunkenTempleBossBeaten, new[] { "Temple3 095 Miniboss ScarabC T1 S3" } },
        { Event.SwampTowerCleared, new[] { "TowerEncounterClose1" } }
    };

    // Reverse mapping: a WorldState flag (encounter or boss identifier) to the events it may complete.
    private static readonly Dictionary<string, List<string>> _eventsPerWorldStateFlag = BuildEventsPerWorldStateFlag();

    private readonly IEventRepository _eventRepository;
    private readonly IRandomizerEngine _randomizerEngine;
    private readonly INotificationManager _notificationManager;
    private readonly ILogger _logger;

    public EventListener(
        IEventRepository eventRepository,
        IRandomizerEngine randomizerEngine,
        INotificationManager notificationManager,
        ILogger logger)
    {
        _eventRepository = eventRepository;
        _randomizerEngine = randomizerEngine;
        _notificationManager = notificationManager;
        _logger = logger;
    }

    public void OnExitingEncounter(string encounterName)
    {
        HandleWorldStateFlag(encounterName);
    }

    public void OnBossBeaten(string bossIdentifier)
    {
        HandleWorldStateFlag(bossIdentifier);
    }

    private static Dictionary<string, List<string>> BuildEventsPerWorldStateFlag()
    {
        Dictionary<string, List<string>> eventsPerFlag = new();
        foreach (KeyValuePair<string, string[]> entry in _eventWorldStateFlags)
        {
            foreach (string flag in entry.Value)
            {
                if (!eventsPerFlag.TryGetValue(flag, out List<string> events))
                {
                    events = new List<string>();
                    eventsPerFlag[flag] = events;
                }
                events.Add(entry.Key);
            }
        }
        return eventsPerFlag;
    }

    private void HandleWorldStateFlag(string flagIdentifier)
    {
        if (!_randomizerEngine.IsRandomized())
        {
            return;
        }

        if (!_eventsPerWorldStateFlag.TryGetValue(flagIdentifier, out List<string> eventNames))
        {
            return;
        }

        foreach (string eventName in eventNames)
        {
            // ExitingEncounter is dispatched even when dying in the encounter, so the event is
            // only completed when the game itself has set every required WorldState flag.
            if (!AreAllFlagsSet(_eventWorldStateFlags[eventName]))
            {
                continue;
            }

            // We check if the event is not already marked as completed.
            if (WorldState.Get(eventName))
            {
                continue;
            }

            _logger.LogInfo($"Event completed: {eventName}");
            WorldState.Set(eventName, true);

            Event completedEvent = _eventRepository.Get(eventName);
            if (_randomizerEngine.IsEventKnown(completedEvent))
            {
                _notificationManager.OnEventCompleted(completedEvent);
            }
        }
    }

    private static bool AreAllFlagsSet(string[] flags)
    {
        foreach (string flag in flags)
        {
            if (!WorldState.Get(flag))
            {
                return false;
            }
        }
        return true;
    }
}

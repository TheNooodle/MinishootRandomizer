using System.Collections.Generic;
using UnityEngine;

namespace MinishootRandomizer;

public class BossPatcher
{
    // Bosses tracked by the game's WorldState. Beating one dispatches a BossBeaten event,
    // which listeners use to update goals and logic caches.
    private Dictionary<string, IReadOnlyList<string>> _bossesPerLocation = new()
    {
        { "Cave", new List<string>
            {
                "Cave 328 Miniboss Blober T3 S3"
            }
        },
        { "Dungeon1", new List<string>
            {
                "Dungeon1 092 Boss1 T1 S3"
            }
        },
        { "Dungeon2", new List<string>
            {
                "Dungeon2 209 Boss2 T1 S3"
            }
        },
        { "Dungeon3", new List<string>
            {
                "Dungeon3 085 Boss3 T3 S3"
            }
        },
        { "Dungeon5", new List<string>
            {
                "Dungeon5 167 Boss4 T3 S3",
                "Dungeon5 066 Miniboss Darker T3 S3",
                "Dungeon5 067 Miniboss Darker T3 S3"
            }
        },
        { "Overworld", new List<string>
            {
                "Overworld 074 Miniboss Snaker T1 S3",
                "Overworld 410 Miniboss Busher T1 S3",
                "Overworld 414 Miniboss Sheller T3 S3"
            }
        },
        { "Snow", new List<string>
            {
                "Snow 003 BossTrueLast T3 S3"
            }
        },
        { "Temple1", new List<string>
            {
                "Temple1 075 Miniboss ScarabA T1 S3"
            }
        },
        { "Temple2", new List<string>
            {
                "Temple2 169 Miniboss ScarabB T1 S3"
            }
        },
        { "Temple3", new List<string>
            {
                "Temple3 095 Miniboss ScarabC T1 S3"
            }
        }
    };
    private Dictionary<string, IPatchAction> _patchActions = new();

    private readonly IRandomizerEngine _randomizerEngine;
    private readonly IObjectFinder _objectFinder;
    private readonly ILogger _logger = new NullLogger();

    public BossPatcher(IRandomizerEngine randomizerEngine, IObjectFinder objectFinder, ILogger logger = null)
    {
        _randomizerEngine = randomizerEngine;
        _objectFinder = objectFinder;
        _logger = logger ?? new NullLogger();
    }

    public void OnEnteringGameLocation(string locationName)
    {
        if (!_randomizerEngine.IsRandomized())
        {
            return;
        }

        if (!_bossesPerLocation.TryGetValue(locationName, out IReadOnlyList<string> bossIdentifiers))
        {
            return;
        }

        foreach (string bossIdentifier in bossIdentifiers)
        {
            if (_patchActions.ContainsKey(bossIdentifier))
            {
                continue;
            }

            IPatchAction patchAction = PatchBoss(bossIdentifier, locationName);
            if (patchAction != null)
            {
                _patchActions.Add(bossIdentifier, patchAction);
                patchAction.Patch();
            }
        }
    }

    public void OnExitingGame()
    {
        foreach (IPatchAction patchAction in _patchActions.Values)
        {
            patchAction.Dispose();
        }
        _patchActions.Clear();
    }

    private IPatchAction PatchBoss(string bossIdentifier, string locationName)
    {
        GameObject bossObject;
        try
        {
            bossObject = _objectFinder.FindObject(new ByName(bossIdentifier, typeof(Boss)));
        }
        catch (ObjectNotFoundException)
        {
            _logger.LogWarning($"Boss {bossIdentifier} not found in location {locationName}; skipping patch.");
            return null;
        }

        CompositeAction compositeAction = new("BossPatcher for " + bossIdentifier);

        compositeAction.Add(new AddComponentAction<EventDestroyableComponent>(bossObject));

        AddComponentAction<RandomizerBossComponent> addComponentAction = new AddComponentAction<RandomizerBossComponent>(bossObject);
        addComponentAction.OnComponentAdded += (component) =>
        {
            component.BossIdentifier = bossIdentifier;
        };
        compositeAction.Add(addComponentAction);

        return new LoggableAction(compositeAction, _logger);
    }
}

using UnityEngine;

namespace MinishootRandomizer;

public class RandomizerBossComponent : MonoBehaviour
{
    private GameEventDispatcher _gameEventDispatcher;
    private EventDestroyableComponent _eventDestroyableComponent;

    public string BossIdentifier;

    void Awake()
    {
        _gameEventDispatcher = Plugin.ServiceContainer.Get<GameEventDispatcher>();
        _eventDestroyableComponent = GetComponent<EventDestroyableComponent>();

        _eventDestroyableComponent.Destroyed += HandleBossDestroyed;
    }

    void OnDestroy()
    {
        _eventDestroyableComponent.Destroyed -= HandleBossDestroyed;
    }

    private void HandleBossDestroyed()
    {
        _gameEventDispatcher.DispatchBossBeaten(BossIdentifier);
    }
}

using System;

namespace MinishootRandomizer;

public class EventMarker : AbstractMarker
{
    private readonly Event _event;

    protected bool _isKnown = false;
    protected bool _isCompleted = false;
    protected LogicAccessibility _logicAccessibility = LogicAccessibility.Inaccessible;

    public EventMarker(Event targetEvent)
    {
        _event = targetEvent;
    }

    public override void ComputeVisibility(IRandomizerEngine engine, ILocationLogicChecker logicChecker, IEventLogicChecker eventLogicChecker, ILogicStateProvider logicStateProvider)
    {
        _isKnown = engine.IsEventKnown(_event);
        _isCompleted = engine.IsEventCompleted(_event);
        if (!_isKnown)
        {
            return;
        }

        LogicState logicState = logicStateProvider.GetLogicState();
        _logicAccessibility = eventLogicChecker.CheckEventLogic(logicState, _event);
    }

    public override int GetSortIndex()
    {
        return 0;
    }

    public override MarkerSpriteInfo GetSpriteInfo()
    {
        return new MarkerSpriteInfo("MedalMarker", new Tuple<float, float>(1.5f, 1.1f));
    }

    public override bool MustShow()
    {
        return _isKnown && !_isCompleted && _logicAccessibility == LogicAccessibility.InLogic;
    }

    public override float GetAnimationAmplitude()
    {
        return AbstractMarker.IN_LOGIC_ANIMATION_AMPLITUDE;
    }
}

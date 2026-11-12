using System;

namespace MinishootRandomizer;

public class OolEventMarker : EventMarker
{
    public OolEventMarker(Event targetEvent) : base(targetEvent)
    {
    }

    public override int GetSortIndex()
    {
        return 10;
    }

    public override MarkerSpriteInfo GetSpriteInfo()
    {
        return new MarkerSpriteInfo("MedalMarkerSimple", new Tuple<float, float>(1.5f, 1.1f));
    }

    public override bool MustShow()
    {
        return _isKnown && !_isCompleted && _logicAccessibility == LogicAccessibility.OutOfLogic;
    }

    public override float GetAnimationAmplitude()
    {
        return AbstractMarker.OUT_OF_LOGIC_ANIMATION_AMPLITUDE;
    }
}

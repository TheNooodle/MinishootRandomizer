using System;
using System.Collections.Generic;

namespace MinishootRandomizer;

public class ObjectiveMarker : AbstractMarker
{
    private Location _location;
    private Event _event;
    private Goals _goal;

    protected bool _isChecked = false;
    protected LogicAccessibility _logicAccessibility = LogicAccessibility.Inaccessible;

    public ObjectiveMarker(Location location, Goals goal)
    {
        _location = location;
        _goal = goal;
    }

    public ObjectiveMarker(Event targetEvent, Goals goal)
    {
        _event = targetEvent;
        _goal = goal;
    }

    public override void ComputeVisibility(IRandomizerEngine engine, ILocationLogicChecker logicChecker, IEventLogicChecker eventLogicChecker, ILogicStateProvider logicStateProvider)
    {
        CompletionGoals completionGoals = engine.GetSetting<CompletionGoals>();
        bool isCurrentGoal = completionGoals.Goal == _goal;
        if (completionGoals.Goal == Goals.Dungeon5AndSnow)
        {
            List<Goals> dualGoals = new List<Goals> { Goals.Dungeon5, Goals.Snow };
            isCurrentGoal = dualGoals.Contains(_goal);
        }

        if (!isCurrentGoal)
        {
            return;
        }

        bool goalCompleted = engine.IsGoalCompleted(_goal);
        if (_event != null)
        {
            _isChecked = goalCompleted;
            if (goalCompleted)
            {
                return;
            }

            LogicState eventLogicState = logicStateProvider.GetLogicState();
            _logicAccessibility = eventLogicChecker.CheckEventLogic(eventLogicState, _event);
            return;
        }

        if (goalCompleted)
        {
            return;
        }

        LogicState logicState = logicStateProvider.GetLogicState();
        _logicAccessibility = logicChecker.CheckLocationLogic(logicState, _location);
        _isChecked = engine.IsLocationChecked(_location);
    }

    public override int GetSortIndex()
    {
        return -1;
    }

    public override MarkerSpriteInfo GetSpriteInfo()
    {
        return new MarkerSpriteInfo("SkullMarker", new Tuple<float, float>(1.5f, 1.1f));
    }

    public override bool MustShow()
    {
        return !_isChecked && _logicAccessibility == LogicAccessibility.InLogic;
    }

    public override float GetAnimationAmplitude()
    {
        return AbstractMarker.IN_LOGIC_ANIMATION_AMPLITUDE;
    }
}

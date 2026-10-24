namespace MinishootRandomizer;

/// <summary>
/// Interface for checking the logic accessibility of events.
/// This interface is used to determine if an event can be completed in logic, out of logic, or is inaccessible.
/// It uses the logic parser to evaluate the logic rule of the event, by considering the accessibility of its region
/// and the current logic state.
/// </summary>
public interface IEventLogicChecker
{
    LogicAccessibility CheckEventLogic(LogicState logicState, Event targetEvent);
}

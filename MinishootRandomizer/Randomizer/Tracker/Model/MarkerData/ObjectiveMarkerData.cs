namespace MinishootRandomizer;

public class ObjectiveMarkerData
{
    private readonly string _objectiveLocationIdentifier;
    private readonly string _objectiveEventIdentifier;
    private readonly Goals _objectiveGoal;

    public string ObjectiveLocationIdentifier => _objectiveLocationIdentifier;
    public string ObjectiveEventIdentifier => _objectiveEventIdentifier;
    public Goals ObjectiveGoal => _objectiveGoal;

    public ObjectiveMarkerData(string objectiveLocationIdentifier, Goals objectiveGoal)
    {
        _objectiveLocationIdentifier = objectiveLocationIdentifier;
        _objectiveGoal = objectiveGoal;
    }

    private ObjectiveMarkerData(string objectiveLocationIdentifier, string objectiveEventIdentifier, Goals objectiveGoal)
    {
        _objectiveLocationIdentifier = objectiveLocationIdentifier;
        _objectiveEventIdentifier = objectiveEventIdentifier;
        _objectiveGoal = objectiveGoal;
    }

    public static ObjectiveMarkerData ForEvent(string objectiveEventIdentifier, Goals objectiveGoal)
    {
        return new ObjectiveMarkerData(null, objectiveEventIdentifier, objectiveGoal);
    }
}

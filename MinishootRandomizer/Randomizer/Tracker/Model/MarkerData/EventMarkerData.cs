namespace MinishootRandomizer;

public class EventMarkerData
{
    private readonly string _eventIdentifier;

    public string EventIdentifier => _eventIdentifier;

    public EventMarkerData(string eventIdentifier)
    {
        _eventIdentifier = eventIdentifier;
    }
}

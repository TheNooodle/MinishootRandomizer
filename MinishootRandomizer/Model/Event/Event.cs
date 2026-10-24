namespace MinishootRandomizer;

public class Event
{
    private readonly string _identifier;
    private readonly string _description;
    private readonly string _region;
    private readonly string _logicRule;
    private readonly EventType _type;

    /**
     * This is the unique identifier of the event, such as "Dungeon 5 boss beaten".
     */
    public string Identifier => _identifier;

    /**
     * This is the ingame description of the event, displayed to the player.
     */
    public string Description => _description;

    /**
     * This is the region in which the event happens.
     */
    public string Region => _region;

    /**
     * This is the logic rule that determines whether the event can be completed.
     */
    public string LogicRule => _logicRule;

    /**
     * This is the type of the event.
     */
    public EventType Type => _type;

    public Event(string identifier, string description, string region, string logicRule, EventType type)
    {
        _identifier = identifier;
        _description = description;
        _region = region;
        _logicRule = logicRule;
        _type = type;
    }
}

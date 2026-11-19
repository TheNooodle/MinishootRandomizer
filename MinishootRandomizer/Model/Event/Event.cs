namespace MinishootRandomizer;

public class Event
{
    public const string AbyssTowerCleared = "Abyss Tower cleared";
    public const string BeachBossBeaten = "Beach boss beaten";
    public const string CrystalGroveTempleBossBeaten = "Crystal Grove Temple boss beaten";
    public const string CrystalGroveTowerCleared = "Crystal Grove Tower cleared";
    public const string DesertBossBeaten = "Desert boss beaten";
    public const string DesertTempleBossBeaten = "Desert Temple boss beaten";
    public const string Dungeon1BossBeaten = "Dungeon 1 boss beaten";
    public const string Dungeon2BossBeaten = "Dungeon 2 boss beaten";
    public const string Dungeon3BossBeaten = "Dungeon 3 boss beaten";
    public const string Dungeon5BossBeaten = "Dungeon 5 boss beaten";
    public const string Dungeon5DarkSpiritsBeaten = "Dungeon 5 dark spirits beaten";
    public const string ForestBossBeaten = "Forest boss beaten";
    public const string SewersBossBeaten = "Sewers boss beaten";
    public const string SunkenTempleBossBeaten = "Sunken Temple boss beaten";
    public const string SwampTowerCleared = "Swamp Tower cleared";
    public const string UnchosenBeatenAtSnow = "Unchosen beaten at Snow";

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

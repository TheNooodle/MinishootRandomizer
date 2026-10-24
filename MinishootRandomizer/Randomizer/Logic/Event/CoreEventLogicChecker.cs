namespace MinishootRandomizer;

public class CoreEventLogicChecker : IEventLogicChecker
{
    private readonly ILogicParser _logicParser;
    private readonly IRegionLogicChecker _regionLogicChecker;
    private readonly IRegionRepository _regionRepository;

    public CoreEventLogicChecker(
        ILogicParser logicParser,
        IRegionLogicChecker regionLogicChecker,
        IRegionRepository regionRepository
    ) {
        _logicParser = logicParser;
        _regionLogicChecker = regionLogicChecker;
        _regionRepository = regionRepository;
    }

    public LogicAccessibility CheckEventLogic(LogicState logicState, Event targetEvent)
    {
        Region region = _regionRepository.Get(targetEvent.Region);
        LogicAccessibility regionAccessibility = _regionLogicChecker.GetRegionAccessibility(region, logicState);

        if (regionAccessibility == LogicAccessibility.Inaccessible)
        {
            // If the event's region is inaccessible, the event is also inaccessible.
            return LogicAccessibility.Inaccessible;
        }
        else
        {
            LogicParsingResult parsingResult = _logicParser.ParseLogic(targetEvent.LogicRule, logicState);
            if (parsingResult.Result)
            {
                // If the event is reachable in logic from within its region, then its accessibility is the same as the region's accessibility.
                return regionAccessibility;
            }
            else
            {
                // If the event is not reachable in logic, we check if it's reachable out of logic.
                LogicState outOfLogicState = new OutOfLogicStateDecorator(logicState);
                LogicParsingResult outOfLogicParsingResult = _logicParser.ParseLogic(targetEvent.LogicRule, outOfLogicState);

                // If the event is reachable out of logic, then it's accessible out of logic.
                return outOfLogicParsingResult.Result ? LogicAccessibility.OutOfLogic : LogicAccessibility.Inaccessible;
            }
        }
    }
}

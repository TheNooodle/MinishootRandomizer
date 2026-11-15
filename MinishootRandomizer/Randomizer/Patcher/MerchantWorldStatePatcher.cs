namespace MinishootRandomizer;

public class MerchantWorldStatePatcher
{
    private static readonly NpcIds[] _shuffledMerchants = new NpcIds[] {
        NpcIds.MercantJar,
        NpcIds.MercantBush,
        NpcIds.MercantFrogger
    };

    private readonly IRandomizerEngine _randomizerEngine;
    private readonly ILogger _logger;

    public MerchantWorldStatePatcher(IRandomizerEngine randomizerEngine, ILogger logger = null)
    {
        _randomizerEngine = randomizerEngine;
        _logger = logger ?? new NullLogger();
    }

    public void OnLoadingSaveFile(bool isNewGame)
    {
        if (!isNewGame)
        {
            return;
        }

        if (!_randomizerEngine.IsRandomized())
        {
            return;
        }

        if (!_randomizerEngine.GetSetting<ShuffleMerchants>().Enabled)
        {
            return;
        }

        foreach (NpcIds merchantId in _shuffledMerchants)
        {
            _logger.LogInfo($"ShuffleMerchants enabled on a new save : clearing WorldState flag {merchantId.Str()}.");
            WorldState.Set(merchantId.Str(), false);
        }
    }
}

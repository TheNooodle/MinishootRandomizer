using System;
using System.Collections.Generic;

namespace MinishootRandomizer;

public class LocalLogicStateProvider : ILogicStateProvider
{
    private readonly IItemRepository _itemRepository;
    private readonly IRandomizerEngine _randomizerEngine;
    private readonly ILogger _logger;

    public LocalLogicStateProvider(
        IItemRepository itemRepository,
        IRandomizerEngine randomizerEngine,
        ILogger logger = null
    ) {
        _itemRepository = itemRepository;
        _randomizerEngine = randomizerEngine;
        _logger = logger ?? new NullLogger();
    }

    public LogicState GetLogicState()
    {
        LogicState logicState = new LogicState();
        ItemsPass(logicState);
        SettingsPass(logicState);
        BountiesPass(logicState);

        return logicState;
    }

    private void ItemsPass(LogicState logicState)
    {
        List<Item> items = _itemRepository.GetAll();
        foreach (Item item in items)
        {
            int count = item.GetOwnedQuantity();
            if (count > 0)
            {
                logicState.SetItemCount(item, count);
            }
        }
    }

    private void SettingsPass(LogicState logicState)
    {
        List<ISetting> settings = _randomizerEngine.GetSettings();
        foreach (ISetting setting in settings)
        {
            logicState.SetSetting(setting);
        }
    }

    private void BountiesPass(LogicState logicState)
    {
        ShopModeSetting shopMode = null;
        try
        {
            shopMode = _randomizerEngine.GetSetting<ShopModeSetting>();
        }
        catch (SettingNotSupported)
        {
            return;
        }

        if (shopMode == null || shopMode.Value != ShopMode.Bounties)
        {
            return;
        }

        foreach (Merchants merchant in Enum.GetValues(typeof(Merchants)))
        {
            Event bounty;
            try
            {
                bounty = _randomizerEngine.GetBounty(merchant);
            }
            catch (Exception e)
            {
                _logger.LogWarning($"Could not retrieve bounty for merchant {merchant}: {e.Message}");
                return;
            }

            logicState.SetMerchantBounty(merchant, bounty.Identifier);
            logicState.SetEventKnown(bounty.Identifier, _randomizerEngine.IsEventKnown(bounty));
            if (_randomizerEngine.IsEventCompleted(bounty))
            {
                logicState.SetEventCompleted(bounty.Identifier);
            }
        }
    }
}

namespace MinishootRandomizer;

public class RandomizerAcademicianTradingInteraction : RandomizerNpcTradingInteraction
{
    private IItemPresentationProvider _presentationProvider;
    private IItemRepository _itemRepository;
    private ILogger _logger;

    private const int InitialXpValue = 10;
    private const int XpFactor = 10;
    private const int SuperCrystalsCost = 10;

    protected override void Awake()
    {
        base.Awake();
        _presentationProvider = Plugin.ServiceContainer.Get<IItemPresentationProvider>();
        _itemRepository = Plugin.ServiceContainer.Get<IItemRepository>();
        _logger = Plugin.ServiceContainer.Get<ILogger>();
    }

    protected override ItemPresentation ResolveShopSlot(RandomizerPickup pickup = null)
    {
        // We count the number of redeemed Lore Tablets.
        int tabletCount = LoreItem.GetTabletCount();

        // We get the corresponding XP Crystals item.
        int xpValue = InitialXpValue + (tabletCount * XpFactor);
        Item item;
        try {
            item = _itemRepository.Get("XP Crystals x" + xpValue);
        } catch(ItemNotFoundException) {
            _logger.LogWarning($"XP Crystals item of value {xpValue} not found");
            item = _itemRepository.Get("XP Crystals x10");
            xpValue = 10;
        }

        // We setup the item...
        RandomizedShopSlot shopSlot = new RandomizedShopSlot(item, SuperCrystalsCost, Currency.SuperCrystal);
        _currentSlot = shopSlot;

        // ... and its presentation, adding a description for the current exchange rate.
        ItemPresentation itemPresentation = _presentationProvider.GetItemPresentation(item);
        itemPresentation.SetDescription($"Exchange rate is {xpValue} XP Crystals for {tabletCount} tablet{(tabletCount > 1 ? "s" : "")}");

        return itemPresentation;
    }

    protected override bool CanShowDialog()
    {
        return true;
    }
}

namespace MinishootRandomizer.Tests;

public class CoreLogicParserTests
{
    private readonly IItemRepository _itemRepository;
    private readonly IRegionRepository _regionRepository;

    public CoreLogicParserTests()
    {
        IItemFactory itemFactory = new DictionaryItemFactory();
        _itemRepository = new CsvItemRepository(
            itemFactory,
            "../../../../MinishootRandomizer/Resources/items.csv"
        );
        _regionRepository = new CsvRegionRepository(
            "../../../../MinishootRandomizer/Resources/regions.csv"
        );
    }

    private CoreLogicParser CreateParser()
    {
        return new CoreLogicParser(_itemRepository, _regionRepository);
    }

    private static LogicState CreateStateWithBounty(Merchants merchant, string bountyEvent, bool completed, bool known = true)
    {
        LogicState state = new LogicState();
        state.SetSetting(new ShopModeSetting(ShopMode.Bounties));
        state.SetMerchantBounty(merchant, bountyEvent);
        state.SetEventKnown(bountyEvent, known);
        if (completed)
        {
            state.SetEventCompleted(bountyEvent);
        }

        return state;
    }

    [Fact]
    public void CanBuyFrom_BountiesMode_BountyKnownButNotCompleted_ReturnsFalse()
    {
        CoreLogicParser parser = CreateParser();
        LogicState state = CreateStateWithBounty(Merchants.Blacksmith, "Abyss Tower cleared", completed: false, known: true);

        Assert.False(parser.ParseLogic("can_buy_from_blacksmith(1000)", state).Result);
    }

    [Fact]
    public void CanBuyFrom_BountiesMode_BountyNotMemorized_ReturnsTrue()
    {
        // The player has not talked to the merchant yet: the bounty is not memorized, so the
        // purchase is not constrained by the bounty completion.
        CoreLogicParser parser = CreateParser();
        LogicState state = CreateStateWithBounty(Merchants.Blacksmith, "Abyss Tower cleared", completed: false, known: false);

        Assert.True(parser.ParseLogic("can_buy_from_blacksmith(1000)", state).Result);
    }

    [Fact]
    public void CanBuyFrom_BountiesMode_BountyCompleted_ReturnsTrue()
    {
        // The completion of the merchant bounty event is enough, regardless of the price.
        CoreLogicParser parser = CreateParser();

        Assert.True(parser.ParseLogic("can_buy_from_blacksmith(1000)",
            CreateStateWithBounty(Merchants.Blacksmith, "Abyss Tower cleared", completed: true)).Result);
        Assert.True(parser.ParseLogic("can_buy_from_jar_merchant(1000)",
            CreateStateWithBounty(Merchants.JarMerchant, "Crystal Grove Tower cleared", completed: true)).Result);
    }

    [Fact]
    public void CanBuyFrom_BountiesMode_MerchantWithoutBounty_ReturnsFalse()
    {
        // The state only carries the bounty for the blacksmith. The other merchants remain locked.
        CoreLogicParser parser = CreateParser();
        LogicState state = CreateStateWithBounty(Merchants.Blacksmith, "Abyss Tower cleared", completed: true);

        Assert.True(parser.ParseLogic("can_buy_from_blacksmith(1000)", state).Result);
        Assert.False(parser.ParseLogic("can_buy_from_town_merchant(1000)", state).Result);
    }

    [Fact]
    public void CanBuyFrom_BountiesMode_NoBountiesInState_ReturnsFalse()
    {
        CoreLogicParser parser = CreateParser();
        LogicState state = new LogicState();
        state.SetSetting(new ShopModeSetting(ShopMode.Bounties));

        Assert.False(parser.ParseLogic("can_buy_from_blacksmith(1000)", state).Result);
    }

    [Theory]
    [InlineData("can_free_bush_merchant", Item.BushMerchant)]
    [InlineData("can_free_frogger_merchant", Item.FroggerMerchant)]
    [InlineData("can_free_jar_merchant", Item.JarMerchant)]
    public void CanFreeMerchantRules_DependsOnMerchantItem(string rule, string itemName)
    {
        CoreLogicParser parser = CreateParser();
        Item merchantItem = _itemRepository.Get(itemName);

        LogicState emptyState = new LogicState();
        Assert.False(parser.ParseLogic(rule, emptyState).Result);

        LogicState freedState = new LogicState();
        freedState.AddItemCount(merchantItem, 1);
        LogicParsingResult result = parser.ParseLogic(rule, freedState);
        Assert.True(result.Result);
        Assert.Contains(itemName, result.UsedItemNames);
    }
}

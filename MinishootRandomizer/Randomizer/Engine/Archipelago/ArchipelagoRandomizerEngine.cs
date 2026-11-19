using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace MinishootRandomizer;

public class ArchipelagoRandomizerEngine : IRandomizerEngine
{
    private static readonly Dictionary<Merchants, string> _merchantStorageNames = new()
    {
        { Merchants.Blacksmith, "Blacksmith" },
        { Merchants.BushMerchant, "Bush Merchant" },
        { Merchants.FroggerMerchant, "Frogger Merchant" },
        { Merchants.JarMerchant, "Jar Merchant" },
        { Merchants.TownMerchant, "Town Merchant" },
    };

    private readonly IArchipelagoClient _client;
    private readonly IItemRepository _itemRepository;
    private readonly ILocationRepository _locationRepository;
    private readonly IEventRepository _eventRepository;
    private readonly IProgressionStorage _progressionStorage;
    private readonly IMessageDispatcher _messageDispatcher;
    private readonly ILogger _logger = new NullLogger();

    private ArchipelagoContext _context;
    private Dictionary<Type, ISetting> _settings = new();
    private List<LocationPool> _locationPools = new();
    private List<Location> _locations = new();
    private List<Location> _checkedLocations = new();
    private Dictionary<Merchants, Event> _bountyEvents = new();

    public ArchipelagoRandomizerEngine(
        IArchipelagoClient client,
        IItemRepository itemRepository,
        ILocationRepository locationRepository,
        IEventRepository eventRepository,
        IProgressionStorage progressionStorage,
        IMessageDispatcher messageDispatcher,
        ILogger logger = null
    )
    {
        _client = client;
        _itemRepository = itemRepository;
        _locationRepository = locationRepository;
        _eventRepository = eventRepository;
        _progressionStorage = progressionStorage;
        _messageDispatcher = messageDispatcher;
        _logger = logger ?? new NullLogger();
    }

    public Item CheckLocation(Location location)
    {
        Item item = PeekLocation(location);
        List<Location> locations = new() { location };
        _messageDispatcher.Dispatch(new SendCheckedLocationsMessage(locations));
        _checkedLocations.Add(location);
        _progressionStorage.SetLocationChecked(location);

        return item;
    }

    public List<Location> GetRandomizedLocations()
    {
        return _locations;
    }

    public List<ISetting> GetSettings()
    {
        return new List<ISetting>(_settings.Values);
    }

    public T GetSetting<T>() where T : ISetting
    {
        if (_settings.TryGetValue(typeof(T), out ISetting setting))
        {
            return (T)setting;
        }

        throw new SettingNotSupported($"Setting {typeof(T).Name} is not supported by ArchipelagoRandomizerEngine!");
    }

    public bool IsLocationChecked(Location location)
    {
        return _checkedLocations.Contains(location);
    }

    public Item PeekLocation(Location location)
    {
        ArchipelagoItemData itemData = _client.GetItemData(location.Identifier);
        if (itemData.IsLocal)
        {
            return _itemRepository.Get(itemData.ItemName);
        }
        else
        {
            return new ArchipelagoItem(
                itemData.ItemName,
                MapArchipelagoItemCategory(itemData.Category),
                itemData.SlotName
            );
        }
    }

    private ItemCategory MapArchipelagoItemCategory(ArchipelagoItemCategory category)
    {
        return category switch
        {
            ArchipelagoItemCategory.Filler => ItemCategory.Filler,
            ArchipelagoItemCategory.Progression => ItemCategory.Progression,
            ArchipelagoItemCategory.Useful => ItemCategory.Helpful,
            ArchipelagoItemCategory.Trap => ItemCategory.Trap,
            ArchipelagoItemCategory.SkipBalancing => ItemCategory.Filler,
            ArchipelagoItemCategory.ProgressionSkipBalancing => ItemCategory.Token,
            _ => throw new ArgumentOutOfRangeException(nameof(category), category, null),
        };
    }

    private void LocalToRemoteSync()
    {
        List<string> remoteCheckedLocationNames = _client.GetCheckedLocationNames();
        List<Location> allLocations = _locationRepository.GetAll();
        List<Location> locationsToSend = new();

        foreach (Location location in allLocations)
        {
            if (_progressionStorage.IsLocationChecked(location) && !remoteCheckedLocationNames.Contains(location.Identifier))
            {
                _checkedLocations.Add(location);
                locationsToSend.Add(location);
            }
            else if (remoteCheckedLocationNames.Contains(location.Identifier) && !_progressionStorage.IsLocationChecked(location))
            {
                // If the remote server considers the location checked, but we don't, we need to check it locally.
                // This can happen if a another game used the "collect" command to get all items from other games, including ours.
                _checkedLocations.Add(location);
                _progressionStorage.SetLocationChecked(location);
            }
        }

        if (locationsToSend.Count > 0)
        {
            _messageDispatcher.Dispatch(new SendCheckedLocationsMessage(locationsToSend));
        }
    }

    private void RemoteToLocalSync()
    {
        List<string> remoteCheckedLocationNames = _client.GetCheckedLocationNames();
        List<Item> itemsToReceive = new();
        foreach (string locationName in remoteCheckedLocationNames)
        {
            try
            {
                Location location = _locationRepository.Get(locationName);
                if (!_progressionStorage.IsLocationChecked(location))
                {
                    _checkedLocations.Add(location);
                    _progressionStorage.SetLocationChecked(location);
                    itemsToReceive.Add(PeekLocation(location));
                }
            }
            catch (LocationNotFoundException e)
            {
                _logger.LogWarning(e.Message);
            }
        }

        foreach (Item item in itemsToReceive)
        {
            _messageDispatcher.Dispatch(new ReceiveItemMessage(item), new List<IStamp> {
                new MustBeInGameStamp()
            });
        }        
    }

    public void OnItemReceived(ArchipelagoItemData itemData)
    {
        _logger.LogInfo($"Received item {itemData.ItemName} at {itemData.SlotName}");
        ReceivedItem item = ReceivedItem.Create(
            _itemRepository.Get(itemData.ItemName),
            itemData.SlotName
        );
        _messageDispatcher.Dispatch(new ReceiveItemMessage(item), new List<IStamp> {
            new MustBeInGameStamp()
        });
    }

    private void InitializeSettings()
    {
        _settings = new()
        {
            { typeof(ShuffleNpcs), new ShuffleNpcs(GetBooleanSettingValue("shuffle_npcs")) },
            { typeof(ShuffleScarabs), new ShuffleScarabs(GetBooleanSettingValue("shuffle_scarabs")) },
            { typeof(ShuffleXpShards), new ShuffleXpShards(GetBooleanSettingValue("shuffle_xp_shards")) },
            { typeof(ShuffleSpirits), new ShuffleSpirits(GetBooleanSettingValue("shuffle_spirits")) },
            { typeof(ShuffleMerchants), new ShuffleMerchants(GetBooleanSettingValue("shuffle_merchants")) },
            { typeof(ShuffleSmallKeys), new ShuffleSmallKeys(GetBooleanSettingValue("shuffle_small_keys")) },
            { typeof(ShuffleBossKeys), new ShuffleBossKeys(GetBooleanSettingValue("shuffle_boss_keys")) },
            { typeof(TrapItemsAppearance), new TrapItemsAppearance(GetEnumSettingValue("trap_items_appearance", TrapItemsAppearanceValue.Anything)) },
            { typeof(ShopModeSetting), new ShopModeSetting(GetEnumSettingValue("shop_mode", ShopMode.Legacy)) },
            { typeof(ShowArchipelagoItemCategory), new ShowArchipelagoItemCategory(GetBooleanSettingValue("show_archipelago_item_category")) },
            { typeof(ShopCostModifier), new ShopCostModifier(GetNumericSettingValue("shop_cost_modifier", 100)) },
            { typeof(ScarabItemsCost), new ScarabItemsCost(GetNumericSettingValue("scarab_items_cost", 3)) },
            { typeof(SpiritTowerRequirement), new SpiritTowerRequirement(GetNumericSettingValue("spirit_tower_requirement", 8)) },
            { typeof(BlockedForest), new BlockedForest(GetBooleanSettingValue("blocked_forest")) },
            { typeof(IgnoreCannonLevelRequirements), new IgnoreCannonLevelRequirements(GetBooleanSettingValue("ignore_cannon_level_requirements")) },
            { typeof(BoostlessSpringboards), new BoostlessSpringboards(GetBooleanSettingValue("boostless_springboards")) },
            { typeof(BoostlessSpiritRaces), new BoostlessSpiritRaces(GetBooleanSettingValue("boostless_spirit_races")) },
            { typeof(BoostlessTorchRaces), new BoostlessTorchRaces(GetBooleanSettingValue("boostless_torch_races")) },
            { typeof(EnablePrimordialCrystalLogic), new EnablePrimordialCrystalLogic(GetBooleanSettingValue("enable_primordial_crystal_logic")) },
            { typeof(PrimordialCrystalActivationThreshold), new PrimordialCrystalActivationThreshold(GetNumericSettingValue("primordial_crystal_activation_threshold", 100)) },
            { typeof(SplitSurf), new SplitSurf(GetBooleanSettingValue("split_surf")) },
            { typeof(SplitSupershot), new SplitSupershot(GetBooleanSettingValue("split_supershot")) },
            { typeof(ProgressiveDash), new ProgressiveDash(GetBooleanSettingValue("progressive_dash")) },
            { typeof(ProgressiveBoost), new ProgressiveBoost(GetBooleanSettingValue("progressive_boost")) },
            { typeof(ProgressivePowers), new ProgressivePowers(GetBooleanSettingValue("progressive_powers")) },
            { typeof(DashlessGaps), new DashlessGaps(GetEnumSettingValue("dashless_gaps", DashlessGapsValue.NeedsDash)) },
            { typeof(CompletionGoals), new CompletionGoals(GetEnumSettingValue("completion_goals", Goals.Dungeon5)) },
        };
    }

    private bool GetBooleanSettingValue(string dataStorageKey, bool defaultValue = false)
    {
        try
        {
            object value = _client.GetDataStorageValue(dataStorageKey);

            return (long)value == 1;
        }
        catch (ArchipelagoLogicException e)
        {
            _logger.LogWarning(e.Message);

            return defaultValue;
        }
    }

    private T GetEnumSettingValue<T>(string dataStorageKey, T defaultValue) where T : Enum
    {
        try
        {
            object value = _client.GetDataStorageValue(dataStorageKey);
            long enumValue = (long)value;
            if (Enum.IsDefined(typeof(T), (int)enumValue))
            {
                return (T)Enum.ToObject(typeof(T), (int)enumValue);
            }
            else
            {
                throw new ArgumentOutOfRangeException(
                    nameof(dataStorageKey),
                    $"Value {(int)enumValue} is not defined in enum {typeof(T).Name}"
                );
            }
        }
        catch (ArchipelagoLogicException e)
        {
            _logger.LogWarning(e.Message);

            return defaultValue;
        }
            
    }

    private int GetNumericSettingValue(string dataStorageKey, int defaultValue)
    {
        try
        {
            object value = _client.GetDataStorageValue(dataStorageKey);

            return (int)(long)value;
        }
        catch (ArchipelagoLogicException e)
        {
            _logger.LogWarning(e.Message);

            return defaultValue;
        }
    }

    private void InitializeLocations()
    {
        List<string> locationNames = _client.GetAllLocationNames();
        foreach (string locationName in locationNames)
        {
            try
            {
                Location location = _locationRepository.Get(locationName);
                if (_locationPools.Contains(location.Pool))
                {
                    _locations.Add(location);
                }
            }
            catch (InvalidLocationException e)
            {
                _logger.LogWarning(e.Message);
            }
            catch (LocationNotFoundException e)
            {
                _logger.LogWarning(e.Message);
            }
        }

        List<string> checkedLocationNames = _client.GetCheckedLocationNames();
        foreach (string locationName in checkedLocationNames)
        {
            try
            {
                Location location = _locationRepository.Get(locationName);
                if (_locationPools.Contains(location.Pool))
                {
                    _checkedLocations.Add(location);
                }
            }
            catch (InvalidLocationException e)
            {
                _logger.LogWarning(e.Message);
            }
            catch (LocationNotFoundException e)
            {
                _logger.LogWarning(e.Message);
            }
        }
    }

    private void InitializePools()
    {
        _locationPools = new()
        {
            LocationPool.Default,
            LocationPool.DungeonSmallKey,
            LocationPool.DungeonBigKey,
            LocationPool.DungeonReward,
        };

        if (GetSetting<ShuffleNpcs>().Enabled)
        {
            _locationPools.Add(LocationPool.TownNpc);
        }
        if (GetSetting<ShuffleScarabs>().Enabled)
        {
            _locationPools.Add(LocationPool.Scarab);
        }
        if (GetSetting<ShuffleXpShards>().Enabled)
        {
            _locationPools.Add(LocationPool.XpCrystals);
        }
        if (GetSetting<ShuffleSpirits>().Enabled)
        {
            _locationPools.Add(LocationPool.Spirit);
        }
        if (GetSetting<ShuffleMerchants>().Enabled)
        {
            _locationPools.Add(LocationPool.MerchantNpc);
        }
    }

    public List<LocationPool> GetLocationPools()
    {
        return _locationPools;
    }

    public void CompleteGoal(Goals goal)
    {
        CompletionGoals completionGoalSetting = GetSetting<CompletionGoals>();
        bool sendCompletion;
        switch (completionGoalSetting.Goal)
        {
            case Goals.Dungeon5:
                sendCompletion = goal == Goals.Dungeon5 && _progressionStorage.IsGoalCompleted(Goals.Dungeon5);
                break;
            case Goals.Snow:
                sendCompletion = goal == Goals.Snow && _progressionStorage.IsGoalCompleted(Goals.Snow);
                break;
            case Goals.Dungeon5AndSnow:
                sendCompletion = (goal == Goals.Dungeon5 || goal == Goals.Snow) && _progressionStorage.IsGoalCompleted(Goals.Dungeon5) && _progressionStorage.IsGoalCompleted(Goals.Snow);
                break;
            case Goals.SpiritTower:
                sendCompletion = goal == Goals.SpiritTower && _progressionStorage.IsGoalCompleted(Goals.SpiritTower);
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
        SendGoalMessage message = new(goal, sendCompletion);
        _messageDispatcher.Dispatch(message);
    }

    public bool IsGoalCompleted(Goals goal)
    {
        return _progressionStorage.IsGoalCompleted(goal);
    }

    public Event GetBounty(Merchants merchant)
    {
        if (_bountyEvents.TryGetValue(merchant, out Event cachedBounty))
        {
            return cachedBounty;
        }

        object value = _client.GetDataStorageValue("merchant_bounties");

        if (value is not JObject bounties)
        {
            throw new ArchipelagoLogicException(
                $"Value of 'merchant_bounties' in the data storage is not a dictionary."
            );
        }

        if (!_merchantStorageNames.TryGetValue(merchant, out string merchantName))
        {
            throw new ArgumentException($"Unknown merchant {merchant}.", nameof(merchant));
        }

        JToken bountyToken = bounties[merchantName];
        if (bountyToken == null || bountyToken.Type == JTokenType.Null)
        {
            throw new ArchipelagoLogicException($"No bounty stored for merchant {merchantName}.");
        }

        string eventIdentifier = (string)bountyToken;
        Event bounty = _eventRepository.Get(eventIdentifier);
        _bountyEvents[merchant] = bounty;

        return bounty;
    }

    public bool IsEventCompleted(Event eventToCheck)
    {
        return _progressionStorage.IsEventCompleted(eventToCheck);
    }

    public void MemorizeEvent(Event bounty)
    {
        _progressionStorage.MemorizeEvent(bounty);
    }

    public bool IsEventKnown(Event bounty)
    {
        return _progressionStorage.IsEventKnown(bounty);
    }

    public bool IsRandomized()
    {
        return true;
    }

    public void SetContext(RandomizerContext context)
    {
        if (context is ArchipelagoContext archipelagoContext)
        {
            _context = archipelagoContext;
        }
        else
        {
            throw new ArgumentException("ContextualRandomizerEngine does not support the provided context.");
        }
    }

    public void Initialize()
    {
        if (_context == null)
        {
            throw new ArgumentException("ArchipelagoRandomizerEngine has not been initialized.");
        }

        try
        {
            _client.ReceiveItems();
            InitializeSettings();
            InitializePools();
            InitializeLocations();
            LocalToRemoteSync();
            RemoteToLocalSync();
        }
        catch (ArchipelagoLoginException e)
        {
            _logger.LogError(e.Message);
        }
    }

    public void Dispose()
    {
        _locationPools.Clear();
        _locations.Clear();
        _checkedLocations.Clear();
        _bountyEvents.Clear();
    }
}

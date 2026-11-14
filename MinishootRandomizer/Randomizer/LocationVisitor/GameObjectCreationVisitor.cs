using System.Collections.Generic;
using UnityEngine;

namespace MinishootRandomizer
{
    public class GameObjectCreationVisitor : ILocationVisitor
    {
        private List<ShopReplacementData> _shopReplacementData = new List<ShopReplacementData>
        {
            new ShopReplacementData("Blacksmith", new List<string> {
                "Town - Blacksmith Item for sale 1",
                "Town - Blacksmith Item for sale 2",
                "Town - Blacksmith Item for sale 3",
                "Town - Blacksmith Item for sale 4",
            }),
            new ShopReplacementData("ScarabCollector", new List<string> {
                "Town - Scarab Collector Item for sale 1",
                "Town - Scarab Collector Item for sale 2",
                "Town - Scarab Collector Item for sale 3",
                "Town - Scarab Collector Item for sale 4",
                "Town - Scarab Collector Item for sale 5",
                "Town - Scarab Collector Item for sale 6",
            }),
            new ShopReplacementData("MercantHub", new List<string> {
                "Town - Merchant Item for sale 1",
                "Town - Merchant Item for sale 2",
                "Town - Merchant Item for sale 3",
            }),
            new ShopReplacementData("MercantBusher", new List<string> {
                "Forest Shop - Item for sale 1",
                "Forest Shop - Item for sale 2",
                "Forest Shop - Item for sale 3",
            }),
            new ShopReplacementData("MercantJar", new List<string> {
                "Jar Shop - Item for sale 1",
                "Jar Shop - Item for sale 2",
                "Jar Shop - Item for sale 3",
            }),
            new ShopReplacementData("MercantFrogger", new List<string> {
                "Swamp Shop - Item for sale 1",
                "Swamp Shop - Item for sale 2",
                "Swamp Shop - Item for sale 3",
            }),
        };

        private readonly IGameObjectFactory _factory;
        private readonly IObjectFinder _objectFinder;
        private readonly PickupManager _pickupManager;
        private readonly IRandomizerEngine _randomizerEngine;
        private readonly ILogger _logger;

        public GameObjectCreationVisitor(
            IGameObjectFactory factory,
            IObjectFinder objectFinder,
            PickupManager pickupManager,
            IRandomizerEngine randomizerEngine,
            ILogger logger = null
        )
        {
            _factory = factory;
            _objectFinder = objectFinder;
            _pickupManager = pickupManager;
            _randomizerEngine = randomizerEngine;
            _logger = logger ?? new NullLogger();
        }

        public IPatchAction VisitPickup(PickupLocation location, Item item)
        {
            _logger.LogDebug($"GameObjectCreationVisitor is visiting PickupLocation {location.Identifier}");
            GameObject replacementGameObject = _factory.CreateGameObjectForItem(item);
            GameObject originalGameObject;
            try
            {
                originalGameObject = _objectFinder.FindObject(location.Selector);
            }
            catch (ObjectNotFoundException)
            {
                throw new GameObjectCreationException($"Could not find {location.Selector} for location {location.Identifier}");
            }

            RandomizerPickup randomizerPickup = replacementGameObject.GetComponent<RandomizerPickup>();
            if (randomizerPickup == null)
            {
                throw new GameObjectCreationException($"GameObject does not have RandomizerPickup component for location {location.Identifier}");
            }


            replacementGameObject.name = "Randomized " + item.Identifier + " at " + location.Identifier;
            replacementGameObject.transform.position = originalGameObject.transform.position;
            randomizerPickup.SetLocation(location);

            ReplacePickupAction replaceAction = new ReplacePickupAction(_pickupManager, originalGameObject, randomizerPickup);
            _logger.LogDebug($"GameObjectCreationVisitor has replaced {location.Selector} with {item.Identifier}");

            return new LoggableAction(replaceAction, _logger);
        }

        public IPatchAction VisitShard(ShardLocation location, Item item)
        {
            _logger.LogDebug($"GameObjectCreationVisitor is visiting ShardLocation {location.Identifier}");
            GameObject gameObject = _factory.CreateGameObjectForItem(item);

            RandomizerPickup randomizerPickup = gameObject.GetComponent<RandomizerPickup>();
            if (randomizerPickup == null)
            {
                throw new GameObjectCreationException($"GameObject does not have RandomizerPickup component for location {location.Identifier}");
            }

            gameObject.transform.position = location.Position;
            gameObject.name = "Randomized " + item.Identifier + " at " + location.Identifier;

            randomizerPickup.SetLocation(location);

            _logger.LogDebug($"GameObjectCreationVisitor has created {item.Identifier} at {location.Position}");
            CreatePickupAction createAction = new CreatePickupAction(_pickupManager, randomizerPickup);

            return new LoggableAction(createAction, _logger);
        }

        public IPatchAction VisitCrystalNpc(CrystalNpcLocation location, Item item)
        {
            _logger.LogDebug($"GameObjectCreationVisitor is visiting PickupLocation {location.Identifier}");
            GameObject replacementGameObject = _factory.CreateGameObjectForItem(item);
            GameObject originalGameObject;
            try
            {
                originalGameObject = _objectFinder.FindObject(location.Selector);
            }
            catch (ObjectNotFoundException)
            {
                throw new GameObjectCreationException($"Could not find GameObject {location.Selector} for location {location.Identifier}");
            }

            RandomizerPickup randomizerPickup = replacementGameObject.GetComponent<RandomizerPickup>();
            if (randomizerPickup == null)
            {
                throw new GameObjectCreationException($"GameObject does not have RandomizerPickup component for location {location.Identifier}");
            }

            replacementGameObject.transform.position = originalGameObject.transform.position;
            replacementGameObject.name = "Randomized " + item.Identifier + " at " + location.Identifier;

            randomizerPickup.SetLocation(location);
            _logger.LogDebug($"GameObjectCreationVisitor has replaced {location.Selector} with {item.Identifier}");
            ReplacePickupAction replaceAction = new ReplacePickupAction(_pickupManager, originalGameObject, randomizerPickup);

            return new LoggableAction(replaceAction, _logger);
        }

        public IPatchAction VisitLinearShop(LinearShopLocation location, Item item)
        {
            _logger.LogDebug($"GameObjectCreationVisitor is visiting LinearShopLocation {location.Identifier}");

            ShopReplacementData shopReplacement = _shopReplacementData.Find(data => data.LocationNames.Contains(location.Identifier));
            if (shopReplacement == null)
            {
                throw new GameObjectCreationException($"No shop replacement data found for {location.Identifier}");
            }

            GameObject npcObject = _objectFinder.FindObject(new ByName(shopReplacement.NpcName, typeof(RandomizerNpcTradingInteraction)));
            RandomizerNpcTradingInteraction interaction = npcObject.GetComponent<RandomizerNpcTradingInteraction>();
            if (interaction == null)
            {
                throw new GameObjectCreationException($"No RandomizerNpcTradingInteraction found for {shopReplacement.NpcName}");
            }

            int price = ComputePrice(location);
            RandomizedShopSlot shopSlot = new RandomizedShopSlot(location, item, price, location.DefaultCurrency);
            interaction.AddShopSlot(shopSlot, shopReplacement.LocationNames.IndexOf(location.Identifier));

            return new NullAction();
        }

        public IPatchAction VisitParallelShop(ChoiceShopLocation location, Item item)
        {
            _logger.LogDebug($"GameObjectCreationVisitor is visiting ChoiceShopLocation {location.Identifier}");

            GameObject originalGameObject;
            try
            {
                originalGameObject = _objectFinder.FindObject(location.Selector);
            }
            catch (ObjectNotFoundException)
            {
                throw new GameObjectCreationException($"Could not find GameObject {location.Selector} for location {location.Identifier}");
            }

            // First, we need to find the RandomizerNpcTradingInteraction that corresponds to this location
            ShopReplacementData shopReplacement = _shopReplacementData.Find(data => data.LocationNames.Contains(location.Identifier));
            if (shopReplacement == null)
            {
                throw new GameObjectCreationException($"No shop replacement data found for {location.Identifier}");
            }

            GameObject npcObject;
            try
            {
                npcObject = _objectFinder.FindObject(new ByName(shopReplacement.NpcName, typeof(RandomizerNpcTradingInteraction)));
            }
            catch (ObjectNotFoundException)
            {
                throw new GameObjectCreationException($"No RandomizerNpcTradingInteraction found for {shopReplacement.NpcName}");
            }
            RandomizerNpcTradingInteraction interaction = npcObject.GetComponent<RandomizerNpcTradingInteraction>();

            // Next, we need to create a RandomizedShopSlot for this location and item
            int price = ComputePrice(location);
            RandomizedShopSlot shopSlot = new RandomizedShopSlot(location, item, price, location.DefaultCurrency);

            // Then, we need to create the item pickup GameObject and assign the RandomizedShopSlot to it
            GameObject replacementGameObject = _factory.CreateGameObjectForItem(item);
            RandomizerPickup randomizerPickup = replacementGameObject.GetComponent<RandomizerPickup>();
            if (randomizerPickup == null)
            {
                throw new GameObjectCreationException($"GameObject does not have RandomizerPickup component for location {location.Identifier}");
            }

            replacementGameObject.transform.position = originalGameObject.transform.position;
            replacementGameObject.name = "Randomized " + item.Identifier + " at " + location.Identifier;

            randomizerPickup.SetLocation(location);
            randomizerPickup.ShopSlot = shopSlot;
            randomizerPickup.Owner = interaction.GetComponent<Npc>();
            _logger.LogDebug($"GameObjectCreationVisitor has replaced {location.Selector} with {item.Identifier}");

            ReplacePickupAction replaceAction = new ReplacePickupAction(_pickupManager, originalGameObject, randomizerPickup);

            return new LoggableAction(replaceAction, _logger);
        }

        public IPatchAction VisitDestroyable(DestroyableLocation location, Item item)
        {
            _logger.LogDebug($"GameObjectCreationVisitor is visiting DestroyableLocation {location.Identifier}");
            GameObject pickupGameObject = _factory.CreateGameObjectForItem(item);

            GameObject destroyableObject = _objectFinder.FindObject(location.DestroyableSelector);
            if (destroyableObject == null)
            {
                throw new GameObjectCreationException($"Could not find GameObject {location.DestroyableSelector} for location {location.Identifier}");
            }

            AddComponentAction<EventDestroyableComponent> addComponentAction = new AddComponentAction<EventDestroyableComponent>(destroyableObject);

            RandomizerPickup randomizerPickup = pickupGameObject.GetComponent<RandomizerPickup>();
            if (randomizerPickup == null)
            {
                throw new GameObjectCreationException($"GameObject does not have RandomizerPickup component for location {location.Identifier}");
            }

            pickupGameObject.transform.position = destroyableObject.transform.position;
            pickupGameObject.transform.position += location.Offset;
            pickupGameObject.name = "Randomized " + item.Identifier + " at " + location.Identifier;

            randomizerPickup.SetLocation(location);
            addComponentAction.OnComponentAdded += randomizerPickup.AssignDestroyable;
            _logger.LogDebug($"GameObjectCreationVisitor has replaced {location.DestroyableSelector} with {item.Identifier}");

            CreatePickupAction createAction = new CreatePickupAction(_pickupManager, randomizerPickup);

            IPatchAction removeOriginalItemAction = new NullAction();
            if (location.ItemSelector != null)
            {
                GameObject itemGameObject = _objectFinder.FindObject(location.ItemSelector);
                if (itemGameObject == null)
                {
                    throw new GameObjectCreationException($"Could not find GameObject {location.ItemSelector} for location {location.Identifier}");
                }
                pickupGameObject.transform.position = itemGameObject.transform.position;
                removeOriginalItemAction = new RemoveGameObjectAction(itemGameObject);
            }

            CompositeAction compositeAction = new CompositeAction("Patch Destroyable Location at " + location.Identifier);
            compositeAction.Add(addComponentAction);
            compositeAction.Add(createAction);
            compositeAction.Add(removeOriginalItemAction);

            return new LoggableAction(compositeAction, _logger);
        }

        public IPatchAction VisitMerchant(MerchantNpcLocation location, Item item)
        {
            _logger.LogDebug($"GameObjectCreationVisitor is visiting MerchantNpcLocation {location.Identifier}");
            GameObject gameObject = _factory.CreateGameObjectForItem(item);

            RandomizerPickup randomizerPickup = gameObject.GetComponent<RandomizerPickup>();
            if (randomizerPickup == null)
            {
                throw new GameObjectCreationException($"GameObject does not have RandomizerPickup component for location {location.Identifier}");
            }

            gameObject.transform.position = location.Position;
            gameObject.name = "Randomized " + item.Identifier + " at " + location.Identifier;

            randomizerPickup.SetLocation(location);

            _logger.LogDebug($"GameObjectCreationVisitor has created {item.Identifier} at {location.Position}");
            CreatePickupAction createAction = new CreatePickupAction(_pickupManager, randomizerPickup);

            return new LoggableAction(createAction, _logger);
        }

        public IPatchAction VisitDungeonReward(DungeonRewardLocation location, Item item)
        {
            // do nothing
            return new NullAction();
        }

        public IPatchAction VisitSpirit(SpiritLocation location, Item item)
        {
            // Spirit Locations do not create GameObjects, as those locations are handled by the RaceListener.
            return new NullAction();
        }

        private int ComputePrice(ShopLocation location)
        {
            if (location.DefaultCurrency == Currency.SuperCrystal)
            {
                // For Super Crystal, we use the ShopCostModifier percentage to compute the price.
                ShopCostModifier modifier = _randomizerEngine.GetSetting<ShopCostModifier>();
                float floatingPrice = modifier.Value * location.DefaultPrice / 100;

                return Mathf.RoundToInt(floatingPrice);
                
            }
            else if (location.DefaultCurrency == Currency.Scarab)
            {
                // For Scarab, we just return the ScarabItemsCost value.
                ScarabItemsCost scarabItemsCost = _randomizerEngine.GetSetting<ScarabItemsCost>();
                return scarabItemsCost.Value;
            }
            else
            {
                // Default case, return the original price
                return location.DefaultPrice;
            }
        }
    }

    public class GameObjectCreationException : System.Exception
    {
        public GameObjectCreationException(string message) : base(message) { }
    }
}

namespace MinishootRandomizer;

public enum ItemCategory
{
    Filler,
    Helpful,
    Progression,
    Token,
    Trap
}

abstract public class Item
{
    public const string AbyssMap = "Abyss Map";
    public const string Academician = "Academician";
    public const string AdvancedEnergy = "Advanced Energy";
    public const string AncientAstrolabe = "Ancient Astrolabe";
    public const string AncientTablet = "Ancient Tablet";
    public const string Bard = "Bard";
    public const string BeachMap = "Beach Map";
    public const string Blastshot = "Blastshot";
    public const string Blacksmith = "Blacksmith";
    public const string BlueForestMap = "Blue Forest Map";
    public const string Boost = "Boost";
    public const string BushMerchant = "Bush Merchant";
    public const string Compass = "Compass";
    public const string CrystalBullet = "Crystal Bullet";
    public const string D1BossKey = "Boss Key (Dungeon 1)";
    public const string D1Reward = "Dungeon 1 Reward";
    public const string D1SmallKey = "Small Key (Dungeon 1)";
    public const string D1SmallKeyRing = "Small Key Ring (Dungeon 1)";
    public const string D2BossKey = "Boss Key (Dungeon 2)";
    public const string D2Reward = "Dungeon 2 Reward";
    public const string D2SmallKey = "Small Key (Dungeon 2)";
    public const string D2SmallKeyRing = "Small Key Ring (Dungeon 2)";
    public const string D3BossKey = "Boss Key (Dungeon 3)";
    public const string D3Reward = "Dungeon 3 Reward";
    public const string D3SmallKey = "Small Key (Dungeon 3)";
    public const string D3SmallKeyRing = "Small Key Ring (Dungeon 3)";
    public const string D4Reward = "Dungeon 4 Reward";
    public const string DarkHeart = "Dark Heart";
    public const string DarkKey = "Dark Key";
    public const string Dash = "Dash";
    public const string DesertMap = "Desert Map";
    public const string EnchantedHeart = "Enchanted Heart";
    public const string EnchantedPowers = "Enchanted Powers";
    public const string EnergyCrystalShard = "Energy Crystal Shard";
    public const string Explorer = "Explorer";
    public const string Flameshot = "Flameshot";
    public const string FamilyChild = "Family Child";
    public const string FamilyParent1 = "Family Parent 1";
    public const string FamilyParent2 = "Family Parent 2";
    public const string FroggerMerchant = "Frogger Merchant";
    public const string GoldenCrystalHeart = "Golden Crystal Heart";
    public const string GreenMap = "Green Map";
    public const string Healer = "Healer";
    public const string HpCrystalShard = "HP Crystal Shard";
    public const string IdolOfProtection = "Idol of protection";
    public const string IdolOfSpirits = "Idol of spirits";
    public const string IdolOfTime = "Idol of time";
    public const string JarMerchant = "Jar Merchant";
    public const string JunkyardMap = "Junkyard Map";
    public const string LuckyHeart = "Lucky Heart";
    public const string TownMerchant = "Town Merchant";
    public const string Overcharge = "Overcharge";
    public const string PowerOfProtection = "Power of protection";
    public const string PowerOfSpirits = "Power of spirits";
    public const string PowerOfTime = "Power of time";
    public const string PrimordialCrystal = "Primordial Crystal";
    public const string PrimordialScarabDialog = "Primordial Scarab Dialog";
    public const string ProgressiveBoost = "Progressive Boost";
    public const string ProgressiveCannon = "Progressive Cannon";
    public const string ProgressiveDash = "Progressive Dash";
    public const string ProgressivePowerOfProtection = "Progressive Power of protection";
    public const string ProgressivePowerOfSpirits = "Progressive Power of spirits";
    public const string ProgressivePowerOfTime = "Progressive Power of time";
    public const string ProgressiveWallet = "Progressive Wallet";
    public const string RestorationEnhancer = "Restoration Enhancer";
    public const string Scarab = "Scarab";
    public const string ScarabCollector = "Scarab Collector";
    public const string ScarabKey = "Scarab Key";
    public const string Spirit = "Spirit";
    public const string SpiritDash = "Spirit Dash";
    public const string SunkenCityMap = "Sunken City Map";
    public const string Supershot = "Supershot";
    public const string Surf = "Surf";
    public const string SurfNormal = "Clean Surf";
    public const string SurfBlue = "Spirit Surf";
    public const string SurfSoiled = "Dirty Surf";
    public const string SurfDungeon = "Void Surf";
    public const string SurfGold = "Golden Surf";
    public const string SwampMap = "Swamp Map";
    public const string VengefulTalisman = "Vengeful Talisman";
    public const string VillageStar = "Village Star";
    public const string WoundedHeart = "Wounded Heart";

    private string _identifier;
    private ItemCategory _category;

    public string Identifier => _identifier;
    public ItemCategory Category => _category;

    public Item(string identifier, ItemCategory category)
    {
        _identifier = identifier;
        _category = category;
    }

    abstract public void Collect();

    public virtual string GetSpriteIdentifier()
    {
        return _identifier;
    }

    public virtual int GetOwnedQuantity()
    {
        return 0;
    }

    public virtual string GetName()
    {
        return _identifier;
    }
    
    public virtual bool CanServeAsATrap()
    {
        return _category != ItemCategory.Trap;
    }
}

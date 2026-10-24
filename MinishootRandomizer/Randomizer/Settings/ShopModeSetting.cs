namespace MinishootRandomizer;

public enum ShopMode
{
    Bounties,
    Wallet,
    Legacy
}

public class ShopModeSetting : ISetting
{
    public ShopMode Value { get; set; }

    public ShopModeSetting(ShopMode value)
    {
        Value = value;
    }
}

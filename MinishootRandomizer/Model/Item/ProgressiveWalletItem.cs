namespace MinishootRandomizer;

public class ProgressiveWalletItem : Item
{
    private const int MaxWallets = 2;

    public ProgressiveWalletItem(string identifier, ItemCategory category) : base(identifier, category)
    {
    }

    public override void Collect()
    {
        for (int i = 0; i < MaxWallets; i++)
        {
            if (!WorldState.Get("ProgressiveWallet" + i))
            {
                WorldState.Set("ProgressiveWallet" + i, true);
                return;
            }
        }
    }

    public override int GetOwnedQuantity()
    {
        int count = 0;
        for (int i = 0; i < MaxWallets; i++)
        {
            if (WorldState.Get("ProgressiveWallet" + i))
            {
                count++;
            }
        }

        return count;
    }

    public override string GetSpriteIdentifier()
    {
        return "SuperCrystalPlus";
    }
}

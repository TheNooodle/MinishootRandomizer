namespace MinishootRandomizer;

public class LoreItem : Item
{
    public LoreItem(string identifier, ItemCategory itemCategory) : base(identifier, itemCategory)
    {}

    public override void Collect()
    {
        int tabletIndex = GetTabletCount() + 1;
        WorldState.Set("LorePickupGiven" + tabletIndex, value: true);
        ReflectionHelper.InvokeStaticAction(typeof(NpcInteraction), "TabletGiven", tabletIndex);
    }

    public override int GetOwnedQuantity()
    {
        return GetTabletCount();
    }

    public static int GetTabletCount()
    {
        int count = 0;
        for (int i = 1; i <= 5; i++)
        {
            if (WorldState.Get("LorePickupGiven" + i))
            {
                count++;
            }
        }

        return count;
    }
}

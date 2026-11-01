namespace MinishootRandomizer;

public class SmallKeyRingItem : SmallKeyItem
{
    public SmallKeyRingItem(string identifier, ItemCategory category, int dungeonId) : base(identifier, category, dungeonId)
    {
    }

    public override void Collect()
    {
        int maxSmallKeyCount = GetMaxSmallKeyCount(DungeonId);
        PlayerState.DungeonKeys[DungeonId] = maxSmallKeyCount;
        ReflectionHelper.InvokeStaticAction(typeof(PlayerState), "KeysChanged");
        for (int i = 0; i < maxSmallKeyCount; i++)
        {
            WorldState.Set($"ObtainedD{DungeonId}SmallKey{i}", true);
        }
    }
}

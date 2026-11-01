using System.Collections.Generic;

namespace MinishootRandomizer;

public class SmallKeyItem : Item
{
    private static readonly Dictionary<int, int> _dungeonIdToSmallKeyCount = new()
    {
        { 1, 4 },
        { 2, 4 },
        { 3, 5 },
    };

    public static IReadOnlyDictionary<int, int> DungeonIdToSmallKeyCount => _dungeonIdToSmallKeyCount;

    public static int GetMaxSmallKeyCount(int dungeonId)
    {
        return _dungeonIdToSmallKeyCount[dungeonId];
    }

    public int DungeonId { get; private set; }

    public SmallKeyItem(string identifier, ItemCategory category, int dungeonId) : base(identifier, category)
    {
        DungeonId = dungeonId;
    }

    public override void Collect()
    {
        PlayerState.DungeonKeys[DungeonId] += 1;
        ReflectionHelper.InvokeStaticAction(typeof(PlayerState), "KeysChanged");
        int obtainedQuantity = GetObtainedQuantity();
        WorldState.Set($"ObtainedD{DungeonId}SmallKey{obtainedQuantity}", true);
    }

    public override string GetSpriteIdentifier()
    {
        return "Small Key";
    }

    public override int GetOwnedQuantity()
    {
        return GetObtainedQuantity();
    }

    private int GetObtainedQuantity()
    {
        int count = 0;
        string key = $"ObtainedD{DungeonId}SmallKey{count}";
        while (WorldState.Get(key))
        {
            count++;
            key = $"ObtainedD{DungeonId}SmallKey{count}";
        }

        return count;
    }
}

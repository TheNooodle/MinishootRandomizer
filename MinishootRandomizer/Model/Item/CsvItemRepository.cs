using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CsvHelper;

namespace MinishootRandomizer;

public class CsvItemRepository : IItemRepository
{
    private readonly IItemFactory _itemFactory;
    private readonly string _csvPath;
    private readonly ILogger _logger;
    private Dictionary<string, Item> _items = null;

    public CsvItemRepository(IItemFactory itemFactory, string csvPath, ILogger logger = null)
    {
        _itemFactory = itemFactory;
        _csvPath = csvPath;
        _logger = logger ?? new NullLogger();
    }

    public Item Get(string identifier)
    {
        if (_items == null)
        {
            LoadItems();
        }

        if (!_items.ContainsKey(identifier))
        {
            throw new ItemNotFoundException(identifier);
        }

        return _items[identifier];
    }

    public List<Item> GetAll()
    {
        if (_items == null)
        {
            LoadItems();
        }

        return new List<Item>(_items.Values);
    }

    private void LoadItems()
    {
        _items = new Dictionary<string, Item>();

        using Stream stream = StreamFactory.CreateStream(_csvPath);
        using StreamReader reader = new(stream);
        using CsvReader csv = new(reader, CultureInfo.InvariantCulture);
        csv.Read();
        csv.ReadHeader();
        while (csv.Read())
        {
            string itemName = csv.GetField("Name");

            Item item = _itemFactory.CreateItem(
                itemName,
                (ItemCategory)Enum.Parse(typeof(ItemCategory), csv.GetField<string>("Category"))
            );
            _items[item.Identifier] = item;
        }
    }
}

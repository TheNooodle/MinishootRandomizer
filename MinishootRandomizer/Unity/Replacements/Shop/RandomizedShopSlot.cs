namespace MinishootRandomizer;

public class RandomizedShopSlot
{
    private Item _item;
    private int _price;
    private Currency _currency;
    private Location _location = null;

    public Item Item => _item;
    public int Price => _price;
    public Currency Currency => _currency;
    public Location Location => _location;

    public RandomizedShopSlot(Item item, int price, Currency currency, Location location = null)
    {
        _location = location;
        _item = item;
        _price = price;
        _currency = currency;
    }
}

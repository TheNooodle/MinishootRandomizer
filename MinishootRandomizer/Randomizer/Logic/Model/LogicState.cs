using System.Collections.Generic;

namespace MinishootRandomizer;

public class LogicState
{
    private Dictionary<string, int> _itemCount = new();
    private List<ISetting> _settings = new();
    private HashSet<string> _completedEvents = new();
    private HashSet<string> _knownEvents = new();
    private Dictionary<Merchants, string> _merchantBounties = new();

    public void AddItemCount(Item item, int count = 1)
    {
        if (_itemCount.TryGetValue(item.Identifier, out int owned))
        {
            _itemCount[item.Identifier] = owned + count;
        }
        else
        {
            _itemCount.Add(item.Identifier, count);
        }
    }

    public void SetItemCount(Item item, int count = 1)
    {
        _itemCount[item.Identifier] = count;
    }

    public virtual bool HasItem(Item item, int count = 1)
    {
        return _itemCount.TryGetValue(item.Identifier, out int owned) && owned >= count;
    }

    public void SetSetting(ISetting setting)
    {
        ISetting existingSetting = _settings.Find(s => s.GetType() == setting.GetType());
        if (existingSetting != null)
        {
            _settings.Remove(existingSetting);
        }

        _settings.Add(setting);
    }

    public virtual T GetSetting<T>() where T : ISetting
    {
        foreach (ISetting setting in _settings)
        {
            if (setting is T typedSetting)
            {
                return typedSetting;
            }
        }

        return default;
    }

    public void SetEventCompleted(string eventName, bool completed = true)
    {
        if (completed)
        {
            _completedEvents.Add(eventName);
        }
        else
        {
            _completedEvents.Remove(eventName);
        }
    }

    public virtual bool IsEventCompleted(string eventName)
    {
        return _completedEvents.Contains(eventName);
    }

    public void SetEventKnown(string eventName, bool known = true)
    {
        if (known)
        {
            _knownEvents.Add(eventName);
        }
        else
        {
            _knownEvents.Remove(eventName);
        }
    }

    public virtual bool IsEventKnown(string eventName)
    {
        return _knownEvents.Contains(eventName);
    }

    public void SetMerchantBounty(Merchants merchant, string eventName)
    {
        _merchantBounties[merchant] = eventName;
    }

    public virtual bool TryGetMerchantBounty(Merchants merchant, out string eventName)
    {
        return _merchantBounties.TryGetValue(merchant, out eventName);
    }

    public virtual string GetCacheKey()
    {
        return LogicTolerance.Strict.ToString();
    }
}

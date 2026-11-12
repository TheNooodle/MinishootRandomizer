using System.Collections.Generic;

namespace MinishootRandomizer
{
    public interface IRandomizerEngine
    {
        public T GetSetting<T>() where T : ISetting;
        public List<LocationPool> GetLocationPools();
        public List<ISetting> GetSettings();
        public List<Location> GetRandomizedLocations();
        public Item PeekLocation(Location location);
        public Item CheckLocation(Location location);
        public bool IsLocationChecked(Location location);
        public void CompleteGoal(Goals goal);
        public bool IsGoalCompleted(Goals goal);
        public Event GetBounty(Merchants merchant);
        public bool IsEventCompleted(Event eventToCheck);
        public void MemorizeEvent(Event bounty);
        public bool IsEventKnown(Event bounty);
        public bool IsRandomized();
        public void SetContext(RandomizerContext context);
        public void Initialize();
        public void Dispose();
    }

    public class SettingNotSupported : System.Exception
    {
        public SettingNotSupported(string message) : base(message) { }
    }
}

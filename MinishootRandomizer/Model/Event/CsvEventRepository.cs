using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CsvHelper;

namespace MinishootRandomizer
{
    public class CsvEventRepository : IEventRepository
    {
        private readonly string _csvPath;
        private readonly ILogger _logger;

        private Dictionary<string, Event> _events = null;

        public CsvEventRepository(string csvPath, ILogger logger = null)
        {
            _csvPath = csvPath;
            _logger = logger ?? new NullLogger();
        }

        public Event Get(string identifier)
        {
            if (_events == null)
            {
                LoadEvents();
            }

            if (!_events.ContainsKey(identifier))
            {
                throw new EventNotFoundException(identifier);
            }

            return _events[identifier];
        }

        public List<Event> GetAll()
        {
            if (_events == null)
            {
                LoadEvents();
            }

            return new List<Event>(_events.Values);
        }

        private void LoadEvents()
        {
            _events = new Dictionary<string, Event>();

            using Stream stream = StreamFactory.CreateStream(_csvPath);
            using StreamReader reader = new(stream);
            using CsvReader csv = new(reader, CultureInfo.InvariantCulture);
            csv.Read();
            csv.ReadHeader();
            while (csv.Read())
            {
                try {
                    Event evt = new Event(
                        csv.GetField("Name"),
                        csv.GetField("Ingame description"),
                        csv.GetField("Region"),
                        csv.GetField("Logic rule"),
                        MapEventType(csv.GetField("Type"))
                    );
                    _events[evt.Identifier] = evt;
                } catch (InvalidEventException e) {
                    _logger.LogWarning(e.Message);
                }
            }
        }

        private EventType MapEventType(string type)
        {
            return type switch
            {
                "Boss" => EventType.Boss,
                "Encounter" => EventType.Encounter,
                "Goal" => EventType.Goal,
                _ => throw new InvalidEventException($"Invalid event type: {type}")
            };
        }
    }
}

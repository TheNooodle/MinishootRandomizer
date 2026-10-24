using System.Collections.Generic;

namespace MinishootRandomizer
{
    public interface IEventRepository
    {
        public Event Get(string identifier);
        public List<Event> GetAll();
    }

    public class EventNotFoundException : System.Exception
    {
        private readonly string _eventName;

        public string EventName => _eventName;

        public EventNotFoundException(string eventName) : base($"Event with identifier {eventName} not found")
        {
            _eventName = eventName;
        }
    }

    public class InvalidEventException : System.Exception
    {
        public InvalidEventException(string message) : base(message)
        {
        }
    }
}

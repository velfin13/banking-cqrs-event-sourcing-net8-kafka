using Banking.Cqrs.Core.Messages;

namespace Banking.Cqrs.Core.Events
{
    public class BaseEvent(string id) : Message(id)
    {
        public int Version { get; set; }
    }
}
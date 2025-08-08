namespace Banking.Cqrs.Core.Events
{
    public class AccountClosedEvent(string id) : BaseEvent(id)
    {
    }
}
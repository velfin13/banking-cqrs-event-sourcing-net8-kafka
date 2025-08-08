namespace Banking.Cqrs.Core.Events
{
    public class FoundsDepositedEvent(string id) : BaseEvent(id)
    {
        public double Amount { get; set; }
    }
}
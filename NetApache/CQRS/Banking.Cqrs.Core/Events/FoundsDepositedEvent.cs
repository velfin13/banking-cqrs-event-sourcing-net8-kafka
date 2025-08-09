namespace Banking.Cqrs.Core.Events
{
    public class FundsDepositedEvent(string id) : BaseEvent(id)
    {
        public double Amount { get; set; }
    }
}
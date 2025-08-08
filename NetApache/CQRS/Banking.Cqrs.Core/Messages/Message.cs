namespace Banking.Cqrs.Core.Messages
{
    public abstract class Message(string id)
    {
        public string Id { get; set; } = id;
    }
}
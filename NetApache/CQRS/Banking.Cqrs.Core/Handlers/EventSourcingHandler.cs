
using Banking.Cqrs.Core.Domain;

namespace Banking.Cqrs.Core.Handlers
{
    public interface IEventSourcingHandler<T>
    {
        Task Save(AgregateRoot aggregate);
        Task<T> GetById(string id);
    }
}
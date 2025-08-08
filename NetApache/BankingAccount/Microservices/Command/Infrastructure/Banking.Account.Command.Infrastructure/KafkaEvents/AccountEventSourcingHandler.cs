using Banking.Account.Command.Application.Aggregates;
using Banking.Cqrs.Core.Domain;
using Banking.Cqrs.Core.Handlers;
using Banking.Cqrs.Core.Infrastructure;

namespace Banking.Account.Command.Infrastructure.KafkaEvents
{
    public class AccountEventSourcingHandler : IEventSourcingHandler<AccountAggregate>
    {
        private readonly IEventStore _eventStore;

        public AccountEventSourcingHandler(IEventStore eventStore)
        {
            _eventStore = eventStore;
        }

        public async Task<AccountAggregate> GetById(string id)
        {
            var aggregate = new AccountAggregate();
            var events = await _eventStore.GetEvents(id);
            if (events != null && events.Count != 0)
            {
                aggregate.ReplayEvent(events);
                var lastEvent = events.Max(e => e.Version);
                aggregate.SetVersion(lastEvent);
            }

            return aggregate;
        }

        public async Task Save(AgregateRoot aggregate)
        {
            await _eventStore.SaveEvents(aggregate.Id, aggregate.GetUncommittedChanges(), aggregate.GetVersion());
            aggregate.MarkChangesAsCommitted();
        }
    }
}
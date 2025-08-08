using Banking.Cqrs.Core.Events;

namespace Banking.Cqrs.Core.Domain
{
    public abstract class AgregateRoot
    {
        public string Id { get; set; } = string.Empty;
        private int version = -1;

        List<BaseEvent> changes = [];

        public int GetVersion()
        {
            return version;
        }

        public void SetVersion(int version)
        {
            this.version = version;
        }

        public List<BaseEvent> GetUncommittedChanges()
        {
            return changes;
        }

        public void MarkChangesAsCommitted()
        {
            changes.Clear();
        }

        public void ApplyChange(BaseEvent @event, bool isNewEvent)
        {
            try
            {
                var ClassOfEvent = @event.GetType();
                var method = GetType().GetMethod("Apply", [ClassOfEvent]) ?? throw new InvalidOperationException($"No Apply method found for event type {ClassOfEvent.Name} in aggregate root {GetType().Name}");
                method.Invoke(this, [@event]);
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                if (isNewEvent)
                {
                    changes.Add(@event);
                }
            }
        }


        public void RaiseEvent(BaseEvent @event)
        {
            ApplyChange(@event, true);
        }

        public void ReplayEvent(IEnumerable<BaseEvent> @events)
        {
            foreach (var @event in @events)
            {
                ApplyChange(@event, false);
            }
        }
    }
}
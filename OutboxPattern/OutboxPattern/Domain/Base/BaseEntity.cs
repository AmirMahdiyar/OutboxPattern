using OutboxPattern.Domain.Contracts;

namespace OutboxPattern.Domain.Base
{
    public abstract class BaseEntity<TId> : IHasDomainEvents
    {
        private List<IDomainEvent> _domainEvents = new();
        public TId Id { get; protected set; }

        public IEnumerable<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();


        #region Behaviors
        public void AddEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
        public void ClearEventList() => _domainEvents.Clear();
        #endregion
    }
}

namespace OutboxPattern.Domain.Contracts
{
    public interface IHasDomainEvents
    {
        IEnumerable<IDomainEvent> DomainEvents { get; }
        void ClearEventList();
        void AddEvent(IDomainEvent domainEvent);
    }
}

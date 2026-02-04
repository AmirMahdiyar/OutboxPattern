using OutboxPattern.Domain.Contracts;

namespace OutboxPattern.Domain.Events.AccountEvents
{
    public class AccountCreated : IDomainEvent
    {
        public Guid AccountId { get; init; }
        public string Name { get; init; }
        public string PhoneNumber { get; init; }

        public AccountCreated(Guid accountId, string name, string phoneNumber)
        {
            AccountId = accountId;
            Name = name;
            PhoneNumber = phoneNumber;
        }

    }
}

using OutboxPattern.Domain.Base;

namespace OutboxPattern.Domain.Entities
{
    public class Wallet : BaseEntity<Guid>
    {
        private Wallet() { } // for ef

        public Wallet(Guid accountId)
        {
            Id = Guid.NewGuid();
            AccountId = accountId;
            Amount = 0;
        }

        public Decimal Amount { get; private set; }

        public Guid AccountId { get; private set; }


    }
}

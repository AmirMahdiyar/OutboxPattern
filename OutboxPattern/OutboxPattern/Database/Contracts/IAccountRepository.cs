using OutboxPattern.Domain.Entities;

namespace OutboxPattern.Database.Contracts
{
    public interface IAccountRepository
    {
        void AddAccount(Account account);
    }
}

using OutboxPattern.Database.Contracts;
using OutboxPattern.Domain.Entities;

namespace OutboxPattern.Database.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly OutboxDbContext _context;

        public AccountRepository(OutboxDbContext context)
        {
            _context = context;
        }

        public void AddAccount(Account account)
        {
            _context.Accounts.Add(account);
        }
    }
}

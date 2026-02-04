using Microsoft.EntityFrameworkCore.Storage;
using OutboxPattern.Database.Contracts;

namespace OutboxPattern.Database
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly OutboxDbContext _context;

        public UnitOfWork(OutboxDbContext context) => _context = context;

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _context.Database.BeginTransactionAsync();
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct)
            => await _context.SaveChangesAsync(ct);

    }
}

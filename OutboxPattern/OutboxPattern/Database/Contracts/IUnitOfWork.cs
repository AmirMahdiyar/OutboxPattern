using Microsoft.EntityFrameworkCore.Storage;

namespace OutboxPattern.Database.Contracts
{
    public interface IUnitOfWork
    {
        Task<IDbContextTransaction> BeginTransactionAsync();
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}

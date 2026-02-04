using Microsoft.EntityFrameworkCore;
using OutboxPattern.Database;
using OutboxPattern.Database.Contracts;
using OutboxPattern.Domain.Entities;
using OutboxPattern.Domain.Events.AccountEvents;
using Quartz;
using System.Text.Json;

namespace OutboxPattern.BackgroundWorkers
{
    public class HandlingAccountCreationJob : IJob
    {
        private readonly OutboxDbContext _context;
        private readonly IUnitOfWork _unitOfWork;

        public HandlingAccountCreationJob(OutboxDbContext context, IUnitOfWork unitOfWork)
        {
            _context = context;
            _unitOfWork = unitOfWork;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            var outboxMessages = await _context
                .OutboxMessages
                .Where(x => x.ProcessedOnUtc == null && x.Type == "AccountCreated")
                .Take(20)
                .ToListAsync();

            if (!outboxMessages.Any()) return;

            foreach (var outboxMessage in outboxMessages)
            {
                var message = JsonSerializer.Deserialize<AccountCreated>(outboxMessage.Content);
                var wallet = new Wallet(message!.AccountId);
                _context.Wallets.Add(wallet);
                outboxMessage.ProcessedOnUtc = DateTime.UtcNow;
            }
            await _context.SaveChangesAsync();

        }
    }
}

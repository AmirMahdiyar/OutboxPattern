using Microsoft.EntityFrameworkCore.Diagnostics;
using OutboxPattern.Database.Outbox;
using OutboxPattern.Domain.Contracts;
using System.Text.Json;

namespace OutboxPattern.Database.Interceptors
{
    public class EventInterceptor : SaveChangesInterceptor
    {
        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            var context = eventData.Context;

            var allEntries = context.ChangeTracker.Entries().ToList();

            var outboxMessages = context!
                .ChangeTracker
                .Entries<IHasDomainEvents>()
                .Select(x => x.Entity)
                .ToList()
                .SelectMany(x =>
                {
                    var domainEvents = x.DomainEvents.ToList();
                    x.ClearEventList();
                    return domainEvents;
                })
                .Select(x => new OutboxMessage()
                {
                    Id = Guid.NewGuid(),
                    Type = x.GetType().Name,
                    OccurredOnUtc = DateTime.UtcNow,
                    Content = JsonSerializer.Serialize(x, x.GetType())
                })
                .ToList();

            if (outboxMessages.Any())
            {
                context.Set<OutboxMessage>().AddRange(outboxMessages);
            }

            return await base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}

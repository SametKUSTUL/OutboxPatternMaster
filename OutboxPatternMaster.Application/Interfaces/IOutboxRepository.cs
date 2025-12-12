using OutboxPatternMaster.Domain.Entities;

namespace OutboxPatternMaster.Application.Interfaces;

public interface IOutboxRepository
{
    Task AddAsync(OutboxMessage message);
    Task<IEnumerable<OutboxMessage>> GetUnprocessedMessagesAsync(int batchSize);
    Task UpdateAsync(OutboxMessage message);
}

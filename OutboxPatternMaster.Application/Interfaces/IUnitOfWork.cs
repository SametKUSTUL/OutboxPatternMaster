namespace OutboxPatternMaster.Application.Interfaces;

public interface IUnitOfWork
{
    IOrderRepository Orders { get; }
    IOutboxRepository Outbox { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}

namespace MonitoringService.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IFlaggingDefinitionRepository FlaggingDefinitions { get; }
        // Add other repositories here as needed
        IFlaggingRuleRepository FlaggingRules { get; }
        Task<int> CommitAsync(CancellationToken cancellationToken = default);
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}

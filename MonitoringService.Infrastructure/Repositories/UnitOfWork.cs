using Microsoft.EntityFrameworkCore.Storage;
using MonitoringService.Application.Interfaces;
using MonitoringService.Infrastructure.Data;
namespace MonitoringService.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MonitoringServiceDbContext _context;
        private IFlaggingDefinitionRepository? _flaggingDefinitions;
        private IFlaggingRuleRepository? _flaggingRuleRepository;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(MonitoringServiceDbContext context)
        {
            _context = context;
        }

        public IFlaggingDefinitionRepository FlaggingDefinitions
        {
            get
            {
                _flaggingDefinitions ??= new FlaggingDefinitionRepository(_context);
                return _flaggingDefinitions;
            }
        }

        public IFlaggingRuleRepository FlaggingRules
        {
            get
            {
                _flaggingRuleRepository ??= new FlaggingRuleRepository(_context);
                return _flaggingRuleRepository;
            }
        }

        public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await _context.SaveChangesAsync(cancellationToken);

                if (_transaction != null)
                {
                    await _transaction.CommitAsync(cancellationToken);
                }
            }
            catch
            {
                await RollbackTransactionAsync(cancellationToken);
                throw;
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync(cancellationToken);
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}

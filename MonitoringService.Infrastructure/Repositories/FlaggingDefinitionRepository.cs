
using Microsoft.EntityFrameworkCore;
using MonitoringService.Application.Interfaces;
using MonitoringService.Domain.Entities;
using MonitoringService.Infrastructure.Data;

namespace MonitoringService.Infrastructure.Repositories
{
    public class FlaggingDefinitionRepository : IFlaggingDefinitionRepository
    {
        private readonly MonitoringServiceDbContext _context;

        public FlaggingDefinitionRepository(MonitoringServiceDbContext context)
        {
            _context = context;
        }

        public async Task<FlaggingDefinition?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.FlaggingDefinitions
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.FlaggingDefinitionId == id, cancellationToken);
        }

        public async Task<FlaggingDefinition?> GetByFlagCodeAsync(string flagCode, CancellationToken cancellationToken = default)
        {
            return await _context.FlaggingDefinitions
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.FlagCode == flagCode, cancellationToken);
        }

        public async Task<IEnumerable<FlaggingDefinition>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.FlaggingDefinitions
                .AsNoTracking()
                .OrderBy(f => f.FlagCode)
                .ToListAsync(cancellationToken);
        }

        public async Task AddAsync(FlaggingDefinition entity, CancellationToken cancellationToken = default)
        {
            await _context.FlaggingDefinitions.AddAsync(entity, cancellationToken);
        }

        public void Update(FlaggingDefinition entity)
        {
            _context.FlaggingDefinitions.Update(entity);
        }

        public void Delete(FlaggingDefinition entity)
        {
            _context.FlaggingDefinitions.Remove(entity);
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.FlaggingDefinitions
                .AnyAsync(f => f.FlaggingDefinitionId == id, cancellationToken);
        }

        public async Task<bool> FlagCodeExistsAsync(string flagCode, int? excludeId = null, CancellationToken cancellationToken = default)
        {
            var query = _context.FlaggingDefinitions.Where(f => f.FlagCode == flagCode);

            if (excludeId.HasValue)
            {
                query = query.Where(f => f.FlaggingDefinitionId != excludeId.Value);
            }

            return await query.AnyAsync(cancellationToken);
        }
    }
}

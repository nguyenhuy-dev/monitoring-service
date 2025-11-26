
using MonitoringService.Domain.Entities;
using System.Data;

namespace MonitoringService.Application.Interfaces
{
    public interface IFlaggingDefinitionRepository
    {
        Task<FlaggingDefinition?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<FlaggingDefinition?> GetByFlagCodeAsync(string flagCode, CancellationToken cancellationToken = default);
        Task<IEnumerable<FlaggingDefinition>> GetAllAsync(CancellationToken cancellationToken = default);
        Task AddAsync(FlaggingDefinition entity, CancellationToken cancellationToken = default);
        void Update(FlaggingDefinition entity);
        void Delete(FlaggingDefinition entity);
        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> FlagCodeExistsAsync(string flagCode, int? excludeId = null, CancellationToken cancellationToken = default);

    }
}

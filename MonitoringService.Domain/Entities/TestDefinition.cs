using Microsoft.EntityFrameworkCore;
namespace MonitoringService.Domain.Entities
{
    [Index(nameof(TestCode))]
    public class TestDefinition
    {
        public int TestDefinitionId { get; set; }

        public string TestName { get; set; } = default!;

        public string TestCode { get; set; } = default!;

        public string Unit { get; set; } = default!;

        public bool? Gender { get; set; }

        public bool IsActive { get; set; }

        public string? TestDefinitionDescription { get; set; }
    }
}

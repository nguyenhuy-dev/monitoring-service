
namespace MonitoringService.Application.Dtos
{
    public class FlaggingRuleDto
    {
        public int FlaggingRuleId { get; set; }
        public int TestDefinitionId { get; set; }
        public int FlaggingDefinitionId { get; set; }
        public double? LowerLimit { get; set; }
        public double? UpperLimit { get; set; }
        public double Tolerance { get; set; }

        // Navigation properties
        public string? TestDefinitionName { get; set; }
        public string? FlagCode { get; set; }
        public string? FlagDescription { get; set; }
    }
}

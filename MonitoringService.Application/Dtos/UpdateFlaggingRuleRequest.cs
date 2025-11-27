namespace MonitoringService.Application.Dtos
{
    public class UpdateFlaggingRuleRequest
    {
        public int TestDefinitionId { get; set; }
        public int FlaggingDefinitionId { get; set; }
        public double? LowerLimit { get; set; }
        public double? UpperLimit { get; set; }
        public double Tolerance { get; set; }
    }
}

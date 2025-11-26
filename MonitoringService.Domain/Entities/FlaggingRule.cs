namespace MonitoringService.Domain.Entities
{
    public class FlaggingRule
    {
        public int FlaggingRuleId { get; set; }

        public int TestDefinitionId { get; set; }

        public int FlaggingDefinitionId { get; set; }

        public double ReferenceValue { get; set; }

        public double Tolerance { get; set; }

        public TestDefinition? TestDefinition { get; set; }

        public FlaggingDefinition? FlaggingDefinition { get; set; }
    }
}

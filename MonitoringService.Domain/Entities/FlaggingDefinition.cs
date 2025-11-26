namespace MonitoringService.Domain.Entities
{
    public class FlaggingDefinition
    {
        public int FlaggingDefinitionId { get; set; }

        public string FlagCode { get; set; } = default!;

        public string FlagDescription { get; set; } = default!;
    }
}

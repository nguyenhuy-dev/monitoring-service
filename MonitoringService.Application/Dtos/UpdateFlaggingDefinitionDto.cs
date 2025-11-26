
namespace MonitoringService.Application.Dtos
{
    public class UpdateFlaggingDefinitionDto
    {
        public int FlaggingDefinitionId { get; set; }
        public string FlagCode { get; set; } = default!;
        public string FlagDescription { get; set; } = default!;
    }
}

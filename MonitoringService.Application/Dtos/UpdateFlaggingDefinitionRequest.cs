
namespace MonitoringService.Application.Dtos
{
    public class UpdateFlaggingDefinitionRequest
    {
        public string FlagCode { get; set; } = default!;
        public string FlagDescription { get; set; } = default!;
    }
}

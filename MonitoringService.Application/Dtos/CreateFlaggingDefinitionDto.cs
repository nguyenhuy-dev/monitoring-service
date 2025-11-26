
namespace MonitoringService.Application.Dtos
{
    public class CreateFlaggingDefinitionDto
    {
        public string FlagCode { get; set; } = default!;

        public string FlagDescription { get; set; } = default!;
    }
}

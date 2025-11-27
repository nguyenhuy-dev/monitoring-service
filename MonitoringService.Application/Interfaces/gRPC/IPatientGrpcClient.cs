using MonitoringService.Application.Dtos.gRPC.GetAllPatients;
namespace MonitoringService.Application.Interfaces.gRPC
{
    public interface IPatientGrpcClient
    {
        /// <summary>
        ///     Gets all patients from patient service via gRPC
        /// </summary>
        /// <param name="cancellation">Cancellation token</param>
        /// <returns>List of patients</returns>
        Task<List<PatientDto>> GetAllPatients(CancellationToken cancellation);
    }
}

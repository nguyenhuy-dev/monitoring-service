using MonitoringService.Application.Dtos.gRPCs.GetPrivileges;
namespace MonitoringService.Application.Interfaces.gRPC
{
    /// <summary>
    ///     Interface for Privilege gRPC Client.
    /// </summary>
    public interface IPrivilegeGrpcClient
    {
        /// <summary>
        ///     Gets the privileges asynchronous.
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<PrivilegeDto>> GetPrivilegesAsync();
    }
}

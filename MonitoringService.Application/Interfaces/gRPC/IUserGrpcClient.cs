using MonitoringService.Application.Dtos.gRPC.GetAllUsers;
namespace MonitoringService.Application.Interfaces.gRPC
{
    public interface IUserGrpcClient
    {
        /// <summary>
        ///     Gets all users from IAM service via gRPC
        /// </summary>
        /// <param name="cancellation">Cancellation token</param>
        /// <returns>List of users</returns>
        Task<List<UserDto>> GetAllUsers(CancellationToken cancellation);

        Task<UserDto?> GetUserById(Guid userId, CancellationToken cancellation);
    }
}

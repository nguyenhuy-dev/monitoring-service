using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
namespace MonitoringService.Infrastructure.Data
{
    public class MonitoringServiceDbContextFactory : IDesignTimeDbContextFactory<MonitoringServiceDbContext>
    {
        public MonitoringServiceDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../MonitoringService.API"))
                .AddUserSecrets("0ccdc8df-2ef4-445f-ad1b-10f5a71d641a")
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<MonitoringServiceDbContext>();
            optionsBuilder.UseNpgsql(connectionString);

            return new MonitoringServiceDbContext(optionsBuilder.Options);
        }
    }
}

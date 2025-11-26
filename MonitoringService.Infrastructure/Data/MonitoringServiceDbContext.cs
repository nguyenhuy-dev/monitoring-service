using Microsoft.EntityFrameworkCore;
using MonitoringService.Domain.Entities;
using System.Reflection;
namespace MonitoringService.Infrastructure.Data
{
    public class MonitoringServiceDbContext(DbContextOptions<MonitoringServiceDbContext> options) : DbContext(options)
    {
        public DbSet<TestDefinition> TestDefinitions { get; set; }

        public DbSet<FlaggingDefinition> FlaggingDefinitions { get; set; }

        public DbSet<FlaggingRule> FlaggingRules { get; set; }

        public DbSet<TestResultRaw> TestResultRaws { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.HasDefaultSchema("public");
        }
    }
}

using Microsoft.EntityFrameworkCore;
using MonitoringService.API.gRPC.Services;
using MonitoringService.Application;
using MonitoringService.Application.Interfaces;
using MonitoringService.Infrastructure.Data;
using MonitoringService.Infrastructure.Repositories;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var configuration = builder.Configuration;

configuration.AddJsonFile("/run/secrets/secrets_file", true);

builder.Services.AddDbContext<MonitoringServiceDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ITestDefinitionRepository, TestDefinitionRepository>();
builder.Services.AddScoped<IFlaggingRuleRepository, FlaggingRuleRepository>();

var applicationAssembly = typeof(IAssemblyReference).Assembly;
builder.Services.AddMediatR(cfg =>
    {
        cfg.RegisterServicesFromAssemblies(applicationAssembly);
    }
);

builder.Services.AddGrpc();


var app = builder.Build();

app.MapOpenApi();

app.UseHttpsRedirection();

app.MapControllers();

app.MapGrpcService<TestDefinitionGrpcService>();
app.MapGrpcService<FlaggingRuleGrpcService>();

await app.RunAsync();

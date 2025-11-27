using Microsoft.EntityFrameworkCore;
using MonitoringService.API.gRPC.Services;
using MonitoringService.Application;
using MonitoringService.Application.Interfaces;
using MonitoringService.Infrastructure.Data;
using MonitoringService.Infrastructure.Repositories;
using Scalar.AspNetCore;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var configuration = builder.Configuration;

configuration.AddJsonFile("/run/secrets/secrets_file", true);

builder.Services.AddDbContext<MonitoringServiceDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ITestDefinitionRepository, TestDefinitionRepository>();
builder.Services.AddScoped<IFlaggingDefinitionRepository, FlaggingDefinitionRepository>();
builder.Services.AddScoped<IFlaggingRuleRepository, FlaggingRuleRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var applicationAssembly = typeof(IAssemblyReference).Assembly;
builder.Services.AddMediatR(cfg =>
    {
        cfg.RegisterServicesFromAssemblies(applicationAssembly);
    }
);

builder.Services.AddGrpc();


var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference().AllowAnonymous();

app.UseHttpsRedirection();

app.MapControllers();

app.MapGrpcService<TestDefinitionGrpcService>();

app.Run();

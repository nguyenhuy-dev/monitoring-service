using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MonitoringService.API.gRPC.Services;
using MonitoringService.API.Middleware;
using MonitoringService.API.Middleware.Authentication;
using MonitoringService.API.Middleware.Authorization;
using MonitoringService.Application;
using MonitoringService.Application.Behaviors;
using MonitoringService.Application.Interfaces;
using MonitoringService.Application.Interfaces.EventBus;
using MonitoringService.Infrastructure.Data;
using MonitoringService.Infrastructure.EventBus;
using MonitoringService.Infrastructure.EventBus.Kafka;
using MonitoringService.Infrastructure.Repositories;
using MonitoringService.Infrastructure.Services;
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
builder.Services.AddScoped<ITestResultRawRepository, TestResultRawRepository>();

var applicationAssembly = typeof(IAssemblyReference).Assembly;
var infrastructureAssembly = typeof(MonitoringService.Infrastructure.IAssemblyReference).Assembly;
builder.Services.AddMediatR(cfg =>
    {
        cfg.RegisterServicesFromAssemblies(applicationAssembly, infrastructureAssembly);
        cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
    }
);
builder.Services.AddValidatorsFromAssembly(applicationAssembly);

builder.Services.AddGrpc();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});

builder.Services.AddAuthentication("JwtBearer")
    .AddScheme<LabAuthenticationSchemeOptions, LabAuthenticationHandler>("JwtBearer", configureOptions =>
        {
            var sectionJwt = configuration.GetSection("Jwt");
            configureOptions.IssuerSigningKey = sectionJwt["SigningKey"] ?? throw new InvalidDataException("'SigningKey' can't be read.");
            configureOptions.ValidIssuer = sectionJwt["Issuer"] ?? throw new InvalidDataException("'Issuer' can't be read.");
            configureOptions.ValidAudience = sectionJwt["Audience"] ?? throw new InvalidDataException("'Audience' can't be read.");
        }
    );
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IAuthorizationCacheService, AuthorizationCacheService>();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, DynamicAuthorizationPolicyProvider>();
builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();

builder.AddKafkaProducer("kafka");
var kafkaTopic = configuration["EVENT_PUBLISHING_TOPICS"];
if (!string.IsNullOrEmpty(kafkaTopic))
    builder.AddKafkaEventPublisher(kafkaTopic);
else
    builder.Services.AddTransient<IEventPublisher, NullEventPublisher>();

var eventConsumingTopics = configuration["EVENT_CONSUMING_TOPICS"];
if (!string.IsNullOrEmpty(eventConsumingTopics))
    builder.AddKafkaEventConsumer(options =>
        {
            options.ServiceName = "MonitoringService";
            options.KafkaGroupId = "monitoring";
            options.Topics.AddRange(eventConsumingTopics.Split(','));
            options.IntegrationEventFactory = IntegrationEventFactory.Instance;
        }
    );
else
    throw new InvalidDataException("'EVENT_CONSUMING_TOPICS' cannot be null.");


var app = builder.Build();

app.MapOpenApi();

app.MapGet("/", () => Results.Ok("Welcome to Monitoring Service")).AllowAnonymous();
app.MapScalarApiReference().AllowAnonymous();

app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseMiddleware<AuthenticationGateMiddleware>();
app.UseAuthorization();

app.MapControllers();

app.MapGrpcService<TestDefinitionGrpcService>();
app.MapGrpcService<FlaggingRuleGrpcService>();

await app.MigrateDbContextAsync<MonitoringServiceDbContext>();

await app.RunAsync();

using FluentValidation;
using LoLCoach.EventBus.RabbitMQ.Extensions;
using LoLCoach.RiotApi.Client.Extensions;
using LoLCoach.Summoner.API.Middleware;
using LoLCoach.Summoner.Application.Commands;
using LoLCoach.Summoner.Application.Mappings;
using LoLCoach.Summoner.Application.Validators;
using LoLCoach.Summoner.Infrastructure.Extensions;
using LoLCoach.Summoner.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ============================================
// Serilog Configuration
// ============================================
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Service", "Summoner.API")
    .WriteTo.Console()
    .WriteTo.Seq(builder.Configuration["Seq:ServerUrl"] ?? "http://localhost:5341")
    .CreateLogger();

builder.Host.UseSerilog();

// ============================================
// Add services to the container
// ============================================

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "LoL Coach - Summoner API",
        Version = "v1",
        Description = "API for analyzing League of Legends summoner profiles"
    });
});

// MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(AnalyzeSummonerCommand).Assembly));

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<AnalyzeSummonerCommandValidator>();

// AutoMapper
builder.Services.AddAutoMapper(typeof(SummonerMappingProfile).Assembly);

// Infrastructure (EF Core, Redis, Repositories)
builder.Services.AddInfrastructure(builder.Configuration);

// Riot API Client
builder.Services.AddRiotApiClient(builder.Configuration);

// RabbitMQ Event Bus
builder.Services.AddRabbitMQEventBus(
    builder.Configuration["RabbitMQ:Host"] ?? "localhost",
    builder.Configuration["RabbitMQ:Username"] ?? "guest",
    builder.Configuration["RabbitMQ:Password"] ?? "guest");

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// OpenTelemetry
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("Summoner.API"))
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddEntityFrameworkCoreInstrumentation()
        .AddSource("Summoner.API")
        .AddOtlpExporter(options =>
        {
            options.Endpoint = new Uri(builder.Configuration["Jaeger:Endpoint"] ?? "http://localhost:4317");
        }))
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddPrometheusExporter());

// Health Checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<SummonerDbContext>();

// ============================================
// Build Application
// ============================================

var app = builder.Build();

// ============================================
// Configure the HTTP request pipeline
// ============================================

// Middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.MapHealthChecks("/health");

// Prometheus metrics endpoint
app.MapPrometheusScrapingEndpoint();

// ============================================
// Database Migration
// ============================================

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<SummonerDbContext>();

    try
    {
        Log.Information("Applying SummonerDb migrations...");
        await dbContext.Database.MigrateAsync();
        Log.Information("SummonerDb migrations applied successfully");
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Error applying SummonerDb migrations");
        throw;
    }
}

// ============================================
// Run Application
// ============================================

try
{
    Log.Information("Starting Summoner.API");
    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
using LoLCoach.LiveCoach.API.Hubs;
using LoLCoach.LiveCoach.API.Services;
using LoLCoach.LiveCoach.Application.Commands;
using LoLCoach.LiveCoach.Infrastructure.Extensions;
using LoLCoach.RiotApi.Client.Extensions;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.Seq(builder.Configuration["Seq:ServerUrl"] ?? "http://localhost:5341")
    .Enrich.WithProperty("Service", "LiveCoach.API")
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(GetLiveGameRecommendationCommand).Assembly));

// Riot API + DDragon
builder.Services.AddRiotApiClient(builder.Configuration);

// LiveCoach Infrastructure (MongoDB matchup data + IMatchupRecommendationService)
builder.Services.AddLiveCoachInfrastructure(builder.Configuration);

// SignalR
builder.Services.AddSignalR();

// Background Service
builder.Services.AddHostedService<LiveGameMonitorService>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins(
            "http://localhost:3000",
            "http://localhost:5173",
            "http://localhost:8080",
            "http://127.0.0.1:8080" 
        )
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseHttpsRedirection();
app.MapControllers();

// SignalR Hub endpoint
app.MapHub<CoachingHub>("/hubs/coaching");

try
{
    Log.Information("Starting LiveCoach.API");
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
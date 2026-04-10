using LoLCoach.DataCollector.Application.Commands;
using LoLCoach.DataCollector.Application.Interfaces;
using LoLCoach.DataCollector.Worker.Configuration;
using LoLCoach.DataCollector.Worker.Persistence;
using LoLCoach.DataCollector.Worker.Workers;
using LoLCoach.EventBus.RabbitMQ.Extensions;
using LoLCoach.RiotApi.Client.Extensions;
using LoLCoach.Summoner.Infrastructure.Extensions;
using LoLCoach.Summoner.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.WithProperty("Service", "DataCollector.Worker")
    .WriteTo.Console()
    .WriteTo.Seq(builder.Configuration["Seq:ServerUrl"] ?? "http://localhost:5341")
    .CreateLogger();

builder.Services.AddSerilog();
builder.Services.Configure<DataCollectionSettings>(builder.Configuration.GetSection("DataCollection"));

builder.Services.AddSingleton<IMongoClient>(_ =>
    new MongoClient(builder.Configuration.GetConnectionString("MongoDB") ?? "mongodb://localhost:27017/lolcoach_analytics"));
builder.Services.AddSingleton(sp => sp.GetRequiredService<IMongoClient>().GetDatabase("lolcoach_analytics"));
builder.Services.AddSingleton<ICollectionStateRepository, CollectionStateRepository>();

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CollectMatchDataCommand).Assembly));

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddRiotApiClient(builder.Configuration);

builder.Services.AddRabbitMQEventBus(
    builder.Configuration["RabbitMQ:Host"] ?? "localhost",
    builder.Configuration["RabbitMQ:Username"] ?? "lolcoach",
    builder.Configuration["RabbitMQ:Password"] ?? "lolcoach123");

builder.Services.AddHostedService<MatchCollectionWorker>();

var host = builder.Build();

using (var scope = host.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<SummonerDbContext>();

    try
    {
        Log.Information("Applying SummonerDb migrations from DataCollector.Worker...");
        await dbContext.Database.MigrateAsync();
        Log.Information("SummonerDb migrations applied successfully");
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Error applying SummonerDb migrations from DataCollector.Worker");
        throw;
    }
}

try
{
    Log.Information("Starting DataCollector Worker");
    await host.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Worker terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
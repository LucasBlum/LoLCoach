// ========================================
// LoLCoach.Summoner.Domain/Entities/Summoner.cs
// ========================================

namespace LoLCoach.Summoner.Domain.Entities;

public class Summoner : BaseEntity
{
    public string Puuid { get; private set; }
    public string Name { get; private set; }
    public string Region { get; private set; }
    public int SummonerLevel { get; private set; }
    public long ProfileIconId { get; private set; }
    public DateTime LastUpdated { get; private set; }

    private readonly List<MatchParticipant> _matches = new();
    public IReadOnlyCollection<MatchParticipant> Matches => _matches.AsReadOnly();

    private Summoner() { } // EF Core

    public static Summoner Create(string puuid, string name, string region, int level, long iconId)
    {
        return new Summoner
        {
            Id = Guid.NewGuid(),
            Puuid = puuid ?? throw new ArgumentNullException(nameof(puuid)),
            Name = name ?? throw new ArgumentNullException(nameof(name)),
            Region = region ?? throw new ArgumentNullException(nameof(region)),
            SummonerLevel = level,
            ProfileIconId = iconId,
            LastUpdated = DateTime.UtcNow
        };
    }

    public void UpdateProfile(string name, int level, long iconId)
    {
        Name = name;
        SummonerLevel = level;
        ProfileIconId = iconId;
        LastUpdated = DateTime.UtcNow;
    }

    public void AddMatch(MatchParticipant participant)
    {
        _matches.Add(participant);
    }
}

// ========================================
// LoLCoach.Summoner.Domain/ValueObjects/SummonerStats.cs
// ========================================

namespace LoLCoach.Summoner.Domain.ValueObjects;

public record SummonerStats
{
    public double WinRate { get; init; }
    public double AverageKDA { get; init; }
    public double AverageCS { get; init; }
    public int TotalGames { get; init; }
    public int Wins { get; init; }
    public int Losses { get; init; }
    public Dictionary<int, ChampionStats> ChampionStatistics { get; init; } = new();

    public static SummonerStats Calculate(IEnumerable<MatchParticipant> matches)
    {
        var matchList = matches.ToList();
        if (!matchList.Any())
            return new SummonerStats();

        var totalGames = matchList.Count;
        var wins = matchList.Count(m => m.Win);

        var avgKDA = matchList.Average(m => 
            m.Deaths == 0 ? (m.Kills + m.Assists) : (m.Kills + m.Assists) / (double)m.Deaths
        );

        var avgCS = matchList.Average(m => m.TotalMinionsKilled + m.NeutralMinionsKilled);

        var championStats = matchList
            .GroupBy(m => m.ChampionId)
            .ToDictionary(
                g => g.Key,
                g => new ChampionStats
                {
                    ChampionId = g.Key,
                    Games = g.Count(),
                    Wins = g.Count(m => m.Win),
                    WinRate = g.Count(m => m.Win) / (double)g.Count() * 100,
                    AverageKDA = g.Average(m => 
                        m.Deaths == 0 ? (m.Kills + m.Assists) : (m.Kills + m.Assists) / (double)m.Deaths
                    )
                }
            );

        return new SummonerStats
        {
            TotalGames = totalGames,
            Wins = wins,
            Losses = totalGames - wins,
            WinRate = wins / (double)totalGames * 100,
            AverageKDA = avgKDA,
            AverageCS = avgCS,
            ChampionStatistics = championStats
        };
    }
}

public record ChampionStats
{
    public int ChampionId { get; init; }
    public int Games { get; init; }
    public int Wins { get; init; }
    public double WinRate { get; init; }
    public double AverageKDA { get; init; }
}

// ========================================
// LoLCoach.Summoner.Domain/Aggregates/SummonerProfile.cs
// ========================================

namespace LoLCoach.Summoner.Domain.Aggregates;

public class SummonerProfile
{
    public Summoner Summoner { get; private set; }
    public SummonerStats Statistics { get; private set; }
    public List<Match> RecentMatches { get; private set; }

    private SummonerProfile() { }

    public static SummonerProfile Create(
        Summoner summoner, 
        IEnumerable<MatchParticipant> participants,
        List<Match> matches)
    {
        return new SummonerProfile
        {
            Summoner = summoner,
            Statistics = SummonerStats.Calculate(participants),
            RecentMatches = matches
        };
    }
}

// ========================================
// LoLCoach.Summoner.Application/Commands/AnalyzeSummonerCommand.cs
// ========================================

namespace LoLCoach.Summoner.Application.Commands;

public record AnalyzeSummonerCommand : IRequest<Result<SummonerProfileDto>>
{
    public string SummonerName { get; init; }
    public string Region { get; init; }
    public int MatchCount { get; init; } = 20;
}

public class AnalyzeSummonerCommandValidator : AbstractValidator<AnalyzeSummonerCommand>
{
    public AnalyzeSummonerCommandValidator()
    {
        RuleFor(x => x.SummonerName)
            .NotEmpty()
            .MaximumLength(100)
            .Matches("^[a-zA-Z0-9 ]+$");

        RuleFor(x => x.Region)
            .NotEmpty()
            .Must(BeValidRegion)
            .WithMessage("Invalid region code");

        RuleFor(x => x.MatchCount)
            .InclusiveBetween(1, 50);
    }

    private bool BeValidRegion(string region)
    {
        var validRegions = new[] { "br1", "na1", "euw1", "eun1", "kr", "jp1", "la1", "la2", "oc1", "ru", "tr1" };
        return validRegions.Contains(region.ToLower());
    }
}

// ========================================
// LoLCoach.Summoner.Application/Handlers/AnalyzeSummonerCommandHandler.cs
// ========================================

namespace LoLCoach.Summoner.Application.Handlers;

public class AnalyzeSummonerCommandHandler : IRequestHandler<AnalyzeSummonerCommand, Result<SummonerProfileDto>>
{
    private readonly ISummonerRepository _summonerRepository;
    private readonly IMatchRepository _matchRepository;
    private readonly IRiotApiClient _riotApiClient;
    private readonly ICacheService _cacheService;
    private readonly IEventBus _eventBus;
    private readonly ILogger<AnalyzeSummonerCommandHandler> _logger;

    public AnalyzeSummonerCommandHandler(
        ISummonerRepository summonerRepository,
        IMatchRepository matchRepository,
        IRiotApiClient riotApiClient,
        ICacheService cacheService,
        IEventBus eventBus,
        ILogger<AnalyzeSummonerCommandHandler> logger)
    {
        _summonerRepository = summonerRepository;
        _matchRepository = matchRepository;
        _riotApiClient = riotApiClient;
        _cacheService = cacheService;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task<Result<SummonerProfileDto>> Handle(
        AnalyzeSummonerCommand request, 
        CancellationToken cancellationToken)
    {
        try
        {
            // 1. Check cache
            var cacheKey = $"summoner:{request.Region}:{request.SummonerName}";
            var cachedProfile = await _cacheService.GetAsync<SummonerProfileDto>(cacheKey);
            
            if (cachedProfile != null)
            {
                _logger.LogInformation("Cache hit for summoner {Name}", request.SummonerName);
                return Result<SummonerProfileDto>.Success(cachedProfile);
            }

            // 2. Fetch from Riot API
            var summonerData = await _riotApiClient.GetSummonerByNameAsync(
                request.SummonerName, 
                request.Region, 
                cancellationToken);

            if (summonerData == null)
                return Result<SummonerProfileDto>.Failure("Summoner not found");

            // 3. Get or create summoner entity
            var summoner = await _summonerRepository.GetByPuuidAsync(summonerData.Puuid)
                ?? Domain.Entities.Summoner.Create(
                    summonerData.Puuid,
                    summonerData.Name,
                    request.Region,
                    summonerData.SummonerLevel,
                    summonerData.ProfileIconId);

            summoner.UpdateProfile(summonerData.Name, summonerData.SummonerLevel, summonerData.ProfileIconId);

            // 4. Fetch match history
            var matchIds = await _riotApiClient.GetMatchIdsByPuuidAsync(
                summonerData.Puuid,
                request.Region,
                request.MatchCount,
                cancellationToken);

            var matches = new List<Match>();
            var participants = new List<MatchParticipant>();

            foreach (var matchId in matchIds)
            {
                var match = await _matchRepository.GetByMatchIdAsync(matchId);
                
                if (match == null)
                {
                    var matchData = await _riotApiClient.GetMatchByIdAsync(matchId, request.Region, cancellationToken);
                    match = Match.Create(matchData);
                    await _matchRepository.AddAsync(match);
                }

                matches.Add(match);
                var participant = match.Participants.FirstOrDefault(p => p.Puuid == summonerData.Puuid);
                if (participant != null)
                    participants.Add(participant);
            }

            // 5. Create aggregate
            var profile = SummonerProfile.Create(summoner, participants, matches);

            // 6. Save to database
            await _summonerRepository.UpsertAsync(summoner);
            await _summonerRepository.SaveChangesAsync();

            // 7. Map to DTO
            var profileDto = MapToDto(profile);

            // 8. Cache result
            await _cacheService.SetAsync(cacheKey, profileDto, TimeSpan.FromMinutes(5));

            // 9. Publish event
            await _eventBus.PublishAsync(new SummonerProfileAnalyzedEvent
            {
                SummonerId = summoner.Id,
                Puuid = summoner.Puuid,
                Region = request.Region,
                Statistics = profileDto.Statistics,
                Timestamp = DateTime.UtcNow
            });

            _logger.LogInformation(
                "Successfully analyzed summoner {Name} with {MatchCount} matches",
                request.SummonerName,
                matches.Count);

            return Result<SummonerProfileDto>.Success(profileDto);
        }
        catch (RiotApiException ex) when (ex.StatusCode == 429)
        {
            _logger.LogWarning("Rate limit exceeded for summoner {Name}", request.SummonerName);
            return Result<SummonerProfileDto>.Failure("Rate limit exceeded. Please try again later.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error analyzing summoner {Name}", request.SummonerName);
            return Result<SummonerProfileDto>.Failure("An error occurred while analyzing the summoner.");
        }
    }

    private static SummonerProfileDto MapToDto(SummonerProfile profile)
    {
        return new SummonerProfileDto
        {
            Name = profile.Summoner.Name,
            Level = profile.Summoner.SummonerLevel,
            ProfileIconId = profile.Summoner.ProfileIconId,
            Region = profile.Summoner.Region,
            Statistics = new StatisticsDto
            {
                TotalGames = profile.Statistics.TotalGames,
                Wins = profile.Statistics.Wins,
                Losses = profile.Statistics.Losses,
                WinRate = profile.Statistics.WinRate,
                AverageKDA = profile.Statistics.AverageKDA,
                AverageCS = profile.Statistics.AverageCS,
                ChampionStats = profile.Statistics.ChampionStatistics
                    .Select(c => new ChampionStatsDto
                    {
                        ChampionId = c.Key,
                        Games = c.Value.Games,
                        Wins = c.Value.Wins,
                        WinRate = c.Value.WinRate,
                        AverageKDA = c.Value.AverageKDA
                    })
                    .OrderByDescending(c => c.Games)
                    .ToList()
            },
            RecentMatches = profile.RecentMatches
                .Select(m => new MatchSummaryDto
                {
                    MatchId = m.MatchId,
                    GameCreation = m.GameCreation,
                    GameDuration = m.GameDuration,
                    GameMode = m.GameMode,
                    Win = m.Participants.First(p => p.Puuid == profile.Summoner.Puuid).Win
                })
                .ToList()
        };
    }
}

// ========================================
// LoLCoach.Summoner.Infrastructure/ExternalServices/RiotApiClient.cs
// ========================================

namespace LoLCoach.Summoner.Infrastructure.ExternalServices;

public class RiotApiClient : IRiotApiClient
{
    private readonly HttpClient _httpClient;
    private readonly IOptions<RiotApiSettings> _settings;
    private readonly ILogger<RiotApiClient> _logger;
    private readonly IAsyncPolicy<HttpResponseMessage> _retryPolicy;

    public RiotApiClient(
        HttpClient httpClient,
        IOptions<RiotApiSettings> settings,
        ILogger<RiotApiClient> logger)
    {
        _httpClient = httpClient;
        _settings = settings;
        _logger = logger;

        // Circuit Breaker + Retry with Polly
        _retryPolicy = Policy
            .HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode && r.StatusCode != System.Net.HttpStatusCode.NotFound)
            .Or<HttpRequestException>()
            .WaitAndRetryAsync(
                3,
                retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    _logger.LogWarning(
                        "Retry {RetryCount} after {Delay}s due to {Reason}",
                        retryCount,
                        timespan.TotalSeconds,
                        outcome.Exception?.Message ?? outcome.Result.ReasonPhrase);
                })
            .WrapAsync(Policy
                .Handle<HttpRequestException>()
                .CircuitBreakerAsync(
                    handledEventsAllowedBeforeBreaking: 5,
                    durationOfBreak: TimeSpan.FromMinutes(1),
                    onBreak: (exception, duration) =>
                    {
                        _logger.LogError("Circuit breaker opened for {Duration}", duration);
                    },
                    onReset: () =>
                    {
                        _logger.LogInformation("Circuit breaker reset");
                    }));
    }

    public async Task<SummonerDto?> GetSummonerByNameAsync(
        string summonerName, 
        string region, 
        CancellationToken cancellationToken)
    {
        var url = $"https://{region}.api.riotgames.com/lol/summoner/v4/summoners/by-name/{Uri.EscapeDataString(summonerName)}";
        
        var response = await _retryPolicy.ExecuteAsync(async () =>
        {
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("X-Riot-Token", _settings.Value.ApiKey);
            
            return await _httpClient.SendAsync(request, cancellationToken);
        });

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
        {
            var retryAfter = response.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(1);
            throw new RiotApiException($"Rate limit exceeded. Retry after {retryAfter}", 429);
        }

        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<SummonerDto>(content);
    }

    public async Task<List<string>> GetMatchIdsByPuuidAsync(
        string puuid,
        string region,
        int count,
        CancellationToken cancellationToken)
    {
        var regionalEndpoint = GetRegionalEndpoint(region);
        var url = $"https://{regionalEndpoint}.api.riotgames.com/lol/match/v5/matches/by-puuid/{puuid}/ids?start=0&count={count}";

        var response = await _retryPolicy.ExecuteAsync(async () =>
        {
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("X-Riot-Token", _settings.Value.ApiKey);
            
            return await _httpClient.SendAsync(request, cancellationToken);
        });

        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<List<string>>(content) ?? new List<string>();
    }

    private static string GetRegionalEndpoint(string region)
    {
        return region.ToLower() switch
        {
            "br1" or "la1" or "la2" or "na1" => "americas",
            "euw1" or "eun1" or "tr1" or "ru" => "europe",
            "kr" or "jp1" => "asia",
            "oc1" => "sea",
            _ => "americas"
        };
    }
}

// ========================================
// LoLCoach.Summoner.API/Controllers/SummonerController.cs
// ========================================

namespace LoLCoach.Summoner.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SummonerController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<SummonerController> _logger;

    public SummonerController(IMediator mediator, ILogger<SummonerController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Analyzes a summoner's profile and recent matches
    /// </summary>
    /// <param name="region">Region code (e.g., br1, na1, euw1)</param>
    /// <param name="summonerName">Summoner name</param>
    /// <param name="matchCount">Number of recent matches to analyze (1-50)</param>
    [HttpGet("{region}/{summonerName}")]
    [ProducesResponseType(typeof(SummonerProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> GetSummonerProfile(
        string region,
        string summonerName,
        [FromQuery] int matchCount = 20)
    {
        var command = new AnalyzeSummonerCommand
        {
            Region = region,
            SummonerName = summonerName,
            MatchCount = matchCount
        };

        var result = await _mediator.Send(command);

        return result.IsSuccess
            ? Ok(result.Value)
            : result.Error == "Summoner not found"
                ? NotFound(new { error = result.Error })
                : result.Error.Contains("Rate limit")
                    ? StatusCode(429, new { error = result.Error })
                    : BadRequest(new { error = result.Error });
    }
}

// ========================================
// LoLCoach.SharedKernel/Results/Result.cs
// ========================================

namespace LoLCoach.SharedKernel.Results;

public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? Error { get; }

    private Result(bool isSuccess, T? value, string? error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    public static Result<T> Success(T value) => new(true, value, null);
    public static Result<T> Failure(string error) => new(false, default, error);
}

// ========================================
// LoLCoach.EventBus.RabbitMQ/RabbitMQEventBus.cs
// ========================================

namespace LoLCoach.EventBus.RabbitMQ;

public class RabbitMQEventBus : IEventBus
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<RabbitMQEventBus> _logger;

    public RabbitMQEventBus(IPublishEndpoint publishEndpoint, ILogger<RabbitMQEventBus> logger)
    {
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task PublishAsync<TEvent>(TEvent @event) where TEvent : class
    {
        try
        {
            await _publishEndpoint.Publish(@event);
            _logger.LogInformation("Published event {EventType}", typeof(TEvent).Name);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error publishing event {EventType}", typeof(TEvent).Name);
            throw;
        }
    }
}

// ========================================
// LoLCoach.Summoner.API/Program.cs
// ========================================

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// MediatR
builder.Services.AddMediatR(cfg => 
    cfg.RegisterServicesFromAssembly(typeof(AnalyzeSummonerCommand).Assembly));

// FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(AnalyzeSummonerCommandValidator).Assembly);

// AutoMapper
builder.Services.AddAutoMapper(typeof(Program).Assembly);

// Database
builder.Services.AddDbContext<SummonerDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("SummonerDb")));

// Redis
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
});

// Repositories
builder.Services.AddScoped<ISummonerRepository, SummonerRepository>();
builder.Services.AddScoped<IMatchRepository, MatchRepository>();

// Services
builder.Services.AddScoped<ICacheService, RedisCacheService>();

// HTTP Clients
builder.Services.AddHttpClient<IRiotApiClient, RiotApiClient>();

// RabbitMQ with MassTransit
builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMQ:Host"], h =>
        {
            h.Username(builder.Configuration["RabbitMQ:Username"]!);
            h.Password(builder.Configuration["RabbitMQ:Password"]!);
        });

        cfg.ConfigureEndpoints(context);
    });
});

// OpenTelemetry
builder.Services.AddOpenTelemetry()
    .WithTracing(tracerProviderBuilder =>
        tracerProviderBuilder
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddEntityFrameworkCoreInstrumentation()
            .AddJaegerExporter())
    .WithMetrics(meterProviderBuilder =>
        meterProviderBuilder
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddPrometheusExporter());

// Logging
builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

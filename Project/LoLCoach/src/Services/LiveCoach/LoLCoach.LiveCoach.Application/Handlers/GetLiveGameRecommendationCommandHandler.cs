using LoLCoach.LiveCoach.Application.Commands;
using LoLCoach.LiveCoach.Application.DTOs;
using LoLCoach.LiveCoach.Application.Services;
using LoLCoach.RiotApi.Client;
using LoLCoach.SharedKernel.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace LoLCoach.LiveCoach.Application.Handlers;

public class GetLiveGameRecommendationCommandHandler : IRequestHandler<GetLiveGameRecommendationCommand, Result<LiveGameRecommendationDto>>
{
    private readonly IRiotApiClient _riotApiClient;
    private readonly IDDragonClient _ddragonClient;
    private readonly IMatchupRecommendationService _matchupService;
    private readonly IContextualCoachingService _contextualCoachingService;
    private readonly ILogger<GetLiveGameRecommendationCommandHandler> _logger;

    public GetLiveGameRecommendationCommandHandler(
        IRiotApiClient riotApiClient,
        IDDragonClient ddragonClient,
        IMatchupRecommendationService matchupService,
        IContextualCoachingService contextualCoachingService,
        ILogger<GetLiveGameRecommendationCommandHandler> logger)
    {
        _riotApiClient = riotApiClient;
        _ddragonClient = ddragonClient;
        _matchupService = matchupService;
        _contextualCoachingService = contextualCoachingService;
        _logger = logger;
    }

    public async Task<Result<LiveGameRecommendationDto>> Handle(GetLiveGameRecommendationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // 1. Buscar account
            var account = await _riotApiClient.GetAccountByRiotIdAsync(request.GameName, request.TagLine, request.Region, cancellationToken);
            if (account == null)
                return Result.Failure<LiveGameRecommendationDto>("Account not found");

            // 2. Verificar se está em partida ativa
            var activeGame = await _riotApiClient.GetActiveGameAsync(account.Puuid, request.Region, cancellationToken);
            if (activeGame == null)
            {
                return Result.Success(new LiveGameRecommendationDto
                {
                    IsInGame = false,
                    Strategy = "Not currently in game"
                });
            }

            // 3. Obter versão atual
            var version = await _ddragonClient.GetCurrentVersionAsync(cancellationToken);
            var player = activeGame.Participants.First(p => p.Puuid == account.Puuid);
            var playerTeamId = player.TeamId;

            // 4. Separar times e buscar nomes ícones reais
            var allies = new List<ChampionDto>();
            var enemies = new List<ChampionDto>();

            foreach (var p in activeGame.Participants)
            {
                var champion = await _ddragonClient.GetChampionByIdAsync(p.ChampionId, cancellationToken);
                var dto = new ChampionDto
                {
                    ChampionId = p.ChampionId,
                    ChampionName = champion?.Name ?? $"Champion {p.ChampionId}",
                    SummonerName = p.SummonerName,
                    IconUrl = champion != null ? _ddragonClient.GetChampionIconUrl(champion.Key, version) : string.Empty
                };

                if (p.TeamId == playerTeamId)
                    allies.Add(dto);
                else
                    enemies.Add(dto);
            }

            // 5. Obter recomendações de build
            var yourChampionId = player.ChampionId;
            var yourChampionName = allies.FirstOrDefault(x => x.ChampionId == yourChampionId)?.ChampionName
                ?? $"Champion {yourChampionId}";
            var enemyChampionIds = enemies.Select(e => e.ChampionId).ToList();
            var builds = await _matchupService.GetRecommendationsAsync(yourChampionId, enemyChampionIds, request.Region, cancellationToken);

            var strategy = builds.Count > 0
                ? $"Build baseada em {builds[0].Games} partidas similares | WR: {builds[0].WinRate:F1}%"
                : "Siga o build padrão — dados insuficientes para este matchup";

            var targetPriorities = enemies.Select(e => e.ChampionName).ToList();
            var elapsedMinutes = Math.Max(1, (int)Math.Floor((DateTimeOffset.UtcNow - DateTimeOffset.FromUnixTimeMilliseconds(activeGame.GameStartTime)).TotalMinutes));

            var contextualTips = await _contextualCoachingService.GenerateTipsAsync(
                new ContextualCoachingContextDto
                {
                    Region = request.Region,
                    GameMode = activeGame.GameMode,
                    ElapsedMinutes = elapsedMinutes,
                    YourChampionName = yourChampionName,
                    AllyTeam = allies,
                    EnemyTeam = enemies,
                    BuildRecommendations = builds,
                    TargetPriorities = targetPriorities,
                    Strategy = strategy
                },
                cancellationToken);

            // 6. Retornar DTO
            return Result.Success(new LiveGameRecommendationDto
            {
                GameId = activeGame.GameId.ToString(),
                IsInGame = true,
                Strategy = strategy,
                ItemRecommendations = builds.FirstOrDefault()?.Items.Select(i => i.ToString()).ToList() ?? new List<string>(),
                TargetPriorities = targetPriorities,
                ContextualTips = contextualTips,
                AllyTeam = allies,
                EnemyTeam = enemies,
                BuildRecommendations = builds
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting live game recommendation");
            return Result.Failure<LiveGameRecommendationDto>(ex.Message);
        }
    }
}
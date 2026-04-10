using System.Text;
using System.Text.Json;
using LoLCoach.LiveCoach.Application.DTOs;
using LoLCoach.LiveCoach.Application.Services;
using LoLCoach.LiveCoach.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;

namespace LoLCoach.LiveCoach.Infrastructure.Services;

public class ContextualCoachingService : IContextualCoachingService
{
    private readonly HttpClient _httpClient;
    private readonly AiCoachSettings _settings;
    private readonly ILogger<ContextualCoachingService> _logger;

    public ContextualCoachingService(
        HttpClient httpClient,
        AiCoachSettings settings,
        ILogger<ContextualCoachingService> logger)
    {
        _httpClient = httpClient;
        _settings = settings;
        _logger = logger;
    }

    public async Task<List<string>> GenerateTipsAsync(
        ContextualCoachingContextDto context,
        CancellationToken cancellationToken = default)
    {
        if (_settings.Enabled && string.Equals(_settings.Provider, "Ollama", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                var aiTips = await GenerateWithOllamaAsync(context, cancellationToken);
                if (aiTips.Count > 0)
                {
                    return aiTips.Take(Math.Max(1, _settings.MaxTips)).ToList();
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Falling back to rule-based contextual coaching");
            }
        }

        return GenerateRuleBasedTips(context)
            .Take(Math.Max(1, _settings.MaxTips))
            .ToList();
    }

    private async Task<List<string>> GenerateWithOllamaAsync(
        ContextualCoachingContextDto context,
        CancellationToken cancellationToken)
    {
        var payload = new
        {
            model = _settings.Model,
            stream = false,
            prompt = BuildPrompt(context)
        };

        var response = await _httpClient.PostAsync(
            "/api/generate",
            new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json"),
            cancellationToken);

        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        var document = JsonDocument.Parse(content);
        var raw = document.RootElement.TryGetProperty("response", out var responseElement)
            ? responseElement.GetString()
            : null;

        return raw?
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(line => line.TrimStart('-', '•', ' '))
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Take(_settings.MaxTips)
            .ToList()
            ?? [];
    }

    private List<string> GenerateRuleBasedTips(ContextualCoachingContextDto context)
    {
        var tips = new List<string>();

        var topBuild = context.BuildRecommendations.FirstOrDefault();
        if (topBuild != null)
        {
            tips.Add($"📦 Seu matchup tem build com {topBuild.WinRate:F1}% de win rate em {topBuild.Games} partidas similares. Priorize esse spike antes de forçar luta.");
        }

        if (context.ElapsedMinutes < 10)
        {
            tips.Add("📊 Foco no early game: mantenha farm consistente e evite trocas longas sem visão lateral até o minuto 10.");
        }
        else if (context.ElapsedMinutes < 20)
        {
            tips.Add("⏱️ Meio de jogo: jogue em volta da wave e do próximo objetivo. Só force se sua build principal estiver alinhada com a recomendação.");
        }
        else
        {
            tips.Add("🎯 Late game: proteja o carry principal do seu time e pressione lutas apenas com alvo prioritário identificado.");
        }

        var priorityTarget = context.TargetPriorities.FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(priorityTarget))
        {
            tips.Add($"⚠️ Alvo prioritário atual: {priorityTarget}. Coordene engage curto e recuo rápido após gastar recursos nele.");
        }

        var enemyBurstCount = context.EnemyTeam.Count(enemy =>
            enemy.ChampionName.Contains("Zed", StringComparison.OrdinalIgnoreCase) ||
            enemy.ChampionName.Contains("Kha", StringComparison.OrdinalIgnoreCase) ||
            enemy.ChampionName.Contains("LeBlanc", StringComparison.OrdinalIgnoreCase) ||
            enemy.ChampionName.Contains("Rengar", StringComparison.OrdinalIgnoreCase));

        if (enemyBurstCount > 0)
        {
            tips.Add("🛡️ O time inimigo tem ameaça de pickoff/burst. Evite rota lateral sem cobertura e mantenha sentinelas profundas antes de avançar.");
        }

        if (tips.Count == 0)
        {
            tips.Add("💡 Jogue em volta da composição do seu time, acompanhe a recomendação de build e procure lutas com vantagem numérica.");
        }

        return tips.Distinct().ToList();
    }

    private string BuildPrompt(ContextualCoachingContextDto context)
    {
        return $"""
Você é um coach de League of Legends. Responda em {_settings.Language}.
Gere {_settings.MaxTips} dicas curtas, práticas e contextuais, uma por linha.
Não invente dados ausentes. Use apenas o contexto fornecido.

Região: {context.Region}
Modo: {context.GameMode}
Minuto: {context.ElapsedMinutes}
Seu campeão: {context.YourChampionName}
Aliados: {string.Join(", ", context.AllyTeam.Select(x => x.ChampionName))}
Inimigos: {string.Join(", ", context.EnemyTeam.Select(x => x.ChampionName))}
Estratégia atual: {context.Strategy}
Alvos prioritários: {string.Join(", ", context.TargetPriorities)}
Builds recomendadas: {string.Join(" | ", context.BuildRecommendations.Select(b => $"items={string.Join(',', b.Items)} wr={b.WinRate:F1}% games={b.Games}"))}
""";
    }
}

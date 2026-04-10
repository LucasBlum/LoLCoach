namespace LoLCoach.LiveCoach.Infrastructure.Configuration;

public class AiCoachSettings
{
    public bool Enabled { get; set; }
    public string Provider { get; set; } = "RuleBased";
    public string OllamaBaseUrl { get; set; } = "http://localhost:11434";
    public string Model { get; set; } = "llama3.1:8b";
    public int MaxTips { get; set; } = 3;
    public string Language { get; set; } = "pt-BR";
}

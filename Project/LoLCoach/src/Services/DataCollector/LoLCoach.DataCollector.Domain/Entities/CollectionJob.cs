using LoLCoach.SharedKernel.Domain;

namespace LoLCoach.DataCollector.Domain.Entities;

public class CollectionJob : BaseEntity
{
    public string JobType { get; private set; } = string.Empty;
    public string Region { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Pending";
    public int MatchesCollected { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public string? ErrorMessage { get; private set; }

    private CollectionJob() { }

    public static CollectionJob Create(string jobType, string region)
    {
        return new CollectionJob
        {
            Id = Guid.NewGuid(),
            JobType = jobType,
            Region = region,
            Status = "Pending"
        };
    }

    public void Start()
    {
        Status = "Running";
        StartedAt = DateTime.UtcNow;
    }

    public void Complete(int matchesCollected)
    {
        Status = "Completed";
        MatchesCollected = matchesCollected;
        CompletedAt = DateTime.UtcNow;
    }

    public void Fail(string error)
    {
        Status = "Failed";
        ErrorMessage = error;
        CompletedAt = DateTime.UtcNow;
    }
}
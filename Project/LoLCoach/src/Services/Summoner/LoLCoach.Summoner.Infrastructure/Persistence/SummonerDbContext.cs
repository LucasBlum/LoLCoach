using LoLCoach.Summoner.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoLCoach.Summoner.Infrastructure.Persistence;

public class SummonerDbContext : DbContext
{
    public DbSet<Domain.Entities.Summoner> Summoners { get; set; }
    public DbSet<Match> Matches { get; set; }
    public DbSet<MatchParticipant> MatchParticipants { get; set; }
    public DbSet<SummonerRankSnapshot> SummonerRankSnapshots { get; set; }

    public SummonerDbContext(DbContextOptions<SummonerDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SummonerDbContext).Assembly);
    }
}
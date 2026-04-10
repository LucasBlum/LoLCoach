using LoLCoach.Summoner.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoLCoach.Summoner.Infrastructure.Persistence.Configurations;

public class MatchConfiguration : IEntityTypeConfiguration<Match>
{
    public void Configure(EntityTypeBuilder<Match> builder)
    {
        builder.ToTable("Matches");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.MatchId)
            .IsRequired();

        builder.Property(m => m.Region)
            .IsRequired();

        builder.Property(m => m.GameCreation)
            .IsRequired();

        builder.Property(m => m.GameDuration)
            .IsRequired();

        builder.Property(m => m.GameMode)
            .IsRequired();

        builder.Property(m => m.QueueId)
            .IsRequired();

        builder.Property(m => m.QueueType)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(m => m.PatchVersion)
            .IsRequired();

        builder.Property(m => m.CreatedAt)
            .IsRequired();

        builder.HasIndex(m => m.MatchId)
            .IsUnique()
            .HasDatabaseName("ix_matches_match_id");

        builder.HasIndex(m => new { m.Region, m.QueueType, m.GameCreation })
            .HasDatabaseName("ix_matches_region_queue_type_creation");

        builder.Ignore(m => m.DomainEvents);
    }
}

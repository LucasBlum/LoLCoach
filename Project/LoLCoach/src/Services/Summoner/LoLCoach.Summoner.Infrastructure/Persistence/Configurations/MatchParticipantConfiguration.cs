using LoLCoach.Summoner.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoLCoach.Summoner.Infrastructure.Persistence.Configurations;

public class MatchParticipantConfiguration : IEntityTypeConfiguration<MatchParticipant>
{
    public void Configure(EntityTypeBuilder<MatchParticipant> builder)
    {
        builder.ToTable("match_participants");

        builder.HasKey(mp => mp.Id);

        builder.Property(mp => mp.Id)
            .HasColumnName("id")
            .IsRequired();

        builder.Property(mp => mp.MatchId)
            .HasColumnName("match_id")
            .IsRequired();

        builder.Property(mp => mp.SummonerId)
            .HasColumnName("summoner_id");

        builder.Property(mp => mp.Puuid)
            .HasColumnName("puuid")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(mp => mp.ChampionId)
            .HasColumnName("champion_id")
            .IsRequired();

        builder.Property(mp => mp.ChampionName)
            .HasColumnName("champion_name")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(mp => mp.Role)
            .HasColumnName("role")
            .HasMaxLength(20);

        builder.Property(mp => mp.Kills)
            .HasColumnName("kills")
            .IsRequired();

        builder.Property(mp => mp.Deaths)
            .HasColumnName("deaths")
            .IsRequired();

        builder.Property(mp => mp.Assists)
            .HasColumnName("assists")
            .IsRequired();

        builder.Property(mp => mp.Win)
            .HasColumnName("win")
            .IsRequired();

        builder.Property(mp => mp.TotalMinionsKilled)
            .HasColumnName("total_minions_killed")
            .IsRequired();

        builder.Property(mp => mp.NeutralMinionsKilled)
            .HasColumnName("neutral_minions_killed")
            .IsRequired();

        builder.Property(mp => mp.ItemsJson)
            .HasColumnName("items_json")
            .HasColumnType("jsonb");

        builder.Property(mp => mp.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        // Indexes
        builder.HasIndex(mp => mp.MatchId)
            .HasDatabaseName("ix_match_participants_match_id");

        builder.HasIndex(mp => mp.SummonerId)
            .HasDatabaseName("ix_match_participants_summoner_id");

        builder.HasIndex(mp => mp.Puuid)
            .HasDatabaseName("ix_match_participants_puuid");

        // Ignore domain events
        builder.Ignore(mp => mp.DomainEvents);
    }
}
using LoLCoach.Summoner.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoLCoach.Summoner.Infrastructure.Persistence.Configurations;

public class SummonerRankSnapshotConfiguration : IEntityTypeConfiguration<SummonerRankSnapshot>
{
    public void Configure(EntityTypeBuilder<SummonerRankSnapshot> builder)
    {
        builder.ToTable("summoner_rank_snapshots");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .IsRequired();

        builder.Property(x => x.SummonerId)
            .HasColumnName("summoner_id")
            .IsRequired();

        builder.Property(x => x.QueueType)
            .HasColumnName("queue_type")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Tier)
            .HasColumnName("tier")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.Rank)
            .HasColumnName("rank")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.LeaguePoints)
            .HasColumnName("league_points")
            .IsRequired();

        builder.Property(x => x.Wins)
            .HasColumnName("wins")
            .IsRequired();

        builder.Property(x => x.Losses)
            .HasColumnName("losses")
            .IsRequired();

        builder.Property(x => x.RecordedAt)
            .HasColumnName("recorded_at")
            .IsRequired();

        builder.HasIndex(x => new { x.SummonerId, x.QueueType, x.RecordedAt })
            .HasDatabaseName("ix_rank_snapshots_summoner_queue_recorded_at");

        builder.HasOne(x => x.Summoner)
            .WithMany()
            .HasForeignKey(x => x.SummonerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

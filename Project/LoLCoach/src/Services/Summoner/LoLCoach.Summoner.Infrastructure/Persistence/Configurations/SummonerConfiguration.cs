using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoLCoach.Summoner.Infrastructure.Persistence.Configurations;

public class SummonerConfiguration : IEntityTypeConfiguration<Domain.Entities.Summoner>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Summoner> builder)
    {
        builder.ToTable("summoners");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .HasColumnName("id")
            .IsRequired();

        builder.Property(s => s.Puuid)
            .HasColumnName("puuid")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(s => s.Name)
            .HasColumnName("name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(s => s.TagLine)
            .HasColumnName("tag_line")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(s => s.Region)
            .HasColumnName("region")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(s => s.SummonerLevel)
            .HasColumnName("summoner_level")
            .IsRequired();

        builder.Property(s => s.ProfileIconId)
            .HasColumnName("profile_icon_id")
            .IsRequired();

        builder.Property(s => s.LastUpdated)
            .HasColumnName("last_updated")
            .IsRequired();

        builder.Property(s => s.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        // Indexes
        builder.HasIndex(s => s.Puuid)
            .IsUnique()
            .HasDatabaseName("ix_summoners_puuid");

        builder.HasIndex(s => new { s.Name, s.TagLine, s.Region })
            .HasDatabaseName("ix_summoners_riot_id_region");

        // Relationships
        builder.HasMany(s => s.MatchParticipants)
            .WithOne(mp => mp.Summoner)
            .HasForeignKey(mp => mp.SummonerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Ignore navigation for domain events
        builder.Ignore(s => s.DomainEvents);
    }
}
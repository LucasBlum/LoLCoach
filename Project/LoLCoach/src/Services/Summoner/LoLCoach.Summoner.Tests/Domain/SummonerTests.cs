using FluentAssertions;

namespace LoLCoach.Summoner.Tests.Domain;

public class SummonerTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateSummoner()
    {
        // Arrange
        var puuid = "test-puuid";
        var name = "TestPlayer";
        var tagLine = "BR1";
        var region = "br1";

        // Act
        var summoner = LoLCoach.Summoner.Domain.Entities.Summoner.Create(puuid, name, tagLine, region, 100, 5891);

        // Assert
        summoner.Should().NotBeNull();
        summoner.Puuid.Should().Be(puuid);
        summoner.Name.Should().Be(name);
        summoner.TagLine.Should().Be(tagLine);
        summoner.Region.Should().Be(region);
        summoner.SummonerLevel.Should().Be(100);
    }

    [Fact]
    public void UpdateProfile_ShouldUpdateFieldsAndTimestamp()
    {
        // Arrange
        var summoner = LoLCoach.Summoner.Domain.Entities.Summoner.Create("puuid", "OldName", "BR1", "br1", 50, 1234);
        var oldTimestamp = summoner.LastUpdated;
        Thread.Sleep(10);

        // Act
        summoner.UpdateProfile("NewName", "NEW", 51, 5678);

        // Assert
        summoner.Name.Should().Be("NewName");
        summoner.TagLine.Should().Be("NEW");
        summoner.SummonerLevel.Should().Be(51);
        summoner.ProfileIconId.Should().Be(5678);
        summoner.LastUpdated.Should().BeAfter(oldTimestamp);
    }
}
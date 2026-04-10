using AutoMapper;
using FluentAssertions;
using LoLCoach.EventBus;
using LoLCoach.RiotApi.Client;
using LoLCoach.RiotApi.Client.Models;
using LoLCoach.Summoner.Application.Commands;
using LoLCoach.Summoner.Application.Handlers;
using LoLCoach.Summoner.Application.Interfaces;
using LoLCoach.Summoner.Domain.Repositories;
using Microsoft.Extensions.Logging;
using Moq;

namespace LoLCoach.Summoner.Tests.Application;

public class AnalyzeSummonerCommandHandlerTests
{
    private readonly Mock<IRiotApiClient> _riotApiClientMock;
    private readonly Mock<ISummonerRepository> _summonerRepoMock;
    private readonly Mock<ISummonerRankSnapshotRepository> _rankSnapshotRepoMock;
    private readonly Mock<IMatchRepository> _matchRepoMock;
    private readonly Mock<ISummonerDiscoveryQueue> _discoveryQueueMock;
    private readonly Mock<ICacheService> _cacheMock;
    private readonly Mock<IEventBus> _eventBusMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<AnalyzeSummonerCommandHandler>> _loggerMock;

    public AnalyzeSummonerCommandHandlerTests()
    {
        _riotApiClientMock = new Mock<IRiotApiClient>();
        _summonerRepoMock = new Mock<ISummonerRepository>();
        _rankSnapshotRepoMock = new Mock<ISummonerRankSnapshotRepository>();
        _matchRepoMock = new Mock<IMatchRepository>();
        _discoveryQueueMock = new Mock<ISummonerDiscoveryQueue>();
        _cacheMock = new Mock<ICacheService>();
        _eventBusMock = new Mock<IEventBus>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<AnalyzeSummonerCommandHandler>>();
    }

    [Fact]
    public async Task Handle_WhenAccountNotFound_ShouldReturnFailure()
    {
        // Arrange
        _riotApiClientMock.Setup(x => x.GetAccountByRiotIdAsync(
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AccountDto?)null);

        var handler = new AnalyzeSummonerCommandHandler(
            _summonerRepoMock.Object,
            _rankSnapshotRepoMock.Object,
            _matchRepoMock.Object,
            _riotApiClientMock.Object,
            _discoveryQueueMock.Object,
            _cacheMock.Object,
            _eventBusMock.Object,
            _mapperMock.Object,
            _loggerMock.Object);

        var command = new AnalyzeSummonerCommand { GameName = "Test", TagLine = "BR1", Region = "br1" };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Account not found");
    }
}
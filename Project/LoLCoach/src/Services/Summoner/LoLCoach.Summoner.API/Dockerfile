FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base

WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project files
COPY ["Services/Summoner/LoLCoach.Summoner.API/LoLCoach.Summoner.API.csproj", "Services/Summoner/LoLCoach.Summoner.API/"]
COPY ["Services/Summoner/LoLCoach.Summoner.Application/LoLCoach.Summoner.Application.csproj", "Services/Summoner/LoLCoach.Summoner.Application/"]
COPY ["Services/Summoner/LoLCoach.Summoner.Domain/LoLCoach.Summoner.Domain.csproj", "Services/Summoner/LoLCoach.Summoner.Domain/"]
COPY ["Services/Summoner/LoLCoach.Summoner.Infrastructure/LoLCoach.Summoner.Infrastructure.csproj", "Services/Summoner/LoLCoach.Summoner.Infrastructure/"]
COPY ["BuildingBlocks/LoLCoach.SharedKernel/LoLCoach.SharedKernel.csproj", "BuildingBlocks/LoLCoach.SharedKernel/"]
COPY ["BuildingBlocks/LoLCoach.EventBus/LoLCoach.EventBus.csproj", "BuildingBlocks/LoLCoach.EventBus/"]
COPY ["BuildingBlocks/LoLCoach.EventBus.RabbitMQ/LoLCoach.EventBus.RabbitMQ.csproj", "BuildingBlocks/LoLCoach.EventBus.RabbitMQ/"]
COPY ["BuildingBlocks/LoLCoach.RiotApi.Client/LoLCoach.RiotApi.Client.csproj", "BuildingBlocks/LoLCoach.RiotApi.Client/"]

# Restore
RUN dotnet restore "Services/Summoner/LoLCoach.Summoner.API/LoLCoach.Summoner.API.csproj"

# Copy source code
COPY . .

# Build
WORKDIR "/src/Services/Summoner/LoLCoach.Summoner.API"
RUN dotnet build "LoLCoach.Summoner.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "LoLCoach.Summoner.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LoLCoach.Summoner.API.dll"]
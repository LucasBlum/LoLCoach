FROM mcr.microsoft.com/dotnet/runtime:9.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project files
COPY ["Services/DataCollector/LoLCoach.DataCollector.Worker/LoLCoach.DataCollector.Worker.csproj", "Services/DataCollector/LoLCoach.DataCollector.Worker/"]
COPY ["Services/DataCollector/LoLCoach.DataCollector.Application/LoLCoach.DataCollector.Application.csproj", "Services/DataCollector/LoLCoach.DataCollector.Application/"]
COPY ["Services/DataCollector/LoLCoach.DataCollector.Domain/LoLCoach.DataCollector.Domain.csproj", "Services/DataCollector/LoLCoach.DataCollector.Domain/"]
COPY ["BuildingBlocks/LoLCoach.RiotApi.Client/LoLCoach.RiotApi.Client.csproj", "BuildingBlocks/LoLCoach.RiotApi.Client/"]
COPY ["BuildingBlocks/LoLCoach.EventBus/LoLCoach.EventBus.csproj", "BuildingBlocks/LoLCoach.EventBus/"]
COPY ["BuildingBlocks/LoLCoach.EventBus.RabbitMQ/LoLCoach.EventBus.RabbitMQ.csproj", "BuildingBlocks/LoLCoach.EventBus.RabbitMQ/"]
COPY ["BuildingBlocks/LoLCoach.SharedKernel/LoLCoach.SharedKernel.csproj", "BuildingBlocks/LoLCoach.SharedKernel/"]

# Restore
RUN dotnet restore "Services/DataCollector/LoLCoach.DataCollector.Worker/LoLCoach.DataCollector.Worker.csproj"

# Copy source code
COPY . .

# Build
WORKDIR "/src/Services/DataCollector/LoLCoach.DataCollector.Worker"
RUN dotnet build "LoLCoach.DataCollector.Worker.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "LoLCoach.DataCollector.Worker.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LoLCoach.DataCollector.Worker.dll"]
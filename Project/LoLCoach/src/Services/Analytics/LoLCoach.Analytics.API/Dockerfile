FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["Services/Analytics/LoLCoach.Analytics.API/LoLCoach.Analytics.API.csproj", "Services/Analytics/LoLCoach.Analytics.API/"]
COPY ["Services/Analytics/LoLCoach.Analytics.Application/LoLCoach.Analytics.Application.csproj", "Services/Analytics/LoLCoach.Analytics.Application/"]
COPY ["Services/Analytics/LoLCoach.Analytics.Domain/LoLCoach.Analytics.Domain.csproj", "Services/Analytics/LoLCoach.Analytics.Domain/"]
COPY ["Services/Analytics/LoLCoach.Analytics.Infrastructure/LoLCoach.Analytics.Infrastructure.csproj", "Services/Analytics/LoLCoach.Analytics.Infrastructure/"]
COPY ["BuildingBlocks/LoLCoach.SharedKernel/LoLCoach.SharedKernel.csproj", "BuildingBlocks/LoLCoach.SharedKernel/"]
COPY ["BuildingBlocks/LoLCoach.EventBus/LoLCoach.EventBus.csproj", "BuildingBlocks/LoLCoach.EventBus/"]
COPY ["BuildingBlocks/LoLCoach.EventBus.RabbitMQ/LoLCoach.EventBus.RabbitMQ.csproj", "BuildingBlocks/LoLCoach.EventBus.RabbitMQ/"]
RUN dotnet restore "Services/Analytics/LoLCoach.Analytics.API/LoLCoach.Analytics.API.csproj"
COPY . .
WORKDIR "/src/Services/Analytics/LoLCoach.Analytics.API"
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LoLCoach.Analytics.API.dll"]
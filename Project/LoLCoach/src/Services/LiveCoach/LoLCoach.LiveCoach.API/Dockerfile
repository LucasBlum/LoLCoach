FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["Services/LiveCoach/LoLCoach.LiveCoach.API/LoLCoach.LiveCoach.API.csproj", "Services/LiveCoach/LoLCoach.LiveCoach.API/"]
COPY ["Services/LiveCoach/LoLCoach.LiveCoach.Application/LoLCoach.LiveCoach.Application.csproj", "Services/LiveCoach/LoLCoach.LiveCoach.Application/"]
COPY ["Services/LiveCoach/LoLCoach.LiveCoach.Domain/LoLCoach.LiveCoach.Domain.csproj", "Services/LiveCoach/LoLCoach.LiveCoach.Domain/"]
COPY ["BuildingBlocks/LoLCoach.RiotApi.Client/LoLCoach.RiotApi.Client.csproj", "BuildingBlocks/LoLCoach.RiotApi.Client/"]
COPY ["BuildingBlocks/LoLCoach.SharedKernel/LoLCoach.SharedKernel.csproj", "BuildingBlocks/LoLCoach.SharedKernel/"]
RUN dotnet restore "Services/LiveCoach/LoLCoach.LiveCoach.API/LoLCoach.LiveCoach.API.csproj"
COPY . .
WORKDIR "/src/Services/LiveCoach/LoLCoach.LiveCoach.API"
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LoLCoach.LiveCoach.API.dll"]
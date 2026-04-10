FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["ApiGateway/LoLCoach.Gateway/LoLCoach.Gateway.csproj", "ApiGateway/LoLCoach.Gateway/"]
RUN dotnet restore "ApiGateway/LoLCoach.Gateway/LoLCoach.Gateway.csproj"
COPY . .
WORKDIR "/src/ApiGateway/LoLCoach.Gateway"
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LoLCoach.Gateway.dll"]
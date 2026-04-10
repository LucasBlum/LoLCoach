# LoL Coach - Arquitetura de Microserviços

## 🎯 Visão Geral do Projeto

Sistema de análise e coaching para League of Legends utilizando arquitetura de microserviços com C# .NET 9, mensageria, cache distribuído e padrões modernos de desenvolvimento.

---

## 🏗️ Arquitetura de Microserviços

### Microserviços Principais

#### 1. **API Gateway (Ocelot + YARP)**
- Ponto de entrada único para todas as requisições
- Rate limiting por usuário/IP
- Autenticação JWT
- Roteamento inteligente
- Circuit Breaker
- Load balancing entre instâncias

**Tecnologias:**
- ASP.NET Core 9
- YARP (Yet Another Reverse Proxy)
- Redis para rate limiting distribuído

#### 2. **Summoner.Service** (Análise de Perfil)
- Busca dados do invocador
- Histórico de partidas (últimas 20-50)
- Cálculo de winrate geral e por campeão
- Estatísticas agregadas (KDA, CS/min, etc)
- Cache de perfis consultados

**Responsabilidades:**
- Integração com Riot API (Summoner, Match)
- Processamento de estatísticas
- Cache inteligente (Redis)

**Banco de Dados:**
- PostgreSQL para dados históricos
- Redis para cache de perfis

#### 3. **Analytics.Service** (Dicas e Meta)
- Análise de winrate por campeão/região
- Builds mais efetivas
- Tier list dinâmica
- Recomendações personalizadas
- Análise de tendências (patch notes)

**Responsabilidades:**
- Agregação de dados massivos
- Machine Learning para recomendações
- Análise de meta atual

**Banco de Dados:**
- MongoDB para dados analíticos
- Redis para cache de tier lists
- TimescaleDB para séries temporais (winrate ao longo do tempo)

#### 4. **LiveCoach.Service** (Coach ao Vivo)
- Monitora partidas em tempo real
- Análise de composição de times
- Recomendação de builds contra composição inimiga
- Sugestão de alvos prioritários
- Análise de power spikes

**Responsabilidades:**
- Polling da Spectator API
- Análise de matchups
- Cálculo de prioridades em tempo real
- WebSocket para updates ao cliente

**Banco de Dados:**
- Redis para estado da partida
- PostgreSQL para histórico de coaching

#### 5. **DataCollector.Service** (Background Worker)
- Coleta dados de partidas ranqueadas
- Popula banco de dados analíticos
- Atualiza tier lists
- Processa patches e mudanças

**Responsabilidades:**
- Jobs agendados (Hangfire/Quartz)
- Coleta massiva de dados
- ETL para analytics

**Banco de Dados:**
- PostgreSQL para filas de processamento
- MongoDB para armazenamento bulk

#### 6. **Notification.Service**
- Notificações em tempo real
- Alertas de partidas
- WebSocket/SignalR
- Push notifications

**Tecnologias:**
- SignalR para WebSockets
- Redis Pub/Sub

---

## 📊 Mensageria e Comunicação

### Message Broker: **RabbitMQ**

#### Filas Principais:

1. **summoner.profile.requested**
   - Publicado por: API Gateway
   - Consumido por: Summoner.Service
   - Payload: `{ summonerName, region, requestId }`

2. **summoner.profile.analyzed**
   - Publicado por: Summoner.Service
   - Consumido por: Notification.Service, Analytics.Service
   - Payload: `{ summonerData, stats, requestId }`

3. **match.data.collected**
   - Publicado por: DataCollector.Service
   - Consumido por: Analytics.Service
   - Payload: `{ matchId, participants, outcome }`

4. **live.game.started**
   - Publicado por: LiveCoach.Service
   - Consumido por: Notification.Service
   - Payload: `{ gameId, participants, timestamp }`

5. **live.recommendation.generated**
   - Publicado por: LiveCoach.Service
   - Consumido por: Notification.Service
   - Payload: `{ gameId, recommendations, timestamp }`

6. **analytics.tier.updated**
   - Publicado por: Analytics.Service
   - Consumido por: Cache invalidation subscribers
   - Payload: `{ region, patch, tierData }`

#### Padrões de Mensageria:

- **Request-Response**: Summoner analysis
- **Publish-Subscribe**: Analytics updates, notifications
- **Work Queue**: Data collection processing
- **Dead Letter Queue**: Para mensagens falhadas
- **Message Retry**: Com exponential backoff

---

## 🗄️ Bancos de Dados

### 1. **PostgreSQL** (Dados Relacionais)
```
Databases:
- summoner_db
  - Tables: Summoners, Matches, MatchParticipants, SummonerStats
- coaching_db
  - Tables: LiveGames, Recommendations, CoachingSessions

Índices importantes:
- summonerId + region
- matchId
- timestamp (particionado por mês)
```

### 2. **MongoDB** (Dados Analíticos)
```
Collections:
- champion_analytics
  - winrates por região/elo/patch
- build_analytics
  - builds vencedoras
- meta_trends
  - tendências ao longo do tempo
```

### 3. **Redis** (Cache + Session)
```
Uso:
- Cache de perfis (TTL: 5min)
- Cache de tier lists (TTL: 1h)
- Session de partidas ao vivo
- Rate limiting
- Pub/Sub para notificações
- Distributed locks
```

### 4. **TimescaleDB** (Séries Temporais)
```
Hypertables:
- champion_winrate_timeseries
- player_performance_timeseries
```

---

## 🔄 Fluxo de Dados

### Fluxo 1: Análise de Perfil

```
[Cliente] 
   ↓ HTTP GET /api/summoner/{region}/{name}
[API Gateway]
   ↓ Verifica cache Redis
   ↓ (Cache miss)
   ↓ Publica em RabbitMQ: summoner.profile.requested
[Summoner.Service]
   ↓ Consome fila
   ↓ Chama Riot API (Summoner + Match)
   ↓ Processa estatísticas
   ↓ Salva em PostgreSQL
   ↓ Cacheia em Redis (5min)
   ↓ Publica: summoner.profile.analyzed
[API Gateway]
   ↓ Retorna resposta ao cliente
[Analytics.Service]
   ↓ Consome evento para atualizar estatísticas globais
```

### Fluxo 2: Recomendações de Build

```
[Cliente]
   ↓ HTTP GET /api/recommendations/{region}/{role}
[API Gateway]
   ↓ Verifica cache Redis
[Analytics.Service]
   ↓ Consulta MongoDB (champion_analytics)
   ↓ Aplica ML para recomendações personalizadas
   ↓ Retorna top 10 campeões + builds
   ↓ Cacheia resultado (1h)
```

### Fluxo 3: Coach ao Vivo

```
[Cliente]
   ↓ WebSocket connect /coaching/{summonerName}
[Notification.Service]
   ↓ Estabelece conexão SignalR
   ↓ Subscreve em Redis Pub/Sub
[LiveCoach.Service]
   ↓ Job a cada 30s: Poll Spectator API
   ↓ Detecta partida ativa
   ↓ Analisa composição de times
   ↓ Consulta Analytics.Service (counter picks)
   ↓ Gera recomendações
   ↓ Publica em Redis Pub/Sub
   ↓ Salva em PostgreSQL (coaching_db)
[Notification.Service]
   ↓ Recebe evento do Pub/Sub
   ↓ Envia via SignalR para cliente
[Cliente]
   ↓ Recebe recomendações em tempo real
```

### Fluxo 4: Coleta de Dados (Background)

```
[DataCollector.Service]
   ↓ Job agendado (Hangfire): A cada 1h
   ↓ Busca partidas ranqueadas recentes
   ↓ Para cada partida:
      ↓ Publica: match.data.collected
[Analytics.Service]
   ↓ Consome fila (batch de 100)
   ↓ Processa estatísticas
   ↓ Atualiza MongoDB (winrates, builds)
   ↓ Atualiza TimescaleDB (timeseries)
   ↓ Publica: analytics.tier.updated
[Cache Invalidation]
   ↓ Limpa caches relevantes no Redis
```

---

## 🏛️ Padrões de Projeto Aplicados

### 1. **Domain-Driven Design (DDD)**
```
Summoner.Service/
├── Domain/
│   ├── Entities/
│   │   ├── Summoner.cs
│   │   ├── Match.cs
│   │   └── MatchParticipant.cs
│   ├── ValueObjects/
│   │   ├── SummonerStats.cs
│   │   └── ChampionMastery.cs
│   ├── Aggregates/
│   │   └── SummonerProfile.cs
│   ├── Repositories/
│   │   └── ISummonerRepository.cs
│   └── Services/
│       └── SummonerAnalysisService.cs
├── Application/
│   ├── Commands/
│   │   └── AnalyzeSummonerCommand.cs
│   ├── Queries/
│   │   └── GetSummonerProfileQuery.cs
│   ├── DTOs/
│   └── Handlers/
├── Infrastructure/
│   ├── Persistence/
│   ├── ExternalServices/
│   │   └── RiotApiClient.cs
│   └── Messaging/
└── API/
    └── Controllers/
```

### 2. **CQRS (Command Query Responsibility Segregation)**
- Commands: Operações de escrita (AnalyzeSummoner, UpdateTierList)
- Queries: Operações de leitura (GetProfile, GetRecommendations)
- MediatR para mediação

### 3. **Event Sourcing** (Opcional para Analytics)
- Eventos de domínio armazenados
- Reconstrução de estado
- Audit trail completo

### 4. **Repository Pattern**
- Abstração de acesso a dados
- Injeção de dependência

### 5. **Unit of Work**
- Transações atômicas
- Rollback automático

### 6. **Circuit Breaker** (Polly)
- Proteção contra falhas da Riot API
- Fallback para dados em cache
- Retry com exponential backoff

### 7. **Strategy Pattern**
- Diferentes estratégias de análise por elo
- Algoritmos de recomendação intercambiáveis

### 8. **Factory Pattern**
- Criação de analisadores específicos
- Build factories

### 9. **Observer Pattern**
- SignalR para notificações
- Event-driven architecture

### 10. **Saga Pattern**
- Orquestração de workflows complexos
- Compensação em caso de falha

---

## 🚀 Tecnologias e Ferramentas

### Backend
- **.NET 9** (C# 13)
- **ASP.NET Core** (APIs)
- **MediatR** (CQRS)
- **MassTransit** (Abstração RabbitMQ)
- **Polly** (Resilience)
- **AutoMapper** (Mapeamento)
- **FluentValidation** (Validação)
- **Serilog** (Logging estruturado)
- **EF Core 9** (ORM PostgreSQL)
- **Dapper** (Queries performáticas)
- **MongoDB.Driver**
- **StackExchange.Redis**
- **Hangfire** (Background jobs)
- **SignalR** (WebSockets)

### Mensageria
- **RabbitMQ** (Message broker)
- **MassTransit** (Abstração e padrões)

### Observabilidade
- **OpenTelemetry** (Tracing distribuído)
- **Prometheus** (Métricas)
- **Grafana** (Dashboards)
- **Seq / ELK** (Logs centralizados)
- **Jaeger** (Tracing)

### Infraestrutura
- **Docker** (Containerização)
- **Docker Compose** (Desenvolvimento local)
- **Kubernetes** (Orquestração - produção)
- **Helm** (Package manager K8s)
- **NGINX** (Load balancer)
- **Consul** (Service discovery)

### CI/CD
- **GitHub Actions**
- **SonarQube** (Code quality)
- **Terraform** (IaC)

### Testes
- **xUnit** (Unit tests)
- **Moq** (Mocking)
- **Testcontainers** (Integration tests)
- **BenchmarkDotNet** (Performance)
- **K6** (Load testing)

---

## 📁 Estrutura de Pastas do Monorepo

```
lol-coach/
├── src/
│   ├── ApiGateway/
│   │   ├── LoLCoach.Gateway/
│   │   └── LoLCoach.Gateway.Tests/
│   ├── Services/
│   │   ├── Summoner/
│   │   │   ├── LoLCoach.Summoner.Domain/
│   │   │   ├── LoLCoach.Summoner.Application/
│   │   │   ├── LoLCoach.Summoner.Infrastructure/
│   │   │   ├── LoLCoach.Summoner.API/
│   │   │   └── LoLCoach.Summoner.Tests/
│   │   ├── Analytics/
│   │   │   ├── LoLCoach.Analytics.Domain/
│   │   │   ├── LoLCoach.Analytics.Application/
│   │   │   ├── LoLCoach.Analytics.Infrastructure/
│   │   │   ├── LoLCoach.Analytics.API/
│   │   │   └── LoLCoach.Analytics.Tests/
│   │   ├── LiveCoach/
│   │   │   ├── LoLCoach.LiveCoach.Domain/
│   │   │   ├── LoLCoach.LiveCoach.Application/
│   │   │   ├── LoLCoach.LiveCoach.Infrastructure/
│   │   │   ├── LoLCoach.LiveCoach.API/
│   │   │   └── LoLCoach.LiveCoach.Tests/
│   │   ├── DataCollector/
│   │   │   ├── LoLCoach.DataCollector.Domain/
│   │   │   ├── LoLCoach.DataCollector.Application/
│   │   │   ├── LoLCoach.DataCollector.Infrastructure/
│   │   │   ├── LoLCoach.DataCollector.Worker/
│   │   │   └── LoLCoach.DataCollector.Tests/
│   │   └── Notification/
│   │       ├── LoLCoach.Notification.Domain/
│   │       ├── LoLCoach.Notification.Application/
│   │       ├── LoLCoach.Notification.Infrastructure/
│   │       ├── LoLCoach.Notification.API/
│   │       └── LoLCoach.Notification.Tests/
│   ├── BuildingBlocks/
│   │   ├── LoLCoach.SharedKernel/
│   │   ├── LoLCoach.EventBus/
│   │   ├── LoLCoach.EventBus.RabbitMQ/
│   │   ├── LoLCoach.IntegrationEvents/
│   │   └── LoLCoach.RiotApi.Client/
│   └── WebApp/
│       └── LoLCoach.WebUI/ (Blazor/React)
├── docker/
│   ├── docker-compose.yml
│   ├── docker-compose.override.yml
│   └── Dockerfiles/
├── k8s/
│   ├── helm/
│   └── manifests/
├── scripts/
├── tests/
│   ├── IntegrationTests/
│   └── LoadTests/
├── docs/
│   ├── architecture/
│   ├── api/
│   └── deployment/
├── .github/
│   └── workflows/
├── LoLCoach.sln
└── README.md
```

---

## 🔐 Segurança

### Práticas Implementadas

1. **API Gateway**: Autenticação JWT centralizada
2. **Rate Limiting**: Por usuário e IP (Redis)
3. **API Keys**: Para Riot API (Azure Key Vault)
4. **HTTPS**: Obrigatório em produção
5. **CORS**: Configurado adequadamente
6. **Input Validation**: FluentValidation
7. **SQL Injection**: Proteção via EF Core/Dapper parametrizado
8. **Secrets Management**: Azure Key Vault / Kubernetes Secrets
9. **Network Policies**: Isolamento de microserviços

---

## 📈 Escalabilidade

### Estratégias

1. **Horizontal Scaling**: 
   - Múltiplas instâncias de cada serviço
   - Load balancing via NGINX/K8s

2. **Database Sharding**:
   - PostgreSQL particionado por região
   - MongoDB sharding por championId

3. **Cache Layers**:
   - L1: In-memory cache (IMemoryCache)
   - L2: Redis distribuído
   - L3: CDN para assets estáticos

4. **Async Processing**:
   - Todas as operações pesadas via mensageria
   - Background jobs para analytics

5. **Read Replicas**:
   - PostgreSQL read replicas para queries
   - MongoDB secondary reads

---

## 🎯 Métricas e Monitoramento

### KPIs Importantes

1. **Performance**:
   - Latência P50, P95, P99
   - Throughput (requests/s)
   - Cache hit rate

2. **Negócio**:
   - Perfis analisados/dia
   - Partidas monitoradas simultaneamente
   - Taxa de acerto das recomendações

3. **Infraestrutura**:
   - CPU/Memory por serviço
   - Taxa de erros da Riot API
   - Tamanho das filas RabbitMQ
   - Tempo de processamento de mensagens

### Dashboards Grafana

1. **API Gateway**: Requisições, latência, erros
2. **Summoner Service**: Análises, cache hits, Riot API calls
3. **Analytics Service**: Processamento de dados, tier updates
4. **LiveCoach Service**: Partidas ativas, recomendações geradas
5. **Infrastructure**: CPU, memória, disco, network

---

## 🧪 Testes

### Pirâmide de Testes

```
        /\
       /E2E\           (Poucos - críticos)
      /------\
     /Integr.\        (Moderados)
    /----------\
   /Unit Tests \      (Muitos - rápidos)
  /--------------\
```

### Coverage Mínimo
- Unit Tests: 80%
- Integration Tests: Fluxos principais
- E2E Tests: User journeys críticos

---

## 🚢 Deploy

### Ambientes

1. **Development**: Docker Compose local
2. **Staging**: Kubernetes (Minikube/K3s)
3. **Production**: Kubernetes (AKS/EKS/GKE)

### CI/CD Pipeline

```
[Git Push] 
   → Build 
   → Unit Tests 
   → SonarQube Analysis
   → Docker Build
   → Push to Registry
   → Integration Tests (Testcontainers)
   → Deploy to Staging
   → E2E Tests
   → Manual Approval
   → Deploy to Production (Blue/Green)
   → Smoke Tests
```

---

## 📊 Estimativa de Recursos

### Produção (Pequena Escala)

- **API Gateway**: 2 instâncias (2 CPU, 4GB RAM cada)
- **Summoner.Service**: 3 instâncias (2 CPU, 4GB RAM cada)
- **Analytics.Service**: 2 instâncias (4 CPU, 8GB RAM cada)
- **LiveCoach.Service**: 2 instâncias (2 CPU, 4GB RAM cada)
- **DataCollector.Service**: 1 instância (4 CPU, 8GB RAM)
- **Notification.Service**: 2 instâncias (1 CPU, 2GB RAM cada)

**Bancos:**
- PostgreSQL: 4 CPU, 16GB RAM, 500GB SSD
- MongoDB: 4 CPU, 16GB RAM, 1TB SSD
- Redis: 2 CPU, 8GB RAM
- RabbitMQ: 2 CPU, 4GB RAM

**Total estimado**: ~40 vCPUs, ~100GB RAM

---

## 🎓 Highlights para Portfolio

### O que torna este projeto destaque:

✅ **Arquitetura Moderna**: Microserviços, Event-Driven, CQRS  
✅ **Escalabilidade**: Design para milhares de usuários simultâneos  
✅ **Padrões de Projeto**: DDD, Repository, Strategy, Circuit Breaker  
✅ **.NET 9**: Features mais recentes do C#  
✅ **Observabilidade**: OpenTelemetry, distributed tracing  
✅ **DevOps**: Docker, K8s, CI/CD completo  
✅ **Performance**: Cache distribuído, async processing  
✅ **Real-time**: WebSockets com SignalR  
✅ **Data Engineering**: ETL, Analytics, Time-series  
✅ **Clean Code**: Testes, documentação, SOLID  

---

## 📝 Próximos Passos

1. ✅ Definir arquitetura
2. ⬜ Setup inicial do monorepo
3. ⬜ Implementar SharedKernel e BuildingBlocks
4. ⬜ Desenvolver Summoner.Service (MVP)
5. ⬜ Configurar RabbitMQ e mensageria
6. ⬜ Implementar API Gateway
7. ⬜ Desenvolver Analytics.Service
8. ⬜ Implementar LiveCoach.Service
9. ⬜ Setup de observabilidade
10. ⬜ Testes e documentação
11. ⬜ Deploy em K8s

---

## 📚 Referências

- [Riot Games API Documentation](https://developer.riotgames.com/)
- [Microsoft Microservices Architecture](https://docs.microsoft.com/en-us/dotnet/architecture/microservices/)
- [eShopOnContainers](https://github.com/dotnet-architecture/eShopOnContainers)
- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)


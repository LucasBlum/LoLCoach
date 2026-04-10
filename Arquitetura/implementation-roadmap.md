# LoL Coach - Roadmap de Implementação

## 📋 Overview

Este documento detalha o plano de implementação em fases do projeto LoL Coach, organizando as tarefas em sprints de 2 semanas cada.

---

## 🎯 Fase 1: Fundação e Infraestrutura (2 semanas)

### Sprint 1.1 - Setup Inicial

**Objetivos:**
- ✅ Setup do monorepo
- ✅ Configuração de infraestrutura local
- ✅ CI/CD básico

**Tarefas:**

1. **Repository Setup**
   - [ ] Criar repositório no GitHub
   - [ ] Setup da estrutura de pastas
   - [ ] Configurar .gitignore e .editorconfig
   - [ ] Adicionar README.md principal
   - [ ] Setup do solution file (.sln)

2. **BuildingBlocks (Shared Kernel)**
   ```
   LoLCoach.SharedKernel/
   ├── Domain/
   │   ├── BaseEntity.cs
   │   ├── IAggregateRoot.cs
   │   └── ValueObject.cs
   ├── Results/
   │   └── Result.cs
   └── Exceptions/
       └── DomainException.cs
   ```

3. **Event Bus Setup**
   ```
   LoLCoach.EventBus/
   ├── IEventBus.cs
   └── IIntegrationEvent.cs
   
   LoLCoach.EventBus.RabbitMQ/
   ├── RabbitMQEventBus.cs
   └── Extensions/
       └── ServiceCollectionExtensions.cs
   ```

4. **Riot API Client (Shared)**
   ```
   LoLCoach.RiotApi.Client/
   ├── IRiotApiClient.cs
   ├── RiotApiClient.cs
   ├── Models/
   │   ├── SummonerDto.cs
   │   ├── MatchDto.cs
   │   └── SpectatorDto.cs
   ├── Exceptions/
   │   └── RiotApiException.cs
   └── Extensions/
       └── ServiceCollectionExtensions.cs
   ```

5. **Docker Compose**
   - [ ] PostgreSQL
   - [ ] MongoDB
   - [ ] Redis
   - [ ] RabbitMQ
   - [ ] TimescaleDB
   - [ ] Prometheus
   - [ ] Grafana
   - [ ] Jaeger
   - [ ] Seq

6. **CI/CD Pipeline (GitHub Actions)**
   ```yaml
   # .github/workflows/ci.yml
   - Build all projects
   - Run unit tests
   - SonarQube analysis
   - Docker build
   - Push to registry
   ```

**Deliverables:**
- ✅ Repositório configurado
- ✅ Infraestrutura rodando localmente
- ✅ BuildingBlocks implementados
- ✅ CI pipeline funcional

**Métricas de Sucesso:**
- `docker-compose up` funciona sem erros
- CI pipeline passa com sucesso
- Coverage > 0% (testes básicos)

---

## 🎯 Fase 2: Summoner Service (MVP) (3 semanas)

### Sprint 2.1 - Domain & Application Layer

**Objetivos:**
- Implementar lógica de domínio do Summoner
- Setup de banco de dados
- Testes unitários

**Tarefas:**

1. **Domain Layer**
   ```
   LoLCoach.Summoner.Domain/
   ├── Entities/
   │   ├── Summoner.cs
   │   ├── Match.cs
   │   └── MatchParticipant.cs
   ├── ValueObjects/
   │   ├── SummonerStats.cs
   │   ├── KDA.cs
   │   └── ChampionMastery.cs
   ├── Aggregates/
   │   └── SummonerProfile.cs
   ├── Repositories/
   │   ├── ISummonerRepository.cs
   │   └── IMatchRepository.cs
   └── Services/
       └── ISummonerAnalysisService.cs
   ```

2. **Application Layer (CQRS)**
   ```
   LoLCoach.Summoner.Application/
   ├── Commands/
   │   ├── AnalyzeSummonerCommand.cs
   │   └── UpdateSummonerCommand.cs
   ├── Queries/
   │   ├── GetSummonerProfileQuery.cs
   │   └── GetMatchHistoryQuery.cs
   ├── Handlers/
   │   ├── AnalyzeSummonerCommandHandler.cs
   │   └── GetSummonerProfileQueryHandler.cs
   ├── DTOs/
   │   ├── SummonerProfileDto.cs
   │   └── MatchSummaryDto.cs
   └── Validators/
       └── AnalyzeSummonerCommandValidator.cs
   ```

3. **Unit Tests**
   ```
   LoLCoach.Summoner.Tests/
   ├── Domain/
   │   ├── SummonerTests.cs
   │   └── SummonerStatsTests.cs
   ├── Application/
   │   └── AnalyzeSummonerCommandHandlerTests.cs
   └── Fixtures/
       └── SummonerTestData.cs
   ```

**Deliverables:**
- Domain models completos
- Commands e Queries implementados
- >80% coverage em Domain/Application

### Sprint 2.2 - Infrastructure & API

**Objetivos:**
- Implementar persistência
- Integração com Riot API
- API REST funcional

**Tarefas:**

1. **Infrastructure Layer**
   ```
   LoLCoach.Summoner.Infrastructure/
   ├── Persistence/
   │   ├── SummonerDbContext.cs
   │   ├── Configurations/
   │   │   ├── SummonerConfiguration.cs
   │   │   └── MatchConfiguration.cs
   │   └── Repositories/
   │       ├── SummonerRepository.cs
   │       └── MatchRepository.cs
   ├── ExternalServices/
   │   └── RiotApiClient.cs (usando shared)
   ├── Caching/
   │   └── RedisCacheService.cs
   └── Messaging/
       └── EventPublisher.cs
   ```

2. **API Layer**
   ```
   LoLCoach.Summoner.API/
   ├── Controllers/
   │   └── SummonerController.cs
   ├── Middleware/
   │   ├── ExceptionHandlingMiddleware.cs
   │   └── RequestLoggingMiddleware.cs
   ├── Program.cs
   ├── appsettings.json
   └── Dockerfile
   ```

3. **Database Migrations**
   - [ ] Create initial migration
   - [ ] Seed data for testing

4. **Integration Tests**
   ```
   LoLCoach.Summoner.IntegrationTests/
   ├── API/
   │   └── SummonerControllerTests.cs
   ├── Infrastructure/
   │   └── SummonerRepositoryTests.cs
   └── Fixtures/
       └── WebApplicationFactory.cs
   ```

**Deliverables:**
- API REST funcional
- Integração com Riot API completa
- Testes de integração passando

### Sprint 2.3 - Mensageria & Observabilidade

**Objetivos:**
- Integração com RabbitMQ
- Setup de observabilidade
- Documentação

**Tarefas:**

1. **Event Publishing**
   - [ ] SummonerProfileAnalyzedEvent
   - [ ] MassTransit configuration
   - [ ] Dead letter queue setup

2. **OpenTelemetry**
   - [ ] Distributed tracing
   - [ ] Metrics export (Prometheus)
   - [ ] Custom metrics (cache hits, API calls)

3. **Logging**
   - [ ] Structured logging (Serilog)
   - [ ] Log to Seq
   - [ ] Correlation IDs

4. **API Documentation**
   - [ ] Swagger/OpenAPI
   - [ ] XML comments
   - [ ] Postman collection

**Deliverables:**
- Eventos publicados corretamente
- Traces visíveis no Jaeger
- Logs estruturados no Seq
- API documentada

**Métricas de Sucesso:**
- Latência P95 < 500ms
- Cache hit rate > 70%
- 0 erros em testes E2E

---

## 🎯 Fase 3: Analytics Service (3 semanas)

### Sprint 3.1 - Data Collection & Processing

**Objetivos:**
- Coletar dados de partidas
- Processar estatísticas
- Armazenar no MongoDB

**Tarefas:**

1. **DataCollector Worker**
   ```
   LoLCoach.DataCollector.Worker/
   ├── Jobs/
   │   ├── CollectRankedMatchesJob.cs
   │   └── UpdateTierListJob.cs
   ├── Services/
   │   └── MatchCollectionService.cs
   └── Program.cs
   ```

2. **Analytics Domain**
   ```
   LoLCoach.Analytics.Domain/
   ├── Aggregates/
   │   ├── ChampionAnalytics.cs
   │   └── BuildAnalytics.cs
   ├── Services/
   │   ├── IWinrateCalculator.cs
   │   └── IBuildAnalyzer.cs
   └── Repositories/
       ├── IChampionAnalyticsRepository.cs
       └── IBuildAnalyticsRepository.cs
   ```

3. **MongoDB Setup**
   - [ ] Collections design
   - [ ] Indexes creation
   - [ ] Aggregation pipelines

4. **Event Consumers**
   - [ ] MatchDataCollectedConsumer
   - [ ] SummonerProfileAnalyzedConsumer

**Deliverables:**
- Worker rodando com Hangfire
- Dados sendo coletados e processados
- MongoDB populado com analytics

### Sprint 3.2 - Recommendation Engine

**Objetivos:**
- Implementar algoritmo de recomendações
- Machine Learning básico
- API de recomendações

**Tarefas:**

1. **ML Models**
   ```
   LoLCoach.Analytics.ML/
   ├── Models/
   │   ├── ChampionRecommendationModel.cs
   │   └── BuildRecommendationModel.cs
   ├── Training/
   │   └── ModelTrainer.cs
   └── Prediction/
       └── RecommendationPredictor.cs
   ```

2. **Recommendation Logic**
   - [ ] Winrate-based ranking
   - [ ] Meta tier calculation
   - [ ] Role-specific recommendations
   - [ ] Personalized suggestions (based on summoner history)

3. **API Endpoints**
   ```csharp
   GET /api/analytics/champions/{region}/tier-list
   GET /api/analytics/champions/{championId}/builds
   GET /api/analytics/recommendations/{role}/{region}
   GET /api/analytics/summoner/{summonerId}/personalized
   ```

**Deliverables:**
- Recomendações funcionando
- ML model treinado (básico)
- API endpoints testados

### Sprint 3.3 - TimescaleDB & Trends

**Objetivos:**
- Análise de tendências temporais
- Dashboard de métricas
- Otimizações

**Tarefas:**

1. **TimescaleDB Integration**
   - [ ] Hypertables setup
   - [ ] Data ingestion pipeline
   - [ ] Time-series queries

2. **Trend Analysis**
   ```csharp
   GET /api/analytics/trends/winrate/{championId}
   GET /api/analytics/trends/meta/{region}
   GET /api/analytics/trends/popularity/{patch}
   ```

3. **Performance Optimization**
   - [ ] Query optimization
   - [ ] Caching strategy
   - [ ] Batch processing

**Deliverables:**
- Análise temporal funcionando
- Dashboards no Grafana
- Performance otimizada

---

## 🎯 Fase 4: LiveCoach Service (3 semanas)

### Sprint 4.1 - Spectator Integration

**Objetivos:**
- Integração com Spectator API
- Detecção de partidas ao vivo
- Estado da partida em Redis

**Tarefas:**

1. **Live Game Detection**
   ```
   LoLCoach.LiveCoach.Worker/
   ├── Jobs/
   │   └── LiveGameMonitorJob.cs
   ├── Services/
   │   ├── ISpectatorService.cs
   │   └── SpectatorService.cs
   └── State/
       └── GameStateManager.cs
   ```

2. **Domain Model**
   ```
   LoLCoach.LiveCoach.Domain/
   ├── Entities/
   │   ├── LiveGame.cs
   │   └── GameRecommendation.cs
   ├── ValueObjects/
   │   ├── TeamComposition.cs
   │   └── ItemBuild.cs
   └── Services/
       └── ICoachingEngine.cs
   ```

3. **Redis State Management**
   - [ ] Game state storage
   - [ ] Pub/Sub for updates
   - [ ] TTL management

**Deliverables:**
- Detecção de partidas funcionando
- Estado armazenado no Redis
- Job rodando a cada 30s

### Sprint 4.2 - Coaching Engine

**Objetivos:**
- Análise de composições
- Recomendações de builds
- Priorização de alvos

**Tarefas:**

1. **Coaching Algorithms**
   ```
   LoLCoach.LiveCoach.Application/
   ├── Services/
   │   ├── CompositionAnalyzer.cs
   │   ├── CounterItemCalculator.cs
   │   ├── TargetPrioritizer.cs
   │   └── PowerSpikeAnalyzer.cs
   └── Recommendations/
       ├── ItemRecommendation.cs
       ├── TargetRecommendation.cs
       └── PositioningRecommendation.cs
   ```

2. **Integration with Analytics**
   - [ ] Fetch champion winrates
   - [ ] Get counter matchups
   - [ ] Calculate gold differentials

3. **Recommendation Generation**
   - [ ] Item builds based on enemy comp
   - [ ] Who to focus in fights
   - [ ] Macro advice (objectives)

**Deliverables:**
- Coaching engine completo
- Recomendações precisas
- Integração com Analytics

### Sprint 4.3 - Real-time Communication

**Objetivos:**
- SignalR hub
- WebSocket para clientes
- Notificações em tempo real

**Tarefas:**

1. **SignalR Hub**
   ```
   LoLCoach.Notification.API/
   ├── Hubs/
   │   └── CoachingHub.cs
   ├── Services/
   │   └── NotificationService.cs
   └── Consumers/
       └── LiveRecommendationConsumer.cs
   ```

2. **Client Integration**
   - [ ] JavaScript/TypeScript client
   - [ ] Connection management
   - [ ] Reconnection logic

3. **Testing**
   - [ ] Load testing (K6)
   - [ ] Connection stability
   - [ ] Message delivery

**Deliverables:**
- WebSocket funcionando
- Cliente conectando
- Recomendações chegando em tempo real

---

## 🎯 Fase 5: API Gateway & Frontend (2 semanas)

### Sprint 5.1 - API Gateway

**Objetivos:**
- YARP configuration
- Rate limiting
- Authentication

**Tarefas:**

1. **Gateway Setup**
   ```
   LoLCoach.Gateway/
   ├── Routes/
   │   └── RouteConfiguration.cs
   ├── Middleware/
   │   ├── RateLimitingMiddleware.cs
   │   └── AuthenticationMiddleware.cs
   └── Program.cs
   ```

2. **Features**
   - [ ] Route configuration
   - [ ] Load balancing
   - [ ] Circuit breaker
   - [ ] Rate limiting (Redis)
   - [ ] JWT authentication

**Deliverables:**
- Gateway funcional
- Todas as rotas configuradas
- Rate limiting ativo

### Sprint 5.2 - Frontend (Opcional)

**Objetivos:**
- UI básica
- Dashboard de perfil
- Coaching interface

**Tarefas:**

1. **Frontend Stack**
   - React/Next.js ou Blazor WebAssembly
   - TailwindCSS
   - Chart.js / Recharts

2. **Pages**
   ```
   /
   /summoner/{region}/{name}
   /recommendations
   /live-coaching
   /dashboard
   ```

3. **Features**
   - [ ] Search summoner
   - [ ] View profile & stats
   - [ ] Live coaching interface
   - [ ] Champion recommendations

**Deliverables:**
- Frontend funcional
- Integração com API
- UI responsiva

---

## 🎯 Fase 6: Production Ready (2 semanas)

### Sprint 6.1 - Kubernetes & Deploy

**Objetivos:**
- Kubernetes manifests
- Helm charts
- CI/CD completo

**Tarefas:**

1. **Kubernetes**
   ```
   k8s/
   ├── namespaces/
   ├── deployments/
   ├── services/
   ├── configmaps/
   ├── secrets/
   └── ingress/
   ```

2. **Helm Charts**
   ```
   helm/
   ├── lolcoach/
   │   ├── Chart.yaml
   │   ├── values.yaml
   │   └── templates/
   ```

3. **CI/CD Production**
   - [ ] Automated tests
   - [ ] Docker registry
   - [ ] Blue/Green deployment
   - [ ] Rollback strategy

**Deliverables:**
- Deploy em K8s funcionando
- CI/CD completo
- Rollback automático

### Sprint 6.2 - Monitoring & Documentation

**Objetivos:**
- Dashboards completos
- Alertas configurados
- Documentação final

**Tarefas:**

1. **Grafana Dashboards**
   - [ ] Service health
   - [ ] API metrics
   - [ ] Database performance
   - [ ] Business metrics

2. **Alerting**
   - [ ] High latency alerts
   - [ ] Error rate alerts
   - [ ] Resource usage alerts
   - [ ] PagerDuty integration

3. **Documentation**
   - [ ] Architecture diagrams
   - [ ] API documentation
   - [ ] Deployment guide
   - [ ] Troubleshooting guide
   - [ ] Contributing guide

**Deliverables:**
- Observabilidade completa
- Documentação profissional
- Projeto production-ready

---

## 📊 Métricas de Sucesso do Projeto

### Performance
- ✅ Latência P95 < 500ms para perfis
- ✅ Latência P99 < 1s para recomendações
- ✅ Cache hit rate > 70%
- ✅ Throughput > 1000 req/s (gateway)

### Qualidade
- ✅ Test coverage > 80%
- ✅ SonarQube Quality Gate: A
- ✅ 0 critical vulnerabilities
- ✅ Code duplication < 3%

### Infraestrutura
- ✅ Uptime > 99.5%
- ✅ RTO < 5 minutes
- ✅ RPO < 1 hour
- ✅ Auto-scaling funcional

### Observabilidade
- ✅ Traces completos no Jaeger
- ✅ Logs estruturados no Seq
- ✅ Dashboards no Grafana
- ✅ Alertas configurados

---

## 🎓 Highlights para Portfolio

### Padrões Demonstrados
- ✅ Clean Architecture
- ✅ Domain-Driven Design
- ✅ CQRS
- ✅ Event Sourcing (parcial)
- ✅ Microservices
- ✅ Event-Driven Architecture

### Tecnologias Modernas
- ✅ .NET 9
- ✅ C# 13
- ✅ Docker & Kubernetes
- ✅ RabbitMQ (MassTransit)
- ✅ Redis
- ✅ PostgreSQL + MongoDB + TimescaleDB
- ✅ OpenTelemetry
- ✅ SignalR

### Boas Práticas
- ✅ Unit + Integration + E2E tests
- ✅ CI/CD pipeline
- ✅ Infrastructure as Code
- ✅ Observability
- ✅ Documentation
- ✅ Security best practices

---

## ⏱️ Cronograma Total

| Fase | Duração | Entregáveis |
|------|---------|-------------|
| Fase 1: Fundação | 2 semanas | Infra + BuildingBlocks |
| Fase 2: Summoner Service | 3 semanas | API de perfis funcionando |
| Fase 3: Analytics Service | 3 semanas | Recomendações + ML |
| Fase 4: LiveCoach Service | 3 semanas | Coaching em tempo real |
| Fase 5: Gateway + Frontend | 2 semanas | UI completa |
| Fase 6: Production Ready | 2 semanas | Deploy + Docs |
| **TOTAL** | **15 semanas** | **Sistema completo** |

---

## 🚀 Próximos Passos Imediatos

1. [ ] Criar repositório no GitHub
2. [ ] Setup inicial do monorepo
3. [ ] Implementar BuildingBlocks
4. [ ] Configurar Docker Compose
5. [ ] Começar Summoner.Service

**Primeira PR:** Fundação + BuildingBlocks
**Segunda PR:** Summoner Service - Domain Layer
**Terceira PR:** Summoner Service - API Complete

Vamos nessa! 🚀

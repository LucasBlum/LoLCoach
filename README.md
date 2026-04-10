# LoL Coach 🏆

> Plataforma de análise e coaching para League of Legends inspirada no **op.gg** e **leagueofgraphs**, construída com arquitetura de microserviços em **.NET 9** e **Next.js 15**.

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Next.js](https://img.shields.io/badge/Next.js-15-000000?logo=nextdotjs)](https://nextjs.org/)
[![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?logo=docker)](https://www.docker.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

---

## Visão Geral

O **LoL Coach** oferece três pilares principais:

| Funcionalidade | Descrição |
|---|---|
| 📊 **Dashboard de Perfil** | Histórico de partidas, WR, KDA, CS/min, evolução de rank — formato op.gg |
| 🤖 **Live Coach** | Recomendações em tempo real baseadas em matchups históricos similares via WebSocket |
| 📈 **Analytics** | Tier lists dinâmicas e estatísticas de campeões calculadas automaticamente |

---

## Arquitetura

```mermaid
graph TB
    Browser["🌐 Browser\nNext.js 15"] -->|HTTP / WebSocket| GW["API Gateway\nYARP · :8000"]

    GW -->|/summoner| SA["Summoner Service\n:7001"]
    GW -->|/analytics| AA["Analytics Service\n:7002"]
    GW -->|/livecoach| LA["LiveCoach Service\n:7069"]

    SA -->|SQL| PG[("PostgreSQL\n:5432")]
    SA -->|cache| RD[("Redis\n:6379")]
    SA -->|publica evento| MQ["RabbitMQ\n:5672"]

    LA -->|cache / pub-sub| RD
    LA -->|Spectator API| RIOT["Riot Games API"]
    SA -->|Account / Summoner\nMatch / League| RIOT

    MQ -->|MatchDataCollected| AA
    AA -->|aggregated stats| MG[("MongoDB\n:27017")]

    DW["DataCollector\nWorker"] -->|coleta periódica| RIOT
    DW -->|publica eventos| MQ
    DW -->|estado| MG
    DW -->|estado| PG

    SA & AA & LA & DW -->|logs| SEQ["Seq\n:8081"]
    SA & AA & LA & DW -->|traces| JG["Jaeger\n:16686"]
```

### Padrões e Princípios

- **DDD** — Aggregates, Entities, Value Objects, Domain Events
- **CQRS** com MediatR — Commands/Queries separados em pipelines distintos
- **Event-Driven** — Eventos de integração via RabbitMQ (MassTransit)
- **Clean Architecture** — Domain → Application → Infrastructure → API
- **Result Pattern** — `Result<T>` sem exceções no fluxo de negócio

---

## Stack Tecnológica

### Backend
| Camada | Tecnologia |
|---|---|
| Runtime | .NET 9 / C# 13 |
| Web | ASP.NET Core 9 |
| CQRS | MediatR 14 |
| ORM | Entity Framework Core 9 + Npgsql |
| Mensageria | MassTransit 8.2.5 + RabbitMQ |
| Resiliência | Polly 8 (Retry + Circuit Breaker) |
| Cache distribuído | StackExchange.Redis |
| Gateway | YARP 2.2 |
| Real-time | SignalR |
| Validação | FluentValidation 11 |
| Mapeamento | AutoMapper 12 |
| Logs | Serilog + Seq |
| Tracing | OpenTelemetry + Jaeger |

### Frontend
| Camada | Tecnologia |
|---|---|
| Framework | Next.js 15 (App Router + SSR) |
| Linguagem | TypeScript |
| Estilo | Tailwind CSS v4 |
| Componentes | shadcn/ui + Radix UI |
| Gráficos | Recharts |
| Animações | Framer Motion |
| Cache/Fetch | TanStack Query v5 |
| Real-time | @microsoft/signalr |
| Estado global | Zustand |

### Infraestrutura
| Serviço | Imagem | Porta(s) |
|---|---|---|
| PostgreSQL | postgres:16-alpine | 5432 |
| MongoDB | mongo:7 | 27017 |
| Redis | redis:7-alpine | 6379 |
| RabbitMQ | rabbitmq:3-management-alpine | 5672 / 15672 |
| Seq | datalust/seq | 8081 |
| Jaeger | jaegertracing/all-in-one | 16686 |

---

## Estrutura do Projeto

```
LoLCoach/
├── src/
│   ├── ApiGateway/
│   │   └── LoLCoach.Gateway/              # YARP Reverse Proxy + Rate Limiting
│   │
│   ├── BuildingBlocks/
│   │   ├── LoLCoach.SharedKernel/         # BaseEntity, Result<T>, DomainException
│   │   ├── LoLCoach.EventBus/             # IEventBus, IntegrationEvent
│   │   ├── LoLCoach.EventBus.RabbitMQ/    # MassTransit implementation
│   │   └── LoLCoach.RiotApi.Client/       # HTTP Client (Polly + Rate Limiting + Cache)
│   │
│   ├── Services/
│   │   ├── Summoner/                      # Perfil, partidas, rank
│   │   │   ├── Domain/
│   │   │   ├── Application/               # Commands, Queries, Handlers, DTOs
│   │   │   ├── Infrastructure/            # EF Core, Repositories, Migrations
│   │   │   ├── API/                       # Controllers, Program.cs
│   │   │   └── Tests/
│   │   │
│   │   ├── Analytics/                     # Tier lists, champion stats
│   │   │   ├── Domain/
│   │   │   ├── Application/               # Consumers, Queries
│   │   │   ├── Infrastructure/            # MongoDB Repositories
│   │   │   └── API/
│   │   │
│   │   ├── LiveCoach/                     # Coaching em tempo real
│   │   │   ├── Domain/
│   │   │   ├── Application/
│   │   │   ├── Infrastructure/            # ContextualCoachingService, SignalR Hub
│   │   │   └── API/
│   │   │
│   │   └── DataCollector/                 # Worker Service de coleta periódica
│   │       ├── Application/
│   │       └── Worker/                    # BackgroundService + MatchCollectionWorker
│   │
│   └── Frontend/
│       └── lolcoach-web/                  # Next.js 15 App Router
│
├── scripts/
│   └── init-db.sql
├── docker-compose.yml
├── .env                                   # ⚠️ NÃO commitado (ver .env.example)
├── .env.example
└── README.md
```

---

## Requisitos

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) 24+
- [Docker Compose](https://docs.docker.com/compose/) v2
- Riot Games API Key — [Developer Portal](https://developer.riotgames.com/) (pessoal ou de produção)

> Para desenvolvimento local sem Docker: **.NET 9 SDK** e **Node.js 20+**.

---

## Início Rápido

### 1. Clone e configure o ambiente

```bash
git clone <url-do-repositorio>
cd LoLCoach

cp .env.example .env
# Edite .env e adicione sua Riot API Key
```

### 2. Configure as variáveis de ambiente

```env
# .env
RIOT_API_KEY=RGAPI-xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
```

> ⚠️ Chaves pessoais do Riot Developer Portal expiram a cada **24 horas**.  
> Regenere em [developer.riotgames.com](https://developer.riotgames.com/).

### 3. Suba todos os serviços

```bash
docker compose up -d
```

O Docker Compose irá:
- Iniciar todos os serviços de infraestrutura (PostgreSQL, Redis, RabbitMQ, MongoDB)
- Aguardar os health checks antes de subir os serviços de aplicação
- Aplicar as migrations do EF Core automaticamente na inicialização
- Servir o frontend em `http://localhost:3000`

### 4. Acesse a aplicação

| Interface | URL |
|---|---|
| **Frontend** | http://localhost:3000 |
| **API Gateway** | http://localhost:8000 |
| **Summoner API** (direto) | http://localhost:7001 |
| **Analytics API** (direto) | http://localhost:7002 |
| **LiveCoach API** (direto) | http://localhost:7069 |
| **Seq (Logs)** | http://localhost:8081 |
| **Jaeger (Tracing)** | http://localhost:16686 |
| **RabbitMQ Management** | http://localhost:15672 |

---

## Exemplos de Uso

### Buscar perfil de um invocador

```
GET http://localhost:8000/api/summoner/{region}/{gameName}/{tagLine}
```

```bash
curl "http://localhost:8000/api/summoner/br1/Faker/KR1"
```

### Buscar recomendações do Live Coach

```
GET http://localhost:8000/api/livecoach/recommendation/{region}/{puuid}
```

### Top campeões por região

```
GET http://localhost:8000/api/analytics/champions/top?region=br1&limit=10
```

---

## Desenvolvimento Local

### Rodando serviços individualmente

```bash
# Infraestrutura apenas
docker compose up -d postgres redis rabbitmq mongodb seq jaeger

# Summoner Service
cd src/Services/Summoner/LoLCoach.Summoner.API
dotnet run

# Frontend
cd src/Frontend/lolcoach-web
npm install
npm run dev
```

### Migrations do EF Core

```bash
cd src/Services/Summoner/LoLCoach.Summoner.Infrastructure

# Criar nova migration
dotnet ef migrations add NomeDaMigration \
  --startup-project ../LoLCoach.Summoner.API

# Aplicar ao banco
dotnet ef database update \
  --startup-project ../LoLCoach.Summoner.API \
  --connection "Host=localhost;Database=summoner_db;Username=lolcoach;Password=lolcoach123"
```

### Testes

```bash
dotnet test src/Services/Summoner/LoLCoach.Summoner.Tests
```

### Rebuild de um serviço específico

```bash
docker compose build summoner-api
docker compose up -d summoner-api
```

---

## Variáveis de Ambiente

Crie um arquivo `.env` na raiz do projeto com base no `.env.example`:

```env
# Riot Games API
RIOT_API_KEY=RGAPI-xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
```

Todas as demais configurações (connection strings, credenciais de infra) já estão definidas com valores padrão no `docker-compose.yml` para ambiente de desenvolvimento.

> Para produção, substitua todas as senhas padrão e use um secrets manager (ex: Azure Key Vault, AWS Secrets Manager).

---

## Observabilidade

### Logs estruturados — Seq

Acesse `http://localhost:8081`. Todos os serviços publicam logs via Serilog com correlação por `RequestId` e `TraceId`.

### Tracing distribuído — Jaeger

Acesse `http://localhost:16686`. Traces de ponta a ponta entre Gateway → Service → Riot API → Database.

### RabbitMQ Management

Acesse `http://localhost:15672` (usuário: `lolcoach` / senha: `lolcoach123`) para monitorar filas e exchanges.

---

## Decisões de Arquitetura

**Por que MassTransit 8.2.5 e não 8.3+?**  
A versão 8.3+ requer licença comercial. O projeto usa a última versão MIT-licenciada.

**Por que PUUID em vez de Summoner ID?**  
A Riot migrou para identificação baseada em PUUID. O `id` (Encrypted Summoner ID) foi removido da resposta do endpoint `summoners/by-puuid`. O projeto usa `lol/league/v4/entries/by-puuid` para league entries.

**Por que dois bancos (PostgreSQL + MongoDB)?**  
PostgreSQL para dados relacionais transacionais (summoners, matches, rank snapshots). MongoDB para agregações analíticas que mudam de shape com frequência (champion stats, matchup data).

---

## Roadmap

- [x] Summoner Service — perfil, partidas, rank, snapshots
- [x] Analytics Service — tier lists, champion stats
- [x] LiveCoach Service — recomendações por matchup
- [x] DataCollector Worker — coleta automática periódica
- [x] API Gateway (YARP) com rate limiting
- [x] Frontend — Dashboard de perfil
- [ ] Frontend — Live Coach UI em tempo real
- [ ] IA contextual (Ollama / llama3) para dicas avançadas
- [ ] Autenticação (RSO — Riot Sign On)
- [ ] Deploy em nuvem (Azure / Railway)

---

## Licença

MIT © 2025

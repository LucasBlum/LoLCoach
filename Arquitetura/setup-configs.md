# ==========================
# scripts/init-databases.sql
# ==========================

-- Create separate databases for each service
CREATE DATABASE summoner_db;
CREATE DATABASE coaching_db;
CREATE DATABASE collector_db;

-- Connect to summoner_db and create tables
\c summoner_db;

CREATE TABLE summoners (
    id UUID PRIMARY KEY,
    puuid VARCHAR(100) UNIQUE NOT NULL,
    name VARCHAR(100) NOT NULL,
    region VARCHAR(10) NOT NULL,
    summoner_level INTEGER NOT NULL,
    profile_icon_id BIGINT NOT NULL,
    last_updated TIMESTAMP NOT NULL,
    created_at TIMESTAMP DEFAULT NOW()
);

CREATE INDEX idx_summoners_puuid ON summoners(puuid);
CREATE INDEX idx_summoners_name_region ON summoners(name, region);

CREATE TABLE matches (
    id UUID PRIMARY KEY,
    match_id VARCHAR(50) UNIQUE NOT NULL,
    region VARCHAR(10) NOT NULL,
    game_creation TIMESTAMP NOT NULL,
    game_duration INTEGER NOT NULL,
    game_mode VARCHAR(50) NOT NULL,
    patch_version VARCHAR(20),
    created_at TIMESTAMP DEFAULT NOW()
);

CREATE INDEX idx_matches_match_id ON matches(match_id);
CREATE INDEX idx_matches_game_creation ON matches(game_creation DESC);

CREATE TABLE match_participants (
    id UUID PRIMARY KEY,
    match_id VARCHAR(50) NOT NULL REFERENCES matches(match_id),
    summoner_id UUID REFERENCES summoners(id),
    puuid VARCHAR(100) NOT NULL,
    champion_id INTEGER NOT NULL,
    role VARCHAR(20),
    kills INTEGER NOT NULL,
    deaths INTEGER NOT NULL,
    assists INTEGER NOT NULL,
    win BOOLEAN NOT NULL,
    total_minions_killed INTEGER NOT NULL,
    neutral_minions_killed INTEGER NOT NULL,
    items JSONB,
    runes JSONB,
    created_at TIMESTAMP DEFAULT NOW()
);

CREATE INDEX idx_participants_match_id ON match_participants(match_id);
CREATE INDEX idx_participants_summoner_id ON match_participants(summoner_id);
CREATE INDEX idx_participants_puuid ON match_participants(puuid);

-- Connect to coaching_db
\c coaching_db;

CREATE TABLE live_games (
    id UUID PRIMARY KEY,
    game_id VARCHAR(50) UNIQUE NOT NULL,
    summoner_id UUID NOT NULL,
    puuid VARCHAR(100) NOT NULL,
    team_composition JSONB NOT NULL,
    enemy_composition JSONB NOT NULL,
    started_at TIMESTAMP NOT NULL,
    status VARCHAR(20) NOT NULL,
    created_at TIMESTAMP DEFAULT NOW()
);

CREATE INDEX idx_live_games_game_id ON live_games(game_id);
CREATE INDEX idx_live_games_summoner_id ON live_games(summoner_id);
CREATE INDEX idx_live_games_status ON live_games(status);

CREATE TABLE coaching_recommendations (
    id UUID PRIMARY KEY,
    game_id VARCHAR(50) NOT NULL REFERENCES live_games(game_id),
    recommendation_type VARCHAR(50) NOT NULL,
    item_recommendations JSONB,
    target_priorities JSONB,
    positioning_tips JSONB,
    created_at TIMESTAMP DEFAULT NOW()
);

CREATE INDEX idx_recommendations_game_id ON coaching_recommendations(game_id);
CREATE INDEX idx_recommendations_created_at ON coaching_recommendations(created_at DESC);

-- Connect to collector_db
\c collector_db;

CREATE TABLE collection_jobs (
    id UUID PRIMARY KEY,
    job_type VARCHAR(50) NOT NULL,
    status VARCHAR(20) NOT NULL,
    region VARCHAR(10),
    tier VARCHAR(20),
    matches_collected INTEGER DEFAULT 0,
    started_at TIMESTAMP,
    completed_at TIMESTAMP,
    error_message TEXT,
    created_at TIMESTAMP DEFAULT NOW()
);

CREATE INDEX idx_jobs_status ON collection_jobs(status);
CREATE INDEX idx_jobs_created_at ON collection_jobs(created_at DESC);

-- ==========================
# observability/prometheus/prometheus.yml
# ==========================

global:
  scrape_interval: 15s
  evaluation_interval: 15s

scrape_configs:
  - job_name: 'prometheus'
    static_configs:
      - targets: ['localhost:9090']

  - job_name: 'apigateway'
    static_configs:
      - targets: ['apigateway:8080']
    metrics_path: '/metrics'

  - job_name: 'summoner-service'
    static_configs:
      - targets: ['summoner-service:8080']
    metrics_path: '/metrics'

  - job_name: 'analytics-service'
    static_configs:
      - targets: ['analytics-service:8080']
    metrics_path: '/metrics'

  - job_name: 'livecoach-service'
    static_configs:
      - targets: ['livecoach-service:8080']
    metrics_path: '/metrics'

  - job_name: 'notification-service'
    static_configs:
      - targets: ['notification-service:8080']
    metrics_path: '/metrics'

  - job_name: 'postgres'
    static_configs:
      - targets: ['postgres:5432']

  - job_name: 'mongodb'
    static_configs:
      - targets: ['mongodb:27017']

  - job_name: 'redis'
    static_configs:
      - targets: ['redis:6379']

  - job_name: 'rabbitmq'
    static_configs:
      - targets: ['rabbitmq:15672']

# ==========================
# .env.example
# ==========================

# Riot API
RIOT_API_KEY=your_riot_api_key_here

# Database Credentials
POSTGRES_USER=lolcoach
POSTGRES_PASSWORD=lolcoach123
MONGO_USER=lolcoach
MONGO_PASSWORD=lolcoach123

# RabbitMQ
RABBITMQ_USER=lolcoach
RABBITMQ_PASSWORD=lolcoach123

# Observability
GRAFANA_ADMIN_PASSWORD=admin
SEQ_API_KEY=

# Application Settings
ASPNETCORE_ENVIRONMENT=Development
LOG_LEVEL=Information

# ==========================
# README.md - Quick Start
# ==========================

# LoL Coach - Microservices Architecture

## 🚀 Quick Start

### Prerequisites
- Docker & Docker Compose
- .NET 9 SDK
- Riot API Key (get from https://developer.riotgames.com/)

### Setup

1. Clone the repository:
```bash
git clone https://github.com/yourusername/lol-coach.git
cd lol-coach
```

2. Create `.env` file from template:
```bash
cp .env.example .env
```

3. Add your Riot API key to `.env`:
```
RIOT_API_KEY=RGAPI-your-key-here
```

4. Start infrastructure:
```bash
docker-compose up -d postgres mongodb redis rabbitmq timescaledb prometheus grafana jaeger seq
```

5. Wait for services to be healthy (~30 seconds):
```bash
docker-compose ps
```

6. Initialize databases (automatic via init script)

7. Build and run services:
```bash
# Build all services
dotnet build LoLCoach.sln

# Or use Docker Compose
docker-compose up --build
```

### Access Points

- **API Gateway**: http://localhost:8000
- **Summoner Service**: http://localhost:8001
- **Analytics Service**: http://localhost:8002
- **LiveCoach Service**: http://localhost:8003
- **Notification Service**: http://localhost:8004

#### Observability
- **Grafana**: http://localhost:3000 (admin/admin)
- **Prometheus**: http://localhost:9090
- **Jaeger UI**: http://localhost:16686
- **Seq Logs**: http://localhost:8081
- **RabbitMQ Management**: http://localhost:15672 (lolcoach/lolcoach123)

### API Examples

#### 1. Analyze Summoner Profile
```bash
curl http://localhost:8000/api/summoner/br1/Solaire-Edu
```

#### 2. Get Champion Recommendations
```bash
curl http://localhost:8000/api/analytics/recommendations/br1/ADC
```

#### 3. Connect to Live Coaching (WebSocket)
```javascript
const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:8004/hubs/coaching")
    .build();

connection.on("ReceiveRecommendation", (data) => {
    console.log("Recommendation:", data);
});

await connection.start();
await connection.invoke("SubscribeToSummoner", "Solaire-Edu", "br1");
```

### Development Workflow

#### Running Individual Services
```bash
# Summoner Service
cd src/Services/Summoner/LoLCoach.Summoner.API
dotnet run

# Analytics Service
cd src/Services/Analytics/LoLCoach.Analytics.API
dotnet run
```

#### Running Tests
```bash
# Unit tests
dotnet test

# Integration tests
dotnet test --filter Category=Integration

# With coverage
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

#### Database Migrations
```bash
# Summoner Service
cd src/Services/Summoner/LoLCoach.Summoner.Infrastructure
dotnet ef migrations add InitialCreate
dotnet ef database update

# Coaching Service
cd src/Services/LiveCoach/LoLCoach.LiveCoach.Infrastructure
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Monitoring

#### View Logs in Seq
1. Open http://localhost:8081
2. Filter by service: `Application = "Summoner.API"`
3. Check for errors: `@Level = "Error"`

#### View Traces in Jaeger
1. Open http://localhost:16686
2. Select service: `summoner-service`
3. Find operations by latency

#### View Metrics in Grafana
1. Open http://localhost:3000
2. Go to Dashboards
3. Select "LoL Coach - Service Metrics"

### Troubleshooting

#### Services won't start
```bash
# Check logs
docker-compose logs -f summoner-service

# Restart specific service
docker-compose restart summoner-service

# Clean restart
docker-compose down -v
docker-compose up --build
```

#### Database connection issues
```bash
# Check PostgreSQL
docker exec -it lolcoach-postgres psql -U lolcoach -d summoner_db

# Check MongoDB
docker exec -it lolcoach-mongodb mongosh -u lolcoach -p lolcoach123

# Check Redis
docker exec -it lolcoach-redis redis-cli ping
```

#### RabbitMQ issues
```bash
# Check queues
docker exec lolcoach-rabbitmq rabbitmqctl list_queues

# Purge queue
docker exec lolcoach-rabbitmq rabbitmqctl purge_queue summoner.profile.requested
```

### Project Structure
```
lol-coach/
├── src/
│   ├── ApiGateway/
│   ├── Services/
│   │   ├── Summoner/
│   │   ├── Analytics/
│   │   ├── LiveCoach/
│   │   ├── DataCollector/
│   │   └── Notification/
│   ├── BuildingBlocks/
│   └── WebApp/
├── tests/
├── docker/
├── k8s/
├── scripts/
└── docs/
```

### Next Steps

1. ✅ Setup infrastructure
2. ⬜ Implement Summoner.Service MVP
3. ⬜ Add unit tests
4. ⬜ Implement Analytics.Service
5. ⬜ Setup CI/CD pipeline
6. ⬜ Deploy to Kubernetes

### Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md)

### License

MIT License - see [LICENSE](LICENSE)

-- Create databases (sem IF NOT EXISTS)
CREATE DATABASE summoner_db;
CREATE DATABASE lolcoach_analytics;

-- Conceder permissões
GRANT ALL PRIVILEGES ON DATABASE summoner_db TO lolcoach;
GRANT ALL PRIVILEGES ON DATABASE lolcoach_analytics TO lolcoach;
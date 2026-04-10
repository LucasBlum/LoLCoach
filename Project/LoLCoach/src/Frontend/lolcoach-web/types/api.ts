export interface StatisticsDto {
  totalGames: number;
  wins: number;
  losses: number;
  winRate: number;
  averageKDA: number;
  averageCS: number;
  championStats: ChampionStatsDto[];
}

export interface ChampionStatsDto {
  championId: number;
  championName: string;
  games: number;
  wins: number;
  winRate: number;
  averageKDA: number;
}

export interface LeagueEntrySummaryDto {
  queueType: string;
  tier: string;
  rank: string;
  leaguePoints: number;
  wins: number;
  losses: number;
}

export interface RankHistoryPointDto {
  queueType: string;
  tier: string;
  rank: string;
  leaguePoints: number;
  recordedAt: string;
  eloScore: number;
}

export interface MatchParticipantSummaryDto {
  puuid: string;
  summonerName: string;
  tagLine: string;
  championId: number;
  championName: string;
  role: string;
  kills: number;
  deaths: number;
  assists: number;
  kda: number;
  cs: number;
  win: boolean;
  items: number[];
}

export interface TeamOverviewDto {
  name: string;
  totalKills: number;
  totalDeaths: number;
  totalAssists: number;
  participants: MatchParticipantSummaryDto[];
}

export interface MatchSummaryDto {
  matchId: string;
  gameCreation: string;
  gameDuration: number;
  gameMode: string;
  queueId: number;
  queueType: string;
  patchVersion: string;
  season: string;
  win: boolean;
  championId: number;
  championName: string;
  role: string;
  kills: number;
  deaths: number;
  assists: number;
  cs: number;
  kda: number;
  items: number[];
  allyTeam: TeamOverviewDto;
  enemyTeam: TeamOverviewDto;
}

export interface MatchTimelinePointDto {
  minute: number;
  totalGoldDiff: number;
  topGoldDiff: number;
  jungleGoldDiff: number;
  midGoldDiff: number;
  botGoldDiff: number;
  supportGoldDiff: number;
}

export interface MatchTimelineDto {
  matchId: string;
  queueType: string;
  points: MatchTimelinePointDto[];
}

export interface SummonerProfileDto {
  name: string;
  tagLine: string;
  level: number;
  profileIconId: number;
  region: string;
  lastUpdatedAt: string;
  statistics: StatisticsDto;
  rankedSoloStatistics: StatisticsDto;
  rankedFlexStatistics: StatisticsDto;
  rankedSoloEntry?: LeagueEntrySummaryDto;
  rankedFlexEntry?: LeagueEntrySummaryDto;
  rankedSoloHistory: RankHistoryPointDto[];
  rankedFlexHistory: RankHistoryPointDto[];
  recentMatches: MatchSummaryDto[];
}

export interface ChampionDto {
  championId: number;
  championName: string;
  summonerName: string;
  iconUrl: string;
}

export interface BuildRecommendationDto {
  items: number[];
  winRate: number;
  games: number;
}

export interface LiveGameRecommendationDto {
  gameId: string;
  isInGame: boolean;
  itemRecommendations: string[];
  targetPriorities: string[];
  contextualTips: string[];
  strategy: string;
  allyTeam: ChampionDto[];
  enemyTeam: ChampionDto[];
  buildRecommendations: BuildRecommendationDto[];
}

export interface ChampionAnalyticsDto {
  championId: number;
  championName: string;
  role: string;
  totalGames: number;
  winRate: number;
}

import type {
  SummonerProfileDto,
  LiveGameRecommendationDto,
  BuildRecommendationDto,
  ChampionAnalyticsDto,
  MatchTimelineDto,
} from "@/types/api";

// SSR (Node.js no container): usa INTERNAL_API_URL → http://gateway:8080
// Browser (client components): usa NEXT_PUBLIC_API_URL → http://localhost:8000
function getBaseUrl() {
  if (typeof window === "undefined") {
    return (
      process.env.INTERNAL_API_URL ??
      process.env.NEXT_PUBLIC_API_URL ??
      "http://localhost:8000"
    );
  }
  return process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:8000";
}

async function get<T>(path: string, options?: RequestInit): Promise<T> {
  const res = await fetch(`${getBaseUrl()}${path}`, {
    headers: { Accept: "application/json" },
    ...options,
  });
  if (!res.ok) {
    const text = await res.text().catch(() => "");
    throw new Error(text || `HTTP ${res.status}`);
  }
  return res.json() as Promise<T>;
}

export const api = {
  getSummonerProfile: (
    region: string,
    gameName: string,
    tagLine: string,
    matchCount = 20,
    forceRefresh = false,
  ) =>
    get<SummonerProfileDto>(
      `/api/summoner/${encodeURIComponent(region)}/${encodeURIComponent(gameName)}/${encodeURIComponent(tagLine)}?matchCount=${matchCount}&forceRefresh=${forceRefresh}`,
      forceRefresh ? { cache: "no-store" } : ({ next: { revalidate: 60 } } as RequestInit),
    ),

  getMatchTimeline: (matchId: string, region?: string) =>
    get<MatchTimelineDto>(
      `/api/summoner/matches/${encodeURIComponent(matchId)}/timeline${
        region ? `?region=${encodeURIComponent(region)}` : ""
      }`,
      { cache: "no-store" },
    ),

  getLiveGame: (region: string, gameName: string, tagLine: string) =>
    get<LiveGameRecommendationDto>(
      `/api/coaching/${encodeURIComponent(region)}/${encodeURIComponent(gameName)}/${encodeURIComponent(tagLine)}`,
      { cache: "no-store" },
    ),

  getBuildRecommendation: (champion: number, enemies: number[], region: string) =>
    get<BuildRecommendationDto[]>(
      `/api/coaching/builds/recommend?champion=${champion}&enemies=${enemies.join(",")}&region=${encodeURIComponent(region)}`,
      { cache: "no-store" },
    ),

  getTopChampions: (region: string, role?: string, limit = 20, minGames = 20) => {
    const params = new URLSearchParams({ limit: String(limit), minGames: String(minGames) });
    if (role) params.set("role", role);
    return get<ChampionAnalyticsDto[]>(`/api/champions/top/${encodeURIComponent(region)}?${params}`, {
      next: { revalidate: 300 },
    } as RequestInit);
  },
};

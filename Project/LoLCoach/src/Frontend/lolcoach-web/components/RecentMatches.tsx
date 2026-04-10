"use client";

import { useState } from "react";
import type { ReactNode } from "react";
import Image from "next/image";
import Link from "next/link";
import type { MatchSummaryDto, MatchTimelineDto } from "@/types/api";
import { ddragon } from "@/lib/ddragon";
import { formatDuration } from "@/lib/utils";
import { api } from "@/lib/api";
import { MatchTimelinePanel } from "@/components/MatchTimelinePanel";

interface RecentMatchesProps {
  matches: MatchSummaryDto[];
  region: string;
  filters?: ReactNode;
}

export function RecentMatches({ matches, region, filters }: RecentMatchesProps) {
  return (
    <div className="bg-gray-900 rounded-xl p-6 lg:col-span-2">
      <div className="flex items-center justify-between gap-3 mb-2 flex-wrap">
        <h3 className="text-lg font-semibold">Partidas Recentes</h3>
        <span className="text-xs text-gray-500">{matches.length} partida(s)</span>
      </div>

      {filters}

      {matches.length === 0 ? (
        <p className="text-gray-500 text-sm">Nenhuma partida encontrada para os filtros selecionados.</p>
      ) : (
        <div className="space-y-3">
          {matches.map((match) => (
            <MatchCard key={match.matchId} match={match} region={region} />
          ))}
        </div>
      )}
    </div>
  );
}

function MatchCard({ match, region }: { match: MatchSummaryDto; region: string }) {
  const [timeline, setTimeline] = useState<MatchTimelineDto | null>(null);
  const [loadingTimeline, setLoadingTimeline] = useState(false);

  async function ensureTimelineLoaded(open: boolean) {
    if (!open || timeline || loadingTimeline) return;
    try {
      setLoadingTimeline(true);
      const data = await api.getMatchTimeline(match.matchId, region);
      setTimeline(data);
    } finally {
      setLoadingTimeline(false);
    }
  }

  return (
    <details
      className={`group rounded-lg border-l-4 ${match.win ? "bg-blue-950/30 border-blue-500" : "bg-red-950/30 border-red-500"}`}
      onToggle={(e) => ensureTimelineLoaded((e.currentTarget as HTMLDetailsElement).open)}
    >
      <summary className="list-none cursor-pointer p-3">
        <div className="flex items-center gap-3">
          <div className="w-10 h-10 rounded-full overflow-hidden bg-gray-700 flex-shrink-0">
            {match.championName && (
              <Image
                src={ddragon.championIcon(match.championName)}
                alt={match.championName}
                width={40}
                height={40}
                className="object-cover"
                unoptimized
              />
            )}
          </div>

          <div className="flex-1 min-w-0">
            <div className="flex items-center gap-2 flex-wrap">
              <span className="text-sm font-medium truncate">{match.championName}</span>
              <span className={`text-xs font-bold px-1.5 py-0.5 rounded ${match.win ? "bg-blue-600 text-white" : "bg-red-600 text-white"}`}>
                {match.win ? "V" : "D"}
              </span>
              <span className="text-[10px] text-gray-400 uppercase">{match.role || "Sem role"}</span>
              <span className="text-[10px] text-gray-300">{match.queueType}</span>
              <span className="text-[10px] text-gray-500">Patch {match.patchVersion}</span>
            </div>
            <p className="text-xs text-gray-400">{match.gameMode}</p>
          </div>

          <div className="hidden md:flex gap-1.5 flex-wrap max-w-52 justify-end">
            {match.items.slice(0, 6).map((itemId) => (
              <div key={itemId} className="w-7 h-7 rounded bg-gray-800 overflow-hidden border border-gray-700">
                <Image
                  src={ddragon.itemIcon(itemId)}
                  alt={`Item ${itemId}`}
                  width={28}
                  height={28}
                  className="object-cover"
                  unoptimized
                />
              </div>
            ))}
          </div>

          <div className="text-right flex-shrink-0">
            <p className="text-sm font-medium">
              {match.kills}/{match.deaths}/{match.assists}
            </p>
            <p className="text-xs text-gray-400">{match.kda.toFixed(2)} KDA · {match.cs} CS</p>
          </div>

          <div className="text-right text-xs text-gray-500 flex-shrink-0 hidden sm:block w-16">
            <div>{formatDuration(match.gameDuration)}</div>
            <div>{new Date(match.gameCreation).toLocaleDateString("pt-BR")}</div>
          </div>
        </div>
      </summary>

      <div className="px-3 pb-4 pt-1 border-t border-gray-800/80">
        <div className="mb-4 md:hidden flex gap-1.5 flex-wrap">
          {match.items.slice(0, 6).map((itemId) => (
            <div key={itemId} className="w-8 h-8 rounded bg-gray-800 overflow-hidden border border-gray-700">
              <Image
                src={ddragon.itemIcon(itemId)}
                alt={`Item ${itemId}`}
                width={32}
                height={32}
                className="object-cover"
                unoptimized
              />
            </div>
          ))}
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <TeamCard team={match.allyTeam} accent="blue" region={region} />
          <TeamCard team={match.enemyTeam} accent="red" region={region} />
        </div>

        {loadingTimeline && <p className="text-xs text-gray-500 mt-4">Carregando timeline...</p>}
        {timeline && <MatchTimelinePanel timeline={timeline} />}
      </div>
    </details>
  );
}

function TeamCard({
  team,
  accent,
  region,
}: {
  team: MatchSummaryDto["allyTeam"];
  accent: "blue" | "red";
  region: string;
}) {
  return (
    <div className="rounded-lg bg-gray-950/50 border border-gray-800 p-3">
      <div className="flex items-center justify-between mb-3">
        <h4 className={`text-sm font-semibold ${accent === "blue" ? "text-blue-400" : "text-red-400"}`}>
          {team.name}
        </h4>
        <span className="text-xs text-gray-400">
          {team.totalKills}/{team.totalDeaths}/{team.totalAssists}
        </span>
      </div>
      <div className="space-y-2">
        {team.participants.map((participant) => (
          <div key={`${participant.puuid}-${participant.championId}`} className="flex items-center gap-2">
            <div className="w-8 h-8 rounded-full overflow-hidden bg-gray-700 flex-shrink-0">
              <Image
                src={ddragon.championIcon(participant.championName)}
                alt={participant.championName}
                width={32}
                height={32}
                className="object-cover"
                unoptimized
              />
            </div>
            <div className="min-w-0 flex-1">
              {participant.tagLine ? (
                <Link
                  href={`/${region}/${encodeURIComponent(participant.summonerName)}/${encodeURIComponent(participant.tagLine)}`}
                  className="text-xs font-medium truncate text-blue-400 hover:underline block"
                >
                  {participant.summonerName}#{participant.tagLine}
                </Link>
              ) : (
                <div className="text-xs font-medium truncate">{participant.summonerName}</div>
              )}
              <div className="text-[10px] text-gray-400">
                {participant.championName} · {participant.role || "Sem role"} · {participant.kills}/{participant.deaths}/{participant.assists} · {participant.cs} CS
              </div>
            </div>
            <div className="hidden sm:flex gap-1 flex-wrap max-w-28 justify-end">
              {participant.items.slice(0, 6).map((itemId) => (
                <div key={itemId} className="w-5 h-5 rounded bg-gray-800 overflow-hidden border border-gray-700">
                  <Image
                    src={ddragon.itemIcon(itemId)}
                    alt={`Item ${itemId}`}
                    width={20}
                    height={20}
                    className="object-cover"
                    unoptimized
                  />
                </div>
              ))}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}

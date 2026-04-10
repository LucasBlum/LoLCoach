"use client";

import Image from "next/image";
import { LineChart, Line, ResponsiveContainer, Tooltip, XAxis, YAxis } from "recharts";
import type { SummonerProfileDto, RankHistoryPointDto, StatisticsDto, LeagueEntrySummaryDto } from "@/types/api";
import { ddragon } from "@/lib/ddragon";
import { winRateColor } from "@/lib/utils";

interface ProfileHeaderProps {
  profile: SummonerProfileDto;
}

export function ProfileHeader({ profile }: ProfileHeaderProps) {
  return (
    <div className="bg-gray-900 rounded-xl p-6 space-y-6">
      <div className="flex gap-6 items-start">
        <div className="relative flex-shrink-0">
          <Image
            src={ddragon.profileIcon(profile.profileIconId)}
            alt="Profile Icon"
            width={80}
            height={80}
            className="rounded-full border-2 border-blue-500"
            unoptimized
          />
          <span className="absolute -bottom-2 left-1/2 -translate-x-1/2 bg-gray-800 text-gray-300 text-xs px-2 py-0.5 rounded-full border border-gray-700 whitespace-nowrap">
            {profile.level}
          </span>
        </div>

        <div className="flex-1 min-w-0">
          <h2 className="text-xl font-bold truncate">
            {profile.name}
            {profile.tagLine ? <span className="text-gray-400">#{profile.tagLine}</span> : null}
          </h2>
          <p className="text-gray-400 text-sm mb-4">{profile.region.toUpperCase()}</p>
          <div className="flex flex-wrap gap-6">
            <Stat label="Ranked Games" value={String(profile.statistics.totalGames)} />
            <Stat label="Ranked WR" value={`${profile.statistics.winRate.toFixed(1)}%`} className={winRateColor(profile.statistics.winRate)} />
            <Stat label="KDA Médio" value={profile.statistics.averageKDA.toFixed(2)} />
            <Stat label="CS médio" value={profile.statistics.averageCS.toFixed(1)} />
            <Stat label="V / D" value={`${profile.statistics.wins} / ${profile.statistics.losses}`} />
          </div>
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-4">
        <RankPanel title="Ranked Solo/Duo" entry={profile.rankedSoloEntry} stats={profile.rankedSoloStatistics} history={profile.rankedSoloHistory} />
        <RankPanel title="Ranked Flex" entry={profile.rankedFlexEntry} stats={profile.rankedFlexStatistics} history={profile.rankedFlexHistory} />
      </div>
    </div>
  );
}

function RankPanel({
  title,
  entry,
  stats,
  history,
}: {
  title: string;
  entry?: LeagueEntrySummaryDto;
  stats: StatisticsDto;
  history: RankHistoryPointDto[];
}) {
  return (
    <div className="rounded-xl border border-gray-800 bg-gray-950/60 p-4">
      <div className="flex items-start justify-between gap-4 mb-3">
        <div>
          <h3 className="text-sm font-semibold text-blue-400">{title}</h3>
          {entry ? (
            <p className="text-lg font-bold text-white mt-1">
              {entry.tier} {entry.rank} · {entry.leaguePoints} LP
            </p>
          ) : (
            <p className="text-sm text-gray-500 mt-1">Sem elo registrado</p>
          )}
        </div>
        <div className="text-right text-xs text-gray-400">
          <div>{stats.totalGames} partidas</div>
          <div className={winRateColor(stats.winRate)}>{stats.winRate.toFixed(1)}% WR</div>
        </div>
      </div>

      <div className="grid grid-cols-3 gap-3 mb-4">
        <MiniStat label="V / D" value={`${stats.wins}/${stats.losses}`} />
        <MiniStat label="KDA" value={stats.averageKDA.toFixed(2)} />
        <MiniStat label="CS" value={stats.averageCS.toFixed(1)} />
      </div>

      {history.length > 0 ? (
        <div className="h-36">
          <ResponsiveContainer width="100%" height="100%">
            <LineChart data={history}>
              <XAxis hide dataKey="recordedAt" />
              <YAxis hide domain={["dataMin - 50", "dataMax + 50"]} />
              <Tooltip
                contentStyle={{ backgroundColor: "#111827", border: "1px solid #374151", borderRadius: 12 }}
                formatter={(value: number) => [`${value} score`, "Elo"]}
                labelFormatter={(_, payload) => {
                  const point = payload?.[0]?.payload as RankHistoryPointDto | undefined;
                  return point ? new Date(point.recordedAt).toLocaleString("pt-BR") : "";
                }}
              />
              <Line type="monotone" dataKey="eloScore" stroke="#60A5FA" strokeWidth={2} dot={false} />
            </LineChart>
          </ResponsiveContainer>
        </div>
      ) : (
        <p className="text-xs text-gray-500">Sem histórico suficiente para gráfico ainda.</p>
      )}
    </div>
  );
}

function Stat({ label, value, className = "text-white" }: { label: string; value: string; className?: string }) {
  return (
    <div>
      <p className={`font-bold text-lg leading-none ${className}`}>{value}</p>
      <p className="text-gray-500 text-xs mt-1">{label}</p>
    </div>
  );
}

function MiniStat({ label, value }: { label: string; value: string }) {
  return (
    <div className="rounded-lg bg-gray-900 px-3 py-2 border border-gray-800">
      <div className="text-xs text-gray-500">{label}</div>
      <div className="text-sm font-semibold text-white">{value}</div>
    </div>
  );
}

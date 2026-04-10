"use client";

import { useEffect, useMemo, useState } from "react";
import Link from "next/link";
import { api } from "@/lib/api";
import type { SummonerProfileDto } from "@/types/api";
import { ProfileHeader } from "@/components/ProfileHeader";
import { ChampionPool } from "@/components/ChampionPool";
import { RecentMatches } from "@/components/RecentMatches";

const REFRESH_COOLDOWN_MS = 5 * 60 * 1000;

type DateFilter = "all" | "7d" | "30d" | "90d";

interface ProfileDashboardClientProps {
  initialProfile: SummonerProfileDto;
  region: string;
  gameName: string;
  tagLine: string;
}

export function ProfileDashboardClient({
  initialProfile,
  region,
  gameName,
  tagLine,
}: ProfileDashboardClientProps) {
  const [profile, setProfile] = useState(initialProfile);
  const [season, setSeason] = useState("all");
  const [queueType, setQueueType] = useState("all");
  const [dateFilter, setDateFilter] = useState<DateFilter>("all");
  const [refreshing, setRefreshing] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [cooldownUntil, setCooldownUntil] = useState<number>(0);

  const cooldownKey = `lolcoach:refresh:${region}:${gameName}:${tagLine}`;

  useEffect(() => {
    const stored = Number(window.localStorage.getItem(cooldownKey) ?? "0");
    if (stored > Date.now()) {
      setCooldownUntil(stored);
    }
  }, [cooldownKey]);

  useEffect(() => {
    const timer = window.setInterval(() => {
      if (cooldownUntil <= Date.now()) {
        setCooldownUntil(0);
        window.localStorage.removeItem(cooldownKey);
      }
    }, 1000);
    return () => window.clearInterval(timer);
  }, [cooldownKey, cooldownUntil]);

  const seasons = useMemo(
    () => [...new Set(profile.recentMatches.map((match) => match.season))].sort().reverse(),
    [profile.recentMatches],
  );

  const queueTypes = useMemo(
    () => [...new Set(profile.recentMatches.map((match) => match.queueType))].sort(),
    [profile.recentMatches],
  );

  const filteredMatches = useMemo(() => {
    return profile.recentMatches.filter((match) => {
      if (season !== "all" && match.season !== season) return false;
      if (queueType !== "all" && match.queueType !== queueType) return false;
      if (dateFilter !== "all") {
        const days = dateFilter === "7d" ? 7 : dateFilter === "30d" ? 30 : 90;
        const cutoff = Date.now() - days * 24 * 60 * 60 * 1000;
        if (new Date(match.gameCreation).getTime() < cutoff) return false;
      }
      return true;
    });
  }, [profile.recentMatches, season, queueType, dateFilter]);

  const remainingCooldownSeconds = Math.max(0, Math.ceil((cooldownUntil - Date.now()) / 1000));
  const canRefresh = !refreshing && remainingCooldownSeconds === 0;

  async function handleRefresh() {
    if (!canRefresh) return;
    setRefreshing(true);
    setError(null);

    try {
      const updated = await api.getSummonerProfile(region, gameName, tagLine, 20, true);
      setProfile(updated);
      const nextCooldown = Date.now() + REFRESH_COOLDOWN_MS;
      setCooldownUntil(nextCooldown);
      window.localStorage.setItem(cooldownKey, String(nextCooldown));
    } catch (e) {
      setError(e instanceof Error ? e.message : "Erro ao atualizar perfil");
    } finally {
      setRefreshing(false);
    }
  }

  return (
    <main className="min-h-screen px-4 py-8 max-w-6xl mx-auto">
      <div className="flex items-center justify-between mb-4 gap-4 flex-wrap">
        <Link href="/" className="text-blue-400 hover:underline text-sm">
          ← Voltar à busca
        </Link>
        <div className="flex items-center gap-3 flex-wrap">
          <span className="text-xs text-gray-500">
            Atualizado em {new Date(profile.lastUpdatedAt).toLocaleString("pt-BR")}
          </span>
          <button
            onClick={handleRefresh}
            disabled={!canRefresh}
            className="bg-emerald-600 hover:bg-emerald-700 disabled:bg-gray-700 disabled:text-gray-400 text-white px-4 py-2 rounded-lg text-sm font-medium transition-colors"
          >
            {refreshing
              ? "Atualizando..."
              : canRefresh
                ? "Atualizar perfil"
                : `Disponível em ${remainingCooldownSeconds}s`}
          </button>
          <Link
            href={`/${region}/${encodeURIComponent(gameName)}/${encodeURIComponent(tagLine)}/live`}
            className="bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg text-sm font-medium transition-colors"
          >
            🎮 Live Coach
          </Link>
        </div>
      </div>

      {error && (
        <div className="mb-4 rounded-lg border border-red-800 bg-red-950/30 px-4 py-3 text-sm text-red-300">
          {error}
        </div>
      )}

      <ProfileHeader profile={profile} />

      <div className="mt-6 grid grid-cols-1 lg:grid-cols-2 gap-6">
        <ChampionPool stats={profile.statistics.championStats} />
        <RecentMatches
          matches={filteredMatches}
          region={region}
          filters={
            <div className="flex flex-wrap gap-3 mb-4">
              <FilterSelect label="Season" value={season} onChange={setSeason} options={["all", ...seasons]} />
              <FilterSelect label="Tipo" value={queueType} onChange={setQueueType} options={["all", ...queueTypes]} />
              <FilterSelect label="Data" value={dateFilter} onChange={(v) => setDateFilter(v as DateFilter)} options={["all", "7d", "30d", "90d"]} labels={{ all: "Todas", "7d": "7 dias", "30d": "30 dias", "90d": "90 dias" }} />
            </div>
          }
        />
      </div>
    </main>
  );
}

function FilterSelect({
  label,
  value,
  onChange,
  options,
  labels,
}: {
  label: string;
  value: string;
  onChange: (value: string) => void;
  options: string[];
  labels?: Record<string, string>;
}) {
  return (
    <label className="flex flex-col gap-1 text-xs text-gray-400 min-w-36">
      {label}
      <select
        value={value}
        onChange={(e) => onChange(e.target.value)}
        className="bg-gray-800 border border-gray-700 text-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:border-blue-500"
      >
        {options.map((option) => (
          <option key={option} value={option}>
            {labels?.[option] ?? (option === "all" ? "Todos" : option)}
          </option>
        ))}
      </select>
    </label>
  );
}

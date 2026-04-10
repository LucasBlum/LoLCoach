import Image from "next/image";
import type { ChampionStatsDto } from "@/types/api";
import { ddragon } from "@/lib/ddragon";
import { winRateColor } from "@/lib/utils";

interface ChampionPoolProps {
  stats: ChampionStatsDto[];
}

export function ChampionPool({ stats }: ChampionPoolProps) {
  const top = stats.slice(0, 7);

  if (top.length === 0) {
    return (
      <div className="bg-gray-900 rounded-xl p-6">
        <h3 className="text-lg font-semibold mb-2">Pool de Campeões</h3>
        <p className="text-gray-500 text-sm">Nenhum dado disponível.</p>
      </div>
    );
  }

  return (
    <div className="bg-gray-900 rounded-xl p-6">
      <h3 className="text-lg font-semibold mb-4">Pool de Campeões</h3>
      <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
        {top.map((champ) => (
          <div key={champ.championId} className="flex items-center gap-3">
            <div className="w-10 h-10 rounded-full overflow-hidden bg-gray-700 flex-shrink-0 border border-gray-600">
              {champ.championName && (
                <Image
                  src={ddragon.championIcon(champ.championName)}
                  alt={champ.championName}
                  width={40}
                  height={40}
                  className="object-cover"
                  unoptimized
                />
              )}
            </div>
            <div className="flex-1 min-w-0">
              <div className="flex justify-between items-center mb-1">
                <span className="text-sm font-medium truncate">{champ.championName}</span>
                <span className={`text-sm font-bold ${winRateColor(champ.winRate)}`}>
                  {champ.winRate.toFixed(1)}%
                </span>
              </div>
              <div className="w-full bg-gray-700 rounded-full h-1.5">
                <div
                  className={`h-1.5 rounded-full transition-all ${champ.winRate >= 50 ? "bg-green-500" : "bg-red-500"}`}
                  style={{ width: `${Math.min(champ.winRate, 100)}%` }}
                />
              </div>
            </div>
            <div className="text-right text-xs text-gray-400 flex-shrink-0 ml-1">
              <p>{champ.games}G</p>
              <p>{champ.averageKDA.toFixed(2)} KDA</p>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}

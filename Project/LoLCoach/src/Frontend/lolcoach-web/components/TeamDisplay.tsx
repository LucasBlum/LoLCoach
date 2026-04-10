import Image from "next/image";
import type { ChampionDto } from "@/types/api";

interface TeamDisplayProps {
  allyTeam: ChampionDto[];
  enemyTeam: ChampionDto[];
}

function ChampionIcon({ champion }: { champion: ChampionDto }) {
  return (
    <div className="flex flex-col items-center gap-1">
      <div className="w-12 h-12 rounded-full overflow-hidden bg-gray-700 border-2 border-gray-600">
        {champion.iconUrl ? (
          <Image
            src={champion.iconUrl}
            alt={champion.championName}
            width={48}
            height={48}
            className="object-cover"
            unoptimized
          />
        ) : (
          <div className="w-full h-full flex items-center justify-center text-xs text-gray-400">?</div>
        )}
      </div>
      <span className="text-xs text-gray-400 max-w-14 text-center leading-tight truncate">
        {champion.summonerName || champion.championName}
      </span>
    </div>
  );
}

export function TeamDisplay({ allyTeam, enemyTeam }: TeamDisplayProps) {
  return (
    <div className="bg-gray-900 rounded-xl p-4">
      <h3 className="text-sm font-semibold text-gray-400 mb-4">Composição de Times</h3>
      <div className="grid grid-cols-2 gap-6">
        <div>
          <p className="text-xs text-blue-400 font-semibold mb-3 uppercase tracking-wide">Aliados</p>
          <div className="flex flex-wrap gap-2">
            {allyTeam.map((c) => (
              <ChampionIcon key={c.championId} champion={c} />
            ))}
          </div>
        </div>
        <div>
          <p className="text-xs text-red-400 font-semibold mb-3 uppercase tracking-wide">Inimigos</p>
          <div className="flex flex-wrap gap-2">
            {enemyTeam.map((c) => (
              <ChampionIcon key={c.championId} champion={c} />
            ))}
          </div>
        </div>
      </div>
    </div>
  );
}

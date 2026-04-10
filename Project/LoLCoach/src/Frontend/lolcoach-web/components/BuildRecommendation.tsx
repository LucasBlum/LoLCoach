import Image from "next/image";
import type { BuildRecommendationDto } from "@/types/api";
import { ddragon } from "@/lib/ddragon";
import { winRateColor } from "@/lib/utils";

interface BuildRecommendationProps {
  builds: BuildRecommendationDto[];
}

export function BuildRecommendation({ builds }: BuildRecommendationProps) {
  return (
    <div className="bg-gray-900 rounded-xl p-4">
      <h3 className="text-sm font-semibold text-purple-400 mb-4">🛡️ Builds por Matchup</h3>
      <div className="space-y-3">
        {builds.map((build, i) => (
          <div key={i} className="bg-gray-800 rounded-lg p-3">
            <div className="flex items-center justify-between mb-2">
              <span className="text-xs text-gray-400 font-medium">Build #{i + 1}</span>
              <div className="flex items-center gap-2">
                <span className={`text-sm font-bold ${winRateColor(build.winRate)}`}>
                  {build.winRate.toFixed(1)}% WR
                </span>
                <span className="text-xs text-gray-500">({build.games} partidas)</span>
              </div>
            </div>
            <div className="flex gap-1.5 flex-wrap">
              {build.items.map((itemId) => (
                <div
                  key={itemId}
                  className="w-9 h-9 rounded bg-gray-700 overflow-hidden border border-gray-600"
                >
                  <Image
                    src={ddragon.itemIcon(itemId)}
                    alt={`Item ${itemId}`}
                    width={36}
                    height={36}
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

import Image from "next/image";
import Link from "next/link";
import { api } from "@/lib/api";
import { ddragon } from "@/lib/ddragon";
import { winRateColor } from "@/lib/utils";

interface TierListPageProps {
  params: Promise<{ region: string }>;
  searchParams: Promise<{ role?: string }>;
}

const ROLES = ["TOP", "JUNGLE", "MID", "BOT", "SUPPORT"];

export default async function TierListPage({ params, searchParams }: TierListPageProps) {
  const { region } = await params;
  const { role } = await searchParams;

  let champions: Awaited<ReturnType<typeof api.getTopChampions>> = [];
  try {
    champions = await api.getTopChampions(region, role, 20);
  } catch {
    // empty state handled below
  }

  return (
    <main className="min-h-screen px-4 py-8 max-w-3xl mx-auto">
      <div className="mb-4">
        <Link href="/" className="text-blue-400 hover:underline text-sm">
          ← Buscar invocador
        </Link>
      </div>

      <h1 className="text-2xl font-bold text-blue-400 mb-6">
        Tier List — {region.toUpperCase()}
      </h1>

      {/* Role filter */}
      <div className="flex gap-2 mb-6 flex-wrap">
        <Link
          href={`/tierlist/${region}`}
          className={`px-3 py-1 rounded-full text-sm transition-colors ${
            !role ? "bg-blue-600 text-white" : "bg-gray-800 text-gray-300 hover:bg-gray-700"
          }`}
        >
          Todos
        </Link>
        {ROLES.map((r) => (
          <Link
            key={r}
            href={`/tierlist/${region}?role=${r}`}
            className={`px-3 py-1 rounded-full text-sm transition-colors ${
              role === r ? "bg-blue-600 text-white" : "bg-gray-800 text-gray-300 hover:bg-gray-700"
            }`}
          >
            {r}
          </Link>
        ))}
      </div>

      {champions.length === 0 ? (
        <div className="bg-gray-900 rounded-xl p-8 text-center">
          <p className="text-gray-400">
            Nenhum dado disponível ainda.
            <br />
            Aguarde a coleta automática de partidas pelo DataCollector Worker.
          </p>
        </div>
      ) : (
        <div className="bg-gray-900 rounded-xl overflow-hidden">
          {champions.map((champ, i) => (
            <div
              key={champ.championId}
              className="flex items-center gap-4 px-4 py-3 border-b border-gray-800 last:border-0 hover:bg-gray-800/50 transition-colors"
            >
              <span className="text-gray-500 w-6 text-right text-sm tabular-nums">{i + 1}</span>

              <div className="w-10 h-10 bg-gray-700 rounded-full overflow-hidden flex-shrink-0">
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
                <p className="font-medium">{champ.championName}</p>
                <p className="text-xs text-gray-400">{champ.role}</p>
              </div>

              <div className="text-right">
                <p className={`font-bold text-sm ${winRateColor(champ.winRate)}`}>
                  {champ.winRate?.toFixed(1)}% WR
                </p>
                <p className="text-xs text-gray-500">{champ.totalGames} jogos</p>
              </div>
            </div>
          ))}
        </div>
      )}
    </main>
  );
}

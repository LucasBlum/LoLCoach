"use client";

import Link from "next/link";
import { useParams } from "next/navigation";
import { LiveCoachPanel } from "@/components/LiveCoachPanel";

export default function LiveCoachPage() {
  const params = useParams<{ region: string; gameName: string; tagLine: string }>();

  return (
    <main className="min-h-screen px-4 py-8 max-w-5xl mx-auto">
      <div className="mb-4">
        <Link
          href={`/${params.region}/${params.gameName}/${params.tagLine}`}
          className="text-blue-400 hover:underline text-sm"
        >
          ← Voltar ao perfil
        </Link>
      </div>

      <h1 className="text-2xl font-bold text-blue-400 mb-6">
        🎮 Live Coach — {decodeURIComponent(params.gameName)}#{params.tagLine}
      </h1>

      <LiveCoachPanel
        region={params.region}
        gameName={decodeURIComponent(params.gameName)}
        tagLine={params.tagLine}
      />
    </main>
  );
}

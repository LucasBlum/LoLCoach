"use client";

import { useEffect, useRef, useState } from "react";
import type { HubConnection } from "@microsoft/signalr";
import { useLiveCoachStore } from "@/lib/store";
import { createCoachingHub } from "@/lib/signalr";
import { api } from "@/lib/api";
import { TeamDisplay } from "@/components/TeamDisplay";
import { BuildRecommendation } from "@/components/BuildRecommendation";

interface LiveCoachPanelProps {
  region: string;
  gameName: string;
  tagLine: string;
}

export function LiveCoachPanel({ region, gameName, tagLine }: LiveCoachPanelProps) {
  const { recommendation, isConnected, setRecommendation, setConnected, reset } =
    useLiveCoachStore();
  const hubRef = useRef<HubConnection | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [countdown, setCountdown] = useState(30);

  // SignalR connection
  useEffect(() => {
    const hub = createCoachingHub();
    hubRef.current = hub;

    hub.on("ReceiveRecommendation", (data) => {
      setRecommendation(data);
      setCountdown(30);
    });

    hub.on("GameEnded", () => reset());

    hub.onreconnected(() => setConnected(true));
    hub.onclose(() => setConnected(false));

    async function start() {
      try {
        await hub.start();
        setConnected(true);
        await hub.invoke("SubscribeToLiveGame", gameName, tagLine, region);
      } catch (e) {
        console.error("SignalR connection failed:", e);
        setConnected(false);
      }
    }

    start();

    return () => {
      hub.stop();
      reset();
    };
  }, [region, gameName, tagLine]); // eslint-disable-line react-hooks/exhaustive-deps

  // HTTP polling fallback (30s interval)
  useEffect(() => {
    async function poll() {
      try {
        const data = await api.getLiveGame(region, gameName, tagLine);
        setRecommendation(data);
        setCountdown(30);
      } catch {
        // not in game or transient error — ignore
      }
    }

    poll();
    const interval = setInterval(poll, 30_000);
    return () => clearInterval(interval);
  }, [region, gameName, tagLine]); // eslint-disable-line react-hooks/exhaustive-deps

  // Countdown ticker
  useEffect(() => {
    const t = setInterval(() => setCountdown((c) => (c > 0 ? c - 1 : 30)), 1000);
    return () => clearInterval(t);
  }, []);

  if (error) {
    return (
      <div className="bg-red-950/30 border border-red-800 rounded-xl p-6 text-center">
        <p className="text-red-400">{error}</p>
      </div>
    );
  }

  if (!recommendation) {
    return (
      <div className="bg-gray-900 rounded-xl p-10 text-center">
        <div className="inline-block w-8 h-8 border-2 border-blue-500 border-t-transparent rounded-full animate-spin mb-4" />
        <p className="text-gray-400">Verificando partida ao vivo...</p>
      </div>
    );
  }

  if (!recommendation.isInGame) {
    return (
      <div className="bg-gray-900 rounded-xl p-10 text-center">
        <p className="text-4xl mb-4">😴</p>
        <p className="text-gray-300 text-lg font-medium">
          {gameName} não está em jogo
        </p>
        <p className="text-gray-500 text-sm mt-2">Próxima verificação em {countdown}s</p>
      </div>
    );
  }

  return (
    <div className="space-y-4">
      {/* Status bar */}
      <div className="flex items-center justify-between bg-gray-900 rounded-xl px-4 py-3">
        <div className="flex items-center gap-2">
          <span className="w-2 h-2 rounded-full bg-green-400 animate-pulse" />
          <span className="text-sm text-gray-300">
            Em jogo {isConnected && "· Live"}
          </span>
        </div>
        <span className="text-xs text-gray-500">Atualiza em {countdown}s</span>
      </div>

      <TeamDisplay allyTeam={recommendation.allyTeam} enemyTeam={recommendation.enemyTeam} />

      {recommendation.strategy && (
        <div className="bg-gray-900 rounded-xl p-4">
          <h3 className="text-sm font-semibold text-blue-400 mb-2">💡 Estratégia</h3>
          <p className="text-gray-300 text-sm">{recommendation.strategy}</p>
        </div>
      )}

      {recommendation.contextualTips.length > 0 && (
        <div className="bg-gray-900 rounded-xl p-4">
          <h3 className="text-sm font-semibold text-purple-400 mb-2">🤖 Dicas Contextuais</h3>
          <ul className="space-y-2">
            {recommendation.contextualTips.map((tip, i) => (
              <li key={i} className="text-gray-300 text-sm">
                {tip}
              </li>
            ))}
          </ul>
        </div>
      )}

      {recommendation.buildRecommendations.length > 0 && (
        <BuildRecommendation builds={recommendation.buildRecommendations} />
      )}

      {recommendation.targetPriorities.length > 0 && (
        <div className="bg-gray-900 rounded-xl p-4">
          <h3 className="text-sm font-semibold text-orange-400 mb-2">🎯 Alvos Prioritários</h3>
          <ul className="space-y-1">
            {recommendation.targetPriorities.map((t, i) => (
              <li key={i} className="text-gray-300 text-sm flex items-center gap-2">
                <span className="text-orange-400 font-bold">{i + 1}.</span>
                {t}
              </li>
            ))}
          </ul>
        </div>
      )}

      {recommendation.itemRecommendations.length > 0 && (
        <div className="bg-gray-900 rounded-xl p-4">
          <h3 className="text-sm font-semibold text-yellow-400 mb-2">⚔️ Itens Sugeridos</h3>
          <ul className="space-y-1">
            {recommendation.itemRecommendations.map((item, i) => (
              <li key={i} className="text-gray-300 text-sm">
                • {item}
              </li>
            ))}
          </ul>
        </div>
      )}
    </div>
  );
}

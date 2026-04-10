"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { api } from "@/lib/api";

const REGIONS = [
  { value: "br1", label: "BR" },
  { value: "na1", label: "NA" },
  { value: "euw1", label: "EUW" },
  { value: "eun1", label: "EUNE" },
  { value: "kr", label: "KR" },
  { value: "jp1", label: "JP" },
  { value: "la1", label: "LAN" },
  { value: "la2", label: "LAS" },
];

export function SearchForm() {
  const router = useRouter();
  const [input, setInput] = useState("");
  const [region, setRegion] = useState("br1");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setError("");

    const trimmed = input.trim();
    const hashIndex = trimmed.indexOf("#");
    if (hashIndex === -1 || !trimmed.slice(0, hashIndex) || !trimmed.slice(hashIndex + 1)) {
      setError("Formato inválido. Use: GameName#TAG");
      return;
    }

    const gameName = trimmed.slice(0, hashIndex).trim();
    const tagLine = trimmed.slice(hashIndex + 1).trim();

    try {
      setLoading(true);
      await api.getSummonerProfile(region, gameName, tagLine, 20, true);
      router.push(`/${region}/${encodeURIComponent(gameName)}/${encodeURIComponent(tagLine)}`);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Não foi possível carregar o jogador.");
    } finally {
      setLoading(false);
    }
  }

  return (
    <form onSubmit={handleSubmit} className="w-full max-w-md">
      <div className="flex gap-2">
        <select
          value={region}
          onChange={(e) => setRegion(e.target.value)}
          className="bg-gray-800 border border-gray-700 text-gray-200 rounded-lg px-3 py-2.5 text-sm focus:outline-none focus:border-blue-500"
        >
          {REGIONS.map((r) => (
            <option key={r.value} value={r.value}>
              {r.label}
            </option>
          ))}
        </select>
        <input
          type="text"
          value={input}
          onChange={(e) => setInput(e.target.value)}
          placeholder="GameName#TAG"
          className="flex-1 bg-gray-800 border border-gray-700 text-gray-200 placeholder-gray-500 rounded-lg px-4 py-2.5 text-sm focus:outline-none focus:border-blue-500"
        />
        <button
          type="submit"
          disabled={loading}
          className="bg-blue-600 hover:bg-blue-700 disabled:bg-gray-700 text-white font-medium px-4 py-2.5 rounded-lg text-sm transition-colors"
        >
          {loading ? "Buscando..." : "Buscar"}
        </button>
      </div>
      {error && <p className="text-red-400 text-xs mt-2">{error}</p>}
    </form>
  );
}

"use client";

import { useMemo, useState } from "react";
import { LineChart, Line, XAxis, YAxis, Tooltip, ResponsiveContainer, ReferenceLine } from "recharts";
import type { MatchTimelineDto, MatchTimelinePointDto } from "@/types/api";

export function MatchTimelinePanel({ timeline }: { timeline: MatchTimelineDto }) {
  const [selectedPoint, setSelectedPoint] = useState<MatchTimelinePointDto | null>(
    timeline.points.at(-1) ?? null,
  );

  const chartData = useMemo(
    () => timeline.points.map((point) => ({ minute: point.minute, goldDiff: point.totalGoldDiff, raw: point })),
    [timeline.points],
  );

  return (
    <div className="rounded-lg bg-gray-950/50 border border-gray-800 p-4 mt-4">
      <div className="flex items-center justify-between mb-3 flex-wrap gap-2">
        <h4 className="text-sm font-semibold text-emerald-400">📈 Timeline de ouro</h4>
        <span className="text-xs text-gray-500">{timeline.queueType}</span>
      </div>

      <div className="h-64">
        <ResponsiveContainer width="100%" height="100%">
          <LineChart
            data={chartData}
            onClick={(state) => {
              const payload = state?.activePayload?.[0]?.payload as { raw?: MatchTimelinePointDto } | undefined;
              if (payload?.raw) setSelectedPoint(payload.raw);
            }}
          >
            <XAxis dataKey="minute" tick={{ fill: "#9CA3AF", fontSize: 12 }} />
            <YAxis tick={{ fill: "#9CA3AF", fontSize: 12 }} />
            <Tooltip
              contentStyle={{ backgroundColor: "#111827", border: "1px solid #374151", borderRadius: 12 }}
              labelStyle={{ color: "#E5E7EB" }}
              formatter={(value: number) => [`${value} ouro`, "Diferença total"]}
            />
            <ReferenceLine y={0} stroke="#4B5563" strokeDasharray="4 4" />
            <Line type="monotone" dataKey="goldDiff" stroke="#34D399" strokeWidth={2} dot={false} activeDot={{ r: 5 }} />
          </LineChart>
        </ResponsiveContainer>
      </div>

      {selectedPoint && (
        <div className="mt-4 grid grid-cols-2 md:grid-cols-5 gap-3">
          <LaneDiffCard label="Top" value={selectedPoint.topGoldDiff} />
          <LaneDiffCard label="Jungle" value={selectedPoint.jungleGoldDiff} />
          <LaneDiffCard label="Mid" value={selectedPoint.midGoldDiff} />
          <LaneDiffCard label="Bot" value={selectedPoint.botGoldDiff} />
          <LaneDiffCard label="Support" value={selectedPoint.supportGoldDiff} />
        </div>
      )}
    </div>
  );
}

function LaneDiffCard({ label, value }: { label: string; value: number }) {
  const positive = value >= 0;
  return (
    <div className="rounded-lg bg-gray-900 border border-gray-800 px-3 py-2">
      <div className="text-[11px] text-gray-400">{label}</div>
      <div className={`text-sm font-semibold ${positive ? "text-emerald-400" : "text-red-400"}`}>
        {positive ? "+" : ""}
        {value}
      </div>
    </div>
  );
}

import { create } from "zustand";
import type { LiveGameRecommendationDto } from "@/types/api";

interface LiveCoachState {
  recommendation: LiveGameRecommendationDto | null;
  isConnected: boolean;
  lastUpdated: Date | null;
  setRecommendation: (rec: LiveGameRecommendationDto) => void;
  setConnected: (connected: boolean) => void;
  reset: () => void;
}

export const useLiveCoachStore = create<LiveCoachState>((set) => ({
  recommendation: null,
  isConnected: false,
  lastUpdated: null,
  setRecommendation: (recommendation) => set({ recommendation, lastUpdated: new Date() }),
  setConnected: (isConnected) => set({ isConnected }),
  reset: () => set({ recommendation: null, isConnected: false, lastUpdated: null }),
}));

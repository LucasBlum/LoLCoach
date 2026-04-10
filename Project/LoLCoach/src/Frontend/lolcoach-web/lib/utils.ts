import { clsx, type ClassValue } from "clsx";
import { twMerge } from "tailwind-merge";

export function cn(...inputs: ClassValue[]) {
  return twMerge(clsx(inputs));
}

export function formatDuration(seconds: number): string {
  const m = Math.floor(seconds / 60);
  const s = seconds % 60;
  return `${m}:${String(s).padStart(2, "0")}`;
}

export function winRateColor(wr: number): string {
  if (wr >= 60) return "text-emerald-400";
  if (wr >= 53) return "text-green-400";
  if (wr >= 47) return "text-gray-300";
  if (wr >= 40) return "text-orange-400";
  return "text-red-400";
}

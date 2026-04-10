import { HubConnectionBuilder, LogLevel, type HubConnection } from "@microsoft/signalr";

const BASE_URL = process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:8000";

export function createCoachingHub(): HubConnection {
  return new HubConnectionBuilder()
    .withUrl(`${BASE_URL}/hubs/coaching`)
    .withAutomaticReconnect()
    .configureLogging(LogLevel.Warning)
    .build();
}

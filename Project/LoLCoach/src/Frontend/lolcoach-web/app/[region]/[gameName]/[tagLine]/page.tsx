import Link from "next/link";
import { api } from "@/lib/api";
import { ProfileDashboardClient } from "@/components/ProfileDashboardClient";

interface ProfilePageProps {
  params: Promise<{ region: string; gameName: string; tagLine: string }>;

}

export default async function ProfilePage({ params }: ProfilePageProps) {
  const routeParams = await params;
  const region = decodeURIComponent(routeParams.region);
  const gameName = decodeURIComponent(routeParams.gameName);
  const tagLine = decodeURIComponent(routeParams.tagLine);

  let profile;
  try {
    profile = await api.getSummonerProfile(region, gameName, tagLine, 20);
  } catch {
    return (
      <main className="min-h-screen flex items-center justify-center px-4">
        <div className="text-center">
          <p className="text-red-400 text-lg mb-4">Invocador não encontrado.</p>
          <Link href="/" className="text-blue-400 hover:underline">
            ← Voltar à busca
          </Link>
        </div>
      </main>
    );
  }

  return (
    <ProfileDashboardClient
      initialProfile={profile}
      region={region}
      gameName={gameName}
      tagLine={tagLine}
    />
  );
}

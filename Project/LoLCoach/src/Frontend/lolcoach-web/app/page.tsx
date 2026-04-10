import { SearchForm } from "@/components/SearchForm";
import Link from "next/link";

export default function Home() {
  return (
    <main className="min-h-screen flex flex-col items-center justify-center px-4 gap-8">
      <div className="text-center">
        <h1 className="text-5xl font-bold text-blue-400 mb-3">LoL Coach</h1>
        <p className="text-gray-400 text-lg">Análise de perfil e coach em tempo real</p>
      </div>

      <SearchForm />

      <div className="flex gap-4 text-sm text-gray-500">
        <Link href="/tierlist/br1" className="hover:text-blue-400 transition-colors">
          📊 Tier List BR
        </Link>
        <Link href="/tierlist/na1" className="hover:text-blue-400 transition-colors">
          📊 Tier List NA
        </Link>
      </div>
    </main>
  );
}

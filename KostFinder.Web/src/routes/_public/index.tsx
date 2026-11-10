import {
  KostFilter,
  KostList,
  MOCK_KOSTS,
  OFFICE_COORDINATES,
} from "@/components/kosts";
import type { KostFilterState, KostItem } from "@/components/kosts";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { createFileRoute, Link } from "@tanstack/react-router";
import {
  Building2,
  CheckCircle2,
  Clock,
  Compass,
  MapPin,
  MessageCircle,
  ShieldCheck,
  Sparkles,
} from "lucide-react";
import { useMemo, useState } from "react";

export const Route = createFileRoute("/_public/")({
  component: HomePage,
});

const initialFilter: KostFilterState = {
  searchQuery: "",
  type: "All",
  maxDistanceKm: null,
  minPrice: null,
  maxPrice: null,
  selectedFacilities: [],
  sortBy: "distance-asc",
};

function HomePage() {
  const [filter, setFilter] = useState<KostFilterState>(initialFilter);

  // Dynamic client-side filtering & sorting of mock kost data
  const filteredKosts = useMemo(() => {
    let result = [...MOCK_KOSTS];

    // Search query filter (name, address, area)
    if (filter.searchQuery.trim()) {
      const q = filter.searchQuery.toLowerCase().trim();
      result = result.filter(
        (k) =>
          k.name.toLowerCase().includes(q) ||
          k.address.toLowerCase().includes(q) ||
          k.area.toLowerCase().includes(q)
      );
    }

    // Type filter
    if (filter.type !== "All") {
      result = result.filter((k) => k.type === filter.type);
    }

    // Distance filter
    if (filter.maxDistanceKm !== null) {
      const maxMeters = filter.maxDistanceKm * 1000;
      result = result.filter((k) => k.distanceMeters <= maxMeters);
    }

    // Facilities filter (all selected facilities must match)
    if (filter.selectedFacilities.length > 0) {
      result = result.filter((k) =>
        filter.selectedFacilities.every((fac) => k.facilities.includes(fac))
      );
    }

    // Sorting
    result.sort((a, b) => {
      if (filter.sortBy === "distance-asc") {
        return a.distanceMeters - b.distanceMeters;
      }
      if (filter.sortBy === "price-asc") {
        return a.basePriceMonthly - b.basePriceMonthly;
      }
      if (filter.sortBy === "price-desc") {
        return b.basePriceMonthly - a.basePriceMonthly;
      }
      return 0;
    });

    return result;
  }, [filter]);

  const handleResetFilter = () => {
    setFilter(initialFilter);
  };

  return (
    <div className="flex flex-col gap-10 pb-16">
      {/* Hero Section */}
      <section className="relative border-b bg-gradient-to-b from-primary/5 via-muted/20 to-background py-12 md:py-16">
        <div className="container mx-auto px-4 flex flex-col items-center text-center">
          <div className="inline-flex items-center gap-1.5 rounded-full border bg-background/80 px-3 py-1 text-xs font-medium text-primary shadow-2xs backdrop-blur-md mb-4">
            <Building2 className="size-3.5" />
            <span>Formulatrix Kost Finder • Area Salatiga</span>
          </div>

          <h1 className="max-w-3xl text-3xl font-extrabold tracking-tight sm:text-4xl md:text-5xl text-foreground">
            Temukan Kost Nyaman Dekat Kantor{" "}
            <span className="text-primary">Formulatrix</span>
          </h1>

          <p className="mt-4 max-w-2xl text-base text-muted-foreground sm:text-lg">
            Direktori kost terverifikasi untuk karyawan baru, tim tetap, dan
            mahasiswa magang di sekitar PT Formulatrix Indonesia, Salatiga.
          </p>

          {/* Quick Pillars */}
          <div className="mt-6 flex flex-wrap items-center justify-center gap-4 text-xs font-medium text-muted-foreground">
            <div className="flex items-center gap-1.5">
              <Compass className="size-4 text-primary" />
              <span>Jarak Akurat ke Kantor</span>
            </div>
            <div className="flex items-center gap-1.5">
              <MessageCircle className="size-4 text-emerald-600" />
              <span>Direct WhatsApp Pemilik</span>
            </div>
            <div className="flex items-center gap-1.5">
              <ShieldCheck className="size-4 text-primary" />
              <span>Bebas Biaya Perantara</span>
            </div>
          </div>
        </div>
      </section>

      {/* Main Container: Search Filter & Listings */}
      <div className="container mx-auto px-4 flex flex-col gap-8">
        {/* Filter Bar Component */}
        <KostFilter
          filter={filter}
          onChange={setFilter}
          onReset={handleResetFilter}
          totalResults={filteredKosts.length}
        />

        {/* Catalog & Map List Component */}
        <KostList
          kosts={filteredKosts}
          totalAllCount={MOCK_KOSTS.length}
          onResetFilter={handleResetFilter}
        />
      </div>

      {/* Why Use KostFinder Section */}
      <section className="container mx-auto px-4 mt-6">
        <div className="rounded-2xl border bg-card p-6 md:p-10 shadow-xs">
          <div className="text-center max-w-xl mx-auto mb-8">
            <h3 className="text-xl md:text-2xl font-bold tracking-tight text-foreground">
              Kenapa Memilih Kost Lewat KostFinder?
            </h3>
            <p className="text-sm text-muted-foreground mt-1">
              Dibuat khusus untuk menjawab kebutuhan hunian keluarga besar Formulatrix.
            </p>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div className="flex flex-col gap-2 rounded-xl bg-muted/30 p-5 border">
              <div className="flex size-10 items-center justify-center rounded-lg bg-primary/10 text-primary">
                <Compass className="size-5" />
              </div>
              <h4 className="font-semibold text-base">Jarak Riil ke Kantor</h4>
              <p className="text-xs text-muted-foreground leading-relaxed">
                Seluruh jarak dihitung langsung terhadap koordinat kantor PT Formulatrix
                Indonesia di Jl. Soekarno-Hatta, memudahkan estimasi waktu tempuh harian.
              </p>
            </div>

            <div className="flex flex-col gap-2 rounded-xl bg-muted/30 p-5 border">
              <div className="flex size-10 items-center justify-center rounded-lg bg-emerald-500/10 text-emerald-600">
                <CheckCircle2 className="size-5" />
              </div>
              <h4 className="font-semibold text-base">Transparan & Terbuka</h4>
              <p className="text-xs text-muted-foreground leading-relaxed">
                Informasi kamar mandi dalam, AC, ketersediaan air, dan token listrik
                dijelaskan secara gamblang tanpa biaya tersembunyi.
              </p>
            </div>

            <div className="flex flex-col gap-2 rounded-xl bg-muted/30 p-5 border">
              <div className="flex size-10 items-center justify-center rounded-lg bg-sky-500/10 text-sky-600">
                <MessageCircle className="size-5" />
              </div>
              <h4 className="font-semibold text-base">Hubungi Langsung Pemilik</h4>
              <p className="text-xs text-muted-foreground leading-relaxed">
                Langsung tanyakan kamar atau jadwalkan survei lewat tombol WhatsApp
                dengan pesan yang sudah disiapkan khusus.
              </p>
            </div>
          </div>
        </div>
      </section>

      {/* Owner CTA Section */}
      <section className="container mx-auto px-4">
        <div className="relative overflow-hidden rounded-2xl bg-primary text-primary-foreground p-8 md:p-12">
          <div className="relative z-10 max-w-2xl flex flex-col gap-3">
            <Badge className="bg-primary-foreground/20 text-primary-foreground w-fit hover:bg-primary-foreground/30">
              Untuk Pengelola & Pemilik Kost
            </Badge>
            <h3 className="text-2xl md:text-3xl font-bold tracking-tight">
              Punya Kost di Sekitar Kantor Formulatrix?
            </h3>
            <p className="text-sm md:text-base text-primary-foreground/80 leading-relaxed">
              Daftarkan kamar kost Anda ke KostFinder agar langsung terhubung
              dengan ratusan karyawan, tim project, dan anak magang yang sedang mencari hunian.
            </p>
            <div className="pt-2 flex flex-wrap gap-3">
              <Button
                variant="secondary"
                size="lg"
                render={<Link to="/auth/login" />}
                className="font-semibold text-primary"
              >
                Masuk / Daftarkan Kost Anda
              </Button>
            </div>
          </div>

          {/* Decorative Pattern */}
          <div className="absolute right-0 top-0 -bottom-10 w-1/3 opacity-10 pointer-events-none hidden md:block">
            <Building2 className="w-full h-full" />
          </div>
        </div>
      </section>
    </div>
  );
}

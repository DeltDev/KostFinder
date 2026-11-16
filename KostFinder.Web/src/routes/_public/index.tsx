import { MOCK_KOSTS } from "@/components/kosts";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { createFileRoute, Link } from "@tanstack/react-router";
import { Compass, Mail, MapPin, MessageCircle, Play } from "lucide-react";
import { useMemo } from "react";

export const Route = createFileRoute("/_public/")({
  component: HomePage,
});

// Manual SVG Doodles and Geometric Artworks inspired by Bento Hero Layout
function IsometricCube({ className }: { className?: string }) {
  return (
    <svg
      viewBox="0 0 120 120"
      className={className}
      fill="none"
      stroke="currentColor"
      strokeWidth="2.5"
      strokeLinecap="round"
      strokeLinejoin="round"
    >
      <defs>
        <pattern
          id="isometric-hatch-1"
          width="8"
          height="8"
          patternTransform="rotate(45 0 0)"
          patternUnits="userSpaceOnUse"
        >
          <line
            x1="0"
            y1="0"
            x2="0"
            y2="8"
            stroke="currentColor"
            strokeWidth="3"
          />
        </pattern>
      </defs>
      {/* Top face */}
      <polygon
        points="60,20 100,42 60,64 20,42"
        fill="currentColor"
        fillOpacity="0.04"
      />
      {/* Left face */}
      <polygon
        points="20,42 60,64 60,105 20,83"
        fill="currentColor"
        fillOpacity="0.08"
      />
      {/* Right face with Hatching Pattern */}
      <polygon
        points="60,64 100,42 100,83 60,105"
        fill="url(#isometric-hatch-1)"
        fillOpacity="0.9"
      />
      {/* Outer Contours & Seams */}
      <path d="M 60 20 L 100 42 L 100 83 L 60 105 L 20 83 L 20 42 Z" />
      <path d="M 60 64 L 60 105" />
      <path d="M 60 64 L 100 42" />
      <path d="M 60 64 L 20 42" />
    </svg>
  );
}

function IsometricWireCube({ className }: { className?: string }) {
  return (
    <svg
      viewBox="0 0 120 120"
      className={className}
      fill="none"
      stroke="currentColor"
      strokeWidth="2.5"
      strokeLinecap="round"
      strokeLinejoin="round"
    >
      <defs>
        <pattern
          id="isometric-hatch-2"
          width="6"
          height="6"
          patternTransform="rotate(-45 0 0)"
          patternUnits="userSpaceOnUse"
        >
          <line
            x1="0"
            y1="0"
            x2="0"
            y2="6"
            stroke="currentColor"
            strokeWidth="2"
          />
        </pattern>
      </defs>
      {/* Outer cube */}
      <polygon points="60,22 96,42 96,82 60,102 24,82 24,42" />
      <path d="M 60 62 L 60 102" />
      <path d="M 60 62 L 96 42" />
      <path d="M 60 62 L 24 42" />
      {/* Left hatched face */}
      <polygon
        points="24,42 60,62 60,102 24,82"
        fill="url(#isometric-hatch-2)"
        fillOpacity="0.85"
      />
      {/* Inner dotted cube */}
      <path
        d="M 60 40 L 78 50 L 78 72 L 60 82 L 42 72 L 42 50 Z"
        strokeDasharray="3 3"
        opacity="0.6"
      />
    </svg>
  );
}

function DoodleArrow({ className }: { className?: string }) {
  return (
    <svg
      className={className}
      viewBox="0 0 100 80"
      fill="none"
      stroke="currentColor"
      strokeWidth="2.2"
      strokeLinecap="round"
      strokeLinejoin="round"
    >
      <path d="M 12 68 C 18 28, 48 12, 86 24" />
      <path d="M 72 16 L 88 24 L 79 38" />
    </svg>
  );
}

function DoodleSpring({ className }: { className?: string }) {
  return (
    <svg
      className={className}
      viewBox="0 0 80 80"
      fill="none"
      stroke="currentColor"
      strokeWidth="2.2"
      strokeLinecap="round"
    >
      <path d="M 22 18 C 42 8, 56 34, 32 38 C 14 42, 18 64, 44 58 C 66 52, 60 76, 42 74" />
    </svg>
  );
}

function DoodleStepArrow({ className }: { className?: string }) {
  return (
    <svg
      className={className}
      viewBox="0 0 60 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="2.2"
      strokeLinecap="round"
      strokeLinejoin="round"
    >
      <path d="M 6 15 C 20 6, 38 6, 52 13" />
      <path d="M 43 7 L 53 14 L 45 20" />
    </svg>
  );
}

function DoodleStepArrowBottom({ className }: { className?: string }) {
  return (
    <svg
      className={className}
      viewBox="0 0 60 26"
      fill="none"
      stroke="currentColor"
      strokeWidth="2.2"
      strokeLinecap="round"
      strokeLinejoin="round"
    >
      <path d="M 6 8 C 18 20, 36 22, 50 14" />
      <path d="M 40 19 L 52 13 L 45 5" />
    </svg>
  );
}

function IsometricMapBoard({ className }: { className?: string }) {
  return (
    <svg
      viewBox="0 0 140 140"
      className={className}
      fill="none"
      stroke="currentColor"
      strokeWidth="2.5"
      strokeLinecap="round"
      strokeLinejoin="round"
    >
      <defs>
        <pattern
          id="map-board-hatch"
          width="8"
          height="8"
          patternTransform="rotate(45 0 0)"
          patternUnits="userSpaceOnUse"
        >
          <line
            x1="0"
            y1="0"
            x2="0"
            y2="8"
            stroke="currentColor"
            strokeWidth="2.5"
          />
        </pattern>
      </defs>
      {/* Isometric plane base */}
      <polygon
        points="70,22 125,54 70,86 15,54"
        fill="currentColor"
        fillOpacity="0.04"
      />
      {/* Front faces / slab depth */}
      <polygon
        points="15,54 70,86 70,98 15,66"
        fill="currentColor"
        fillOpacity="0.08"
      />
      <polygon
        points="70,86 125,54 125,66 70,98"
        fill="url(#map-board-hatch)"
        fillOpacity="0.9"
      />
      <path d="M 15 54 L 70 86 L 125 54" />
      <path d="M 15 66 L 70 98 L 125 66" />
      <path d="M 15 54 L 15 66" />
      <path d="M 70 86 L 70 98" />
      <path d="M 125 54 L 125 66" />
      {/* Grid lines on isometric plane */}
      <line
        x1="42"
        y1="38"
        x2="97"
        y2="70"
        strokeDasharray="3 3"
        opacity="0.4"
      />
      <line
        x1="97"
        y1="38"
        x2="42"
        y2="70"
        strokeDasharray="3 3"
        opacity="0.4"
      />
      {/* Stylized Route path */}
      <path d="M 38 62 Q 60 50 70 56 T 102 44" strokeWidth="3" />
      {/* Formulatrix Flag Marker at Center */}
      <circle cx="70" cy="56" r="3.5" fill="currentColor" />
      <path d="M 70 56 L 70 30" strokeWidth="2.5" />
      <polygon points="70,30 88,25 70,20" fill="currentColor" />
      {/* Surrounding Pin dots */}
      <circle cx="42" cy="50" r="3" fill="currentColor" />
      <circle cx="102" cy="44" r="3" fill="currentColor" />
      <circle cx="85" cy="72" r="3" fill="currentColor" />
    </svg>
  );
}

function HomePage() {
  const featuredKosts = useMemo(() => {
    return MOCK_KOSTS.filter((k) => k.availableRooms > 0).slice(0, 3);
  }, []);

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    }).format(price);
  };

  return (
    <div className="flex flex-col gap-16 md:gap-24 lg:gap-32 pb-24 md:pb-32">
      {/* Hero Section: Split Bento Collage matching Hero 171 style */}
      <section className="relative overflow-hidden border-b bg-background py-12 md:py-20">
        <div className="container max-w-6xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="grid grid-cols-1 lg:grid-cols-12 gap-10 lg:gap-12 items-center">
            {/* Left Column: Heading, Subtitle, CTA & Social Proof */}
            <div className="lg:col-span-6 xl:col-span-6 flex flex-col justify-center">
              <h1 className="text-4xl font-extrabold tracking-tight sm:text-5xl lg:text-6xl text-foreground leading-[1.12]">
                Cari Kost Dekat Kantor Lebih Mudah
              </h1>

              <p className="mt-5 text-base sm:text-lg text-muted-foreground leading-relaxed max-w-xl">
                Direktori terkurasi untuk karyawan tetap, tim project, dan
                mahasiswa magang di sekitar PT Formulatrix Indonesia, Salatiga.
                Tanpa ribet, tanpa biaya perantara.
              </p>

              {/* Action Buttons */}
              <div className="mt-8 flex flex-wrap items-center gap-3">
                <Button size="lg" render={<Link to="/kosts" />}>
                  Mulai Cari Kost
                </Button>
                <Button
                  variant="outline"
                  size="lg"
                  onClick={() => {
                    document
                      .getElementById("alur-pendaftaran-kost")
                      ?.scrollIntoView({ behavior: "smooth" });
                  }}
                >
                  Daftarkan Kost
                </Button>
              </div>

              {/* Bottom Social Proof & Quick Info */}
              <div className="mt-12 flex flex-wrap items-center gap-6 pt-6 border-t border-border/60">
                {/* Avatar Stack + Count */}
                <div className="flex items-center gap-3">
                  <div className="flex -space-x-2.5 overflow-hidden">
                    <img
                      className="inline-block size-9 rounded-full ring-2 ring-background object-cover"
                      src="https://images.unsplash.com/photo-1534528741775-53994a69daeb?w=100&h=100&fit=crop&crop=faces"
                      alt="User avatar 1"
                    />
                    <img
                      className="inline-block size-9 rounded-full ring-2 ring-background object-cover"
                      src="https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=100&h=100&fit=crop&crop=faces"
                      alt="User avatar 2"
                    />
                    <img
                      className="inline-block size-9 rounded-full ring-2 ring-background object-cover"
                      src="https://images.unsplash.com/photo-1517841905240-472988babdf9?w=100&h=100&fit=crop&crop=faces"
                      alt="User avatar 3"
                    />
                    <div className="flex size-9 items-center justify-center rounded-full bg-muted text-[11px] font-bold text-muted-foreground ring-2 ring-background">
                      +
                    </div>
                  </div>
                  <div>
                    <div className="text-xl font-bold tracking-tight text-foreground leading-none">
                      100+
                    </div>
                    <div className="text-xs text-muted-foreground mt-0.5">
                      Karyawan & Magang
                    </div>
                  </div>
                </div>

                <div className="hidden sm:block h-9 w-px bg-border/80" />

                {/* Office Guide info button */}
                <div className="flex items-center gap-3">
                  <button
                    type="button"
                    onClick={() => {
                      document
                        .getElementById("kost-pilihan")
                        ?.scrollIntoView({ behavior: "smooth" });
                    }}
                    className="flex size-10 shrink-0 items-center justify-center rounded-full border bg-muted/60 text-foreground shadow-2xs hover:bg-muted transition-colors cursor-pointer"
                    title="Lihat Kost Pilihan"
                  >
                    <Play className="size-4 fill-foreground translate-x-0.5" />
                  </button>
                  <div className="text-xs">
                    <div className="font-semibold text-foreground">
                      Lokasi Salatiga
                    </div>
                    <div className="text-muted-foreground">
                      Radius Jl. Soekarno-Hatta
                    </div>
                  </div>
                </div>
              </div>
            </div>

            {/* Right Column: Bento Collage Grid */}
            <div className="lg:col-span-6 xl:col-span-6 relative">
              {/* Hand-drawn Arrow Doodle pointing to the top card */}
              <DoodleArrow className="absolute -left-12 top-4 w-16 h-14 text-muted-foreground/60 pointer-events-none hidden xl:block -rotate-12" />

              {/* Bento Grid */}
              <div className="grid grid-cols-2 gap-3.5 sm:gap-4">
                {/* 1. Top Card: Horizontal with Isometric Art */}
                <div className="col-span-2 rounded-3xl border bg-muted/30 p-6 flex items-center justify-center min-h-[160px] sm:min-h-[185px] relative overflow-hidden group hover:border-foreground/20 transition-all">
                  <IsometricCube className="size-24 sm:size-28 text-foreground transition-transform duration-500 group-hover:scale-105" />
                </div>

                {/* 2. Middle-Left: 99% Stat Card with Signal Bars */}
                <div className="rounded-3xl border bg-muted/30 p-5 sm:p-6 flex flex-col justify-between min-h-[170px] sm:min-h-[195px] group hover:border-foreground/20 transition-all">
                  <div className="flex items-start justify-between">
                    <span className="text-3xl sm:text-4xl font-extrabold tracking-tight text-foreground">
                      99%
                    </span>
                    <div className="flex items-end gap-1 h-6">
                      <div className="w-1.5 h-2 rounded-xs bg-foreground" />
                      <div className="w-1.5 h-3.5 rounded-xs bg-foreground" />
                      <div className="w-1.5 h-5 rounded-xs bg-foreground" />
                      <div className="w-1.5 h-6 rounded-xs bg-foreground" />
                    </div>
                  </div>
                  <p className="text-xs sm:text-sm text-muted-foreground leading-relaxed mt-4">
                    Data kost akurat & terverifikasi langsung terhadap titik
                    lokasi kantor
                  </p>
                </div>

                {/* 3. Middle-Right: Wireframe Isometric Art Card */}
                <div className="rounded-3xl border bg-muted/30 p-5 flex items-center justify-center min-h-[170px] sm:min-h-[195px] group hover:border-foreground/20 transition-all">
                  <IsometricWireCube className="size-24 sm:size-28 text-foreground transition-transform duration-500 group-hover:scale-105" />
                </div>

                {/* 4. Bottom-Left: Waveform Audio/Chat Bars */}
                <div className="rounded-3xl border bg-muted/30 p-5 flex items-center justify-center min-h-[105px] group hover:border-foreground/20 transition-all">
                  <div className="flex items-center gap-1.5">
                    <div className="w-1.5 h-4 rounded-full bg-foreground animate-pulse" />
                    <div className="w-1.5 h-8 rounded-full bg-foreground" />
                    <div className="w-1.5 h-12 rounded-full bg-foreground" />
                    <div className="w-1.5 h-8 rounded-full bg-foreground" />
                    <div className="w-1.5 h-4 rounded-full bg-foreground animate-pulse" />
                  </div>
                </div>

                {/* 5. Bottom-Right: UI Skeleton Lines Preview */}
                <div className="rounded-3xl border bg-muted/30 p-5 flex items-center min-h-[105px] group hover:border-foreground/20 transition-all">
                  <div className="flex items-center gap-3 w-full">
                    <div className="size-9 shrink-0 rounded-full bg-muted-foreground/20" />
                    <div className="flex-1 space-y-2">
                      <div className="h-2.5 w-4/5 rounded-full bg-muted-foreground/25" />
                      <div className="h-2 w-3/5 rounded-full bg-muted-foreground/15" />
                    </div>
                  </div>
                </div>
              </div>

              {/* Hand-drawn Spring Squiggle Doodle */}
              <DoodleSpring className="absolute -bottom-6 -right-6 w-16 h-16 text-muted-foreground/50 pointer-events-none hidden sm:block rotate-12" />
            </div>
          </div>
        </div>
      </section>

      {/* Featured Kosts Section */}
      <section
        id="kost-pilihan"
        className="container max-w-6xl mx-auto px-4 sm:px-6 lg:px-8 flex flex-col gap-10 md:gap-14 scroll-mt-20"
      >
        {/* Section Header */}
        <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-4">
          <div className="space-y-1">
            <h2 className="text-2xl sm:text-3xl font-bold tracking-tight text-foreground">
              Kost Pilihan Dekat Kantor
            </h2>
            <p className="text-sm sm:text-base text-muted-foreground">
              Rekomendasi hunian siap huni dengan jarak terdekat ke kantor PT
              Formulatrix Indonesia.
            </p>
          </div>

          <Button
            variant="outline"
            size="default"
            render={<Link to="/kosts" />}
            className="shrink-0 self-start sm:self-auto gap-2"
          >
            <Compass className="size-4" />
            <span>Lihat Semua di Peta</span>
          </Button>
        </div>

        {/* 3 Featured Cards using standard shadcn Card */}
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6 items-stretch">
          {featuredKosts.map((kost) => (
            <Card
              key={kost.id}
              className="pt-0 flex flex-col h-full justify-between overflow-hidden"
            >
              <img
                src={kost.primaryImage}
                alt={kost.name}
                className="aspect-[16/9] w-full object-cover bg-muted"
                loading="lazy"
              />

              <CardHeader className="space-y-2">
                <div className="flex items-center justify-between gap-2">
                  <Badge variant="outline" className="shrink-0 font-medium">
                    {kost.type === "Male"
                      ? "Putra"
                      : kost.type === "Female"
                        ? "Putri"
                        : "Campur"}
                  </Badge>
                  <span className="flex items-center gap-1 text-xs font-medium text-muted-foreground shrink-0">
                    <MapPin className="size-3 text-primary shrink-0" />
                    {kost.distanceMeters} m ke kantor
                  </span>
                </div>

                <div>
                  <CardTitle className="text-base font-bold leading-snug line-clamp-1">
                    {kost.name}
                  </CardTitle>
                  <CardDescription className="text-xs text-muted-foreground line-clamp-1 mt-0.5">
                    {kost.address}
                  </CardDescription>
                </div>
              </CardHeader>

              <CardContent className="flex-1 space-y-2">
                <div className="flex flex-wrap gap-1.5">
                  {kost.facilities.slice(0, 3).map((f) => (
                    <Badge key={f} variant="secondary" className="text-xs font-normal">
                      {f}
                    </Badge>
                  ))}
                </div>
              </CardContent>

              <CardFooter className="flex items-center justify-between mt-auto">
                <div>
                  <div className="text-base font-bold leading-tight">
                    {formatPrice(kost.basePriceMonthly)}
                  </div>
                  <div className="text-xs text-muted-foreground mt-0.5">
                    {kost.availableRooms} kamar kosong
                  </div>
                </div>
                <Button
                  variant="outline"
                  size="sm"
                  onClick={() => {
                    const msg = encodeURIComponent(
                      `Halo, saya ingin menanyakan info kamar di ${kost.name} dari Formulatrix Kost Finder.`
                    );
                    window.open(
                      `https://wa.me/${kost.contactWhatsApp}?text=${msg}`,
                      "_blank"
                    );
                  }}
                >
                  <MessageCircle className="size-4" />
                  Hubungi
                </Button>
              </CardFooter>
            </Card>
          ))}
        </div>

        {/* Bento Explorer Card with Isometric Map Graphic matching Hero */}
        <div className="relative overflow-hidden rounded-3xl border bg-card p-6 sm:p-8 md:p-10 shadow-xs">
          {/* Subtle SVG Grid Background */}
          <div
            aria-hidden="true"
            className="pointer-events-none absolute inset-0 -z-10 overflow-hidden"
          >
            <svg
              className="absolute inset-0 h-full w-full stroke-foreground/[0.04] [mask-image:radial-gradient(ellipse_70%_70%_at_80%_40%,#000_60%,transparent_100%)]"
              aria-hidden="true"
            >
              <defs>
                <pattern
                  id="explorer-grid"
                  width="36"
                  height="36"
                  patternUnits="userSpaceOnUse"
                  x="50%"
                  y="-1"
                >
                  <path d="M.5 36V.5H36" fill="none" />
                </pattern>
              </defs>
              <rect
                width="100%"
                height="100%"
                strokeWidth="0"
                fill="url(#explorer-grid)"
              />
            </svg>
            <div className="absolute -bottom-24 -left-24 w-80 h-80 rounded-full bg-primary/10 blur-3xl" />
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-12 gap-8 items-center">
            {/* Left Content */}
            <div className="lg:col-span-8 space-y-5">
              <div className="space-y-2">
                <h3 className="text-2xl sm:text-3xl font-extrabold tracking-tight text-foreground">
                  Lihat Sebaran Seluruh Kost di Peta Interaktif
                </h3>
                <p className="text-sm sm:text-base text-muted-foreground leading-relaxed max-w-2xl">
                  Buka tampilan peta layar penuh untuk membandingkan jarak riil
                  setiap hunian terhadap gerbang utama PT Formulatrix Indonesia
                  di Jl. Soekarno-Hatta, lengkap dengan filter tipe kamar,
                  fasilitas, dan anggaran.
                </p>
              </div>

              {/* Quick Stat Tags matching Hero */}
              <div className="flex flex-wrap gap-2 pt-1">
                <div className="rounded-xl border bg-muted/30 px-3 py-1.5 text-xs text-foreground font-medium">
                  <strong>6</strong> Kost Terverifikasi
                </div>
                <div className="rounded-xl border bg-muted/30 px-3 py-1.5 text-xs text-foreground font-medium">
                  Radius <strong>0 - 3 km</strong> dari kantor
                </div>
                <div className="rounded-xl border bg-muted/30 px-3 py-1.5 text-xs text-foreground font-medium">
                  Langsung ke WhatsApp Pemilik
                </div>
              </div>

              <div className="pt-2">
                <Button
                  size="lg"
                  render={<Link to="/kosts" />}
                  className="gap-2"
                >
                  <MapPin className="size-4" />
                  <span>
                    Buka Peta Interaktif & Seluruh Kost ({MOCK_KOSTS.length})
                  </span>
                </Button>
              </div>
            </div>

            {/* Right Graphic: Isometric Map Board in Bento Card */}
            <div className="lg:col-span-4 flex justify-center relative">
              <DoodleArrow className="absolute -left-6 -top-6 w-14 h-12 text-muted-foreground/60 pointer-events-none hidden xl:block -rotate-12" />

              <div className="w-full max-w-[280px] rounded-3xl border bg-muted/30 p-6 flex flex-col items-center justify-center text-center relative group hover:border-foreground/20 transition-all">
                <IsometricMapBoard className="size-28 text-foreground transition-transform duration-500 group-hover:scale-105" />
                <div className="mt-4 space-y-1">
                  <div className="text-xs font-semibold text-foreground">
                    Salatiga • Jl. Soekarno-Hatta
                  </div>
                  <div className="text-[11px] text-muted-foreground">
                    Titik Koordinat Riil PT Formulatrix
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>

      {/* Pendaftaran Kost Baru Section */}
      <section
        id="alur-pendaftaran-kost"
        className="container max-w-6xl mx-auto px-4 sm:px-6 lg:px-8 scroll-mt-24 space-y-10 md:space-y-14"
      >
        {/* Centered Section Header */}
        <div className="text-center max-w-2xl mx-auto space-y-2">
          <h2 className="text-2xl sm:text-3xl font-bold tracking-tight text-foreground">
            Pendaftaran Kost Baru
          </h2>
          <p className="text-sm sm:text-base text-muted-foreground leading-relaxed">
            Punya properti kost di sekitar kantor Formulatrix? Daftarkan hunian
            Anda melalui tim HRD via email untuk verifikasi resmi dan penayangan
            langsung di direktori.
          </p>
        </div>

        {/* 2-Column Layout: Graphic on Left, Workflow Steps on Right */}
        <div className="grid grid-cols-1 lg:grid-cols-12 gap-8 lg:gap-12 items-center">
          {/* Left Column: Decorative Visual / Image */}
          <div className="lg:col-span-4 flex justify-center relative">
            <div className="w-full max-w-[280px] rounded-3xl border bg-muted/30 p-6 flex flex-col items-center justify-center text-center relative group hover:border-foreground/20 transition-all">
              <IsometricWireCube className="size-28 text-foreground transition-transform duration-500 group-hover:scale-105" />
              <div className="mt-4 space-y-1">
                <div className="text-xs font-semibold text-foreground">
                  hrd-salatiga@formulatrix.com
                </div>
                <div className="text-[11px] text-muted-foreground">
                  Verifikasi Resmi Formulatrix
                </div>
              </div>
            </div>

            {/* Hand-drawn arrow doodle pointing from image towards the steps on the right */}
            <DoodleArrow className="absolute -right-6 top-8 w-14 h-12 text-muted-foreground/60 pointer-events-none hidden xl:block scale-x-[-1] rotate-12" />
          </div>

          {/* Right Column: 3-Step Workflow & Action Buttons */}
          <div className="lg:col-span-8 space-y-6">
            {/* 3-Step Workflow */}
            <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
              <div className="relative rounded-2xl border bg-muted/20 p-4 space-y-1.5">
                <span className="text-xs font-bold text-muted-foreground">
                  01
                </span>
                <div className="font-semibold text-xs text-foreground">
                  Kirim Email ke HRD
                </div>
                <p className="text-[11px] text-muted-foreground leading-relaxed">
                  Kirim rincian nama kost, alamat, tipe kamar, fasilitas,
                  rentang harga, dan kontak WhatsApp.
                </p>
                {/* Vector Arrow 1 -> 2 */}
                <DoodleStepArrow className="absolute -right-4.5 top-4 z-20 w-7 h-4 text-muted-foreground/60 hidden sm:block pointer-events-none translate-x-1/2" />
              </div>

              <div className="relative rounded-2xl border bg-muted/20 p-4 space-y-1.5">
                <span className="text-xs font-bold text-muted-foreground">
                  02
                </span>
                <div className="font-semibold text-xs text-foreground">
                  Verifikasi HRD
                </div>
                <p className="text-[11px] text-muted-foreground leading-relaxed">
                  Tim HRD meninjau keabsahan dan kelayakan jarak riil terhadap
                  kantor PT Formulatrix Indonesia.
                </p>
                {/* Vector Arrow 2 -> 3 (Bottom Arc) */}
                <DoodleStepArrowBottom className="absolute -right-4.5 bottom-4 z-20 w-8 h-4 text-muted-foreground/60 hidden sm:block pointer-events-none translate-x-1/2 rotate-3" />
              </div>

              <div className="relative rounded-2xl border bg-muted/20 p-4 space-y-1.5">
                <span className="text-xs font-bold text-muted-foreground">
                  03
                </span>
                <div className="font-semibold text-xs text-foreground">
                  Akun Dibuatkan Admin
                </div>
                <p className="text-[11px] text-muted-foreground leading-relaxed">
                  Admin membuatkan kredensial login portal dan properti Anda
                  otomatis tampil di direktori.
                </p>
              </div>
            </div>

            {/* Action Buttons */}
            <div className="flex flex-wrap items-center gap-3 pt-2">
              <Button
                size="lg"
                render={
                  <a href="mailto:hrd-salatiga@formulatrix.com?subject=Pengajuan%20Pendaftaran%20Kost%20Baru%20-%20Formulatrix%20Salatiga&body=Halo%20Tim%20HRD%20Formulatrix%20Salatiga,%0A%0ASaya%20ingin%20mengajukan%20pendaftaran%20kost%20untuk%20katalog%20KostFinder.%0A%0A-%20Nama%20Kost:%20%0A-%20Alamat%20Lengkap:%20%0A-%20Estimasi%20Jarak%20ke%20Kantor:%20%0A-%20Tipe%20(Putra/Putri/Campur):%20%0A-%20Fasilitas%20Utama:%20%0A-%20Rentang%20Harga:%20%0A-%20Nomor%20WhatsApp%20Pemilik:%20%0A%0ATerima%20kasih." />
                }
              >
                <Mail className="size-4" />
                <span>Kirim Pengajuan via Email</span>
              </Button>

              <Button
                variant="outline"
                size="lg"
                render={<Link to="/auth/login" />}
              >
                Sudah Punya Akun? Masuk
              </Button>
            </div>
          </div>
        </div>
      </section>
    </div>
  );
}

import { useState } from "react";
import { Link } from "@tanstack/react-router";
import {
  ArrowLeft,
  ArrowUpRight,
  Building2,
  ExternalLink,
  Heart,
  Maximize2,
  Navigation,
  ShieldCheck,
  Sparkles,
  Star,
} from "lucide-react";
import type { KostSummaryDto, OfficeResponseDto } from "@/api/types.gen";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Separator } from "@/components/ui/separator";
import { SidebarHeader, SidebarContent } from "@/components/ui/sidebar";
import { formatDistance, formatPrice } from "./utils";
import {
  getMockReviewsForKost,
  getMockReviewSummary,
  getMockRoomsForKost,
} from "./mock-kosts";

export interface KostExplorerSidebarDetailProps {
  kost: KostSummaryDto;
  selectedOffice: OfficeResponseDto | null;
  distanceMeters: number;
  onBack: () => void;
}

export function KostExplorerSidebarDetail({
  kost,
  selectedOffice,
  distanceMeters,
  onBack,
}: KostExplorerSidebarDetailProps) {
  const [isSaved, setIsSaved] = useState(false);
  const [activeTab, setActiveTab] = useState<"rooms" | "reviews">("rooms");
  const rooms = getMockRoomsForKost(kost.id);
  const reviews = getMockReviewsForKost(kost.id);
  const reviewSummary = getMockReviewSummary(kost.id);

  const typeLabel =
    kost.type === "Male"
      ? "Putra"
      : kost.type === "Female"
        ? "Putri"
        : "Campur";

  return (
    <div className="flex flex-col h-full overflow-hidden bg-background">
      {/* Top Sticky Navigation */}
      <SidebarHeader className="p-3 border-b border-border/80 bg-background/95 backdrop-blur-md shrink-0">
        <div className="flex items-center justify-between gap-2">
          <Button
            variant="ghost"
            size="sm"
            onClick={onBack}
            className="h-8 px-2 gap-1.5 text-xs font-medium text-muted-foreground hover:text-foreground cursor-pointer"
          >
            <ArrowLeft className="size-4" />
            <span>Kembali ke daftar</span>
          </Button>

          <div className="flex items-center gap-1">
            <Button
              variant="ghost"
              size="icon-sm"
              onClick={() => setIsSaved(!isSaved)}
              className="size-8 text-muted-foreground hover:text-rose-500 cursor-pointer"
              title={isSaved ? "Hapus dari favorit" : "Simpan ke favorit"}
            >
              <Heart
                className={`size-4 ${isSaved ? "fill-rose-500 text-rose-500" : ""}`}
              />
            </Button>
          </div>
        </div>
      </SidebarHeader>

      {/* Scrollable Detail Body */}
      <SidebarContent className="flex-1 overflow-y-auto p-4 space-y-4">
        {/* Main Photo Gallery Preview */}
        <div className="relative aspect-[16/10] w-full rounded-2xl overflow-hidden border border-border/70 bg-muted shrink-0 shadow-sm">
          {kost.primaryThumbnailUrl ? (
            <img
              src={kost.primaryThumbnailUrl}
              alt={kost.name ?? "Kost"}
              className="w-full h-full object-cover"
            />
          ) : (
            <div className="w-full h-full flex flex-col items-center justify-center gap-2 bg-muted/60 text-muted-foreground">
              <Building2 className="size-12 opacity-30" />
              <span className="text-xs">Foto kost belum tersedia</span>
            </div>
          )}

          {/* Type & Availability Badges */}
          <div className="absolute top-3 left-3 flex items-center gap-1.5">
            <Badge
              variant="secondary"
              className="backdrop-blur-md bg-background/90 text-foreground font-semibold text-xs shadow-sm"
            >
              {typeLabel}
            </Badge>
            {(kost.availableRooms ?? 0) > 0 ? (
              <Badge className="bg-emerald-600 text-white font-medium text-xs shadow-sm">
                {kost.availableRooms} kamar kosong
              </Badge>
            ) : (
              <Badge variant="destructive" className="text-xs shadow-sm">
                Kamar Penuh
              </Badge>
            )}
          </div>
        </div>

        {/* Title, Address & Price */}
        <div className="space-y-2">
          <div className="flex items-start justify-between gap-2">
            <h2 className="text-lg font-bold tracking-tight text-foreground line-clamp-2">
              {kost.name}
            </h2>
          </div>

          <p className="text-xs text-muted-foreground line-clamp-2 leading-relaxed">
            {kost.address ?? "Salatiga, Jawa Tengah"}
          </p>

          {/* Quick Metrics */}
          <div className="flex flex-wrap items-center gap-x-3 gap-y-1 text-xs text-muted-foreground pt-1">
            <div className="flex items-center gap-1 text-amber-500 font-bold">
              <Star className="size-3.5 fill-amber-500" />
              <span>{reviewSummary.averageRating}</span>
              <span className="text-muted-foreground font-normal">
                ({reviewSummary.totalReviews} ulasan)
              </span>
            </div>

            <span>•</span>

            <div className="flex items-center gap-1 text-primary font-medium truncate max-w-[240px]">
              <Navigation className="size-3 shrink-0" />
              <span className="truncate">
                {formatDistance(distanceMeters)}{" "}
                {selectedOffice ? `ke ${selectedOffice.name}` : ""}
              </span>
            </div>
          </div>

          {/* Monthly Price Box */}
          <div className="pt-2 flex items-baseline justify-between">
            <div>
              <span className="text-xs text-muted-foreground">Mulai dari</span>
              <div className="text-xl font-extrabold text-foreground tracking-tight">
                {formatPrice(kost.basePriceMonthly ?? 0)}
                <span className="text-xs font-medium text-muted-foreground">
                  {" "}
                  / bulan
                </span>
              </div>
            </div>

            {kost.latitude != null && kost.longitude != null && (
              <a
                href={`https://www.google.com/maps/search/?api=1&query=${kost.latitude},${kost.longitude}`}
                target="_blank"
                rel="noopener noreferrer"
                className="inline-flex items-center gap-1 text-xs font-semibold text-primary hover:underline"
              >
                <ExternalLink className="size-3" />
                <span>Google Maps</span>
              </a>
            )}
          </div>
        </div>

        {/* Dedicated Option 2 CTA Button */}
        <div className="pt-1 pb-2">
          <Button
            render={
              <Link
                to="/kosts/$kostId"
                params={{ kostId: kost.id ?? "detail" }}
              />
            }
            className="w-full gap-2 font-semibold shadow-sm cursor-pointer"
          >
            <span>Lihat Halaman Lengkap</span>
            <ArrowUpRight className="size-4" />
          </Button>
        </div>

        <Separator />

        {/* Tab Toggle: Kamar & Ulasan */}
        <div className="w-full grid grid-cols-2 p-1 rounded-xl bg-muted text-muted-foreground">
          <button
            type="button"
            onClick={() => setActiveTab("rooms")}
            className={`py-1.5 px-3 rounded-lg text-xs font-semibold transition-all cursor-pointer ${
              activeTab === "rooms"
                ? "bg-background text-foreground shadow-sm"
                : "hover:text-foreground"
            }`}
          >
            Pilihan Kamar ({rooms.length})
          </button>
          <button
            type="button"
            onClick={() => setActiveTab("reviews")}
            className={`py-1.5 px-3 rounded-lg text-xs font-semibold transition-all cursor-pointer ${
              activeTab === "reviews"
                ? "bg-background text-foreground shadow-sm"
                : "hover:text-foreground"
            }`}
          >
            Ulasan ({reviews.length})
          </button>
        </div>

        {/* TAB 1: Pilihan Kamar (Rooms) */}
        {activeTab === "rooms" && (
          <div className="pt-1 space-y-3">
            <div className="text-xs text-muted-foreground flex items-center justify-between">
              <span>Tersedia beberapa tipe kamar di kost ini</span>
              <span className="font-semibold text-foreground">
                {rooms.filter((r) => r.isAvailable).length} Tipe Tersedia
              </span>
            </div>

            {rooms.map((room) => (
              <Card
                key={room.id}
                className="overflow-hidden border-border/80 shadow-none hover:border-border transition-all"
              >
                <div className="flex gap-3 p-3">
                  {/* Room Thumbnail */}
                  <div className="relative size-20 rounded-lg overflow-hidden shrink-0 border bg-muted">
                    <img
                      src={room.image}
                      alt={room.name}
                      className="w-full h-full object-cover"
                    />
                    {!room.isAvailable && (
                      <div className="absolute inset-0 bg-background/80 backdrop-blur-[1px] flex items-center justify-center">
                        <span className="text-[10px] font-bold text-destructive">
                          Penuh
                        </span>
                      </div>
                    )}
                  </div>

                  {/* Room Details */}
                  <div className="flex-1 min-w-0 space-y-1">
                    <div className="flex items-start justify-between gap-1">
                      <div className="font-bold text-xs text-foreground truncate">
                        {room.name}
                      </div>
                      <Badge
                        variant={room.isAvailable ? "default" : "secondary"}
                        className="text-[9px] px-1 py-0 font-medium shrink-0"
                      >
                        {room.isAvailable
                          ? `${room.availableCount} Kamar`
                          : "Penuh"}
                      </Badge>
                    </div>

                    <div className="flex items-center gap-2 text-[11px] text-muted-foreground">
                      <span className="flex items-center gap-1">
                        <Maximize2 className="size-3" />
                        {room.size}
                      </span>
                      <span>•</span>
                      <span className="truncate">{room.type}</span>
                    </div>

                    <div className="text-xs font-extrabold text-primary">
                      {formatPrice(room.priceMonthly)}
                      <span className="text-[10px] font-normal text-muted-foreground">
                        {" "}
                        / bulan
                      </span>
                    </div>
                  </div>
                </div>

                {/* Room Facilities preview */}
                <div className="px-3 pb-3 pt-0 flex flex-wrap gap-1">
                  {room.facilities.slice(0, 3).map((fac) => (
                    <Badge
                      key={fac}
                      variant="outline"
                      className="text-[9px] px-1.5 py-0 font-normal text-muted-foreground"
                    >
                      {fac}
                    </Badge>
                  ))}
                  {room.facilities.length > 3 && (
                    <span className="text-[9px] text-muted-foreground self-center">
                      +{room.facilities.length - 3} lainnya
                    </span>
                  )}
                </div>
              </Card>
            ))}
          </div>
        )}

        {/* TAB 2: Ulasan & Rating (Reviews) */}
        {activeTab === "reviews" && (
          <div className="pt-1 space-y-3">
            {/* Review Summary Score Card */}
            <Card className="p-3 bg-muted/30 border-border/70 shadow-none">
              <div className="flex items-center gap-4">
                <div className="text-center px-2">
                  <div className="text-3xl font-extrabold text-foreground">
                    {reviewSummary.averageRating}
                  </div>
                  <div className="flex items-center justify-center text-amber-500 mt-0.5">
                    {[...Array(5)].map((_, i) => (
                      <Star key={i} className="size-3 fill-amber-500" />
                    ))}
                  </div>
                  <div className="text-[10px] text-muted-foreground mt-0.5">
                    {reviewSummary.totalReviews} ulasan
                  </div>
                </div>

                <Separator orientation="vertical" className="h-12" />

                <div className="flex-1 space-y-1.5 text-xs">
                  <div className="flex items-center justify-between text-muted-foreground">
                    <span className="flex items-center gap-1 text-[11px]">
                      <Sparkles className="size-3 text-primary" /> Kebersihan
                    </span>
                    <span className="font-bold text-foreground text-[11px]">
                      {reviewSummary.cleanlinessRating} / 5
                    </span>
                  </div>
                  <div className="flex items-center justify-between text-muted-foreground">
                    <span className="flex items-center gap-1 text-[11px]">
                      <ShieldCheck className="size-3 text-emerald-500" /> Keamanan
                    </span>
                    <span className="font-bold text-foreground text-[11px]">
                      {reviewSummary.safetyRating} / 5
                    </span>
                  </div>
                </div>
              </div>
            </Card>

            {/* List of Reviews */}
            <div className="space-y-3 pt-1">
              {reviews.map((rev) => (
                <Card
                  key={rev.id}
                  className="p-3 border-border/70 shadow-none space-y-2"
                >
                  <div className="flex items-start justify-between gap-2">
                    <div className="flex items-center gap-2">
                      <div className="size-7 rounded-full bg-primary/10 text-primary font-bold text-xs flex items-center justify-center">
                        {rev.userName.charAt(0)}
                      </div>
                      <div>
                        <div className="font-semibold text-xs text-foreground">
                          {rev.userName}
                        </div>
                        {rev.userRole && (
                          <div className="text-[10px] text-muted-foreground">
                            {rev.userRole}
                          </div>
                        )}
                      </div>
                    </div>

                    <div className="flex items-center gap-0.5 text-amber-500">
                      <Star className="size-3 fill-amber-500" />
                      <span className="text-xs font-bold text-foreground">
                        {rev.rating}
                      </span>
                    </div>
                  </div>

                  <p className="text-xs text-muted-foreground leading-relaxed">
                    "{rev.comment}"
                  </p>

                  {rev.images && rev.images.length > 0 && (
                    <div className="flex gap-1.5 pt-1">
                      {rev.images.map((img, idx) => (
                        <img
                          key={idx}
                          src={img}
                          alt="Foto ulasan"
                          className="size-14 rounded-md object-cover border"
                        />
                      ))}
                    </div>
                  )}

                  <div className="text-[10px] text-muted-foreground/80 pt-0.5">
                    {rev.createdAt}
                  </div>
                </Card>
              ))}
            </div>
          </div>
        )}
      </SidebarContent>
    </div>
  );
}

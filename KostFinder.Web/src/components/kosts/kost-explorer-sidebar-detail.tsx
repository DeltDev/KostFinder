import { useMemo, useState } from "react";
import { Link } from "@tanstack/react-router";
import { useQuery } from "@tanstack/react-query";
import {
  ArrowLeft,
  ArrowUpRight,
  Building2,
  ExternalLink,
  Maximize2,
  Navigation,
  ShieldCheck,
  Sparkles,
  Star,
  MessageCircle,
  CheckCircle2,
  AlertCircle,
  RefreshCw,
  Bed,
} from "lucide-react";
import {
  getApiKostsByIdOptions,
  getApiReviewsKostByKostIdOptions,
} from "@/api/@tanstack/react-query.gen";
import type { KostSummaryDto, OfficeResponseDto } from "@/api/types.gen";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Separator } from "@/components/ui/separator";
import { SidebarHeader, SidebarContent } from "@/components/ui/sidebar";
import { Skeleton } from "@/components/ui/skeleton";
import { formatDistance, formatPrice } from "./utils";

export interface KostExplorerSidebarDetailProps {
  kost: KostSummaryDto;
  selectedOffice: OfficeResponseDto | null;
  distanceMeters: number;
  activeTab?: "rooms" | "reviews";
  onTabChange?: (tab: "rooms" | "reviews") => void;
  onBack: () => void;
}

export function KostExplorerSidebarDetail({
  kost,
  selectedOffice,
  distanceMeters,
  activeTab: controlledActiveTab,
  onTabChange,
  onBack,
}: KostExplorerSidebarDetailProps) {
  const [internalTab, setInternalTab] = useState<"rooms" | "reviews">("rooms");
  const activeTab = controlledActiveTab ?? internalTab;
  const [activeImageIndex, setActiveImageIndex] = useState(0);

  const handleTabClick = (tab: "rooms" | "reviews") => {
    setInternalTab(tab);
    onTabChange?.(tab);
  };

  // 1. Fetch live full Kost Detail (including rooms & facilities)
  const {
    data: kostDetail,
    isLoading: isLoadingDetail,
    isError: isErrorDetail,
    refetch: refetchDetail,
  } = useQuery({
    ...getApiKostsByIdOptions({ path: { id: kost.id ?? "" } }),
    enabled: !!kost.id,
    staleTime: 5 * 60 * 1000,
  });

  // 2. Fetch live public reviews for this kost
  const {
    data: reviewsPaged,
    isLoading: isLoadingReviews,
    isError: isErrorReviews,
    refetch: refetchReviews,
  } = useQuery({
    ...getApiReviewsKostByKostIdOptions({
      path: { kostId: kost.id ?? "" },
      query: { pageNumber: 1 },
    }),
    enabled: !!kost.id,
    staleTime: 5 * 60 * 1000,
  });

  // Images gallery sorted by display order
  const images = useMemo(() => {
    if (kostDetail?.images && kostDetail.images.length > 0) {
      return [...kostDetail.images].sort(
        (a, b) => (a.displayOrder ?? 0) - (b.displayOrder ?? 0)
      );
    }
    return [];
  }, [kostDetail?.images]);

  const activeImage = images[activeImageIndex] ?? images[0];

  // Review Summary statistics calculated from live public reviews
  const reviews = reviewsPaged?.items ?? [];
  const totalReviews = reviewsPaged?.totalCount ?? reviews.length;

  const reviewSummary = useMemo(() => {
    if (reviews.length === 0) return null;
    const avgOverall = (
      reviews.reduce((sum, r) => sum + (r.rating ?? 0), 0) / reviews.length
    ).toFixed(1);
    const avgCleanliness = (
      reviews.reduce((sum, r) => sum + (r.cleanlinessRating ?? 0), 0) /
      reviews.length
    ).toFixed(1);
    const avgSafety = (
      reviews.reduce((sum, r) => sum + (r.safetyRating ?? 0), 0) /
      reviews.length
    ).toFixed(1);

    return {
      averageRating: avgOverall,
      cleanlinessRating: avgCleanliness,
      safetyRating: avgSafety,
      totalReviews,
    };
  }, [reviews, totalReviews]);

  // WhatsApp Contact Direct Link
  const waUrl = useMemo(() => {
    const rawNumber = kostDetail?.contactNumber;
    if (!rawNumber) return null;
    const cleanPhone = rawNumber.replace(/[^0-9]/g, "");
    if (!cleanPhone) return null;
    const waNumber = cleanPhone.startsWith("0") ? "62" + cleanPhone.slice(1) : cleanPhone;
    const message = encodeURIComponent(
      `Halo ${kostDetail?.contactName || "Pemilik Kost"}, saya melihat hunian "${kostDetail?.name || kost.name}" di KostFinder. Apakah saat ini masih ada kamar yang tersedia?`
    );
    return `https://wa.me/${waNumber}?text=${message}`;
  }, [kostDetail, kost.name]);

  const type = kostDetail?.type ?? kost.type;
  const typeLabel =
    type === "Male"
      ? "Putra"
      : type === "Female"
        ? "Putri"
        : "Campur";

  const rooms = kostDetail?.rooms ?? [];
  const totalAvailableRooms = rooms.length > 0
    ? rooms.reduce((sum, r) => sum + (r.availableRooms ?? 0), 0)
    : (kost.availableRooms ?? 0);

  const availableRoomsCount = rooms.filter(
    (r) => (r.availableRooms ?? 0) > 0
  ).length;

  const formatReviewDate = (isoString?: string) => {
    if (!isoString) return "";
    try {
      const date = new Date(isoString);
      return date.toLocaleDateString("id-ID", {
        day: "numeric",
        month: "short",
        year: "numeric",
      });
    } catch {
      return isoString;
    }
  };

  return (
    <div className="flex flex-col h-full overflow-hidden bg-sidebar">
      {/* Top Sticky Navigation */}
      <SidebarHeader className="p-3 border-b bg-card/60 backdrop-blur-md shrink-0">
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

          {isLoadingDetail && (
            <span className="text-[11px] text-muted-foreground animate-pulse">
              Memperbarui detail...
            </span>
          )}
        </div>
      </SidebarHeader>

      {/* Scrollable Detail Body */}
      <SidebarContent className="flex-1 overflow-y-auto p-4 space-y-4">
        {/* Error Notification if Detail failed to load */}
        {isErrorDetail && (
          <div className="p-3 rounded-xl border border-destructive/30 bg-destructive/10 text-destructive flex items-center justify-between gap-2 text-xs">
            <div className="flex items-center gap-2">
              <AlertCircle className="size-4 shrink-0" />
              <span>Gagal memuat detail lengkap kost.</span>
            </div>
            <Button
              variant="outline"
              size="sm"
              onClick={() => refetchDetail()}
              className="h-7 text-xs gap-1"
            >
              <RefreshCw className="size-3" />
              <span>Coba Lagi</span>
            </Button>
          </div>
        )}

        {/* Main Photo Gallery Preview */}
        <div className="space-y-2">
          <div className="relative aspect-[16/10] w-full rounded-2xl overflow-hidden border border-border/70 bg-muted shrink-0 shadow-sm">
            {activeImage?.imagePath || kost.primaryThumbnailUrl ? (
              <img
                src={activeImage?.imagePath || kost.primaryThumbnailUrl}
                alt={activeImage?.caption || kost.name}
                className="w-full h-full object-cover transition-all"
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
              {totalAvailableRooms > 0 ? (
                <Badge className="bg-emerald-600 text-white font-medium text-xs shadow-sm">
                  {totalAvailableRooms} kamar kosong
                </Badge>
              ) : (
                <Badge variant="destructive" className="text-xs shadow-sm">
                  Kamar Penuh
                </Badge>
              )}
            </div>
          </div>

          {/* Multiple Image Thumbnail Strip */}
          {images.length > 1 && (
            <div className="flex items-center gap-2 overflow-x-auto pb-1 pt-0.5 no-scrollbar">
              {images.map((img, idx) => (
                <button
                  key={img.id || idx}
                  type="button"
                  onClick={() => setActiveImageIndex(idx)}
                  className={`relative size-14 rounded-lg overflow-hidden border-2 shrink-0 transition-all cursor-pointer ${
                    activeImageIndex === idx
                      ? "border-primary ring-2 ring-primary/20 scale-105"
                      : "border-border/60 opacity-70 hover:opacity-100"
                  }`}
                >
                  <img
                    src={img.thumbnailPath || img.imagePath}
                    alt={img.caption || `Foto ${idx + 1}`}
                    className="w-full h-full object-cover"
                  />
                </button>
              ))}
            </div>
          )}
        </div>

        {/* Title, Address & Price */}
        <div className="space-y-2">
          <div className="flex items-start justify-between gap-2">
            <h2 className="text-lg font-bold tracking-tight text-foreground line-clamp-2">
              {kostDetail?.name || kost.name}
            </h2>
          </div>

          <p className="text-xs text-muted-foreground line-clamp-2 leading-relaxed">
            {kostDetail?.address || kost.address || "Salatiga, Jawa Tengah"}
          </p>

          {/* Quick Metrics (Rating & Distance) */}
          <div className="flex flex-wrap items-center gap-x-3 gap-y-1 text-xs text-muted-foreground pt-1">
            <div className="flex items-center gap-1 text-amber-500 font-bold">
              <Star className="size-3.5 fill-amber-500" />
              <span>
                {reviewSummary ? reviewSummary.averageRating : "Baru"}
              </span>
              <span className="text-muted-foreground font-normal">
                ({totalReviews} ulasan)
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
                {formatPrice(
                  kostDetail?.basePriceMonthly ?? kost.basePriceMonthly ?? 0
                )}
                <span className="text-xs font-medium text-muted-foreground">
                  {" "}
                  / bulan
                </span>
              </div>
            </div>

            {(kostDetail?.gmapsUrl || (kost.latitude != null && kost.longitude != null)) && (
              <a
                href={
                  kostDetail?.gmapsUrl ||
                  `https://www.google.com/maps/search/?api=1&query=${kost.latitude},${kost.longitude}`
                }
                target="_blank"
                rel="noopener noreferrer"
                className="inline-flex items-center gap-1 text-xs font-semibold text-primary hover:underline cursor-pointer"
              >
                <ExternalLink className="size-3" />
                <span>Google Maps</span>
              </a>
            )}
          </div>
        </div>

        {/* Tentang Kost (Description) */}
        {kostDetail?.description && (
          <div className="space-y-1.5 pt-1">
            <h3 className="text-xs font-semibold text-foreground">Tentang Kost</h3>
            <p className="text-xs text-muted-foreground leading-relaxed whitespace-pre-line line-clamp-4 hover:line-clamp-none transition-all">
              {kostDetail.description}
            </p>
          </div>
        )}

        {/* Fasilitas Hunian (Kost Facilities) */}
        {kostDetail?.facilities && kostDetail.facilities.length > 0 && (
          <div className="space-y-2 pt-1">
            <div className="text-xs font-semibold text-foreground flex items-center justify-between">
              <span>Fasilitas Hunian</span>
              <span className="text-[10px] text-muted-foreground font-normal">
                {kostDetail.facilities.length} fasilitas
              </span>
            </div>
            <div className="flex flex-wrap gap-1.5">
              {kostDetail.facilities.map((fac) => (
                <Badge
                  key={fac.id || fac.facilityId}
                  variant="secondary"
                  className="text-[11px] font-normal px-2 py-0.5 gap-1 bg-muted/70 text-foreground"
                >
                  <CheckCircle2 className="size-3 text-primary shrink-0" />
                  <span>{fac.name}</span>
                </Badge>
              ))}
            </div>
          </div>
        )}

        {/* Action Buttons: WhatsApp & Full Page */}
        <div className="pt-2 space-y-2">
          {waUrl && (
            <a
              href={waUrl}
              target="_blank"
              rel="noopener noreferrer"
              className="flex items-center justify-center gap-2 w-full py-2.5 px-4 rounded-xl bg-emerald-600 hover:bg-emerald-700 text-white font-semibold text-xs shadow-sm transition-colors cursor-pointer"
            >
              <MessageCircle className="size-4" />
              <span>
                Hubungi Pemilik ({kostDetail?.contactName || "WhatsApp"})
              </span>
            </a>
          )}

          <Button
            render={
              <Link
                to="/kosts/$kostId"
                params={{ kostId: kost.id ?? "detail" }}
              />
            }
            variant="outline"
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
            onClick={() => handleTabClick("rooms")}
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
            onClick={() => handleTabClick("reviews")}
            className={`py-1.5 px-3 rounded-lg text-xs font-semibold transition-all cursor-pointer ${
              activeTab === "reviews"
                ? "bg-background text-foreground shadow-sm"
                : "hover:text-foreground"
            }`}
          >
            Ulasan ({totalReviews})
          </button>
        </div>

        {/* TAB 1: Pilihan Kamar (Rooms) */}
        {activeTab === "rooms" && (
          <div className="pt-1 space-y-3">
            {isLoadingDetail ? (
              <div className="space-y-3">
                {[1, 2].map((i) => (
                  <Card key={i} className="p-3 flex gap-3 animate-pulse border-border/60">
                    <Skeleton className="size-20 rounded-lg shrink-0" />
                    <div className="flex-1 space-y-2 py-1">
                      <Skeleton className="h-4 w-3/4" />
                      <Skeleton className="h-3 w-1/2" />
                      <Skeleton className="h-4 w-1/3" />
                    </div>
                  </Card>
                ))}
              </div>
            ) : rooms.length === 0 ? (
              <div className="py-8 text-center space-y-2 border border-dashed rounded-xl bg-muted/20">
                <Bed className="size-8 mx-auto text-muted-foreground/40" />
                <p className="text-xs font-medium text-muted-foreground">
                  Belum ada tipe kamar yang didaftarkan untuk kost ini.
                </p>
              </div>
            ) : (
              <>
                <div className="text-xs text-muted-foreground flex items-center justify-between">
                  <span>Tipe kamar tersedia</span>
                  <span className="font-semibold text-foreground">
                    {availableRoomsCount} Tipe Tersedia
                  </span>
                </div>

                {rooms.map((room) => {
                  const isAvailable = (room.availableRooms ?? 0) > 0;
                  const roomThumb =
                    room.images?.[0]?.thumbnailPath ||
                    room.images?.[0]?.imagePath;

                  return (
                    <Card
                      key={room.id}
                      className="overflow-hidden border-border/80 shadow-none hover:border-border transition-all"
                    >
                      <div className="flex gap-3 p-3">
                        {/* Room Thumbnail */}
                        <div className="relative size-20 rounded-lg overflow-hidden shrink-0 border bg-muted">
                          {roomThumb ? (
                            <img
                              src={roomThumb}
                              alt={room.name}
                              className="w-full h-full object-cover"
                            />
                          ) : (
                            <div className="w-full h-full flex items-center justify-center text-muted-foreground">
                              <Bed className="size-6 opacity-30" />
                            </div>
                          )}
                          {!isAvailable && (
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
                              variant={isAvailable ? "default" : "secondary"}
                              className="text-[9px] px-1.5 py-0 font-medium shrink-0"
                            >
                              {isAvailable
                                ? `${room.availableRooms} Kamar`
                                : "Penuh"}
                            </Badge>
                          </div>

                          {(room.length != null || room.width != null) && (
                            <div className="flex items-center gap-2 text-[11px] text-muted-foreground">
                              <span className="flex items-center gap-1">
                                <Maximize2 className="size-3" />
                                {room.length ?? "-"} x {room.width ?? "-"} m
                              </span>
                            </div>
                          )}

                          <div className="text-xs font-extrabold text-primary">
                            {formatPrice(room.priceMonthly ?? 0)}
                            <span className="text-[10px] font-normal text-muted-foreground">
                              {" "}
                              / bulan
                            </span>
                          </div>
                        </div>
                      </div>

                      {/* Room Facilities preview */}
                      {room.facilities && room.facilities.length > 0 && (
                        <div className="px-3 pb-3 pt-0 flex flex-wrap gap-1">
                          {room.facilities.slice(0, 3).map((fac) => (
                            <Badge
                              key={fac.id || fac.facilityId}
                              variant="outline"
                              className="text-[9px] px-1.5 py-0 font-normal text-muted-foreground"
                            >
                              {fac.name}
                            </Badge>
                          ))}
                          {room.facilities.length > 3 && (
                            <span className="text-[9px] text-muted-foreground self-center">
                              +{room.facilities.length - 3} lainnya
                            </span>
                          )}
                        </div>
                      )}
                    </Card>
                  );
                })}
              </>
            )}
          </div>
        )}

        {/* TAB 2: Ulasan & Rating (Reviews) */}
        {activeTab === "reviews" && (
          <div className="pt-1 space-y-3">
            {/* Review Summary Score Card */}
            {reviewSummary ? (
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
            ) : !isLoadingReviews && (
              <Card className="p-3 bg-muted/20 border-dashed border-border/70 shadow-none text-center">
                <p className="text-xs text-muted-foreground">
                  Kost ini belum memiliki ulasan dari penghuni.
                </p>
              </Card>
            )}

            {/* List of Reviews */}
            <div className="space-y-3 pt-1">
              {isLoadingReviews ? (
                <div className="space-y-3">
                  {[1, 2].map((i) => (
                    <Card key={i} className="p-3 space-y-2 border-border/60 animate-pulse">
                      <div className="flex items-center gap-2">
                        <Skeleton className="size-7 rounded-full" />
                        <Skeleton className="h-3 w-28" />
                      </div>
                      <Skeleton className="h-3 w-full" />
                      <Skeleton className="h-3 w-3/4" />
                    </Card>
                  ))}
                </div>
              ) : isErrorReviews ? (
                <div className="p-3 rounded-xl border border-destructive/30 bg-destructive/10 text-destructive flex items-center justify-between gap-2 text-xs">
                  <span>Gagal memuat ulasan.</span>
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => refetchReviews()}
                    className="h-6 text-xs gap-1"
                  >
                    <RefreshCw className="size-3" />
                    <span>Coba Lagi</span>
                  </Button>
                </div>
              ) : reviews.length === 0 ? (
                <div className="py-6 text-center text-xs text-muted-foreground">
                  Jadilah yang pertama memberikan ulasan untuk kost ini!
                </div>
              ) : (
                reviews.map((rev) => (
                  <Card
                    key={rev.id}
                    className="p-3 border-border/70 shadow-none space-y-2"
                  >
                    <div className="flex items-start justify-between gap-2">
                      <div className="flex items-center gap-2">
                        <div className="size-7 rounded-full bg-primary/10 text-primary font-bold text-xs flex items-center justify-center">
                          {(rev.userName || "U").charAt(0).toUpperCase()}
                        </div>
                        <div>
                          <div className="font-semibold text-xs text-foreground">
                            {rev.userName || "Penghuni Kost"}
                          </div>
                        </div>
                      </div>

                      <div className="flex items-center gap-0.5 text-amber-500">
                        <Star className="size-3 fill-amber-500" />
                        <span className="text-xs font-bold text-foreground">
                          {rev.rating ?? 5}
                        </span>
                      </div>
                    </div>

                    {rev.comment && (
                      <p className="text-xs text-muted-foreground leading-relaxed">
                        "{rev.comment}"
                      </p>
                    )}

                    {rev.images && rev.images.length > 0 && (
                      <div className="flex gap-1.5 pt-1 overflow-x-auto no-scrollbar">
                        {rev.images.map((img, idx) => (
                          <img
                            key={img.id || idx}
                            src={img.thumbnailPath || img.imagePath}
                            alt={img.caption || "Foto ulasan"}
                            className="size-14 rounded-md object-cover border"
                          />
                        ))}
                      </div>
                    )}

                    <div className="text-[10px] text-muted-foreground/80 pt-0.5">
                      {formatReviewDate(rev.createdAt)}
                    </div>
                  </Card>
                ))
              )}
            </div>
          </div>
        )}
      </SidebarContent>
    </div>
  );
}

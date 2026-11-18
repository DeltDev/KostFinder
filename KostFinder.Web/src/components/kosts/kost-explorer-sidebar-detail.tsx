import {
  getApiKostsByIdOptions,
  getApiReviewsKostByKostIdOptions,
} from "@/api/@tanstack/react-query.gen";
import type { KostSummaryDto, OfficeResponseDto } from "@/api/types.gen";
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import {
  Carousel,
  CarouselContent,
  CarouselItem,
  CarouselNext,
  CarouselPrevious,
  type CarouselApi,
} from "@/components/ui/carousel";
import { Separator } from "@/components/ui/separator";
import { SidebarContent, SidebarHeader } from "@/components/ui/sidebar";
import { Skeleton } from "@/components/ui/skeleton";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { useQuery } from "@tanstack/react-query";
import { Link, useNavigate } from "@tanstack/react-router";
import { useAuth, useOsrmRoute } from "@/hooks";
import { getImageUrl } from "@/lib/image";
import { KostReviewDialog } from "./kost-review-dialog";
import { DeleteKostReviewDialog } from "./delete-kost-review-dialog";
import { KostUserReviewCard } from "./kost-user-review-card";
import { cn } from "cn";
import {
  AlertCircle,
  ArrowLeft,
  ArrowUpRight,
  Bed,
  Building2,
  CheckCircle2,
  ExternalLink,
  Maximize2,
  MessageCircle,
  Navigation,
  RefreshCw,
  ShieldCheck,
  Sparkles,
  Star,
} from "lucide-react";
import { useEffect, useMemo, useState } from "react";
import { formatDistance, formatDuration, formatPrice } from "./utils";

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
  const [carouselApi, setCarouselApi] = useState<CarouselApi>();
  const [currentSlide, setCurrentSlide] = useState(0);

  const {
    distanceMeters: osrmDistanceMeters,
    durationSeconds: osrmDurationSeconds,
    isFallback: isRouteFallback,
  } = useOsrmRoute(selectedOffice, kost);

  const displayDistanceMeters =
    !isRouteFallback && osrmDistanceMeters != null
      ? osrmDistanceMeters
      : distanceMeters;

  const { user, isAuthenticated } = useAuth();
  const navigate = useNavigate();
  const [isReviewDialogOpen, setIsReviewDialogOpen] = useState(false);
  const [reviewToEdit, setReviewToEdit] = useState<import("@/api/types.gen").PublicReviewDto | null>(null);
  const [isDeleteDialogOpen, setIsDeleteDialogOpen] = useState(false);
  const [isDeletedLocally, setIsDeletedLocally] = useState(false);
  const [localUserReview, setLocalUserReview] = useState<import("@/api/types.gen").PublicReviewDto | null>(null);

  useEffect(() => {
    setLocalUserReview(null);
    setReviewToEdit(null);
    setIsDeletedLocally(false);
  }, [kost.id]);

  useEffect(() => {
    if (!carouselApi) return;
    setCurrentSlide(carouselApi.selectedScrollSnap());
    const onSelect = () => {
      setCurrentSlide(carouselApi.selectedScrollSnap());
    };
    carouselApi.on("select", onSelect);
    return () => {
      carouselApi.off("select", onSelect);
    };
  }, [carouselApi]);

  useEffect(() => {
    carouselApi?.scrollTo(0);
  }, [kost.id, carouselApi]);

  const handleTabChange = (tab: "rooms" | "reviews") => {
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
  });

  // Images gallery sorted by display order
  const images = useMemo(() => {
    if (kostDetail?.images && kostDetail.images.length > 0) {
      return [...kostDetail.images].sort(
        (a, b) => (a.displayOrder ?? 0) - (b.displayOrder ?? 0),
      );
    }
    return [];
  }, [kostDetail?.images]);

  const displayImages = useMemo(() => {
    if (images.length > 0) return images;
    if (kost.primaryThumbnailUrl) {
      return [
        {
          id: "primary-thumb",
          imagePath: kost.primaryThumbnailUrl,
          caption: kost.name,
          thumbnailPath: kost.primaryThumbnailUrl,
        },
      ];
    }
    return [];
  }, [images, kost.primaryThumbnailUrl, kost.name]);

  // Review Summary statistics calculated from live public reviews
  const reviews = reviewsPaged?.items ?? [];
  const totalReviews = reviewsPaged?.totalCount ?? reviews.length;

  const currentUserReview = useMemo(() => {
    if (isDeletedLocally) return null;
    if (localUserReview) return localUserReview;
    if (!isAuthenticated || !user) return null;
    return (
      reviews.find(
        (r) =>
          r.userName?.trim().toLowerCase() === user.fullName?.trim().toLowerCase(),
      ) ?? null
    );
  }, [isDeletedLocally, localUserReview, isAuthenticated, user, reviews]);

  const otherReviews = useMemo(() => {
    if (!currentUserReview) return reviews;
    return reviews.filter(
      (r) => r.id !== currentUserReview.id && r !== currentUserReview,
    );
  }, [reviews, currentUserReview]);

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
    const waNumber = cleanPhone.startsWith("0")
      ? "62" + cleanPhone.slice(1)
      : cleanPhone;
    const message = encodeURIComponent(
      `Halo ${kostDetail?.contactName || "Pemilik Kost"}, saya melihat hunian "${kostDetail?.name || kost.name}" di KostFinder. Apakah saat ini masih ada kamar yang tersedia?`,
    );
    return `https://wa.me/${waNumber}?text=${message}`;
  }, [kostDetail, kost.name]);

  const type = kostDetail?.type ?? kost.type;
  const typeLabel =
    type === "Male" ? "Putra" : type === "Female" ? "Putri" : "Campur";

  const rooms = kostDetail?.rooms ?? [];
  const totalAvailableRooms =
    rooms.length > 0
      ? rooms.reduce((sum, r) => sum + (r.availableRooms ?? 0), 0)
      : (kost.availableRooms ?? 0);

  const availableRoomsCount = rooms.filter(
    (r) => (r.availableRooms ?? 0) > 0,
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
      {/* Top Navigation */}
      <SidebarHeader className="border-b">
        <div className="flex items-center justify-between gap-2">
          <Button
            variant="ghost"
            size="sm"
            onClick={onBack}
            className="gap-1.5 text-xs text-muted-foreground hover:text-foreground cursor-pointer"
          >
            <ArrowLeft className="size-4" />
            <span>Kembali ke daftar</span>
          </Button>

          {isLoadingDetail && (
            <span className="text-xs text-muted-foreground animate-pulse">
              Memperbarui...
            </span>
          )}
        </div>
      </SidebarHeader>

      {/* Scrollable Detail Body */}
      <SidebarContent className="flex-1 overflow-y-auto p-4 flex flex-col gap-4">
        {/* Error Alert */}
        {isErrorDetail && (
          <Alert variant="destructive">
            <AlertCircle />
            <AlertTitle>Gagal memuat detail kost</AlertTitle>
            <AlertDescription className="flex items-center justify-between gap-2">
              <span>Terjadi kendala saat memuat data lengkap kost.</span>
              <Button
                variant="outline"
                size="xs"
                onClick={() => refetchDetail()}
                className="cursor-pointer"
              >
                <RefreshCw />
                <span>Coba Lagi</span>
              </Button>
            </AlertDescription>
          </Alert>
        )}

        {/* Photo Gallery Carousel */}
        <div className="flex flex-col gap-2">
          <Carousel setApi={setCarouselApi} className="w-full relative">
            <CarouselContent>
              {displayImages.length > 0 ? (
                displayImages.map((img, idx) => (
                  <CarouselItem key={img.id || idx}>
                    <div className="relative aspect-[16/10] w-full rounded-xl overflow-hidden border bg-muted">
                      <img
                        src={getImageUrl(img.imagePath)}
                        alt={img.caption || `${kost.name} - ${idx + 1}`}
                        className="size-full object-cover"
                      />
                    </div>
                  </CarouselItem>
                ))
              ) : (
                <CarouselItem>
                  <div className="relative aspect-[16/10] w-full rounded-xl overflow-hidden border bg-muted flex flex-col items-center justify-center gap-2 text-muted-foreground">
                    <Building2 className="size-10 opacity-30" />
                    <span className="text-xs">Foto kost belum tersedia</span>
                  </div>
                </CarouselItem>
              )}
            </CarouselContent>

            {/* Type & Availability Badges */}
            <div className="absolute top-2.5 left-2.5 flex items-center gap-1.5 pointer-events-none">
              <Badge variant="secondary">{typeLabel}</Badge>
              {totalAvailableRooms > 0 ? (
                <Badge variant="outline">
                  {totalAvailableRooms} kamar kosong
                </Badge>
              ) : (
                <Badge variant="destructive">Kamar Penuh</Badge>
              )}
            </div>

            {/* Navigation Controls */}
            {displayImages.length > 1 && (
              <>
                <CarouselPrevious className="left-2" />
                <CarouselNext className="right-2" />

                <div className="absolute bottom-2.5 right-2.5 pointer-events-none">
                  <Badge variant="secondary">
                    {currentSlide + 1} / {displayImages.length}
                  </Badge>
                </div>
              </>
            )}
          </Carousel>

          {/* Multiple Image Thumbnail Strip */}
          {displayImages.length > 1 && (
            <div className="flex items-center gap-2 overflow-x-auto pb-1 no-scrollbar">
              {displayImages.map((img, idx) => (
                <button
                  key={img.id || idx}
                  type="button"
                  onClick={() => carouselApi?.scrollTo(idx)}
                  className={cn(
                    "relative size-14 rounded-lg overflow-hidden border-2 shrink-0 transition-all cursor-pointer",
                    currentSlide === idx
                      ? "border-primary"
                      : "border-transparent opacity-70 hover:opacity-100",
                  )}
                >
                  <img
                    src={getImageUrl(img.thumbnailPath || img.imagePath)}
                    alt={img.caption || `Foto ${idx + 1}`}
                    className="size-full object-cover"
                  />
                </button>
              ))}
            </div>
          )}
        </div>

        {/* Title, Address & Quick Metrics */}
        <div className="flex flex-col gap-2">
          <h2 className="font-heading text-lg font-bold tracking-tight text-foreground line-clamp-2">
            {kostDetail?.name || kost.name}
          </h2>

          <p className="text-xs text-muted-foreground line-clamp-2 leading-relaxed">
            {kostDetail?.address || kost.address || "Salatiga, Jawa Tengah"}
          </p>

          <div className="flex flex-wrap items-center gap-x-3 gap-y-1 text-xs text-muted-foreground pt-1">
            <div className="flex items-center gap-1 text-amber-500 font-semibold">
              <Star className="size-3.5 fill-amber-500 text-amber-500" />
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
                {formatDistance(displayDistanceMeters)}{" "}
                {selectedOffice ? `ke ${selectedOffice.name}` : ""}
                {osrmDurationSeconds != null && !isRouteFallback
                  ? ` (~${formatDuration(osrmDurationSeconds)})`
                  : ""}
              </span>
            </div>
          </div>

          {/* Monthly Price Box */}
          <div className="pt-2 flex items-baseline justify-between border-t mt-1">
            <div>
              <span className="text-xs text-muted-foreground">Mulai dari</span>
              <div className="text-xl font-bold text-foreground tracking-tight">
                {formatPrice(
                  kostDetail?.basePriceMonthly ?? kost.basePriceMonthly ?? 0,
                )}
                <span className="text-xs font-normal text-muted-foreground">
                  {" "}
                  / bulan
                </span>
              </div>
            </div>

            {(kostDetail?.gmapsUrl ||
              (kost.latitude != null && kost.longitude != null)) && (
              <a
                href={
                  kostDetail?.gmapsUrl ||
                  `https://www.google.com/maps/search/?api=1&query=${kost.latitude},${kost.longitude}`
                }
                target="_blank"
                rel="noopener noreferrer"
                className="inline-flex items-center gap-1 text-xs font-medium text-primary hover:underline cursor-pointer"
              >
                <ExternalLink className="size-3" />
                <span>Google Maps</span>
              </a>
            )}
          </div>
        </div>

        {/* Tentang Kost */}
        {kostDetail?.description?.trim() ? (
          <div className="flex flex-col gap-1.5">
            <h3 className="text-xs font-semibold text-foreground">
              Tentang Kost
            </h3>
            <p className="text-xs text-muted-foreground whitespace-pre-line leading-relaxed">
              {kostDetail.description}
            </p>
          </div>
        ) : null}

        {/* Fasilitas Hunian */}
        {kostDetail?.facilities && kostDetail.facilities.length > 0 && (
          <div className="flex flex-col gap-2">
            <div className="text-xs font-semibold text-foreground flex items-center justify-between">
              <span>Fasilitas Hunian</span>
              <span className="text-xs text-muted-foreground font-normal">
                {kostDetail.facilities.length} fasilitas
              </span>
            </div>
            <div className="flex flex-wrap gap-1.5">
              {kostDetail.facilities.map((fac) => (
                <Badge
                  key={fac.id || fac.facilityId}
                  variant="secondary"
                  className="gap-1 font-normal"
                >
                  <CheckCircle2 className="size-3 text-primary" />
                  <span>{fac.name}</span>
                </Badge>
              ))}
            </div>
          </div>
        )}

        {/* Action Buttons: WhatsApp & Full Page */}
        <div className="flex flex-col gap-2">
          {waUrl && (
            <Button
              render={
                <a href={waUrl} target="_blank" rel="noopener noreferrer" />
              }
              className="w-full gap-2 cursor-pointer"
            >
              <MessageCircle className="size-4" />
              <span>
                Hubungi Pemilik ({kostDetail?.contactName || "WhatsApp"})
              </span>
            </Button>
          )}

          <Button
            render={
              <Link
                to="/kosts/$kostId"
                params={{ kostId: kost.id ?? "detail" }}
                target="_blank"
                rel="noopener noreferrer"
              />
            }
            variant="outline"
            className="w-full gap-2 cursor-pointer"
          >
            <span>Lihat Halaman Lengkap</span>
            <ArrowUpRight className="size-4" />
          </Button>
        </div>

        <Separator />

        {/* Tabs: Kamar & Ulasan */}
        <Tabs
          value={activeTab}
          onValueChange={(val) => handleTabChange(val as "rooms" | "reviews")}
          className="w-full gap-3"
        >
          <TabsList className="w-full grid grid-cols-2">
            <TabsTrigger value="rooms" className="gap-1.5">
              <span>Pilihan Kamar</span>
              <Badge variant="secondary">{rooms.length}</Badge>
            </TabsTrigger>
            <TabsTrigger value="reviews" className="gap-1.5">
              <span>Ulasan</span>
              <Badge variant="secondary">{totalReviews}</Badge>
            </TabsTrigger>
          </TabsList>

          {/* TAB 1: Pilihan Kamar */}
          <TabsContent value="rooms" className="flex flex-col gap-3">
            {isLoadingDetail ? (
              <div className="flex flex-col gap-3">
                {[1, 2].map((i) => (
                  <Card key={i} size="sm">
                    <CardContent className="flex flex-row gap-3">
                      <Skeleton className="size-20 rounded-lg shrink-0" />
                      <div className="flex-1 flex flex-col gap-2 py-1">
                        <Skeleton className="h-4 w-3/4 rounded" />
                        <Skeleton className="h-3 w-1/2 rounded" />
                        <Skeleton className="h-4 w-1/3 rounded" />
                      </div>
                    </CardContent>
                  </Card>
                ))}
              </div>
            ) : rooms.length === 0 ? (
              <div className="py-8 text-center flex flex-col items-center justify-center gap-2 border border-dashed rounded-lg bg-muted/20 p-4">
                <Bed className="size-8 text-muted-foreground/40" />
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
                    <Card key={room.id} size="sm">
                      <CardContent className="flex flex-col gap-3">
                        <div className="flex gap-3">
                          {/* Room Thumbnail */}
                          <div className="relative size-20 rounded-lg overflow-hidden shrink-0 border bg-muted">
                            {roomThumb ? (
                              <img
                                src={getImageUrl(roomThumb)}
                                alt={room.name}
                                className="size-full object-cover"
                              />
                            ) : (
                              <div className="size-full flex items-center justify-center text-muted-foreground">
                                <Bed className="size-6 opacity-30" />
                              </div>
                            )}
                          </div>

                          {/* Room Details */}
                          <div className="flex-1 min-w-0 flex flex-col justify-between">
                            <div className="flex flex-col gap-1">
                              <div className="flex items-start justify-between gap-1">
                                <div className="font-semibold text-xs text-foreground truncate">
                                  {room.name}
                                </div>
                                <Badge
                                  variant={
                                    isAvailable ? "secondary" : "destructive"
                                  }
                                >
                                  {isAvailable
                                    ? `${room.availableRooms} Kamar`
                                    : "Penuh"}
                                </Badge>
                              </div>

                              {(room.length != null || room.width != null) && (
                                <div className="flex items-center gap-1.5 text-xs text-muted-foreground">
                                  <Maximize2 className="size-3" />
                                  <span>
                                    {room.length ?? "-"} x {room.width ?? "-"} m
                                  </span>
                                </div>
                              )}
                            </div>

                            <div className="text-xs font-bold text-foreground">
                              {formatPrice(room.priceMonthly ?? 0)}
                              <span className="font-normal text-muted-foreground">
                                {" "}
                                / bulan
                              </span>
                            </div>
                          </div>
                        </div>

                        {/* Room Facilities preview */}
                        {room.facilities && room.facilities.length > 0 && (
                          <div className="flex flex-wrap gap-1 border-t pt-2">
                            {room.facilities.slice(0, 3).map((fac) => (
                              <Badge
                                key={fac.id || fac.facilityId}
                                variant="outline"
                              >
                                {fac.name}
                              </Badge>
                            ))}
                            {room.facilities.length > 3 && (
                              <span className="text-xs text-muted-foreground self-center">
                                +{room.facilities.length - 3} lainnya
                              </span>
                            )}
                          </div>
                        )}
                      </CardContent>
                    </Card>
                  );
                })}
              </>
            )}
          </TabsContent>

          {/* TAB 2: Ulasan & Rating */}
          <TabsContent value="reviews" className="flex flex-col gap-3">
            {/* Review Summary Card */}
            {reviewSummary ? (
              <Card size="sm">
                <CardContent className="flex items-center gap-4">
                  <div className="text-center px-2">
                    <div className="text-2xl font-bold text-foreground">
                      {reviewSummary.averageRating}
                    </div>
                    <div className="flex items-center justify-center text-amber-500 mt-0.5">
                      {[...Array(5)].map((_, i) => (
                        <Star
                          key={i}
                          className="size-3 fill-amber-500 text-amber-500"
                        />
                      ))}
                    </div>
                    <div className="text-xs text-muted-foreground mt-0.5">
                      {reviewSummary.totalReviews} ulasan
                    </div>
                  </div>

                  <Separator orientation="vertical" className="h-10" />

                  <div className="flex-1 flex flex-col gap-1.5 text-xs">
                    <div className="flex items-center justify-between text-muted-foreground">
                      <span className="flex items-center gap-1.5">
                        <Sparkles className="size-3.5 text-primary" />{" "}
                        Kebersihan
                      </span>
                      <span className="font-semibold text-foreground">
                        {reviewSummary.cleanlinessRating} / 5
                      </span>
                    </div>
                    <div className="flex items-center justify-between text-muted-foreground">
                      <span className="flex items-center gap-1.5">
                        <ShieldCheck className="size-3.5 text-primary" />{" "}
                        Keamanan
                      </span>
                      <span className="font-semibold text-foreground">
                        {reviewSummary.safetyRating} / 5
                      </span>
                    </div>
                  </div>
                </CardContent>
              </Card>
            ) : (
              !isLoadingReviews && (
                <div className="py-6 text-center text-xs text-muted-foreground border border-dashed rounded-lg p-4">
                  Kost ini belum memiliki ulasan dari penghuni.
                </div>
              )
            )}

            {/* User Review / Write Review Action */}
            {currentUserReview ? (
              <div className="flex flex-col gap-1.5 pt-1">
                <KostUserReviewCard
                  review={currentUserReview}
                  onEdit={() => {
                    setReviewToEdit(currentUserReview);
                    setIsReviewDialogOpen(true);
                  }}
                  onDelete={() => setIsDeleteDialogOpen(true)}
                />

                <DeleteKostReviewDialog
                  open={isDeleteDialogOpen}
                  onOpenChange={setIsDeleteDialogOpen}
                  reviewId={currentUserReview.id}
                  kostName={kost.name}
                  onConfirm={async () => {
                    setIsDeletedLocally(true);
                    setLocalUserReview(null);
                    setReviewToEdit(null);
                    refetchReviews();
                  }}
                />
              </div>
            ) : (
              <div className="flex items-center justify-center py-1">
                <Button
                  variant="outline"
                  className="gap-2 cursor-pointer"
                  onClick={() => {
                    if (!isAuthenticated) {
                      navigate({ to: "/auth/login" });
                      return;
                    }
                    setReviewToEdit(null);
                    setIsReviewDialogOpen(true);
                  }}
                >
                  <Star className="size-4 fill-amber-500 text-amber-500" />
                  <span>Tulis Ulasan</span>
                </Button>
              </div>
            )}

            <KostReviewDialog
              open={isReviewDialogOpen}
              onOpenChange={(nextOpen) => {
                setIsReviewDialogOpen(nextOpen);
                if (!nextOpen) {
                  setReviewToEdit(null);
                }
              }}
              kostId={kost.id ?? ""}
              kostName={kost.name}
              review={reviewToEdit}
              onSuccess={(reviewData) => {
                if (reviewToEdit) {
                  // Edit existing review
                  setLocalUserReview({
                    ...reviewToEdit,
                    rating: reviewData.rating,
                    cleanlinessRating: reviewData.cleanlinessRating,
                    safetyRating: reviewData.safetyRating,
                    comment: reviewData.comment,
                    images: reviewData.images.map((img, idx) => ({
                      id: `updated-img-${idx}`,
                      imagePath: img.imagePath,
                      thumbnailPath: img.thumbnailPath,
                      caption: img.caption,
                    })),
                  });
                } else {
                  // Create new review
                  setIsDeletedLocally(false);
                  setLocalUserReview({
                    id: `local-${Date.now()}`,
                    userName: user?.fullName || "Saya",
                    rating: reviewData.rating,
                    cleanlinessRating: reviewData.cleanlinessRating,
                    safetyRating: reviewData.safetyRating,
                    comment: reviewData.comment,
                    images: reviewData.images.map((img, idx) => ({
                      id: `local-img-${idx}`,
                      imagePath: img.imagePath,
                      thumbnailPath: img.thumbnailPath,
                      caption: img.caption,
                    })),
                    createdAt: new Date().toISOString(),
                  });
                }
                refetchReviews();
              }}
            />

            {/* List of Reviews */}
            <div className="flex flex-col gap-3 pt-1">
              {isLoadingReviews ? (
                <div className="flex flex-col gap-3">
                  {[1, 2].map((i) => (
                    <Card key={i} size="sm">
                      <CardContent className="flex flex-col gap-2">
                        <div className="flex items-center gap-2">
                          <Skeleton className="size-7 rounded-full" />
                          <Skeleton className="h-3 w-28 rounded" />
                        </div>
                        <Skeleton className="h-3 w-full rounded" />
                        <Skeleton className="h-3 w-3/4 rounded" />
                      </CardContent>
                    </Card>
                  ))}
                </div>
              ) : isErrorReviews ? (
                <Alert variant="destructive">
                  <AlertCircle />
                  <AlertTitle>Gagal memuat ulasan</AlertTitle>
                  <AlertDescription className="flex items-center justify-between gap-2">
                    <span>Terjadi kendala saat memuat data ulasan.</span>
                    <Button
                      variant="outline"
                      size="xs"
                      onClick={() => refetchReviews()}
                      className="cursor-pointer"
                    >
                      <RefreshCw />
                      <span>Coba Lagi</span>
                    </Button>
                  </AlertDescription>
                </Alert>
              ) : otherReviews.length === 0 ? (
                !currentUserReview && (
                  <div className="py-6 text-center text-xs text-muted-foreground">
                    Jadilah yang pertama memberikan ulasan untuk kost ini!
                  </div>
                )
              ) : (
                otherReviews.map((rev) => (
                  <Card key={rev.id} size="sm">
                    <CardContent className="flex flex-col gap-2">
                      <div className="flex items-start justify-between gap-2">
                        <div className="flex items-center gap-2">
                          <div className="size-7 rounded-full bg-muted text-foreground font-semibold text-xs flex items-center justify-center">
                            {(rev.userName || "U").charAt(0).toUpperCase()}
                          </div>
                          <div className="font-semibold text-xs text-foreground">
                            {rev.userName || "Penghuni Kost"}
                          </div>
                        </div>

                        <div className="flex items-center gap-0.5 text-amber-500">
                          <Star className="size-3 fill-amber-500 text-amber-500" />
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
                              src={getImageUrl(img.thumbnailPath || img.imagePath)}
                              alt={img.caption || "Foto ulasan"}
                              className="size-14 rounded-md object-cover border"
                            />
                          ))}
                        </div>
                      )}

                      <div className="text-xs text-muted-foreground pt-0.5">
                        {formatReviewDate(rev.createdAt)}
                      </div>
                    </CardContent>
                  </Card>
                ))
              )}
            </div>

          </TabsContent>
        </Tabs>
      </SidebarContent>
    </div>
  );
}

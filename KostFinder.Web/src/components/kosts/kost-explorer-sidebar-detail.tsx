import {
  getApiKostsByIdOptions,
} from "@/api/@tanstack/react-query.gen";
import type {
  KostSummaryDto,
  OfficeResponseDto,
  PublicReviewDto,
  RoomDetailResponseDto,
} from "@/api/types.gen";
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
import {
  kostDetailMessages,
  kostDetailValueMessages,
} from "@/i18n/messages/kost-detail";
import {
  publicKostMessages,
  publicKostValueMessages,
} from "@/i18n/messages/public-kosts";
import { useQuery } from "@tanstack/react-query";
import {
  Link,
  useNavigate,
  useRouterState,
} from "@tanstack/react-router";
import { useAuth, useInfiniteScroll, useOsrmRoute } from "@/hooks";
import { getLoginRedirectTarget } from "@/lib/auth-redirect";
import { getImageUrl } from "@/lib/image";
import { KostReviewDialog } from "./kost-review-dialog";
import { DeleteKostReviewDialog } from "./delete-kost-review-dialog";
import { KostUserReviewCard } from "./kost-user-review-card";
import {
  KostGalleryDialog,
  type KostGalleryImage,
} from "./kost-gallery-dialog";
import { getReviewPermissions, resolveMyReview } from "./review-identity";
import { useKostReviews } from "./use-kost-reviews";
import { cn } from "cn";
import {
  AlertCircle,
  ArrowLeft,
  ArrowUpRight,
  Bed,
  Building2,
  CheckCircle2,
  ExternalLink,
  Loader2,
  Maximize2,
  MessageCircle,
  Navigation,
  RefreshCw,
  ShieldCheck,
  Sparkles,
  Star,
} from "lucide-react";
import { useEffect, useMemo, useRef, useState } from "react";
import { useIntl } from "react-intl";
import { formatAverage, formatDistance } from "./utils";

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
  const [carouselGalleryIndex, setCarouselGalleryIndex] = useState<number | null>(
    null,
  );
  const [roomGallery, setRoomGallery] = useState<{
    images: KostGalleryImage[];
    title: string;
    index: number;
  } | null>(null);
  const [reviewGallery, setReviewGallery] = useState<{
    review: PublicReviewDto;
    index: number;
  } | null>(null);

  const intl = useIntl();

  const getRoomImages = (room: RoomDetailResponseDto): KostGalleryImage[] =>
    [...(room.images ?? [])]
      .sort((a, b) => (a.displayOrder ?? 0) - (b.displayOrder ?? 0))
      .map((img) => ({
        src: getImageUrl(img.imagePath || img.thumbnailPath),
        thumbnail: getImageUrl(img.thumbnailPath || img.imagePath),
        caption: img.caption?.trim() || undefined,
      }))
      .filter((image) => Boolean(image.src));

  // One mapping drives both the thumbnails and the gallery so their indices stay in sync.
  const getReviewImages = (review: PublicReviewDto) =>
    (review.images ?? [])
      .map((img) => ({
        src: getImageUrl(img.imagePath || img.thumbnailPath),
        thumbnail: getImageUrl(img.thumbnailPath || img.imagePath),
        caption:
          img.caption ||
          intl.formatMessage(kostDetailMessages.reviewPhotoCaption),
      }))
      .filter((image) => Boolean(image.src));

  const formatPrice = (price: number) => {
    return intl.formatNumber(price, {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    });
  };

  const formatDuration = (seconds: number) => {
    const minutes = Math.round(seconds / 60);
    if (minutes < 1) {
      return intl.formatMessage(
        publicKostValueMessages.durationLessThanMinute
      );
    }
    if (minutes >= 60) {
      const hours = Math.floor(minutes / 60);
      const remainingMins = minutes % 60;
      return remainingMins > 0
        ? intl.formatMessage(publicKostValueMessages.durationHoursMinutes, {
            hours,
            minutes: remainingMins,
          })
        : intl.formatMessage(publicKostValueMessages.durationHours, {
            hours,
          });
    }
    return intl.formatMessage(publicKostValueMessages.durationMinutes, {
      minutes,
    });
  };

  const formatReviewDate = (isoString?: string) => {
    if (!isoString) return "";
    try {
      return intl.formatDate(new Date(isoString), {
        day: "numeric",
        month: "short",
        year: "numeric",
      });
    } catch {
      return isoString;
    }
  };

  const {
    distanceMeters: osrmDistanceMeters,
    durationSeconds: osrmDurationSeconds,
    isFallback: isRouteFallback,
  } = useOsrmRoute(selectedOffice, kost);

  const displayDistanceMeters =
    !isRouteFallback && osrmDistanceMeters != null
      ? osrmDistanceMeters
      : distanceMeters;

  const { user } = useAuth();
  const navigate = useNavigate();
  const currentLocation = useRouterState({ select: (s) => s.location });
  const [isReviewDialogOpen, setIsReviewDialogOpen] = useState(false);
  const [isEditingReview, setIsEditingReview] = useState(false);
  const [isDeleteDialogOpen, setIsDeleteDialogOpen] = useState(false);
  const loadMoreReviewsRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    setIsEditingReview(false);
    setIsReviewDialogOpen(false);
    setIsDeleteDialogOpen(false);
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

  // 2. Fetch the public reviews of this kost, page by page: GET /api/reviews/kost/{kostId}
  const {
    items: reviews,
    totalCount: totalReviews,
    summary: reviewSummary,
    isLoading: isLoadingReviews,
    isError: isErrorReviews,
    refetch: refetchReviews,
    hasNextPage,
    isFetchingNextPage,
    fetchNextPage,
  } = useKostReviews(kost.id);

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

  // Kept index-aligned with displayImages so a clicked slide opens the same photo in the lightbox.
  const galleryImages = useMemo(
    () =>
      displayImages.map((img) => ({
        src: getImageUrl(img.imagePath || img.thumbnailPath),
        caption: img.caption?.trim() || undefined,
      })),
    [displayImages],
  );

  // The signed-in author's review, resolved from the public listing (see resolveMyReview).
  const myReview = useMemo<PublicReviewDto | null>(
    () =>
      resolveMyReview(reviews, {
        kostId: kost.id ?? "",
        fullName: user?.fullName,
      }),
    [reviews, kost.id, user?.fullName],
  );

  const otherReviews = useMemo(() => {
    if (!myReview) return reviews;
    return reviews.filter((review) => review.id !== myReview.id);
  }, [reviews, myReview]);

  const permissions = getReviewPermissions(user, myReview);

  useInfiniteScroll(loadMoreReviewsRef, {
    enabled: hasNextPage && !isFetchingNextPage,
    onLoadMore: () => fetchNextPage(),
  });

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
      intl.formatMessage(publicKostValueMessages.detailWhatsAppMessage, {
        contactName:
          kostDetail?.contactName ||
          intl.formatMessage(publicKostMessages.detailOwnerFallback),
        kostName: kostDetail?.name || kost.name,
      }),
    );
    return `https://wa.me/${waNumber}?text=${message}`;
  }, [kostDetail, kost.name]);

  const type = kostDetail?.type ?? kost.type;
  const typeLabel =
    type === "Male"
      ? intl.formatMessage(publicKostMessages.typeMale)
      : type === "Female"
        ? intl.formatMessage(publicKostMessages.typeFemale)
        : intl.formatMessage(publicKostMessages.typeMixed);

  const rooms = kostDetail?.rooms ?? [];
  const totalAvailableRooms =
    rooms.length > 0
      ? rooms.reduce((sum, r) => sum + (r.availableRooms ?? 0), 0)
      : (kost.availableRooms ?? 0);

  const availableRoomsCount = rooms.filter(
    (r) => (r.availableRooms ?? 0) > 0,
  ).length;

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
            <span>{intl.formatMessage(publicKostMessages.detailBackToList)}</span>
          </Button>

          {isLoadingDetail && (
            <span className="text-xs text-muted-foreground animate-pulse">
              {intl.formatMessage(publicKostMessages.detailUpdating)}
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
            <AlertTitle>
              {intl.formatMessage(publicKostMessages.detailLoadErrorTitle)}
            </AlertTitle>
            <AlertDescription className="flex items-center justify-between gap-2">
              <span>
                {intl.formatMessage(
                  publicKostMessages.detailLoadErrorDescription
                )}
              </span>
              <Button
                variant="outline"
                size="xs"
                onClick={() => refetchDetail()}
                className="cursor-pointer"
              >
                <RefreshCw />
                <span>
                  {intl.formatMessage(publicKostMessages.commonRetry)}
                </span>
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
                    <button
                      type="button"
                      onClick={() => setCarouselGalleryIndex(idx)}
                      aria-label={intl.formatMessage(
                        kostDetailValueMessages.galleryViewPhoto,
                        { index: idx + 1, total: displayImages.length },
                      )}
                      className="group relative block aspect-[16/10] w-full cursor-zoom-in overflow-hidden rounded-xl border bg-muted outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-inset"
                    >
                      <img
                        src={getImageUrl(img.imagePath || img.thumbnailPath)}
                        alt={img.caption || `${kost.name} - ${idx + 1}`}
                        className="size-full object-cover transition-transform duration-300 group-hover:scale-105"
                      />
                      <span className="pointer-events-none absolute inset-0 flex items-center justify-center bg-black/30 text-white opacity-0 transition-opacity group-hover:opacity-100 group-focus-visible:opacity-100">
                        <Maximize2 className="size-6" />
                      </span>
                    </button>
                  </CarouselItem>
                ))
              ) : (
                <CarouselItem>
                  <div className="relative aspect-[16/10] w-full rounded-xl overflow-hidden border bg-muted flex flex-col items-center justify-center gap-2 text-muted-foreground">
                    <Building2 className="size-10 opacity-30" />
                    <span className="text-xs">
                      {intl.formatMessage(publicKostMessages.detailNoPhotos)}
                    </span>
                  </div>
                </CarouselItem>
              )}
            </CarouselContent>

            {/* Type & Availability Badges */}
            <div className="absolute top-2.5 left-2.5 flex items-center gap-1.5 pointer-events-none">
              <Badge variant="secondary">{typeLabel}</Badge>
              {totalAvailableRooms > 0 ? (
                <Badge
                  variant="outline"
                  className="border-emerald-500/40 bg-emerald-500/90 text-white"
                >
                  {intl.formatMessage(
                    publicKostValueMessages.commonRoomsAvailable,
                    { count: totalAvailableRooms }
                  )}
                </Badge>
              ) : (
                <Badge variant="destructive">
                  {intl.formatMessage(publicKostMessages.commonRoomsFull)}
                </Badge>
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
                    alt={
                      img.caption ||
                      intl.formatMessage(publicKostValueMessages.commonPhotoAlt, {
                        index: idx + 1,
                      })
                    }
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

          {(kostDetail?.isRecommended ?? kost.isRecommended) && (
            <Badge className="w-fit gap-1 text-[11px]">
              <Sparkles className="size-3" />
              <span>Rekomendasi HR</span>
            </Badge>
          )}

          <p className="text-xs text-muted-foreground line-clamp-2 leading-relaxed">
            {kostDetail?.address || kost.address || "Salatiga, Jawa Tengah"}
          </p>

          <div className="flex flex-wrap items-center gap-x-3 gap-y-1 text-xs text-muted-foreground pt-1">
            <div className="flex items-center gap-1 text-amber-500 font-semibold">
              <Star className="size-3.5 fill-amber-500 text-amber-500" />
              <span>
                {totalReviews === 0
                  ? intl.formatMessage(publicKostMessages.detailNew)
                  : formatAverage(reviewSummary.averageRating)}
              </span>
              <span className="text-muted-foreground font-normal">
                (
                {intl.formatMessage(
                  publicKostValueMessages.detailReviewsCount,
                  { count: totalReviews }
                )}
                )
              </span>
            </div>

            <span>•</span>

            <div className="flex items-center gap-1 text-primary font-medium truncate max-w-[240px]">
              <Navigation className="size-3 shrink-0" />
              <span className="truncate">
                {formatDistance(displayDistanceMeters)}{" "}
                {selectedOffice
                  ? intl.formatMessage(
                      publicKostValueMessages.detailDistanceToOffice,
                      { officeName: selectedOffice.name ?? "" }
                    )
                  : ""}
                {osrmDurationSeconds != null && !isRouteFallback
                  ? intl.formatMessage(
                      publicKostValueMessages.detailRouteDuration,
                      { duration: formatDuration(osrmDurationSeconds) }
                    )
                  : ""}
              </span>
            </div>
          </div>

          {/* Monthly Price Box */}
          <div className="pt-2 flex items-baseline justify-between border-t mt-1">
            <div>
              <span className="text-xs text-muted-foreground">
                {intl.formatMessage(publicKostMessages.commonStartingFrom)}
              </span>
              <div className="text-xl font-bold text-foreground tracking-tight">
                {formatPrice(
                  kostDetail?.basePriceMonthly ?? kost.basePriceMonthly ?? 0,
                )}
                <span className="text-xs font-normal text-muted-foreground">
                  {" "}
                  {intl.formatMessage(publicKostMessages.commonPerMonth)}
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
              {intl.formatMessage(publicKostMessages.detailAbout)}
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
              <span>
                {intl.formatMessage(publicKostMessages.detailFacilities)}
              </span>
              <span className="text-xs text-muted-foreground font-normal">
                {intl.formatMessage(
                  publicKostValueMessages.detailFacilitiesCount,
                  { count: kostDetail.facilities.length }
                )}
              </span>
            </div>
            <div className="flex flex-wrap gap-1.5">
              {kostDetail.facilities.map((fac) => (
                <Badge
                  key={fac.id ?? fac.name}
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
                {intl.formatMessage(
                  publicKostValueMessages.detailContactOwner,
                  { contact: kostDetail?.contactName || "WhatsApp" }
                )}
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
            <span>
              {intl.formatMessage(publicKostMessages.detailViewFullPage)}
            </span>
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
              <span>
                {intl.formatMessage(publicKostMessages.detailRoomOptions)}
              </span>
              <Badge variant="secondary">{rooms.length}</Badge>
            </TabsTrigger>
            <TabsTrigger value="reviews" className="gap-1.5">
              <span>
                {intl.formatMessage(publicKostMessages.detailReviewsTab)}
              </span>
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
                  {intl.formatMessage(publicKostMessages.detailNoRooms)}
                </p>
              </div>
            ) : (
              <>
                <div className="text-xs text-muted-foreground flex items-center justify-between">
                  <span>
                    {intl.formatMessage(
                      publicKostMessages.detailAvailableRoomTypes,
                    )}
                  </span>
                  <span className="font-semibold text-foreground">
                    {intl.formatMessage(
                      publicKostValueMessages.detailAvailableTypesCount,
                      { count: availableRoomsCount },
                    )}
                  </span>
                </div>

                {rooms.map((room) => {
                  const isAvailable = (room.availableRooms ?? 0) > 0;
                  const roomImages = getRoomImages(room);
                  const roomThumb = roomImages[0]?.thumbnail ?? roomImages[0]?.src;
                  const roomTitle =
                    room.name ||
                    intl.formatMessage(kostDetailMessages.roomFallback);

                  return (
                    <Card key={room.id} size="sm">
                      <CardContent className="flex flex-col gap-3">
                        <div className="flex gap-3">
                          {/* Room Thumbnail */}
                          <div className="relative size-20 rounded-lg overflow-hidden shrink-0 border bg-muted">
                            {roomThumb ? (
                              <button
                                type="button"
                                onClick={() =>
                                  setRoomGallery({
                                    images: roomImages,
                                    title: roomTitle,
                                    index: 0,
                                  })
                                }
                                aria-label={intl.formatMessage(
                                  kostDetailValueMessages.viewRoomPhotos,
                                  { count: roomImages.length, roomName: roomTitle },
                                )}
                                className="group relative block size-full cursor-zoom-in outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-inset"
                              >
                                <img
                                  src={roomThumb}
                                  alt={roomTitle}
                                  className="size-full object-cover transition-transform duration-300 group-hover:scale-105"
                                />
                                <span className="pointer-events-none absolute inset-0 flex items-center justify-center bg-black/30 text-white opacity-0 transition-opacity group-hover:opacity-100 group-focus-visible:opacity-100">
                                  <Maximize2 />
                                </span>
                                {roomImages.length > 1 && (
                                  <span className="pointer-events-none absolute right-1 bottom-1 rounded-full bg-black/60 px-1.5 text-[10px] font-medium text-white">
                                    {roomImages.length}
                                  </span>
                                )}
                              </button>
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
                                    ? intl.formatMessage(
                                        publicKostValueMessages.detailRoomCount,
                                        { count: room.availableRooms ?? 0 },
                                      )
                                    : intl.formatMessage(
                                        publicKostMessages.commonRoomsFull,
                                      )}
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
                                {intl.formatMessage(
                                  publicKostMessages.commonPerMonth,
                                )}
                              </span>
                            </div>
                          </div>
                        </div>

                        {/* Room Facilities preview */}
                        {room.facilities && room.facilities.length > 0 && (
                          <div className="flex flex-wrap gap-1 border-t pt-2">
                            {room.facilities.slice(0, 3).map((fac) => (
                              <Badge
                                key={fac.id ?? fac.name}
                                variant="outline"
                              >
                                {fac.name}
                              </Badge>
                            ))}
                            {room.facilities.length > 3 && (
                              <span className="text-xs text-muted-foreground self-center">
                                {intl.formatMessage(
                                  publicKostValueMessages.commonMoreItems,
                                  { count: room.facilities.length - 3 },
                                )}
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
            {totalReviews > 0 ? (
              <Card size="sm">
                <CardContent className="flex items-center gap-4">
                  <div className="text-center px-2">
                    <div className="text-2xl font-bold text-foreground">
                      {formatAverage(reviewSummary.averageRating)}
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
                      {hasNextPage
                        ? intl.formatMessage(
                            publicKostValueMessages.detailReviewsSummary,
                            {
                              shown: reviewSummary.totalReviews,
                              total: totalReviews,
                            },
                          )
                        : intl.formatMessage(
                            publicKostValueMessages.detailReviewsCount,
                            { count: totalReviews },
                          )}
                    </div>
                  </div>

                  <Separator orientation="vertical" className="h-10" />

                  <div className="flex-1 flex flex-col gap-1.5 text-xs">
                    <div className="flex items-center justify-between text-muted-foreground">
                      <span className="flex items-center gap-1.5">
                        <Sparkles className="size-3.5 text-primary" />{" "}
                        {intl.formatMessage(publicKostMessages.detailCleanliness)}
                      </span>
                      <span className="font-semibold text-foreground">
                        {formatAverage(reviewSummary.cleanlinessRating)} / 5
                      </span>
                    </div>
                    <div className="flex items-center justify-between text-muted-foreground">
                      <span className="flex items-center gap-1.5">
                        <ShieldCheck className="size-3.5 text-primary" />{" "}
                        {intl.formatMessage(publicKostMessages.detailSafety)}
                      </span>
                      <span className="font-semibold text-foreground">
                        {formatAverage(reviewSummary.safetyRating)} / 5
                      </span>
                    </div>
                  </div>
                </CardContent>
              </Card>
            ) : (
              !isLoadingReviews && (
                <div className="py-6 text-center text-xs text-muted-foreground border border-dashed rounded-lg p-4">
                  {intl.formatMessage(publicKostMessages.detailNoReviews)}
                </div>
              )
            )}

            {/* User Review / Write Review Action */}
            {myReview ? (
              <div className="flex flex-col gap-1.5 pt-1">
                <KostUserReviewCard
                  review={myReview}
                  onEdit={
                    permissions.canEdit
                      ? () => {
                          setIsEditingReview(true);
                          setIsReviewDialogOpen(true);
                        }
                      : undefined
                  }
                  onDelete={
                    permissions.canDelete
                      ? () => setIsDeleteDialogOpen(true)
                      : undefined
                  }
                />

                <DeleteKostReviewDialog
                  open={isDeleteDialogOpen}
                  onOpenChange={setIsDeleteDialogOpen}
                  reviewId={myReview.id}
                  kostId={kost.id ?? ""}
                  kostName={kost.name}
                  isStaff={permissions.isStaff}
                />
              </div>
            ) : permissions.canWrite ? (
              <div className="flex items-center justify-center py-1">
                <Button
                  variant="outline"
                  className="gap-2 cursor-pointer"
                  onClick={() => {
                    if (!permissions.isAuthenticated) {
                      navigate({
                        to: "/auth/login",
                        search: {
                          redirect: getLoginRedirectTarget(currentLocation),
                        },
                      });
                      return;
                    }
                    setIsEditingReview(false);
                    setIsReviewDialogOpen(true);
                  }}
                >
                  <Star className="size-4 fill-amber-500 text-amber-500" />
                  <span>
                    {intl.formatMessage(publicKostMessages.detailWriteReview)}
                  </span>
                </Button>
              </div>
            ) : null}

            <KostReviewDialog
              open={isReviewDialogOpen}
              onOpenChange={(nextOpen) => {
                setIsReviewDialogOpen(nextOpen);
                if (!nextOpen) setIsEditingReview(false);
              }}
              kostId={kost.id ?? ""}
              kostName={kost.name}
              review={isEditingReview ? myReview : null}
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
                  <AlertTitle>
                    {intl.formatMessage(
                      publicKostMessages.detailReviewsLoadErrorTitle,
                    )}
                  </AlertTitle>
                  <AlertDescription className="flex items-center justify-between gap-2">
                    <span>
                      {intl.formatMessage(
                        publicKostMessages.detailReviewsLoadErrorDescription,
                      )}
                    </span>
                    <Button
                      variant="outline"
                      size="xs"
                      onClick={() => refetchReviews()}
                      className="cursor-pointer"
                    >
                      <RefreshCw />
                      <span>
                        {intl.formatMessage(publicKostMessages.commonRetry)}
                      </span>
                    </Button>
                  </AlertDescription>
                </Alert>
              ) : otherReviews.length === 0 ? (
                !myReview && (
                  <div className="py-6 text-center text-xs text-muted-foreground">
                    {intl.formatMessage(publicKostMessages.detailFirstReview)}
                  </div>
                )
              ) : (
                otherReviews.map((rev) => {
                  const images = getReviewImages(rev);

                  return (
                    <Card key={rev.id} size="sm">
                      <CardContent className="flex flex-col gap-2">
                        <div className="flex items-start justify-between gap-2">
                          <div className="flex items-center gap-2">
                            <div className="size-7 rounded-full bg-muted text-foreground font-semibold text-xs flex items-center justify-center">
                              {(rev.userName || "U").charAt(0).toUpperCase()}
                            </div>
                            <div className="font-semibold text-xs text-foreground">
                              {rev.userName ||
                                intl.formatMessage(
                                  publicKostMessages.detailResidentFallback,
                                )}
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

                        {images.length > 0 && (
                          <div className="flex gap-1.5 pt-1 overflow-x-auto no-scrollbar">
                            {images.map((image, idx) => (
                              <button
                                key={`${image.src}-${idx}`}
                                type="button"
                                onClick={() =>
                                  setReviewGallery({ review: rev, index: idx })
                                }
                                aria-label={intl.formatMessage(
                                  kostDetailValueMessages.enlargeReviewPhoto,
                                  { index: idx + 1 },
                                )}
                                className="group relative size-14 shrink-0 cursor-zoom-in overflow-hidden rounded-md border bg-muted outline-none focus-visible:ring-2 focus-visible:ring-ring"
                              >
                                <img
                                  src={image.thumbnail}
                                  alt={image.caption}
                                  className="size-full object-cover transition-transform duration-300 group-hover:scale-105"
                                />
                                <span className="pointer-events-none absolute inset-0 flex items-center justify-center bg-black/30 text-white opacity-0 transition-opacity group-hover:opacity-100 group-focus-visible:opacity-100">
                                  <Maximize2 className="size-3.5" />
                                </span>
                              </button>
                            ))}
                          </div>
                        )}

                        <div className="text-xs text-muted-foreground pt-0.5">
                          {formatReviewDate(rev.createdAt)}
                        </div>
                      </CardContent>
                    </Card>
                  );
                })
              )}
            </div>

            {/* Auto load-more with a manual fallback */}
            {hasNextPage && (
              <div
                ref={loadMoreReviewsRef}
                className="flex flex-col items-center gap-1 pt-1"
              >
                {isFetchingNextPage ? (
                  <span className="flex items-center gap-1.5 text-[11px] text-muted-foreground">
                    <Loader2 className="size-3.5 animate-spin" />
                    {intl.formatMessage(
                      publicKostMessages.detailLoadingMoreReviews,
                    )}
                  </span>
                ) : (
                  <Button
                    variant="ghost"
                    size="sm"
                    onClick={() => fetchNextPage()}
                    className="cursor-pointer text-xs"
                  >
                    {intl.formatMessage(publicKostMessages.detailLoadMore)}
                  </Button>
                )}
              </div>
            )}

            {!hasNextPage && totalReviews > 0 && otherReviews.length > 0 && (
              <p className="text-center text-[11px] text-muted-foreground">
                {intl.formatMessage(publicKostMessages.detailAllReviewsShown)}
              </p>
            )}
          </TabsContent>
        </Tabs>
      </SidebarContent>

      {roomGallery && (
        <KostGalleryDialog
          images={roomGallery.images}
          index={roomGallery.index}
          open
          onOpenChange={(isOpen) => {
            if (!isOpen) setRoomGallery(null);
          }}
          onIndexChange={(index) =>
            setRoomGallery((current) =>
              current ? { ...current, index } : null,
            )
          }
          title={roomGallery.title}
        />
      )}

      {carouselGalleryIndex !== null && (
        <KostGalleryDialog
          images={galleryImages}
          index={carouselGalleryIndex}
          open
          onOpenChange={(isOpen) => {
            if (!isOpen) setCarouselGalleryIndex(null);
          }}
          onIndexChange={setCarouselGalleryIndex}
          title={kost.name}
        />
      )}

      {reviewGallery && (
        <KostGalleryDialog
          images={getReviewImages(reviewGallery.review)}
          index={reviewGallery.index}
          open
          onOpenChange={(isOpen) => {
            if (!isOpen) setReviewGallery(null);
          }}
          onIndexChange={(index) =>
            setReviewGallery((current) =>
              current ? { ...current, index } : null,
            )
          }
          title={intl.formatMessage(
            kostDetailValueMessages.reviewPhotoGalleryTitle,
            {
              name:
                reviewGallery.review.userName ||
                intl.formatMessage(kostDetailMessages.reviewResidentFallback),
            },
          )}
        />
      )}
    </div>
  );
}

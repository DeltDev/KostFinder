import { getApiKostsFeaturedOptions } from "@/api/@tanstack/react-query.gen";
import { Reveal } from "@/components/animation";
import {
  buildFeaturedOfficeGroups,
  formatDistance,
  formatPrice,
  type FeaturedKostCardItem,
} from "@/components/kosts";
import { Skeleton } from "@/components/ui/skeleton";
import { getImageUrl } from "@/lib/image";
import { homeMessages, homeValueMessages } from "@/i18n/messages";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Progress } from "@/components/ui/progress";
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import {
  Carousel,
  CarouselContent,
  CarouselItem,
  CarouselNext,
  CarouselPrevious,
  type CarouselApi,
} from "@/components/ui/carousel";
import { useQuery } from "@tanstack/react-query";
import { Link } from "@tanstack/react-router";
import { Building2, Compass, MapPin, MessageCircle } from "lucide-react";
import {
  useEffect,
  useMemo,
  useRef,
  useState,
  type CSSProperties,
} from "react";
import { useIntl } from "react-intl";

const AUTOPLAY_MS = 9_000;

// The featured endpoint only exposes thumbnail paths; stored full images share the same
// name without the `_thumb` suffix.
function toFullImageUrl(path: string): string {
  return path.replace(/_thumb\.webp(?=$|[?#])/i, ".webp");
}

interface FeaturedKostCardProps {
  kost: FeaturedKostCardItem;
}

function FeaturedKostCard({ kost }: FeaturedKostCardProps) {
  const intl = useIntl();
  const typeLabel =
    kost.type === "Male"
      ? homeMessages.kostTypeMale
      : kost.type === "Female"
        ? homeMessages.kostTypeFemale
        : homeMessages.kostTypeMixed;

  return (
    <Card className="relative pt-0 flex flex-col h-full justify-between">
      <div className="relative h-48 w-full shrink-0 rounded-t-xl bg-muted">
        <div className="absolute inset-0 flex flex-col items-center justify-center gap-2 text-muted-foreground">
          <Building2 className="size-10 opacity-30" />
          <span className="text-xs">
            {intl.formatMessage(homeMessages.featuredNoPhoto)}
          </span>
        </div>
        {kost.primaryImage ? (
          <img
            src={getImageUrl(toFullImageUrl(kost.primaryImage))}
            alt={kost.name}
            className="absolute inset-0 size-full rounded-t-xl object-cover"
            loading="lazy"
            onError={(event) => {
              event.currentTarget.style.display = "none";
            }}
          />
        ) : null}
      </div>

      <CardHeader className="space-y-2">
        <div className="flex items-center justify-between gap-2">
          <Badge variant="outline" className="shrink-0 font-medium">
            {intl.formatMessage(typeLabel)}
          </Badge>
          <span className="flex items-center gap-1 text-xs font-medium text-muted-foreground shrink-0">
            <MapPin className="size-3 text-primary shrink-0" />
            {intl.formatMessage(homeValueMessages.featuredDistanceToOffice, {
              distance: formatDistance(kost.distanceMeters),
            })}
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
          {kost.facilities.slice(0, 3).map((facility) => (
            <Badge
              key={facility}
              variant="secondary"
              className="text-xs font-normal"
            >
              {facility}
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
            {intl.formatMessage(homeValueMessages.roomsAvailable, {
              count: kost.availableRooms,
            })}
          </div>
        </div>
        <Button
          variant="outline"
          size="sm"
          className="relative z-20"
          onClick={() => {
            const msg = encodeURIComponent(
              intl.formatMessage(homeValueMessages.whatsappInquiry, {
                kostName: kost.name,
              }),
            );
            window.open(
              `https://wa.me/${kost.contactNumber}?text=${msg}`,
              "_blank",
            );
          }}
        >
          <MessageCircle data-icon="inline-start" />
          {intl.formatMessage(homeMessages.contact)}
        </Button>
      </CardFooter>
      <Link
        to="/kosts"
        search={{ kostId: kost.id }}
        aria-label={intl.formatMessage(homeValueMessages.featuredViewDetail, {
          kostName: kost.name,
        })}
        className="absolute inset-0 z-10 rounded-xl focus-visible:ring-2 focus-visible:ring-ring focus-visible:outline-none"
      />
    </Card>
  );
}

/** Featured kosts grouped per office; the heading follows whichever slide is active. */
export function FeaturedKostsCarousel() {
  const intl = useIntl();
  const [api, setApi] = useState<CarouselApi>();
  const [activeIndex, setActiveIndex] = useState(0);
  const [isHovered, setIsHovered] = useState(false);
  const [isTouching, setIsTouching] = useState(false);
  const [reducedMotion] = useState(
    () =>
      typeof window !== "undefined" &&
      window.matchMedia("(prefers-reduced-motion: reduce)").matches,
  );
  const remainingRef = useRef(AUTOPLAY_MS);
  const startedAtRef = useRef(0);
  const isPaused = isHovered || isTouching;

  const { data, isPending, isError } = useQuery({
    ...getApiKostsFeaturedOptions(),
    staleTime: 1000 * 60 * 5,
  });
  const groups = useMemo(() => buildFeaturedOfficeGroups(data?.offices), [data]);

  useEffect(() => {
    if (!api) return;
    const sync = () => setActiveIndex(api.selectedScrollSnap());
    sync();
    api.on("select", sync);
    return () => {
      api.off("select", sync);
    };
  }, [api]);

  useEffect(() => {
    remainingRef.current = AUTOPLAY_MS;
  }, [activeIndex]);

  // Pausing keeps the unused time so the CSS bar and the timer stay in sync.
  useEffect(() => {
    if (!api || reducedMotion) return;
    if (isPaused) {
      if (startedAtRef.current > 0) {
        remainingRef.current = Math.max(
          0,
          remainingRef.current - (performance.now() - startedAtRef.current),
        );
      }
      return;
    }
    startedAtRef.current = performance.now();
    const timer = window.setTimeout(() => api.scrollNext(), remainingRef.current);
    return () => window.clearTimeout(timer);
  }, [api, activeIndex, isPaused, reducedMotion]);

  const active = groups[activeIndex] ?? groups[0];

  return (
    <>
      <Reveal>
        <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-4">
          <div className="flex flex-col gap-1" aria-live="polite">
            <h2 className="text-2xl sm:text-3xl font-bold tracking-tight text-foreground">
              {isPending ? (
                <Skeleton className="h-9 w-72" />
              ) : active ? (
                intl.formatMessage(homeValueMessages.featuredOfficeTitle, {
                  city: active.city,
                })
              ) : (
                intl.formatMessage(homeMessages.featuredTitle)
              )}
            </h2>
            <div className="text-sm sm:text-base text-muted-foreground">
              {isPending ? (
                <Skeleton className="h-5 w-80" />
              ) : active ? (
                intl.formatMessage(homeValueMessages.featuredOfficeSubtitle, {
                  officeName: active.officeName,
                })
              ) : (
                intl.formatMessage(homeValueMessages.featuredSubtitleFallback)
              )}
            </div>
          </div>

          <Button
            variant="outline"
            size="default"
            render={<Link to="/kosts" />}
            className="shrink-0 self-start sm:self-auto gap-2"
          >
            <Compass data-icon="inline-start" />
            <span>{intl.formatMessage(homeMessages.viewAllOnMap)}</span>
          </Button>
        </div>
      </Reveal>

      {isError ? (
        <p className="py-12 text-center text-sm text-muted-foreground">
          {intl.formatMessage(homeMessages.featuredLoadError)}{" "}
          <Link to="/kosts" className="underline">
            {intl.formatMessage(homeMessages.featuredViewAllKosts)}
          </Link>
          .
        </p>
      ) : isPending ? (
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
          {[0, 1, 2].map((index) => (
            <Card key={index} className="pt-0 overflow-hidden">
              <Skeleton className="h-48 w-full rounded-none" />
              <CardHeader className="space-y-3">
                <Skeleton className="h-5 w-2/3" />
                <Skeleton className="h-4 w-full" />
              </CardHeader>
              <CardContent>
                <Skeleton className="h-5 w-1/2" />
              </CardContent>
              <CardFooter>
                <Skeleton className="h-9 w-24" />
              </CardFooter>
            </Card>
          ))}
        </div>
      ) : groups.length > 0 ? (
        <>
          <Carousel
            setApi={setApi}
            opts={{ align: "start", loop: true }}
            className="px-1"
            onPointerEnter={(event) => {
              if (event.pointerType === "mouse") setIsHovered(true);
            }}
            onPointerLeave={(event) => {
              if (event.pointerType === "mouse") setIsHovered(false);
            }}
            onPointerDown={(event) => {
              if (event.pointerType === "touch") setIsTouching(true);
            }}
            onPointerUp={(event) => {
              if (event.pointerType === "touch") setIsTouching(false);
            }}
            onPointerCancel={() => setIsTouching(false)}
          >
            <CarouselContent>
              {groups.map((group) => (
                <CarouselItem key={group.officeId}>
                  <div className="grid grid-cols-1 md:grid-cols-3 gap-6 items-stretch p-1">
                    {group.kosts.length > 0 ? (
                      group.kosts.map((kost, index) => (
                        <Reveal
                          key={kost.id}
                          delay={index * 120}
                          className="h-full w-full"
                        >
                          <FeaturedKostCard kost={kost} />
                        </Reveal>
                      ))
                    ) : (
                      <p className="col-span-full py-12 text-center text-sm text-muted-foreground">
                        {intl.formatMessage(homeMessages.featuredEmptyOffice)}{" "}
                        <Link to="/kosts" className="underline">
                          {intl.formatMessage(homeMessages.featuredViewAllKosts)}
                        </Link>
                        .
                      </p>
                    )}
                  </div>
                </CarouselItem>
              ))}
            </CarouselContent>
            <CarouselPrevious className="-left-3 sm:-left-12" />
            <CarouselNext className="-right-3 sm:-right-12" />
          </Carousel>

          <div className="flex flex-col gap-3">
            <div
              className="flex flex-wrap justify-center gap-2"
              aria-label={intl.formatMessage(
                homeMessages.featuredChooseOffice,
              )}
            >
              {groups.map((group, index) => {
                const isActive = index === activeIndex;
                return (
                  <Button
                    key={group.officeId}
                    type="button"
                    size="xs"
                    variant={isActive ? "default" : "outline"}
                    onClick={() => api?.scrollTo(index)}
                    aria-current={isActive ? "true" : undefined}
                    className="rounded-full"
                  >
                    {group.city}
                  </Button>
                );
              })}
            </div>

            {!reducedMotion && (
              <Progress
                key={activeIndex}
                value={null}
                aria-hidden="true"
                className="carousel-timer"
                style={
                  {
                    "--timer-duration": `${AUTOPLAY_MS}ms`,
                    "--timer-play-state": isPaused ? "paused" : "running",
                  } as CSSProperties
                }
              />
            )}
          </div>
        </>
      ) : null}
    </>
  );
}

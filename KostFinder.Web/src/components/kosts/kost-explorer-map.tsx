import type { KostSummaryDto, OfficeResponseDto } from "@/api/types.gen";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Map,
  MapMarker,
  MapRoute,
  MarkerContent,
  MarkerPopup,
  type MapRef,
} from "@/components/ui/map";
import { SidebarInset } from "@/components/ui/sidebar";
import { kostDetailMessages } from "@/i18n/messages/kost-detail";
import {
  publicKostMessages,
  publicKostValueMessages,
} from "@/i18n/messages/public-kosts";
import {
  Building2,
  Compass,
  ExternalLink,
  MapPin,
  PanelLeft,
  RotateCcw,
  Sparkles,
} from "lucide-react";
import { useOsrmRoute } from "@/hooks";
import { getImageUrl } from "@/lib/image";
import { formatDistance } from "./utils";
import { FormattedMessage, useIntl } from "react-intl";

export interface KostExplorerMapProps {
  mapRef: React.RefObject<MapRef | null>;
  mapContainerRef: React.RefObject<HTMLDivElement | null>;
  offices: OfficeResponseDto[];
  kosts: KostSummaryDto[];
  selectedOffice: OfficeResponseDto | null;
  selectedKost: KostSummaryDto | null;
  isSidebarOpen: boolean;
  onToggleSidebar: () => void;
  onSelectOffice: (office: OfficeResponseDto) => void;
  onSelectKost: (kost: KostSummaryDto | null) => void;
  onClearSelectedKost: () => void;
}

export function KostExplorerMap({
  mapRef,
  mapContainerRef,
  offices,
  kosts,
  selectedOffice,
  selectedKost,
  isSidebarOpen,
  onToggleSidebar,
  onSelectOffice,
  onSelectKost,
  onClearSelectedKost,
}: KostExplorerMapProps) {
  const {
    coordinates: routeCoordinates,
    distanceMeters: routeDistanceMeters,
    durationSeconds: routeDurationSeconds,
    isFallback: isRouteFallback,
  } = useOsrmRoute(selectedOffice, selectedKost);

  const intl = useIntl();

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

  const displayRouteDistanceMeters =
    !isRouteFallback && routeDistanceMeters != null
      ? routeDistanceMeters
      : (selectedKost?.distanceToOfficeMeters ?? 0);

  return (
    <SidebarInset className="relative flex-1 h-full overflow-hidden bg-muted/20">
      <div
        ref={mapContainerRef}
        className="relative w-full h-full overflow-hidden"
      >
        {/* Floating Top Control Bar */}
        <div className="absolute top-4 left-4 z-20 flex items-center gap-2 max-w-[calc(100%-2rem)] pointer-events-auto flex-wrap">
          {/* Quick Toggle Button for Sidebar */}
          <Button
            size="sm"
            variant="outline"
            onClick={onToggleSidebar}
            className="h-8 text-xs px-2.5 gap-1.5 shadow-md bg-background/95 backdrop-blur-md hover:bg-background cursor-pointer"
            title={
              isSidebarOpen
                ? intl.formatMessage(publicKostMessages.mapClosePanelShortcut)
                : intl.formatMessage(publicKostMessages.mapOpenPanelShortcut)
            }
            aria-label={
              isSidebarOpen
                ? intl.formatMessage(publicKostMessages.mapClosePanel)
                : intl.formatMessage(publicKostMessages.mapOpenPanel)
            }
          >
            <PanelLeft className="size-3.5 text-primary" />
            <span>
              {isSidebarOpen
                ? intl.formatMessage(publicKostMessages.mapClosePanel)
                : intl.formatMessage(publicKostMessages.mapOpenPanel)}
            </span>
          </Button>

          {selectedKost && (
            <div className="flex items-center gap-1.5 rounded-lg border border-primary/40 bg-background/95 px-2.5 py-1.5 shadow-md backdrop-blur-md text-xs">
              <span className="size-2 rounded-full bg-primary animate-pulse" />
              <span className="text-foreground font-medium truncate max-w-[160px] sm:max-w-xs">
                <FormattedMessage
                  {...publicKostValueMessages.mapRouteLabel}
                  values={{
                    strong: (chunks) => <strong>{chunks}</strong>,
                    kostName: selectedKost.name ?? "",
                    distance: formatDistance(displayRouteDistanceMeters),
                    durationSuffix:
                      routeDurationSeconds != null && !isRouteFallback
                        ? intl.formatMessage(
                            publicKostValueMessages.mapRouteDuration,
                            {
                              duration: formatDuration(routeDurationSeconds),
                            }
                          )
                        : "",
                  }}
                />
              </span>
              <button
                type="button"
                onClick={onClearSelectedKost}
                className="ml-1 text-muted-foreground hover:text-destructive cursor-pointer text-xs font-bold"
                title={intl.formatMessage(publicKostMessages.mapRemoveRoute)}
                aria-label={intl.formatMessage(
                  publicKostMessages.mapRemoveRoute
                )}
              >
                ✕
              </button>
            </div>
          )}

          <Button
            size="sm"
            variant="outline"
            disabled={
              !selectedOffice ||
              selectedOffice.longitude == null ||
              selectedOffice.latitude == null
            }
            onClick={() => {
              if (
                !selectedOffice ||
                selectedOffice.longitude == null ||
                selectedOffice.latitude == null
              )
                return;
              onSelectKost(null);
              mapRef.current?.flyTo({
                center: [selectedOffice.longitude, selectedOffice.latitude],
                zoom: 14,
                duration: 700,
              });
            }}
            className="h-8 text-xs px-2.5 gap-1.5 shadow-md bg-background/95 backdrop-blur-md hover:bg-background cursor-pointer"
            title={
              selectedOffice
                ? intl.formatMessage(
                    publicKostValueMessages.mapCenterToOfficeNamed,
                    { officeName: selectedOffice.name ?? "" }
                  )
                : intl.formatMessage(publicKostMessages.mapCenterToOffice)
            }
          >
            <RotateCcw className="size-3" />
            <span className="hidden sm:inline">
              {intl.formatMessage(publicKostMessages.mapCenterToOffice)}
            </span>
          </Button>

          {selectedOffice && (
            <a
              href={`https://www.google.com/maps/search/?api=1&query=${selectedOffice.latitude},${selectedOffice.longitude}`}
              target="_blank"
              rel="noopener noreferrer"
              className="hidden xl:inline-flex items-center gap-1 rounded-lg border bg-background/95 px-2.5 py-1.5 shadow-md backdrop-blur-md text-xs font-medium text-muted-foreground hover:text-foreground transition-colors cursor-pointer"
            >
              <ExternalLink className="size-3" />
              <span>
                {intl.formatMessage(publicKostMessages.mapOpenInGoogleMaps)}
              </span>
            </a>
          )}
        </div>

        {/* mapcn Map Component */}
        <Map
          ref={mapRef}
          center={[
            selectedOffice?.longitude ?? 110.5186,
            selectedOffice?.latitude ?? -7.3482,
          ]}
          zoom={14}
          className="h-full w-full"
        >
          {/* Route Line between Selected Kost and Selected Office (OSRM or straight-line fallback) */}
          {routeCoordinates.length >= 2 && (
            <MapRoute
              id="selected-kost-route"
              coordinates={routeCoordinates}
              color="#2563eb"
              width={isRouteFallback ? 3.5 : 4}
              opacity={0.9}
              dashArray={isRouteFallback ? [3, 2] : undefined}
            />
          )}

          {/* Formulatrix Offices Markers */}
          {offices
            .filter(
              (
                o,
              ): o is typeof o & {
                id: string;
                longitude: number;
                latitude: number;
              } => o.id != null && o.longitude != null && o.latitude != null,
            )
            .map((office) => {
              const isSelectedOffice = office.id === selectedOffice?.id;
              return (
                <MapMarker
                  key={office.id}
                  longitude={office.longitude}
                  latitude={office.latitude}
                  onClick={() => onSelectOffice(office)}
                >
                  <MarkerContent>
                    <div
                      className={`flex items-center gap-1.5 rounded-full px-3 py-1.5 text-xs font-bold shadow-xl ring-2 cursor-pointer select-none transition-all ${
                        isSelectedOffice
                          ? "bg-primary text-primary-foreground ring-background scale-110 z-30"
                          : "bg-background/95 text-foreground border border-border ring-border hover:scale-105"
                      }`}
                    >
                      <Building2 className="size-3.5 shrink-0" />
                      <span className="truncate max-w-[160px]">
                        {office.name}
                      </span>
                    </div>
                  </MarkerContent>
                  <MarkerPopup className="w-64 max-w-none space-y-1.5 rounded-2xl shadow-xl">
                    <div className="font-bold text-xs text-primary flex items-center gap-1.5">
                      <Building2 className="size-4 shrink-0" />
                      <span>{office.name}</span>
                    </div>
                    <div className="text-[11px] text-muted-foreground leading-relaxed">
                      {office.address}
                    </div>
                    <div className="text-[10px] text-muted-foreground pt-1.5 border-t border-border/50">
                      {isSelectedOffice
                        ? intl.formatMessage(
                            publicKostMessages.mapOfficeSelectedHint
                          )
                        : intl.formatMessage(
                            publicKostMessages.mapOfficeSelectHint
                          )}
                    </div>
                  </MarkerPopup>
                </MapMarker>
              );
            })}

          {/* Kost Markers */}
          {kosts.map((kost) => {
            if (kost.latitude === undefined || kost.longitude === undefined) {
              return null;
            }
            const isSelected = selectedKost?.id === kost.id;
            const distanceMeters = kost.distanceToOfficeMeters ?? 0;
            return (
              <MapMarker
                key={kost.id}
                longitude={kost.longitude}
                latitude={kost.latitude}
                onClick={() => onSelectKost(kost)}
              >
                <MarkerContent>
                  <button
                    type="button"
                    className={`flex items-center gap-1 rounded-full px-2.5 py-1 text-xs font-bold transition-all shadow-md cursor-pointer ${
                      isSelected
                        ? "bg-foreground text-background ring-2 ring-primary scale-110 z-30"
                        : "bg-background/95 text-foreground border border-border/80 hover:bg-foreground hover:text-background hover:scale-105"
                    }`}
                  >
                    <MapPin className="size-3 shrink-0" />
                    <span>{formatPrice(kost.basePriceMonthly ?? 0)}</span>
                  </button>
                </MarkerContent>
                <MarkerPopup className="w-72 max-w-none space-y-2.5 rounded-2xl shadow-xl">
                  <div className="flex gap-2.5 items-start">
                    <div className="relative size-16 rounded-lg overflow-hidden shrink-0 border bg-muted flex items-center justify-center">
                      {kost.primaryThumbnailUrl ? (
                        <img
                          src={getImageUrl(kost.primaryThumbnailUrl)}
                          alt={
                            kost.name ??
                            intl.formatMessage(
                              publicKostMessages.commonKostImageAlt
                            )
                          }
                          className="h-full w-full object-cover"
                        />
                      ) : (
                        <Building2 className="size-7 opacity-30 text-muted-foreground" />
                      )}
                    </div>
                    <div className="min-w-0 flex-1">
                      <div className="flex items-center gap-1">
                        <Badge
                          variant="secondary"
                          className="text-[9px] py-0 px-1 font-semibold"
                        >
                          {kost.type === "Male"
                            ? intl.formatMessage(publicKostMessages.typeMale)
                            : kost.type === "Female"
                              ? intl.formatMessage(
                                  publicKostMessages.typeFemale
                                )
                              : intl.formatMessage(
                                  publicKostMessages.typeMixed
                                )}
                        </Badge>
                        {kost.isRecommended && (
                          <Badge className="gap-0.5 px-1 py-0 text-[9px]">
                            <Sparkles className="size-2.5" />
                            <span>
                              {intl.formatMessage(kostDetailMessages.recommended)}
                            </span>
                          </Badge>
                        )}
                      </div>
                      <div className="font-bold text-xs text-foreground truncate mt-0.5">
                        {kost.name}
                      </div>
                      <div className="text-[11px] text-muted-foreground flex items-center gap-1 mt-0.5">
                        <Compass className="size-3 shrink-0 text-primary" />
                        <span className="truncate">
                          {selectedOffice
                            ? intl.formatMessage(
                                publicKostValueMessages.mapDistanceToOffice,
                                {
                                  distance: formatDistance(distanceMeters),
                                  officeName: selectedOffice.name ?? "",
                                }
                              )
                            : "-"}
                        </span>
                      </div>
                      <div className="text-xs font-bold text-primary mt-1">
                        {formatPrice(kost.basePriceMonthly ?? 0)}
                        <span className="text-[10px] font-normal text-muted-foreground">
                          {" "}
                          {intl.formatMessage(
                            publicKostMessages.commonPerMonth
                          )}
                        </span>
                      </div>
                    </div>
                  </div>
                  <div className="flex items-center justify-between pt-2 border-t border-border/60 text-[11px]">
                    <span className="text-muted-foreground font-medium">
                      {(kost.availableRooms ?? 0) > 0
                        ? intl.formatMessage(
                            publicKostValueMessages.commonRoomsAvailable,
                            { count: kost.availableRooms }
                          )
                        : intl.formatMessage(
                            publicKostMessages.commonRoomsFull
                          )}
                    </span>
                    <a
                      href={`https://www.google.com/maps/search/?api=1&query=${kost.latitude},${kost.longitude}`}
                      target="_blank"
                      rel="noopener noreferrer"
                      className="inline-flex items-center gap-1 text-xs font-semibold text-primary hover:underline cursor-pointer"
                      onClick={(e) => e.stopPropagation()}
                    >
                      <ExternalLink className="size-3" />
                      <span>Google Maps</span>
                    </a>
                  </div>
                </MarkerPopup>
              </MapMarker>
            );
          })}
        </Map>
      </div>
    </SidebarInset>
  );
}

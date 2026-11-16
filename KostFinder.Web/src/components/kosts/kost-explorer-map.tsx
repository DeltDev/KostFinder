import type { KostSummaryDto, OfficeResponseDto } from "@/api/types.gen";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Map,
  MapControls,
  MapMarker,
  MapRoute,
  MarkerContent,
  MarkerPopup,
  type MapRef,
} from "@/components/ui/map";
import { SidebarInset } from "@/components/ui/sidebar";
import {
  Building2,
  Compass,
  ExternalLink,
  MapPin,
  PanelLeft,
  RotateCcw,
} from "lucide-react";
import { useMemo } from "react";
import { formatDistance, formatPrice } from "./utils";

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
  getDistanceMeters: (kost: KostSummaryDto) => number;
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
  getDistanceMeters,
}: KostExplorerMapProps) {
  const routeCoordinates: [number, number][] = useMemo(() => {
    if (
      !selectedKost ||
      !selectedOffice ||
      selectedKost.longitude == null ||
      selectedKost.latitude == null ||
      selectedOffice.longitude == null ||
      selectedOffice.latitude == null
    ) {
      return [];
    }
    return [
      [selectedOffice.longitude, selectedOffice.latitude],
      [selectedKost.longitude, selectedKost.latitude],
    ];
  }, [selectedOffice, selectedKost]);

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
                ? "Sembunyikan Daftar Kost (Ctrl+B)"
                : "Buka Daftar Kost (Ctrl+B)"
            }
            aria-label={
              isSidebarOpen ? "Sembunyikan Daftar Kost" : "Buka Daftar Kost"
            }
          >
            <PanelLeft className="size-3.5 text-primary" />
            <span>
              {isSidebarOpen ? "Tutup Panel" : `Daftar Kost (${kosts.length})`}
            </span>
          </Button>

          <div className="flex items-center gap-2 rounded-lg border bg-background/95 px-3 py-1.5 shadow-md backdrop-blur-md text-xs">
            <span className="font-semibold text-foreground flex items-center gap-1.5">
              <MapPin className="size-3.5 text-primary" />
              <span>Peta Kost</span>
            </span>
            <span className="text-muted-foreground">•</span>
            <span className="text-muted-foreground">
              {kosts.length} kost aktif
            </span>
            {selectedOffice && (
              <>
                <span className="text-muted-foreground hidden sm:inline">•</span>
                <span className="hidden sm:inline-flex items-center gap-1 text-foreground font-medium">
                  <Building2 className="size-3 text-primary" />
                  <span className="truncate max-w-[200px]">
                    {selectedOffice.name}
                  </span>
                </span>
              </>
            )}
          </div>

          {selectedKost && (
            <div className="flex items-center gap-1.5 rounded-lg border border-primary/40 bg-background/95 px-2.5 py-1.5 shadow-md backdrop-blur-md text-xs">
              <span className="size-2 rounded-full bg-primary animate-pulse" />
              <span className="text-foreground font-medium truncate max-w-[160px] sm:max-w-xs">
                Rute: <strong>{selectedKost.name}</strong> (
                {formatDistance(getDistanceMeters(selectedKost))})
              </span>
              <button
                type="button"
                onClick={onClearSelectedKost}
                className="ml-1 text-muted-foreground hover:text-destructive cursor-pointer text-xs font-bold"
                title="Hapus Rute"
                aria-label="Hapus Rute"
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
                ? `Pusatkan ke ${selectedOffice.name}`
                : "Pusatkan ke Kantor"
            }
          >
            <RotateCcw className="size-3" />
            <span className="hidden sm:inline">Pusatkan ke Kantor</span>
          </Button>

          {selectedOffice && (
            <a
              href={`https://www.google.com/maps/search/?api=1&query=${selectedOffice.latitude},${selectedOffice.longitude}`}
              target="_blank"
              rel="noopener noreferrer"
              className="hidden xl:inline-flex items-center gap-1 rounded-lg border bg-background/95 px-2.5 py-1.5 shadow-md backdrop-blur-md text-xs font-medium text-muted-foreground hover:text-foreground transition-colors cursor-pointer"
            >
              <ExternalLink className="size-3" />
              <span>Buka di Google Maps</span>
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
          <MapControls
            position="top-right"
            showZoom
            showCompass
            showFullscreen
            showLocate
          />

          {/* Direct Route Line between Selected Kost and Selected Office */}
          {routeCoordinates.length === 2 && (
            <MapRoute
              id="selected-kost-direct-route"
              coordinates={routeCoordinates}
              color="#2563eb"
              width={3.5}
              opacity={0.9}
              dashArray={[3, 2]}
            />
          )}

          {/* Formulatrix Offices Markers */}
          {offices
            .filter(
              (
                o
              ): o is typeof o & {
                id: string;
                longitude: number;
                latitude: number;
              } => o.id != null && o.longitude != null && o.latitude != null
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
                    <span className="truncate max-w-[160px]">{office.name}</span>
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
                      ? "Kantor terpilih untuk perhitungan jarak hunian"
                      : "Klik untuk memilih kantor ini"}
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
            const distanceMeters = getDistanceMeters(kost);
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
                          src={kost.primaryThumbnailUrl}
                          alt={kost.name ?? "Kost"}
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
                            ? "Putra"
                            : kost.type === "Female"
                              ? "Putri"
                              : "Campur"}
                        </Badge>
                      </div>
                      <div className="font-bold text-xs text-foreground truncate mt-0.5">
                        {kost.name}
                      </div>
                      <div className="text-[11px] text-muted-foreground flex items-center gap-1 mt-0.5">
                        <Compass className="size-3 shrink-0 text-primary" />
                        <span className="truncate">
                          {selectedOffice
                            ? `${formatDistance(distanceMeters)} ke ${selectedOffice.name}`
                            : "-"}
                        </span>
                      </div>
                      <div className="text-xs font-bold text-primary mt-1">
                        {formatPrice(kost.basePriceMonthly ?? 0)}
                        <span className="text-[10px] font-normal text-muted-foreground">
                          {" "}
                          / bulan
                        </span>
                      </div>
                    </div>
                  </div>
                  <div className="flex items-center justify-between pt-2 border-t border-border/60 text-[11px]">
                    <span className="text-muted-foreground font-medium">
                      {(kost.availableRooms ?? 0) > 0
                        ? `${kost.availableRooms} kamar kosong`
                        : "Kamar Penuh"}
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

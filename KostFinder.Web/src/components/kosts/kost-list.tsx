import { Button } from "@/components/ui/button";
import {
  publicKostMessages,
  publicKostValueMessages,
} from "@/i18n/messages/public-kosts";
import {
  Grid3X3,
  Map,
  RotateCcw,
  SlidersHorizontal,
} from "lucide-react";
import { cn } from "cn";
import { useState } from "react";
import { useIntl } from "react-intl";
import { KostCard } from "./kost-card";
import { KostGalleryDialog } from "./kost-gallery-dialog";
import { KostMapPreview } from "./kost-map-preview";
import type { KostItem } from "./types";

export type ViewMode = "grid" | "split" | "map";

export interface KostListProps {
  kosts: KostItem[];
  totalAllCount: number;
  onResetFilter?: () => void;
  className?: string;
}

export function KostList({
  kosts,
  totalAllCount,
  onResetFilter,
  className,
}: KostListProps) {
  const intl = useIntl();
  const [viewMode, setViewMode] = useState<ViewMode>("grid");
  const [selectedKost, setSelectedKost] = useState<KostItem | null>(null);
  const [gallery, setGallery] = useState<{ kost: KostItem; index: number } | null>(
    null,
  );

  const openGallery = (kost: KostItem) => setGallery({ kost, index: 0 });
  const galleryImages = gallery
    ? [
        ...new Set(
          [gallery.kost.primaryImage, ...gallery.kost.images].filter(Boolean),
        ),
      ]
    : [];

  return (
    <div className={cn("flex flex-col gap-6", className)}>
      {/* View Switcher & Result Counter */}
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
        <div className="flex items-baseline gap-2">
          <h2 className="text-xl font-bold tracking-tight text-foreground">
            {intl.formatMessage(publicKostMessages.listTitle)}
          </h2>
          <span className="text-sm text-muted-foreground">
            ({intl.formatMessage(publicKostValueMessages.listResultSummary, {
              shown: kosts.length,
              total: totalAllCount,
            })})
          </span>
        </div>

        {/* View Mode Segmented Controls */}
        <div className="inline-flex items-center rounded-lg border bg-card p-1 shadow-2xs">
          <button
            type="button"
            onClick={() => setViewMode("grid")}
            className={cn(
              "inline-flex items-center gap-1.5 rounded-md px-3 py-1.5 text-xs font-medium transition-all",
              viewMode === "grid"
                ? "bg-primary text-primary-foreground shadow-2xs"
                : "text-muted-foreground hover:text-foreground",
            )}
          >
            <Grid3X3 className="size-3.5" />
            <span>{intl.formatMessage(publicKostMessages.listGridView)}</span>
          </button>

          <button
            type="button"
            onClick={() => setViewMode("split")}
            className={cn(
              "hidden md:inline-flex items-center gap-1.5 rounded-md px-3 py-1.5 text-xs font-medium transition-all",
              viewMode === "split"
                ? "bg-primary text-primary-foreground shadow-2xs"
                : "text-muted-foreground hover:text-foreground",
            )}
          >
            <SlidersHorizontal className="size-3.5" />
            <span>{intl.formatMessage(publicKostMessages.listSplitView)}</span>
          </button>

          <button
            type="button"
            onClick={() => setViewMode("map")}
            className={cn(
              "inline-flex items-center gap-1.5 rounded-md px-3 py-1.5 text-xs font-medium transition-all",
              viewMode === "map"
                ? "bg-primary text-primary-foreground shadow-2xs"
                : "text-muted-foreground hover:text-foreground",
            )}
          >
            <Map className="size-3.5" />
            <span>{intl.formatMessage(publicKostMessages.listMapView)}</span>
          </button>
        </div>
      </div>

      {/* Empty State */}
      {kosts.length === 0 && (
        <div className="flex flex-col items-center justify-center rounded-2xl border border-dashed p-12 text-center bg-card">
          <div className="flex size-14 items-center justify-center rounded-full bg-muted text-muted-foreground mb-4">
            <SlidersHorizontal className="size-6" />
          </div>
          <h3 className="text-lg font-semibold text-foreground">
            {intl.formatMessage(publicKostMessages.listEmptyTitle)}
          </h3>
          <p className="mt-1 max-w-md text-sm text-muted-foreground">
            {intl.formatMessage(publicKostMessages.listEmptyDescription)}
          </p>
          {onResetFilter && (
            <Button
              variant="outline"
              onClick={onResetFilter}
              className="mt-5 gap-2"
            >
              <RotateCcw className="size-4" />
              {intl.formatMessage(publicKostMessages.commonResetAllFilters)}
            </Button>
          )}
        </div>
      )}

      {/* Main Content Renderers Based on ViewMode */}
      {kosts.length > 0 && (
        <>
          {viewMode === "grid" && (
            <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3">
              {kosts.map((kost) => (
                <KostCard
                  key={kost.id}
                  kost={kost}
                  onSelect={(k) => setSelectedKost(k)}
                  onOpenGallery={openGallery}
                />
              ))}
            </div>
          )}

          {viewMode === "split" && (
            <div className="grid grid-cols-1 lg:grid-cols-12 gap-6 items-start">
              {/* Left Column: List */}
              <div className="lg:col-span-6 grid grid-cols-1 sm:grid-cols-2 gap-4 max-h-[820px] overflow-y-auto pr-1">
                {kosts.map((kost) => (
                  <KostCard
                    key={kost.id}
                    kost={kost}
                    onSelect={(k) => setSelectedKost(k)}
                    onOpenGallery={openGallery}
                    className={cn(
                      selectedKost?.id === kost.id && "ring-2 ring-primary",
                    )}
                  />
                ))}
              </div>

              {/* Right Column: Sticky Map */}
              <div className="lg:col-span-6 lg:sticky lg:top-20">
                <KostMapPreview
                  kosts={kosts}
                  selectedKost={selectedKost}
                  onSelectKost={setSelectedKost}
                />
              </div>
            </div>
          )}

          {viewMode === "map" && (
            <div className="flex flex-col gap-6">
              <KostMapPreview
                kosts={kosts}
                selectedKost={selectedKost}
                onSelectKost={setSelectedKost}
              />

              {/* Quick Horizontal Scroll for Kosts under Map */}
              <div className="flex flex-col gap-2">
                <span className="text-xs font-semibold text-muted-foreground uppercase tracking-wider">
                  {intl.formatMessage(publicKostMessages.listMapAreaTitle)}
                </span>
                <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-4">
                  {kosts.map((kost) => (
                    <KostCard
                      key={kost.id}
                      kost={kost}
                      onSelect={(k) => setSelectedKost(k)}
                      onOpenGallery={openGallery}
                      className={cn(
                        selectedKost?.id === kost.id && "ring-2 ring-primary",
                      )}
                    />
                  ))}
                </div>
              </div>
            </div>
          )}
        </>
      )}

      {gallery && (
        <KostGalleryDialog
          images={galleryImages}
          index={gallery.index}
          open
          onOpenChange={(isOpen) => {
            if (!isOpen) setGallery(null);
          }}
          onIndexChange={(index) =>
            setGallery((current) =>
              current ? { ...current, index } : null,
            )
          }
          title={gallery.kost.name}
        />
      )}
    </div>
  );
}

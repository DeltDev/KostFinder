import type { KostSummaryDto, OfficeResponseDto } from "@/api/types.gen";
import { Button } from "@/components/ui/button";
import { SidebarContent } from "@/components/ui/sidebar";
import { Search } from "lucide-react";
import { KostExplorerItemCard } from "./kost-explorer-item-card";

export interface KostExplorerSidebarListProps {
  kosts: KostSummaryDto[];
  isLoading: boolean;
  isError: boolean;
  selectedKost: KostSummaryDto | null;
  selectedOffice: OfficeResponseDto | null;
  onSelectKost: (kost: KostSummaryDto) => void;
  onRetry: () => void;
  onResetFilters: () => void;
  getDistanceMeters: (kost: KostSummaryDto) => number;
}

export function KostExplorerSidebarList({
  kosts,
  isLoading,
  isError,
  selectedKost,
  selectedOffice,
  onSelectKost,
  onRetry,
  onResetFilters,
  getDistanceMeters,
}: KostExplorerSidebarListProps) {
  return (
    <SidebarContent className="flex-1 overflow-y-auto p-3 flex flex-col gap-2.5">
      {isLoading ? (
        <div className="space-y-2.5">
          {Array.from({ length: 4 }).map((_, i) => (
            <div
              key={i}
              className="p-3 rounded-2xl border border-border/50 bg-card animate-pulse flex gap-3.5"
            >
              <div className="size-24 sm:size-28 rounded-xl bg-muted shrink-0" />
              <div className="flex-1 space-y-2.5 py-1">
                <div className="h-4 bg-muted rounded w-3/4" />
                <div className="h-3 bg-muted rounded w-1/2" />
                <div className="h-3 bg-muted rounded w-2/3" />
                <div className="pt-2 flex justify-between items-center border-t border-border/30 mt-2">
                  <div className="h-4 bg-muted rounded w-1/3" />
                  <div className="h-6 bg-muted rounded w-16" />
                </div>
              </div>
            </div>
          ))}
        </div>
      ) : isError ? (
        <div className="flex flex-col items-center justify-center h-64 text-center p-6 space-y-3">
          <div className="flex size-12 items-center justify-center rounded-2xl bg-destructive/10 text-destructive">
            <Search className="size-6" />
          </div>
          <div className="space-y-1">
            <h4 className="font-semibold text-sm text-foreground">
              Gagal memuat daftar kost
            </h4>
            <p className="text-xs text-muted-foreground max-w-xs">
              Terjadi kendala saat menghubungi server. Silakan coba kembali.
            </p>
          </div>
          <Button
            variant="outline"
            size="sm"
            onClick={onRetry}
            className="cursor-pointer"
          >
            Coba Lagi
          </Button>
        </div>
      ) : kosts.length === 0 ? (
        <div className="flex flex-col items-center justify-center h-64 text-center p-6 space-y-3">
          <div className="flex size-12 items-center justify-center rounded-2xl bg-muted text-muted-foreground">
            <Search className="size-6" />
          </div>
          <div className="space-y-1">
            <h4 className="font-semibold text-sm text-foreground">
              Tidak ada kost yang cocok
            </h4>
            <p className="text-xs text-muted-foreground max-w-xs">
              Coba ubah kata kunci pencarian atau sesuaikan pilihan filter tipe
              kost Anda.
            </p>
          </div>
          <Button variant="outline" size="sm" onClick={onResetFilters}>
            Reset Semua Filter
          </Button>
        </div>
      ) : (
        kosts.map((kost) => (
          <KostExplorerItemCard
            key={kost.id}
            kost={kost}
            isSelected={selectedKost?.id === kost.id}
            distanceMeters={getDistanceMeters(kost)}
            selectedOfficeName={selectedOffice?.name}
            onSelect={onSelectKost}
          />
        ))
      )}
    </SidebarContent>
  );
}

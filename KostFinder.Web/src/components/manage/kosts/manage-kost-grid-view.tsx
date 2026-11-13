import { Building2 } from "lucide-react";
import { ManageKostCard } from "./manage-kost-card";
import type { ManagedKost, ManageListingStatus } from "./types";

export interface ManageKostGridViewProps {
  kosts: ManagedKost[];
  isLoading?: boolean;
  canAssignOwner?: boolean;
  onAssignOwner?: (kost: ManagedKost) => void;
  onToggleStatus?: (id: string, currentStatus: ManageListingStatus) => void;
}

export function ManageKostGridView({
  kosts,
  isLoading = false,
  canAssignOwner = false,
  onAssignOwner,
  onToggleStatus,
}: ManageKostGridViewProps) {
  return (
    <div>
      {isLoading ? (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {Array.from({ length: 3 }).map((_, i) => (
            <div
              key={i}
              className="h-64 rounded-xl border bg-muted/20 animate-pulse"
            />
          ))}
        </div>
      ) : kosts.length === 0 ? (
        <div className="flex flex-col items-center justify-center rounded-2xl border border-dashed p-12 text-center bg-card">
          <Building2 className="size-8 text-muted-foreground mb-3" />
          <h3 className="text-base font-semibold text-foreground">
            Belum ada kost ditemukan
          </h3>
          <p className="text-xs text-muted-foreground max-w-sm mt-1">
            Tidak ada properti kost yang cocok dengan filter atau pencarian Anda.
          </p>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {kosts.map((kost) => (
            <ManageKostCard
              key={kost.id}
              kost={kost}
              onToggleStatus={(id, currentStatus) =>
                onToggleStatus?.(id, currentStatus)
              }
              canAssignOwner={canAssignOwner}
              onAssignOwner={onAssignOwner}
            />
          ))}
        </div>
      )}
    </div>
  );
}

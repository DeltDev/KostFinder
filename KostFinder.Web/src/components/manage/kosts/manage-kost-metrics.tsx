import { Card, CardContent } from "@/components/ui/card";
import type { ManagedKost } from "./types";

export interface ManageKostMetricsProps {
  kosts: ManagedKost[];
  totalCount?: number;
  canAssignOwner?: boolean;
  isLoading?: boolean;
  className?: string;
}

export function ManageKostMetrics({
  kosts,
  totalCount,
  canAssignOwner = false,
  isLoading = false,
  className,
}: ManageKostMetricsProps) {
  const displayTotal = totalCount ?? kosts.length;
  const publishedCount = kosts.filter((k) => k.status === "Published").length;
  const draftCount = kosts.filter((k) => k.status === "Draft").length;
  const unassignedCount = kosts.filter((k) => !k.ownerId).length;
  const partnerCount = kosts.filter((k) => k.isOfficialPartner).length;

  return (
    <div className={`grid grid-cols-2 sm:grid-cols-4 gap-3 ${className ?? ""}`}>
      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            Total Properti
          </span>
          <div className="text-2xl font-bold tracking-tight text-foreground">
            {isLoading ? "..." : displayTotal}
          </div>
        </CardContent>
      </Card>

      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            Listing Tayang
          </span>
          <div className="text-2xl font-bold tracking-tight text-foreground">
            {isLoading ? "..." : publishedCount}
          </div>
        </CardContent>
      </Card>

      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            Draft Listing
          </span>
          <div className="text-2xl font-bold tracking-tight text-foreground">
            {isLoading ? "..." : draftCount}
          </div>
        </CardContent>
      </Card>

      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            {canAssignOwner ? "Belum Di-assign" : "Rekanan FMLX"}
          </span>
          <div className="text-2xl font-bold tracking-tight text-foreground">
            {isLoading
              ? "..."
              : canAssignOwner
                ? unassignedCount
                : partnerCount}
          </div>
        </CardContent>
      </Card>
    </div>
  );
}

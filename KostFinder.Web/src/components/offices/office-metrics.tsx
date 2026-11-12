import type { OfficeResponseDto } from "@/api/types.gen";
import { Card, CardContent } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import { cn } from "@/lib/utils";

export interface OfficeMetricsProps {
  offices: OfficeResponseDto[];
  isLoading?: boolean;
  className?: string;
}

export function OfficeMetrics({
  offices,
  isLoading,
  className,
}: OfficeMetricsProps) {
  const totalCount = offices.length;
  const activeCount = offices.filter((office) => office.isActive).length;
  const distinctCitiesCount = new Set(
    offices.map((office) => office.city?.trim()).filter(Boolean),
  ).size;

  return (
    <div className={cn("grid grid-cols-1 sm:grid-cols-3 gap-3", className)}>
      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            Total Lokasi
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-16" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {totalCount}
            </div>
          )}
        </CardContent>
      </Card>

      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            Lokasi Aktif
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-16" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {activeCount}
            </div>
          )}
        </CardContent>
      </Card>

      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            Kota Operasional
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-24" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground truncate">
              {distinctCitiesCount} Kota
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}

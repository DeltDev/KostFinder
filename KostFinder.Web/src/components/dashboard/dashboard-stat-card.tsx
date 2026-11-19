import { Card, CardContent } from "@/components/ui/card";
import type { LucideIcon } from "lucide-react";

export interface DashboardStatCardProps {
  label: string;
  value: string;
  hint?: string;
  icon: LucideIcon;
}

export function DashboardStatCard({
  label,
  value,
  hint,
  icon: Icon,
}: DashboardStatCardProps) {
  return (
    <Card className="p-4">
      <CardContent className="flex flex-col gap-2 p-0">
        <div className="flex items-center justify-between gap-3">
          <span className="text-xs font-medium text-muted-foreground">
            {label}
          </span>
          <Icon className="size-4 text-muted-foreground" aria-hidden="true" />
        </div>

        <div className="text-2xl font-semibold tracking-tight text-foreground tabular-nums">
          {value}
        </div>

        {hint ? (
          <p className="text-xs text-muted-foreground">{hint}</p>
        ) : null}
      </CardContent>
    </Card>
  );
}

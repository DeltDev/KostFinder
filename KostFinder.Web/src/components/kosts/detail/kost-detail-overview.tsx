import { CheckCircle2, Maximize2, Navigation, Zap } from "lucide-react";
import { Card } from "@/components/ui/card";
import { Separator } from "@/components/ui/separator";
import type { KostItem } from "../types";
import { formatDistance } from "../utils";
import { cn } from "cn";

export interface KostDetailOverviewProps {
  kost: KostItem;
  className?: string;
}

export function KostDetailOverview({ kost, className }: KostDetailOverviewProps) {
  return (
    <div className={cn("space-y-10", className)}>
      {/* Overview Highlights */}
      <section className="space-y-4">
        <h2 className="text-xl font-bold tracking-tight text-foreground">
          Tentang Kost Ini
        </h2>
        <p className="text-muted-foreground leading-relaxed">
          {kost.description}
        </p>

        <div className="grid grid-cols-2 sm:grid-cols-3 gap-4 pt-2">
          <Card className="p-4 shadow-none bg-muted/20 border-border/70 space-y-1">
            <div className="text-muted-foreground text-xs flex items-center gap-1.5">
              <Maximize2 className="size-3.5 text-primary" />
              <span>Kapasitas</span>
            </div>
            <div className="font-bold text-sm text-foreground">
              {kost.totalRooms} Total Kamar
            </div>
          </Card>

          <Card className="p-4 shadow-none bg-muted/20 border-border/70 space-y-1">
            <div className="text-muted-foreground text-xs flex items-center gap-1.5">
              <Navigation className="size-3.5 text-primary" />
              <span>Jarak Kantor</span>
            </div>
            <div className="font-bold text-sm text-foreground">
              {formatDistance(kost.distanceMeters)}
            </div>
          </Card>

          <Card className="p-4 shadow-none bg-muted/20 border-border/70 space-y-1">
            <div className="text-muted-foreground text-xs flex items-center gap-1.5">
              <Zap className="size-3.5 text-amber-500" />
              <span>Listrik</span>
            </div>
            <div className="font-bold text-sm text-foreground">
              {kost.electricityIncluded ? "Termasuk Listrik" : "Token Mandiri"}
            </div>
          </Card>
        </div>
      </section>

      <Separator />

      {/* Fasilitas Kost Section */}
      <section className="space-y-4">
        <h2 className="text-xl font-bold tracking-tight text-foreground">
          Fasilitas yang Disediakan
        </h2>
        <div className="grid grid-cols-2 sm:grid-cols-3 gap-3">
          {kost.facilities.map((fac) => (
            <div
              key={fac}
              className="flex items-center gap-2.5 p-3 rounded-xl border border-border/70 bg-card text-xs font-medium text-foreground"
            >
              <CheckCircle2 className="size-4 text-emerald-500 shrink-0" />
              <span>{fac}</span>
            </div>
          ))}
        </div>
      </section>
    </div>
  );
}

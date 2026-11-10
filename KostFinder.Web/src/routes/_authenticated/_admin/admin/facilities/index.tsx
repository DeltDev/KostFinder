import {
  AdminFacilityTable,
  MOCK_ADMIN_FACILITIES,
} from "@/components/admin";
import type { AdminFacility } from "@/components/admin";
import { Badge } from "@/components/ui/badge";
import { Card, CardContent } from "@/components/ui/card";
import { createFileRoute } from "@tanstack/react-router";
import { Bath, Check, Clock, Settings, Sparkles, Wifi } from "lucide-react";
import { useState } from "react";

export const Route = createFileRoute(
  "/_authenticated/_admin/admin/facilities/"
)({
  component: AdminFacilitiesPage,
});

function AdminFacilitiesPage() {
  const [facilities, setFacilities] = useState<AdminFacility[]>(
    MOCK_ADMIN_FACILITIES
  );

  const roomCount = facilities.filter((f) => f.category === "Room").length;
  const sharedCount = facilities.filter((f) => f.category === "Shared").length;
  const policyCount = facilities.filter((f) => f.category === "Policy").length;

  return (
    <div className="flex flex-col gap-6">
      {/* Category Summary KPIs */}
      <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
        <Card className="p-4">
          <CardContent className="p-0 flex items-center justify-between">
            <div>
              <span className="text-[11px] text-muted-foreground uppercase font-semibold">
                Fasilitas Kamar (Pribadi)
              </span>
              <div className="text-xl font-bold">{roomCount} Master Data</div>
            </div>
            <div className="flex size-8 items-center justify-center rounded-lg bg-primary/10 text-primary">
              <Bath className="size-4" />
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex items-center justify-between">
            <div>
              <span className="text-[11px] text-muted-foreground uppercase font-semibold">
                Fasilitas Bersama
              </span>
              <div className="text-xl font-bold text-sky-600">
                {sharedCount} Master Data
              </div>
            </div>
            <div className="flex size-8 items-center justify-center rounded-lg bg-sky-500/10 text-sky-600">
              <Wifi className="size-4" />
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex items-center justify-between">
            <div>
              <span className="text-[11px] text-muted-foreground uppercase font-semibold">
                Kebijakan & Akses 24 Jam
              </span>
              <div className="text-xl font-bold text-purple-600">
                {policyCount} Master Data
              </div>
            </div>
            <div className="flex size-8 items-center justify-center rounded-lg bg-purple-500/10 text-purple-600">
              <Clock className="size-4" />
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Main Facilities Table & Add Form */}
      <AdminFacilityTable
        facilities={facilities}
        onUpdateFacilities={setFacilities}
      />
    </div>
  );
}


import {
  AdminFacilityTable,
  MOCK_ADMIN_FACILITIES,
} from "@/components/admin";
import type { AdminFacility } from "@/components/admin";
import { Card, CardContent } from "@/components/ui/card";
import { createFileRoute } from "@tanstack/react-router";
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
  const envCount = facilities.filter(
    (f) => f.category === "Environment"
  ).length;
  const policyCount = facilities.filter((f) => f.category === "Policy").length;

  return (
    <div className="flex flex-col gap-6">
      {/* Page Header */}
      <div className="flex flex-col gap-1">
        <h1 className="text-2xl font-bold tracking-tight text-foreground">
          Master Fasilitas
        </h1>
        <p className="text-xs text-muted-foreground">
          Kelola master data fasilitas kamar, fasilitas bersama, keamanan sekitar, dan kebijakan kost.
        </p>
      </div>

      {/* Category Summary KPIs */}
      <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-5 gap-3">
        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Total Fasilitas
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {facilities.length}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Kamar Pribadi
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {roomCount}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Fasilitas Bersama
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {sharedCount}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Keamanan Sekitar
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {envCount}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4 col-span-2 sm:col-span-1">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Aturan & Akses
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {policyCount}
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Main Facilities Table */}
      <AdminFacilityTable
        facilities={facilities}
        onUpdateFacilities={setFacilities}
      />
    </div>
  );
}


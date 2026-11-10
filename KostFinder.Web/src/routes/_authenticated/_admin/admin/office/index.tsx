import {
  AdminOfficeManager,
  MOCK_OFFICE_BRANCHES,
} from "@/components/admin";
import type { OfficeBranch } from "@/components/admin";
import { Card, CardContent } from "@/components/ui/card";
import { createFileRoute } from "@tanstack/react-router";
import { useState } from "react";

export const Route = createFileRoute("/_authenticated/_admin/admin/office/")({
  component: AdminOfficePage,
});

function AdminOfficePage() {
  const [branches, setBranches] = useState<OfficeBranch[]>(MOCK_OFFICE_BRANCHES);

  const distinctCitiesCount = new Set(branches.map((b) => b.city)).size;

  return (
    <div className="flex flex-col gap-6">
      {/* Page Header */}
      <div className="flex flex-col gap-1">
        <h1 className="text-2xl font-bold tracking-tight text-foreground">
          Lokasi Kantor & Cabang
        </h1>
        <p className="text-xs text-muted-foreground">
          Kelola lokasi kantor, pabrik, dan lab R&D untuk kalkulasi jarak hunian bagi karyawan.
        </p>
      </div>

      {/* Quick Summary Metrics */}
      <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Total Lokasi
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {branches.length}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Kota Operasional
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground truncate">
              {distinctCitiesCount} Kota
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Main Office Manager */}
      <AdminOfficeManager
        branches={branches}
        onUpdateBranches={setBranches}
      />
    </div>
  );
}

import { getApiKostsManageOptions } from "@/api/@tanstack/react-query.gen";
import {
  ManageKostTable,
  type ManagedKost,
} from "@/components/manage/kosts";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { useAuth } from "@/hooks";
import { useQuery } from "@tanstack/react-query";
import { createFileRoute, Link } from "@tanstack/react-router";
import { Plus } from "lucide-react";
import { useEffect, useMemo, useState } from "react";

export const Route = createFileRoute("/_authenticated/_manage/manage/kosts/")({
  component: ManageKostsPage,
});

function ManageKostsPage() {
  const { user } = useAuth();
  const roles = user?.roles?.map((r) => r.toLowerCase()) ?? [];
  const isAdmin = roles.includes("admin") || roles.length === 0;
  const isHr = roles.includes("humanresources") || roles.includes("hr");
  const canAssignOwner = isAdmin || isHr;

  const [kosts, setKosts] = useState<ManagedKost[]>([]);

  const {
    data: pagedData,
    isLoading,
    isError,
  } = useQuery({
    ...getApiKostsManageOptions({
      query: {
        PageNumber: 1,
        PageSize: 50,
      },
    }),
    enabled: canAssignOwner,
  });

  useEffect(() => {
    if (pagedData?.items) {
      setKosts(pagedData.items as ManagedKost[]);
    }
  }, [pagedData]);

  // Scoped kosts: Admin/HR see all, Kost Owner sees only their owned kosts
  const scopedKosts = useMemo(() => {
    if (canAssignOwner) {
      return kosts;
    }
    return kosts.filter(
      (k) => k.ownerName === user?.fullName || k.ownerId === user?.id
    );
  }, [kosts, canAssignOwner, user]);

  const totalAvailableRooms = scopedKosts.reduce(
    (acc, k) => acc + (k.availableRooms ?? 0),
    0
  );
  const publishedCount = scopedKosts.filter((k) => k.status === "Published").length;
  const draftCount = scopedKosts.filter((k) => k.status === "Draft").length;
  const unassignedCount = scopedKosts.filter((k) => !k.ownerId).length;
  const partnerCount = scopedKosts.filter((k) => k.isOfficialPartner).length;

  return (
    <div className="container mx-auto flex flex-col gap-6 p-4 py-6 md:p-8">
      {/* Page Header */}
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div className="flex flex-col gap-1">
          <h1 className="text-2xl font-bold tracking-tight text-foreground">
            {canAssignOwner ? "Manajemen Properti Kost" : "Kelola Properti Kost"}
          </h1>
          <p className="text-xs text-muted-foreground">
            {canAssignOwner
              ? "Kelola semua listing properti kost mitra, delegasikan kepemilikan akun Kost Owner, dan pantau ketersediaan kamar."
              : "Kelola daftar kamar kost Anda, perbarui ketersediaan unit kosong secara instan, dan pastikan data listing selalu mutakhir."}
          </p>
        </div>

        <Button
          render={<Link to="/manage/kosts/create" />}
          size="sm"
          className="gap-2 self-start sm:self-auto shrink-0"
        >
          <Plus className="size-4" />
          <span>Tambah Kost Baru</span>
        </Button>
      </div>

      {/* Quick Metrics */}
      <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-5 gap-3">
        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Total Properti
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {isLoading ? "..." : scopedKosts.length}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Kamar Siap Huni
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {isLoading ? "..." : totalAvailableRooms}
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

        <Card className="p-4 col-span-2 sm:col-span-1">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              {canAssignOwner ? "Belum Di-assign" : "Rekanan FMLX"}
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {isLoading ? "..." : (canAssignOwner ? unassignedCount : partnerCount)}
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Main Kosts Table / Grid */}
      <ManageKostTable
        kosts={scopedKosts}
        onUpdateKosts={setKosts}
        canAssignOwner={canAssignOwner}
        isLoading={isLoading}
      />
    </div>
  );
}

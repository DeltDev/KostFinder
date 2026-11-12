import {
  deleteApiFacilitiesByIdMutation,
  getApiFacilitiesOptions,
  getApiFacilitiesQueryKey,
  postApiFacilitiesMutation,
  putApiFacilitiesByIdMutation,
} from "@/api/@tanstack/react-query.gen";
import type { CreateFacilityDto, UpdateFacilityDto } from "@/api/types.gen";
import { AdminFacilityTable } from "@/components/admin";
import type { AdminFacility } from "@/components/admin";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { toast } from "@/components/ui/toast";
import { getErrorMessage } from "@/lib/error";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { createFileRoute } from "@tanstack/react-router";
import { AlertCircle } from "lucide-react";
import { useEffect, useMemo, useState } from "react";

export const Route = createFileRoute(
  "/_authenticated/_admin/admin/facilities/"
)({
  component: AdminFacilitiesPage,
});

function AdminFacilitiesPage() {
  const queryClient = useQueryClient();

  const { data, isLoading, isError, error, isFetching, refetch } = useQuery({
    ...getApiFacilitiesOptions(),
  });

  const createFacilityMutation = useMutation({
    ...postApiFacilitiesMutation(),
    onSuccess: (created) => {
      queryClient.invalidateQueries({ queryKey: getApiFacilitiesQueryKey() });

      toast.add({
        title: "Fasilitas Ditambahkan",
        description: `Fasilitas "${created?.name ?? ""}" berhasil ditambahkan ke master data.`,
        type: "success",
      });
    },
    onError: (mutationError) => {
      toast.add({
        title: "Gagal Menambahkan Fasilitas",
        description: getErrorMessage(
          mutationError,
          "Terjadi kesalahan saat menambahkan fasilitas.",
        ),
        type: "error",
      });
    },
  });

  const updateFacilityMutation = useMutation({
    ...putApiFacilitiesByIdMutation(),
    onSuccess: (updated) => {
      queryClient.invalidateQueries({ queryKey: getApiFacilitiesQueryKey() });

      toast.add({
        title: "Fasilitas Diperbarui",
        description: `Fasilitas "${updated?.name ?? ""}" berhasil diperbarui.`,
        type: "success",
      });
    },
    onError: (mutationError) => {
      toast.add({
        title: "Gagal Memperbarui Fasilitas",
        description: getErrorMessage(
          mutationError,
          "Terjadi kesalahan saat memperbarui fasilitas.",
        ),
        type: "error",
      });
    },
  });

  const handleCreate = async (input: CreateFacilityDto) => {
    await createFacilityMutation.mutateAsync({ body: input });
  };

  const handleUpdate = async (id: number, input: UpdateFacilityDto) => {
    await updateFacilityMutation.mutateAsync({ path: { id }, body: input });
  };

  const deleteFacilityMutation = useMutation({
    ...deleteApiFacilitiesByIdMutation(),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: getApiFacilitiesQueryKey() });

      toast.add({
        title: "Fasilitas Dihapus",
        description: "Fasilitas telah dihapus dari master data.",
        type: "success",
      });
    },
    onError: (mutationError) => {
      toast.add({
        title: "Gagal Menghapus Fasilitas",
        description: getErrorMessage(
          mutationError,
          "Terjadi kesalahan saat menghapus fasilitas.",
        ),
        type: "error",
      });
    },
  });

  const handleDelete = async (id: number) => {
    await deleteFacilityMutation.mutateAsync({ path: { id } });
  };

  // GET /api/facilities returns the master data grouped by category; the table works on a flat list.
  const apiFacilities = useMemo<AdminFacility[]>(
    () =>
      (data ?? []).flatMap((group) =>
        (group.facilities ?? []).map((facility) => ({
          id: facility.id ?? 0,
          name: facility.name ?? "",
          category: (group.category ?? "Room") as AdminFacility["category"],
          iconName: facility.iconName ?? "sparkles",
        })),
      ),
    [data],
  );

  // The table still edits a local list; reset it to the server data whenever the GET completes.
  const [facilities, setFacilities] = useState<AdminFacility[]>([]);
  useEffect(() => {
    if (data) setFacilities(apiFacilities);
  }, [data, apiFacilities]);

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

      {/* Error Banner */}
      {isError && (
        <div className="flex items-center justify-between p-4 bg-destructive/10 border border-destructive/20 rounded-lg text-sm text-destructive gap-3">
          <div className="flex items-center gap-2">
            <AlertCircle className="size-4 shrink-0" />
            <span>
              Gagal memuat data fasilitas:{" "}
              {getErrorMessage(error, "Terjadi kesalahan saat memuat data.")}
            </span>
          </div>
          <Button
            variant="outline"
            size="sm"
            onClick={() => refetch()}
            disabled={isFetching}
          >
            Coba Lagi
          </Button>
        </div>
      )}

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
        isLoading={isLoading}
        onCreate={handleCreate}
        onUpdate={handleUpdate}
        onDelete={handleDelete}
      />
    </div>
  );
}

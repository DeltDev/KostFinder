import {
  getApiKostsManageOptions,
  getApiKostsManageQueryKey,
  getApiKostsManageSummaryQueryKey,
  patchApiKostsByIdStatusMutation,
} from "@/api/@tanstack/react-query.gen";
import type { KostType, PublicationStatus } from "@/api/types.gen";
import {
  AssignOwnerDialog,
  ManageKostList,
  ManageKostMetrics,
  ToggleKostStatusDialog,
  type ManagedKost,
  type ManageListingStatus,
} from "@/components/manage/kosts";
import { Button } from "@/components/ui/button";
import { toast } from "@/components/ui/toast";
import { useAuth } from "@/hooks";
import { getErrorMessage } from "@/lib/error";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { createFileRoute, Link } from "@tanstack/react-router";
import { Plus } from "lucide-react";
import { useMemo, useState } from "react";
import { z } from "zod";

const manageKostsSearchSchema = z.object({
  search: z
    .string()
    .optional()
    .transform((val) => {
      const trimmed = val?.trim();
      return trimmed ? trimmed : undefined;
    })
    .catch(undefined),
  status: z
    .enum(["All", "Public", "Private"] as const)
    .optional()
    .transform((val) => (val === "All" ? undefined : val))
    .catch(undefined),
  type: z
    .enum(["All", "Male", "Female", "Mixed"] as const)
    .optional()
    .transform((val) => (val === "All" ? undefined : val))
    .catch(undefined),
  assigned: z
    .enum(["All", "Assigned", "Unassigned"] as const)
    .optional()
    .transform((val) => (val === "All" ? undefined : val))
    .catch(undefined),
  page: z
    .number()
    .int()
    .positive()
    .optional()
    .transform((val) => (val && val > 1 ? val : undefined))
    .catch(undefined),
  pageSize: z
    .number()
    .int()
    .positive()
    .optional()
    .transform((val) => (val && val !== 6 ? val : undefined))
    .catch(undefined),
  view: z
    .enum(["table", "grid"] as const)
    .optional()
    .transform((val) => (val === "table" ? undefined : val))
    .catch(undefined),
});

export type ManageKostsSearch = z.infer<typeof manageKostsSearchSchema>;

export const Route = createFileRoute("/_authenticated/_manage/manage/kosts/")({
  validateSearch: manageKostsSearchSchema,
  component: ManageKostsPage,
});

function ManageKostsPage() {
  const queryClient = useQueryClient();
  const searchParams = Route.useSearch();

  const { user } = useAuth();
  const roles = user?.roles?.map((r) => r.toLowerCase()) ?? [];
  const isAdmin = roles.includes("admin") || roles.length === 0;
  const isHr = roles.includes("humanresources") || roles.includes("hr");
  const canAssignOwner = isAdmin || isHr;

  const [selectedKostToAssign, setSelectedKostToAssign] =
    useState<ManagedKost | null>(null);
  const [kostStatusToToggle, setKostStatusToToggle] = useState<{
    kost: ManagedKost;
    targetStatus: PublicationStatus;
  } | null>(null);

  const {
    data: pagedData,
    isLoading,
    isFetching,
  } = useQuery({
    ...getApiKostsManageOptions({
      query: {
        SearchTerm: searchParams.search,
        Status: searchParams.status as PublicationStatus | undefined,
        Type: searchParams.type as KostType | undefined,
        IsAssigned:
          searchParams.assigned === undefined
            ? undefined
            : searchParams.assigned === "Assigned",
        PageNumber: searchParams.page ?? 1,
        PageSize: searchParams.pageSize ?? 6,
      },
    }),
    enabled: canAssignOwner,
  });

  const toggleStatusMutation = useMutation({
    ...patchApiKostsByIdStatusMutation(),
    onSuccess: (_, variables) => {
      queryClient.invalidateQueries({ queryKey: getApiKostsManageQueryKey() });
      queryClient.invalidateQueries({
        queryKey: getApiKostsManageSummaryQueryKey(),
      });
      const isPublic = variables.body?.status === "Public";
      toast.add({
        title: "Status Listing Diubah",
        description: `Status listing berhasil diubah menjadi ${isPublic ? "Publik" : "Privat"}.`,
        type: "success",
      });
      setKostStatusToToggle(null);
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Mengubah Status",
        description: getErrorMessage(error, "Terjadi kesalahan saat memperbarui status kost."),
        type: "error",
      });
    },
  });

  const handleToggleStatus = (
    id: string,
    currentStatus: ManageListingStatus,
  ) => {
    const targetKost = rawItems.find((k) => k.id === id);
    if (!targetKost) return;

    const nextStatus: PublicationStatus =
      currentStatus === "Public" ? "Private" : "Public";

    setKostStatusToToggle({
      kost: targetKost,
      targetStatus: nextStatus,
    });
  };

  const handleConfirmToggleStatus = () => {
    if (!kostStatusToToggle?.kost.id) return;

    toggleStatusMutation.mutate({
      path: { id: kostStatusToToggle.kost.id },
      body: { status: kostStatusToToggle.targetStatus },
    });
  };

  const handleAssignOwner = (
    kost: ManagedKost,
    targetOwner?: { id: string; fullName: string },
  ) => {
    queryClient.invalidateQueries({ queryKey: getApiKostsManageQueryKey() });
    queryClient.invalidateQueries({
      queryKey: getApiKostsManageSummaryQueryKey(),
    });
    toast.add({
      title: "Kepemilikan Ditautkan",
      description: targetOwner
        ? `${kost.name} berhasil ditautkan ke ${targetOwner.fullName}.`
        : `Tautan kepemilikan ${kost.name} dicabut.`,
      type: "success",
    });
  };

  const rawItems = (pagedData?.items as ManagedKost[]) ?? [];

  // Scoped kosts: Admin/HR see all, Kost Owner sees only their owned kosts
  const scopedKosts = useMemo(() => {
    if (canAssignOwner) {
      return rawItems;
    }
    return rawItems.filter(
      (k) => k.ownerName === user?.fullName || k.ownerId === user?.id,
    );
  }, [rawItems, canAssignOwner, user]);

  return (
    <div className="container mx-auto flex flex-col gap-6 p-4 py-6 md:p-8">
      {/* Page Header */}
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div className="flex flex-col gap-1">
          <h1 className="text-2xl font-bold tracking-tight text-foreground">
            {canAssignOwner
              ? "Manajemen Properti Kost"
              : "Kelola Properti Kost"}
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
      <ManageKostMetrics canAssignOwner={canAssignOwner} />

      {/* Main Kosts Table / Grid */}
      <ManageKostList
        kosts={scopedKosts}
        totalCount={pagedData?.totalCount ?? 0}
        totalPages={pagedData?.totalPages ?? 1}
        canAssignOwner={canAssignOwner}
        onAssignOwner={setSelectedKostToAssign}
        onToggleStatus={handleToggleStatus}
        isLoading={isLoading || isFetching}
      />

      {/* Assign Owner Dialog */}
      <AssignOwnerDialog
        open={Boolean(selectedKostToAssign)}
        onOpenChange={(open) => {
          if (!open) setSelectedKostToAssign(null);
        }}
        kost={selectedKostToAssign}
        onAssign={handleAssignOwner}
      />

      {/* Confirm Toggle Publication Status Dialog */}
      <ToggleKostStatusDialog
        open={Boolean(kostStatusToToggle)}
        onOpenChange={(open) => {
          if (!open) setKostStatusToToggle(null);
        }}
        kost={kostStatusToToggle?.kost ?? null}
        targetStatus={kostStatusToToggle?.targetStatus ?? "Public"}
        isPending={toggleStatusMutation.isPending}
        onConfirm={handleConfirmToggleStatus}
      />
    </div>
  );
}

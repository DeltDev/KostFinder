import {
  getApiOfficesManageOptions,
  getApiOfficesManageSummaryQueryKey,
} from "@/api/@tanstack/react-query.gen";
import type { OfficeResponseDto } from "@/api/types.gen";
import {
  CreateOfficeDialog,
  DeleteOfficeDialog,
  EditOfficeDialog,
  OfficeList,
  OfficeMetrics,
} from "@/components/offices";
import { Button } from "@/components/ui/button";
import { getErrorMessage } from "@/lib/error";
import { useQuery, useQueryClient } from "@tanstack/react-query";
import { createFileRoute } from "@tanstack/react-router";
import { AlertCircle } from "lucide-react";
import { useState } from "react";
import { z } from "zod";

const officeSearchSchema = z.object({
  search: z
    .string()
    .optional()
    .transform((val) => {
      const trimmed = val?.trim();
      return trimmed ? trimmed : undefined;
    })
    .catch(undefined),
  status: z
    .enum(["active", "inactive"] as const)
    .optional()
    .catch(undefined),
});

export const Route = createFileRoute("/_authenticated/_admin/admin/office/")({
  validateSearch: officeSearchSchema,
  component: AdminOfficePage,
});

function AdminOfficePage() {
  const queryClient = useQueryClient();
  const searchParams = Route.useSearch();
  const [isCreateDialogOpen, setIsCreateDialogOpen] = useState(false);
  const [officeToEdit, setOfficeToEdit] = useState<OfficeResponseDto | null>(
    null,
  );
  const [officeToDelete, setOfficeToDelete] =
    useState<OfficeResponseDto | null>(null);
  const hasActiveFilter = Boolean(searchParams.search || searchParams.status);

  const {
    data: offices = [],
    isLoading,
    isError,
    error,
    refetch,
    isFetching,
  } = useQuery({
    ...getApiOfficesManageOptions(
      hasActiveFilter
        ? {
            query: {
              Search: searchParams.search,
              IsActive:
                searchParams.status === "active"
                  ? true
                  : searchParams.status === "inactive"
                    ? false
                    : undefined,
            },
          }
        : undefined,
    ),
  });

  const handleRefresh = () => {
    refetch();
    queryClient.invalidateQueries({
      queryKey: getApiOfficesManageSummaryQueryKey(),
    });
  };

  return (
    <div className="flex flex-col gap-6">
      {/* Page Header */}
      <div className="flex flex-col gap-1">
        <h1 className="text-2xl font-bold tracking-tight text-foreground">
          Lokasi Kantor & Cabang
        </h1>
        <p className="text-xs text-muted-foreground">
          Kelola lokasi kantor, pabrik, dan lab R&amp;D untuk kalkulasi jarak
          hunian bagi karyawan.
        </p>
      </div>

      {/* Error Banner */}
      {isError && (
        <div className="flex items-center justify-between p-4 bg-destructive/10 border border-destructive/20 rounded-lg text-sm text-destructive gap-3">
          <div className="flex items-center gap-2">
            <AlertCircle className="size-4 shrink-0" />
            <span>
              Gagal memuat data kantor:{" "}
              {getErrorMessage(error, "Terjadi kesalahan saat memuat data.")}
            </span>
          </div>
          <Button
            variant="outline"
            size="sm"
            onClick={handleRefresh}
            disabled={isFetching}
          >
            Coba Lagi
          </Button>
        </div>
      )}

      {/* Quick Summary Metrics */}
      <OfficeMetrics />

      {/* Main Office Directory */}
      <OfficeList
        offices={offices}
        isLoading={isLoading}
        onClickCreateOffice={() => setIsCreateDialogOpen(true)}
        onClickEditOffice={setOfficeToEdit}
        onClickDeleteOffice={setOfficeToDelete}
      />

      {/* Create Office Dialog */}
      <CreateOfficeDialog
        open={isCreateDialogOpen}
        onOpenChange={setIsCreateDialogOpen}
      />

      {/* Edit Office Dialog */}
      <EditOfficeDialog
        open={!!officeToEdit}
        office={officeToEdit}
        onOpenChange={(open) => {
          if (!open) setOfficeToEdit(null);
        }}
      />

      {/* Delete Office Dialog */}
      <DeleteOfficeDialog
        open={!!officeToDelete}
        office={officeToDelete}
        onOpenChange={(open) => {
          if (!open) setOfficeToDelete(null);
        }}
      />
    </div>
  );
}

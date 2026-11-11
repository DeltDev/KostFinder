import {
  getApiUsersOptions,
  getApiUsersSummaryQueryKey,
} from "@/api/@tanstack/react-query.gen";
import type { UserRole } from "@/api/types.gen";
import { Button } from "@/components/ui/button";
import type { ManagedUser } from "@/components/users";
import {
  UserMetrics,
  UserTable,
  mapUserResponseDtoToManagedUser,
} from "@/components/users";
import { getErrorMessage } from "@/lib/error";
import { useQuery, useQueryClient } from "@tanstack/react-query";
import { createFileRoute } from "@tanstack/react-router";
import { AlertCircle, RefreshCw } from "lucide-react";
import { useEffect, useState } from "react";
import { z } from "zod";

export const userSearchSchema = z.object({
  search: z.string().optional().default("").catch(""),
  role: z
    .enum(["All", "Admin", "HumanResources", "KostOwner", "User"] as const)
    .optional()
    .default("All")
    .catch("All"),
  status: z
    .enum(["All", "Active", "Suspended"] as const)
    .optional()
    .default("All")
    .catch("All"),
  page: z.number().int().positive().optional().default(1).catch(1),
  pageSize: z.number().int().positive().optional().default(10).catch(10),
});

export type UserSearch = z.infer<typeof userSearchSchema>;

export const Route = createFileRoute("/_authenticated/_admin/admin/users/")({
  validateSearch: userSearchSchema,
  component: AdminUsersPage,
});

function AdminUsersPage() {
  const queryClient = useQueryClient();
  const searchParams = Route.useSearch();

  const {
    data: pagedData,
    isLoading,
    isError,
    error,
    refetch,
    isFetching,
  } = useQuery({
    ...getApiUsersOptions({
      query: {
        Search: searchParams.search.trim() || undefined,
        Role:
          searchParams.role === "All"
            ? undefined
            : (searchParams.role as UserRole),
        PageNumber: searchParams.page,
        PageSize: searchParams.pageSize,
      },
    }),
  });

  const [users, setUsers] = useState<ManagedUser[]>([]);

  useEffect(() => {
    if (pagedData?.items) {
      setUsers(pagedData.items.map(mapUserResponseDtoToManagedUser));
    } else if (
      pagedData &&
      (!pagedData.items || pagedData.items.length === 0)
    ) {
      setUsers([]);
    }
  }, [pagedData]);

  const handleRefresh = () => {
    refetch();
    queryClient.invalidateQueries({ queryKey: getApiUsersSummaryQueryKey() });
  };

  return (
    <div className="flex flex-col gap-6">
      {/* Page Header */}
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div className="flex flex-col gap-1">
          <h1 className="text-2xl font-bold tracking-tight text-foreground">
            Manajemen Pengguna
          </h1>
          <p className="text-xs text-muted-foreground">
            Kelola akun terdaftar, otorisasi RBAC (Admin, HR, Kost Owner, User),
            dan status akun pengguna.
          </p>
        </div>
        <Button
          variant="outline"
          size="sm"
          onClick={handleRefresh}
          disabled={isFetching}
          className="self-start sm:self-auto"
        >
          <RefreshCw className={`size-4 ${isFetching ? "animate-spin" : ""}`} />
          <span>Muat Ulang</span>
        </Button>
      </div>

      {/* Error Banner */}
      {isError && (
        <div className="flex items-center justify-between p-4 bg-destructive/10 border border-destructive/20 rounded-lg text-sm text-destructive gap-3">
          <div className="flex items-center gap-2">
            <AlertCircle className="size-4 shrink-0" />
            <span>
              Gagal memuat data pengguna:{" "}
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

      {/* Quick Role Metrics */}
      <UserMetrics />

      {/* Main Users Table */}
      <UserTable
        users={users}
        onUpdateUsers={setUsers}
        isLoading={isLoading}
        totalCount={pagedData?.totalCount ?? 0}
        totalPages={pagedData?.totalPages ?? 1}
      />
    </div>
  );
}

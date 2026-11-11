import { getApiUsersOptions } from "@/api/@tanstack/react-query.gen";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import type { ManagedUser } from "@/components/users";
import { UserTable, mapUserResponseDtoToManagedUser } from "@/components/users";
import { getErrorMessage } from "@/lib/error";
import { useQuery } from "@tanstack/react-query";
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
});

export type UserSearch = z.infer<typeof userSearchSchema>;

export const Route = createFileRoute("/_authenticated/_admin/admin/users/")({
  validateSearch: userSearchSchema,
  component: AdminUsersPage,
});

function AdminUsersPage() {
  const {
    data: apiUsers,
    isLoading,
    isError,
    error,
    refetch,
    isFetching,
  } = useQuery({
    ...getApiUsersOptions(),
  });

  const [users, setUsers] = useState<ManagedUser[]>([]);

  useEffect(() => {
    if (apiUsers) {
      setUsers(apiUsers.map(mapUserResponseDtoToManagedUser));
    }
  }, [apiUsers]);

  const userCount = users.filter((u) => u.role === "User").length;
  const ownerCount = users.filter((u) => u.role === "KostOwner").length;
  const hrCount = users.filter((u) => u.role === "HumanResources").length;
  const adminCount = users.filter((u) => u.role === "Admin").length;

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
          onClick={() => refetch()}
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
            onClick={() => refetch()}
            disabled={isFetching}
          >
            Coba Lagi
          </Button>
        </div>
      )}

      {/* Quick Role Metrics */}
      <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-5 gap-3">
        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Total Akun
            </span>
            {isLoading ? (
              <Skeleton className="h-8 w-16" />
            ) : (
              <div className="text-2xl font-bold tracking-tight text-foreground">
                {users.length}
              </div>
            )}
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              User
            </span>
            {isLoading ? (
              <Skeleton className="h-8 w-16" />
            ) : (
              <div className="text-2xl font-bold tracking-tight text-foreground">
                {userCount}
              </div>
            )}
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Kost Owner
            </span>
            {isLoading ? (
              <Skeleton className="h-8 w-16" />
            ) : (
              <div className="text-2xl font-bold tracking-tight text-foreground">
                {ownerCount}
              </div>
            )}
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              HR Onboarding
            </span>
            {isLoading ? (
              <Skeleton className="h-8 w-16" />
            ) : (
              <div className="text-2xl font-bold tracking-tight text-foreground">
                {hrCount}
              </div>
            )}
          </CardContent>
        </Card>

        <Card className="p-4 col-span-2 sm:col-span-1">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Administrator
            </span>
            {isLoading ? (
              <Skeleton className="h-8 w-16" />
            ) : (
              <div className="text-2xl font-bold tracking-tight text-foreground">
                {adminCount}
              </div>
            )}
          </CardContent>
        </Card>
      </div>

      {/* Main Users Table */}
      <UserTable users={users} onUpdateUsers={setUsers} isLoading={isLoading} />
    </div>
  );
}

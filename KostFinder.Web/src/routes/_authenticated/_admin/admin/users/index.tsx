import {
  getApiUsersOptions,
  getApiUsersSummaryQueryKey,
} from "@/api/@tanstack/react-query.gen";
import type { UserResponseDto, UserRole } from "@/api/types.gen";
import { Button } from "@/components/ui/button";
import {
  CreateUserDialog,
  DeleteUserDialog,
  EditUserDialog,
  EditUserRoleDialog,
  UserMetrics,
  UserTable,
} from "@/components/admin";
import {
  adminUserMessages,
  adminUserValueMessages,
} from "@/i18n/messages/admin-users";
import { getErrorMessage } from "@/lib/error";
import { useQuery, useQueryClient } from "@tanstack/react-query";
import { createFileRoute } from "@tanstack/react-router";
import { AlertCircle } from "lucide-react";
import { useState } from "react";
import { useIntl } from "react-intl";
import { z } from "zod";

const userSearchSchema = z.object({
  search: z.string().optional().default("").catch(""),
  role: z
    .enum(["All", "Admin", "HumanResources", "KostOwner", "User"] as const)
    .optional()
    .default("All")
    .catch("All"),
  page: z.number().int().positive().optional().default(1).catch(1),
  pageSize: z.number().int().positive().optional().default(10).catch(10),
});

export const Route = createFileRoute("/_authenticated/_admin/admin/users/")({
  validateSearch: userSearchSchema,
  component: AdminUsersPage,
});

function AdminUsersPage() {
  const intl = useIntl();
  const queryClient = useQueryClient();
  const searchParams = Route.useSearch();

  const [isCreateDialogOpen, setIsCreateDialogOpen] = useState(false);
  const [selectedUserForRole, setSelectedUserForRole] =
    useState<UserResponseDto | null>(null);
  const [userToEdit, setUserToEdit] = useState<UserResponseDto | null>(null);
  const [userToDelete, setUserToDelete] = useState<UserResponseDto | null>(
    null,
  );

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

  const handleRefresh = () => {
    refetch();
    queryClient.invalidateQueries({ queryKey: getApiUsersSummaryQueryKey() });
  };

  return (
    <div className="flex flex-col gap-6">
      {/* Page Header */}
      <div className="flex flex-col gap-1">
        <h1 className="text-2xl font-bold tracking-tight text-foreground">
          {intl.formatMessage(adminUserMessages.pageTitle)}
        </h1>
        <p className="text-xs text-muted-foreground">
          {intl.formatMessage(adminUserMessages.pageDescription)}
        </p>
      </div>

      {/* Error Banner */}
      {isError && (
        <div className="flex items-center justify-between p-4 bg-destructive/10 border border-destructive/20 rounded-lg text-sm text-destructive gap-3">
          <div className="flex items-center gap-2">
            <AlertCircle className="size-4 shrink-0" />
            <span>
              {intl.formatMessage(adminUserValueMessages.loadError, {
                message: getErrorMessage(
                  error,
                  intl.formatMessage(adminUserMessages.loadErrorFallback),
                ),
              })}
            </span>
          </div>
          <Button
            variant="outline"
            size="sm"
            onClick={handleRefresh}
            disabled={isFetching}
          >
            {intl.formatMessage(adminUserMessages.retry)}
          </Button>
        </div>
      )}

      {/* Quick Role Metrics */}
      <UserMetrics />

      {/* Main Users Table */}
      <UserTable
        users={pagedData?.items ?? []}
        isLoading={isLoading}
        totalCount={pagedData?.totalCount ?? 0}
        totalPages={pagedData?.totalPages ?? 1}
        onClickCreateUser={() => setIsCreateDialogOpen(true)}
        onClickEditUser={setUserToEdit}
        onClickEditUserRole={setSelectedUserForRole}
        onClickDeleteUser={setUserToDelete}
      />

      {/* Role Change Dialog */}
      <EditUserRoleDialog
        open={!!selectedUserForRole}
        user={selectedUserForRole}
        onOpenChange={(open) => {
          if (!open) setSelectedUserForRole(null);
        }}
      />

      {/* Create User Dialog */}
      <CreateUserDialog
        open={isCreateDialogOpen}
        onOpenChange={setIsCreateDialogOpen}
      />

      {/* Edit User Profile Dialog */}
      <EditUserDialog
        open={!!userToEdit}
        user={userToEdit}
        onOpenChange={(open) => {
          if (!open) setUserToEdit(null);
        }}
      />

      {/* Delete User Confirmation Dialog */}
      <DeleteUserDialog
        open={!!userToDelete}
        user={userToDelete}
        onOpenChange={(open) => {
          if (!open) setUserToDelete(null);
        }}
      />
    </div>
  );
}

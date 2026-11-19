import { getApiKostsManageOptions } from "@/api/@tanstack/react-query.gen";
import type { KostType, PublicationStatus } from "@/api/types.gen";
import {
  AssignOwnerDialog,
  DeleteKostDialog,
  ManageKostList,
  ManageKostMetrics,
  ToggleKostStatusDialog,
  type ManagedKost,
  type ManageListingStatus,
} from "@/components/manage/kosts";
import { Button } from "@/components/ui/button";
import { useAuth } from "@/hooks";
import { manageKostMessages } from "@/i18n/messages/manage-kosts";
import { useQuery } from "@tanstack/react-query";
import { createFileRoute, Link } from "@tanstack/react-router";
import { Plus } from "lucide-react";
import { useMemo, useState } from "react";
import { useIntl } from "react-intl";
import { manageKostsSearchSchema } from "@/lib/route-search";

export type { ManageKostsSearch } from "@/lib/route-search";

export const Route = createFileRoute("/_authenticated/_manage/manage/kosts/")({
  validateSearch: manageKostsSearchSchema,
  component: ManageKostsPage,
});

function ManageKostsPage() {
  const intl = useIntl();
  const searchParams = Route.useSearch();

  const { user } = useAuth();
  const roles = user?.roles?.map((r) => r.toLowerCase()) ?? [];
  const isAdmin = roles.includes("admin");
  const isHr = roles.includes("humanresources") || roles.includes("hr");
  const isKostOwner = roles.includes("kostowner");
  const canAssignOwner = isAdmin || isHr;

  const [selectedKostToAssign, setSelectedKostToAssign] =
    useState<ManagedKost | null>(null);
  const [kostStatusToChange, setKostStatusToChange] =
    useState<ManagedKost | null>(null);
  const [selectedKostToDelete, setSelectedKostToDelete] =
    useState<ManagedKost | null>(null);

  const canDeleteKost = (targetKost: ManagedKost) => {
    if (isAdmin || isHr) return true;
    if (isKostOwner && targetKost.ownerId && targetKost.ownerId === user?.id) {
      return true;
    }
    return false;
  };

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

  const handleOpenStatusDialog = (id: string) => {
    const targetKost = rawItems.find((k) => k.id === id);
    if (!targetKost) return;
    setKostStatusToChange(targetKost);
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
            {intl.formatMessage(
              canAssignOwner
                ? manageKostMessages.pageAdminTitle
                : manageKostMessages.pageOwnerTitle,
            )}
          </h1>
          <p className="text-xs text-muted-foreground">
            {intl.formatMessage(
              canAssignOwner
                ? manageKostMessages.pageAdminDescription
                : manageKostMessages.pageOwnerDescription,
            )}
          </p>
        </div>

        <Button
          render={<Link to="/manage/kosts/create" />}
          size="sm"
          className="gap-2 self-start sm:self-auto shrink-0"
        >
          <Plus className="size-4" />
          <span>{intl.formatMessage(manageKostMessages.addKost)}</span>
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
        onToggleStatus={handleOpenStatusDialog}
        onDeleteKost={setSelectedKostToDelete}
        canDeleteKost={canDeleteKost}
        isLoading={isLoading || isFetching}
      />

      {/* Assign Owner Dialog */}
      <AssignOwnerDialog
        open={Boolean(selectedKostToAssign)}
        onOpenChange={(open) => {
          if (!open) setSelectedKostToAssign(null);
        }}
        kost={selectedKostToAssign}
      />

      {/* Change Publication Status Dialog */}
      <ToggleKostStatusDialog
        open={Boolean(kostStatusToChange)}
        onOpenChange={(open) => {
          if (!open) setKostStatusToChange(null);
        }}
        kost={kostStatusToChange}
      />

      {/* Delete Kost Confirmation Dialog */}
      <DeleteKostDialog
        open={Boolean(selectedKostToDelete)}
        onOpenChange={(open) => {
          if (!open) setSelectedKostToDelete(null);
        }}
        kost={selectedKostToDelete}
      />
    </div>
  );
}

import {
  getApiDashboardHrOptions,
  getApiDashboardHrQueryKey,
  getApiKostsManageOptions,
  getApiKostsManageQueryKey,
  getApiKostsManageSummaryQueryKey,
  patchApiKostsByIdRecommendationMutation,
} from "@/api/@tanstack/react-query.gen";
import type { ManagedKostItemDto } from "@/api/types.gen";
import {
  HrRecommendationTable,
  type HrKostListing,
  type HrRecommendationStatusFilter,
} from "@/components/hr";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { toast } from "@/components/ui/toast";
import { hrMessages, hrValueMessages } from "@/i18n/messages/hr";
import { getErrorMessage } from "@/lib/error";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { createFileRoute } from "@tanstack/react-router";
import { useMemo } from "react";
import { FormattedMessage, useIntl } from "react-intl";
import { z } from "zod";

const hrRecommendationsSearchSchema = z.object({
  search: z.string().optional().catch(undefined),
  status: z
    .enum(["all", "recommended", "regular"] as const)
    .optional()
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
    .transform((val) => (val && val !== 10 ? val : undefined))
    .catch(undefined),
});

export const Route = createFileRoute(
  "/_authenticated/_hr/hr/recommendations/"
)({
  validateSearch: hrRecommendationsSearchSchema,
  component: HrRecommendationsPage,
});

function toHrListing(kost: ManagedKostItemDto): HrKostListing {
  return {
    id: kost.id ?? "",
    name: kost.name ?? "",
    type: kost.type ?? "Mixed",
    address: kost.address ?? "",
    officeName: kost.officeName ?? "",
    distanceMeters: kost.distanceToOfficeMeters ?? null,
    basePriceMonthly: kost.basePriceMonthly ?? 0,
    availableRooms: kost.availableRooms ?? 0,
    ownerName: kost.ownerName ?? null,
    isRecommended: kost.isRecommended ?? false,
    primaryImage: kost.primaryThumbnailUrl ?? "",
  };
}

function HrRecommendationsPage() {
  const intl = useIntl();
  const queryClient = useQueryClient();
  const searchParams = Route.useSearch();
  const navigate = Route.useNavigate();

  const activeSearch = searchParams.search ?? "";
  const statusFilter: HrRecommendationStatusFilter =
    searchParams.status ?? "all";
  const pageNumber = searchParams.page ?? 1;
  const pageSize = searchParams.pageSize ?? 10;

  const { data, isLoading, isError, refetch } = useQuery({
    ...getApiKostsManageOptions({
      query: {
        SearchTerm: activeSearch || undefined,
        IsRecommended:
          statusFilter === "all" ? undefined : statusFilter === "recommended",
        PageNumber: pageNumber,
        PageSize: pageSize,
        SortBy: "newest",
      },
    }),
    placeholderData: (previousData) => previousData,
  });

  const { data: dashboardData } = useQuery({
    ...getApiDashboardHrOptions(),
  });

  const listings = useMemo<HrKostListing[]>(
    () => (data?.items ?? []).map(toHrListing),
    [data?.items]
  );

  const updateRecommendationMutation = useMutation({
    ...patchApiKostsByIdRecommendationMutation(),
    onSuccess: (result, variables) => {
      queryClient.invalidateQueries({ queryKey: getApiKostsManageQueryKey() });
      queryClient.invalidateQueries({
        queryKey: getApiKostsManageSummaryQueryKey(),
      });
      queryClient.invalidateQueries({ queryKey: getApiDashboardHrQueryKey() });

      const nextVal =
        result?.isRecommended ?? variables.body?.isRecommended ?? false;
      const name =
        listings.find((l) => l.id === variables.path.id)?.name ?? "Kost";

      toast.add({
        title: intl.formatMessage(
          nextVal
            ? hrMessages.recommendationsToastMarkedTitle
            : hrMessages.recommendationsToastUnmarkedTitle
        ),
        description: intl.formatMessage(
          nextVal
            ? hrValueMessages.recommendationsToastMarkedDescription
            : hrValueMessages.recommendationsToastUnmarkedDescription,
          { name }
        ),
        type: nextVal ? "success" : "info",
      });
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Mengubah Rekomendasi",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat memperbarui rekomendasi kost."
        ),
        type: "error",
      });
    },
  });

  const totalCount = data?.totalCount ?? 0;
  const recommendedCount = dashboardData?.summary?.recommendedCount ?? 0;
  const regularCount =
    (dashboardData?.summary?.totalKosts ?? 0) - recommendedCount;

  const handleToggleRecommend = (id: string) => {
    const listing = listings.find((l) => l.id === id);
    if (!listing || updateRecommendationMutation.isPending) return;

    updateRecommendationMutation.mutate({
      path: { id },
      body: { isRecommended: !listing.isRecommended },
    });
  };

  const updateSearch = (patch: {
    search?: string;
    status?: HrRecommendationStatusFilter;
    page?: number;
    pageSize?: number;
  }) => {
    navigate({
      search: (prev) => ({
        ...prev,
        ...patch,
        page: patch.page ?? undefined,
      }),
    });
  };

  return (
    <div className="flex flex-col gap-6">
      {/* Page Header */}
      <div className="flex flex-col gap-1">
        <h1 className="text-2xl font-bold tracking-tight text-foreground">
          {intl.formatMessage(hrMessages.recommendationsTitle)}
        </h1>
        <p className="text-xs text-muted-foreground">
          <FormattedMessage
            {...hrValueMessages.recommendationsDescription}
            values={{ strong: (chunks) => <strong>{chunks}</strong> }}
          />
        </p>
      </div>

      {/* Metrics Cards */}
      <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              {intl.formatMessage(hrMessages.recommendationsMetricsTotal)}
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {dashboardData?.summary?.totalKosts ?? totalCount}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              {intl.formatMessage(hrMessages.statusRecommended)}
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {recommendedCount}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              {intl.formatMessage(hrMessages.recommendationsMetricsRegular)}
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {regularCount}
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Live Data State */}
      {isLoading && (
        <p className="text-xs text-muted-foreground">Memuat data kost...</p>
      )}

      {isError && (
        <Card className="p-4">
          <CardContent className="p-0 flex items-center justify-between gap-3">
            <span className="text-xs text-muted-foreground">
              Gagal memuat data kost.
            </span>
            <Button
              variant="outline"
              size="sm"
              onClick={() => refetch()}
              className="cursor-pointer"
            >
              Coba Lagi
            </Button>
          </CardContent>
        </Card>
      )}

      {/* Recommendation Table */}
      <HrRecommendationTable
        listings={listings}
        searchQuery={activeSearch}
        statusFilter={statusFilter}
        pageNumber={pageNumber}
        pageSize={pageSize}
        totalCount={totalCount}
        onSearchChange={(search) =>
          updateSearch({ search: search.trim() || undefined })
        }
        onStatusFilterChange={(status) =>
          updateSearch({ status: status === "all" ? undefined : status })
        }
        onPageChange={(page) => updateSearch({ page })}
        onPageSizeChange={(size) =>
          navigate({
            search: (prev) => ({
              ...prev,
              pageSize: size === 10 ? undefined : size,
              page: undefined,
            }),
          })
        }
        onToggleRecommend={handleToggleRecommend}
      />
    </div>
  );
}

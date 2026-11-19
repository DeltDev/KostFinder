import {
  getApiKostsManageOptions,
  getApiKostsManageQueryKey,
  getApiKostsManageSummaryQueryKey,
  patchApiKostsByIdRecommendationMutation,
} from "@/api/@tanstack/react-query.gen";
import type { ManagedKostItemDto } from "@/api/types.gen";
import { HrVerificationTable } from "@/components/hr";
import type { HrKostListing } from "@/components/hr";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { toast } from "@/components/ui/toast";
import { hrMessages, hrValueMessages } from "@/i18n/messages/hr";
import { getErrorMessage } from "@/lib/error";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { createFileRoute } from "@tanstack/react-router";
import { useMemo } from "react";
import { FormattedMessage, useIntl } from "react-intl";

export const Route = createFileRoute(
  "/_authenticated/_hr/hr/recommendations/"
)({
  component: HrRecommendationsPage,
});

const PAGE_SIZE = 50;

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

  const { data, isLoading, isError, refetch } = useQuery({
    ...getApiKostsManageOptions({
      query: { PageSize: PAGE_SIZE, SortBy: "newest" },
    }),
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

  const recommendedCount = listings.filter((l) => l.isRecommended).length;
  const regularCount = listings.length - recommendedCount;

  const handleToggleRecommend = (id: string) => {
    const listing = listings.find((l) => l.id === id);
    if (!listing || updateRecommendationMutation.isPending) return;

    updateRecommendationMutation.mutate({
      path: { id },
      body: { isRecommended: !listing.isRecommended },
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
              {listings.length}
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

      {/* Verification / Recommendation Table */}
      <HrVerificationTable
        listings={listings}
        onToggleRecommend={handleToggleRecommend}
      />
    </div>
  );
}

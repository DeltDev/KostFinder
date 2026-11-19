import {
  deleteApiReviewsByIdMutation,
  getApiKostsOptions,
  getApiReviewsOptions,
  getApiReviewsQueryKey,
} from "@/api/@tanstack/react-query.gen";
import {
  ManageReviewTable,
  type KostReview,
  type ManageReviewRatingFilter,
} from "@/components/manage/reviews";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { toast } from "@/components/ui/toast";
import { useAuth } from "@/hooks";
import {
  manageReviewMessages,
  manageReviewValueMessages,
} from "@/i18n/messages/manage-reviews";
import { getErrorMessage } from "@/lib/error";
import {
  keepPreviousData,
  useMutation,
  useQuery,
  useQueryClient,
} from "@tanstack/react-query";
import { createFileRoute } from "@tanstack/react-router";
import { AlertCircle } from "lucide-react";
import { useEffect, useMemo, useState } from "react";
import { useIntl } from "react-intl";

export const Route = createFileRoute("/_authenticated/_manage/manage/reviews/")(
  {
    component: ManageReviewsPage,
  },
);

/** Search is debounced so typing does not fire a request per keystroke. */
const SEARCH_DEBOUNCE_MS = 300;

/** The public kost listing caps a page at 50, which is enough for the filter dropdown. */
const KOST_FILTER_PAGE_SIZE = 50;

function ManageReviewsPage() {
  const intl = useIntl();
  const queryClient = useQueryClient();
  const { user } = useAuth();
  const roles = user?.roles?.map((r) => r.toLowerCase()) ?? [];
  const isAdmin = roles.includes("admin");
  const isHr = roles.includes("humanresources") || roles.includes("hr");
  const canModerate = isAdmin || isHr;

  // Search, filters and the page are sent to the backend, which owns the filtering and the pagination.
  const [searchInput, setSearchInput] = useState("");
  const [searchTerm, setSearchTerm] = useState("");
  const [ratingFilter, setRatingFilter] =
    useState<ManageReviewRatingFilter>("all");
  const [kostFilter, setKostFilter] = useState("all");
  const [pageNumber, setPageNumber] = useState(1);
  const [pageSize, setPageSize] = useState(10);

  useEffect(() => {
    const trimmed = searchInput.trim();
    const timeout = setTimeout(() => {
      if (trimmed !== searchTerm) {
        setSearchTerm(trimmed);
        setPageNumber(1);
      }
    }, SEARCH_DEBOUNCE_MS);

    return () => clearTimeout(timeout);
  }, [searchInput, searchTerm]);

  const ratingQuery =
    ratingFilter === "all"
      ? {}
      : ratingFilter === "low"
        ? { MaxRating: 2 }
        : { Rating: Number(ratingFilter) };

  const { data, isLoading, isError, error, isFetching, refetch } = useQuery({
    ...getApiReviewsOptions({
      query: {
        SearchTerm: searchTerm || undefined,
        KostId: kostFilter === "all" ? undefined : kostFilter,
        PageNumber: pageNumber,
        PageSize: pageSize,
        ...ratingQuery,
      },
    }),
    placeholderData: keepPreviousData,
  });

  const { data: kostOptionsData } = useQuery({
    ...getApiKostsOptions({
      query: { PageNumber: 1, PageSize: KOST_FILTER_PAGE_SIZE },
    }),
  });

  const deleteReviewMutation = useMutation({
    ...deleteApiReviewsByIdMutation(),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: getApiReviewsQueryKey() });

      toast.add({
        title: intl.formatMessage(manageReviewMessages.toastDeletedTitle),
        description: intl.formatMessage(
          manageReviewMessages.toastDeletedDescription,
        ),
        type: "success",
      });
    },
    onError: (mutationError) => {
      toast.add({
        title: intl.formatMessage(manageReviewMessages.toastDeleteErrorTitle),
        description: getErrorMessage(
          mutationError,
          intl.formatMessage(
            manageReviewMessages.toastDeleteErrorFallback,
          ),
        ),
        type: "error",
      });
    },
  });

  const handleDeleteReview = async (id: string) => {
    await deleteReviewMutation.mutateAsync({ path: { id } });

    // Removing the last row of a page leaves it empty; step back to the previous page.
    if ((data?.items?.length ?? 0) === 1 && pageNumber > 1) {
      setPageNumber(pageNumber - 1);
    }
  };

  const handleRatingFilterChange = (value: ManageReviewRatingFilter) => {
    setRatingFilter(value);
    setPageNumber(1);
  };

  const handleKostFilterChange = (value: string) => {
    setKostFilter(value);
    setPageNumber(1);
  };

  const handlePageSizeChange = (size: number) => {
    setPageSize(size);
    setPageNumber(1);
  };

  const reviews: KostReview[] = data?.items ?? [];

  const availableKosts = useMemo(
    () =>
      (kostOptionsData?.items ?? [])
        .filter((kost) => kost.id && kost.name)
        .map((kost) => ({ id: kost.id as string, name: kost.name as string })),
    [kostOptionsData],
  );

  const totalCount = data?.totalCount ?? 0;
  const totalPages = data?.totalPages ?? 0;

  return (
    <div className="container mx-auto flex flex-col gap-6 p-4 py-6 md:p-8">
      {/* Page Header */}
      <div className="flex flex-col gap-1">
        <h1 className="text-2xl font-bold tracking-tight text-foreground">
          {canModerate
            ? intl.formatMessage(manageReviewMessages.pageTitleModerate)
            : intl.formatMessage(manageReviewMessages.pageTitleOwner)}
        </h1>
        <p className="text-xs text-muted-foreground">
          {canModerate
            ? intl.formatMessage(manageReviewMessages.pageDescriptionModerate)
            : intl.formatMessage(manageReviewMessages.pageDescriptionOwner)}
        </p>
      </div>

      {/* Error Banner */}
      {isError && (
        <div className="flex items-center justify-between p-4 bg-destructive/10 border border-destructive/20 rounded-lg text-sm text-destructive gap-3">
          <div className="flex items-center gap-2">
            <AlertCircle className="size-4 shrink-0" />
            <span>
              {intl.formatMessage(manageReviewValueMessages.loadError, {
                message: getErrorMessage(
                  error,
                  intl.formatMessage(manageReviewMessages.loadErrorFallback),
                ),
              })}
            </span>
          </div>
          <Button
            variant="outline"
            size="sm"
            onClick={() => refetch()}
            disabled={isFetching}
          >
            {intl.formatMessage(manageReviewMessages.retry)}
          </Button>
        </div>
      )}

      {/* Summary KPIs (counts come from the backend, so they follow the active search) */}
      <div className="grid grid-cols-2 sm:grid-cols-3 gap-3">
        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              {intl.formatMessage(manageReviewMessages.metricsTotal)}
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {totalCount}
            </div>
            <span className="text-[11px] text-muted-foreground">
              {searchTerm || ratingFilter !== "all" || kostFilter !== "all"
                ? intl.formatMessage(manageReviewMessages.metricsFiltered)
                : intl.formatMessage(manageReviewMessages.metricsAll)}
            </span>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              {intl.formatMessage(manageReviewMessages.metricsPage)}
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {totalPages === 0 ? 0 : pageNumber} / {totalPages}
            </div>
            <span className="text-[11px] text-muted-foreground">
              {pageSize > 0
                ? intl.formatMessage(manageReviewValueMessages.metricsPerPage, {
                    count: pageSize,
                  })
                : "—"}
            </span>
          </CardContent>
        </Card>

        <Card className="p-4 col-span-2 sm:col-span-1">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              {intl.formatMessage(manageReviewMessages.metricsFilterActive)}
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {ratingFilter === "all"
                ? intl.formatMessage(manageReviewMessages.metricsAllFilter)
                : ratingFilter === "low"
                  ? "≤ 2★"
                  : `${ratingFilter}★`}
            </div>
            <span className="text-[11px] text-muted-foreground">
              {intl.formatMessage(manageReviewMessages.metricsAppliedByServer)}
            </span>
          </CardContent>
        </Card>
      </div>

      {/* Main Reviews Table */}
      <ManageReviewTable
        reviews={reviews}
        isLoading={isLoading}
        searchQuery={searchInput}
        ratingFilter={ratingFilter}
        kostFilter={kostFilter}
        pageNumber={pageNumber}
        pageSize={pageSize}
        totalCount={totalCount}
        onSearchChange={setSearchInput}
        onRatingFilterChange={handleRatingFilterChange}
        onKostFilterChange={handleKostFilterChange}
        onPageChange={setPageNumber}
        onPageSizeChange={handlePageSizeChange}
        onDeleteReview={canModerate ? handleDeleteReview : undefined}
        canModerate={canModerate}
        availableKosts={availableKosts}
      />
    </div>
  );
}

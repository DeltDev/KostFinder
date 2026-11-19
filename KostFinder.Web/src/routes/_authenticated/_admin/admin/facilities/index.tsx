import {
  deleteApiFacilitiesByIdMutation,
  getApiFacilitiesOptions,
  getApiFacilitiesQueryKey,
  postApiFacilitiesMutation,
  putApiFacilitiesByIdMutation,
} from "@/api/@tanstack/react-query.gen";
import type { CreateFacilityDto, UpdateFacilityDto } from "@/api/types.gen";
import type {
  AdminFacility,
  FacilityCategoryFilter,
} from "@/components/admin";
import {
  DeleteFacilityDialog,
  FacilityDialog,
  FacilityTable,
} from "@/components/admin";
import { Button } from "@/components/ui/button";
import { toast } from "@/components/ui/toast";
import { useDebounceValue } from "@/hooks";
import { getErrorMessage } from "@/lib/error";
import { adminMessages, adminValueMessages } from "@/i18n/messages/admin";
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
import { z } from "zod";

const facilitySearchSchema = z.object({
  search: z
    .string()
    .optional()
    .transform((val) => {
      const trimmed = val?.trim();
      return trimmed ? trimmed : undefined;
    })
    .catch(undefined),
  category: z
    .enum(["Room", "Shared", "Environment", "Policy"] as const)
    .optional()
    .catch(undefined),
  page: z
    .number()
    .int()
    .positive()
    .optional()
    .transform((val) => (val === 1 ? undefined : val))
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
  "/_authenticated/_admin/admin/facilities/",
)({
  validateSearch: facilitySearchSchema,
  component: AdminFacilitiesPage,
});

function AdminFacilitiesPage() {
  const intl = useIntl();
  const queryClient = useQueryClient();
  const searchParams = Route.useSearch();
  const navigate = Route.useNavigate();

  const activeSearch = searchParams.search ?? "";
  const categoryFilter: FacilityCategoryFilter =
    searchParams.category ?? "all";
  const pageNumber = searchParams.page ?? 1;
  const pageSize = searchParams.pageSize ?? 10;

  // Local state for search input
  const [searchInput, setSearchInput] = useState(activeSearch);
  const debouncedSearch = useDebounceValue(searchInput);

  // Dialog states for Create / Edit / Delete
  const [isFormOpen, setIsFormOpen] = useState(false);
  const [facilityToEdit, setFacilityToEdit] = useState<AdminFacility | null>(
    null,
  );
  const [facilityToDelete, setFacilityToDelete] =
    useState<AdminFacility | null>(null);

  // Keep searchInput in sync when searchParam changes externally (e.g. back/forward navigation)
  useEffect(() => {
    setSearchInput(activeSearch);
  }, [activeSearch]);

  // Push debounced search to URL search params
  useEffect(() => {
    const trimmed = debouncedSearch.trim();
    if (trimmed !== activeSearch) {
      navigate({
        search: (prev) => ({
          ...prev,
          search: trimmed || undefined,
          page: undefined,
        }),
      });
    }
  }, [debouncedSearch, activeSearch, navigate]);

  const { data, isLoading, isError, error, isFetching, refetch } = useQuery({
    ...getApiFacilitiesOptions({
      query: {
        SearchTerm: activeSearch || undefined,
        Category: categoryFilter === "all" ? undefined : categoryFilter,
        PageNumber: pageNumber,
        PageSize: pageSize,
      },
    }),
    placeholderData: keepPreviousData,
  });

  const invalidateFacilities = () =>
    queryClient.invalidateQueries({ queryKey: getApiFacilitiesQueryKey() });

  const createFacilityMutation = useMutation({
    ...postApiFacilitiesMutation(),
    onSuccess: (created) => {
      invalidateFacilities();

      toast.add({
        title: intl.formatMessage(adminMessages.facilitiesToastCreateTitle),
        description: intl.formatMessage(
          adminValueMessages.facilitiesToastCreateDescription,
          { name: created?.name ?? "" },
        ),
        type: "success",
      });
    },
    onError: (mutationError) => {
      toast.add({
        title: intl.formatMessage(adminMessages.facilitiesToastCreateErrorTitle),
        description: getErrorMessage(
          mutationError,
          intl.formatMessage(
            adminMessages.facilitiesToastCreateErrorFallback,
          ),
        ),
        type: "error",
      });
    },
  });

  const updateFacilityMutation = useMutation({
    ...putApiFacilitiesByIdMutation(),
    onSuccess: (updated) => {
      invalidateFacilities();

      toast.add({
        title: intl.formatMessage(adminMessages.facilitiesToastUpdateTitle),
        description: intl.formatMessage(
          adminValueMessages.facilitiesToastUpdateDescription,
          { name: updated?.name ?? "" },
        ),
        type: "success",
      });
    },
    onError: (mutationError) => {
      toast.add({
        title: intl.formatMessage(adminMessages.facilitiesToastUpdateErrorTitle),
        description: getErrorMessage(
          mutationError,
          intl.formatMessage(
            adminMessages.facilitiesToastUpdateErrorFallback,
          ),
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
      invalidateFacilities();

      toast.add({
        title: intl.formatMessage(adminMessages.facilitiesToastDeleteTitle),
        description: intl.formatMessage(
          adminMessages.facilitiesToastDeleteDescription,
        ),
        type: "success",
      });
    },
    onError: (mutationError) => {
      toast.add({
        title: intl.formatMessage(adminMessages.facilitiesToastDeleteErrorTitle),
        description: getErrorMessage(
          mutationError,
          intl.formatMessage(
            adminMessages.facilitiesToastDeleteErrorFallback,
          ),
        ),
        type: "error",
      });
    },
  });

  const handleCategoryChange = (value: FacilityCategoryFilter) => {
    navigate({
      search: (prev) => ({
        ...prev,
        category: value === "all" ? undefined : value,
        page: undefined,
      }),
    });
  };

  const handlePageChange = (page: number) => {
    navigate({
      search: (prev) => ({
        ...prev,
        page: page > 1 ? page : undefined,
      }),
    });
  };

  const handlePageSizeChange = (size: number) => {
    navigate({
      search: (prev) => ({
        ...prev,
        pageSize: size === 10 ? undefined : size,
        page: undefined,
      }),
    });
  };

  const handleDelete = async (id: number) => {
    await deleteFacilityMutation.mutateAsync({ path: { id } });

    // Removing the last row of a page leaves it empty; step back to the previous page.
    if ((data?.items?.length ?? 0) === 1 && pageNumber > 1) {
      handlePageChange(pageNumber - 1);
    }
  };

  const facilities = useMemo<AdminFacility[]>(
    () =>
      (data?.items ?? []).map((facility) => ({
        id: facility.id ?? 0,
        name: facility.name ?? "",
        category: (facility.facilityCategory ??
          "Room") as AdminFacility["category"],
        iconName: facility.iconName ?? "sparkles",
      })),
    [data],
  );

  const totalCount = data?.totalCount ?? 0;

  return (
    <div className="flex flex-col gap-6">
      {/* Page Header */}
      <div className="flex flex-col gap-1">
        <h1 className="text-2xl font-bold tracking-tight text-foreground">
          {intl.formatMessage(adminMessages.facilitiesTitle)}
        </h1>
        <p className="text-xs text-muted-foreground">
          {intl.formatMessage(adminMessages.facilitiesDescription)}
        </p>
      </div>

      {/* Error Banner */}
      {isError && (
        <div className="flex items-center justify-between p-4 bg-destructive/10 border border-destructive/20 rounded-lg text-sm text-destructive gap-3">
          <div className="flex items-center gap-2">
            <AlertCircle className="size-4 shrink-0" />
            <span>
              {intl.formatMessage(adminValueMessages.facilitiesLoadError, {
                message: getErrorMessage(
                  error,
                  intl.formatMessage(adminMessages.loadErrorFallback),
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
            {intl.formatMessage(adminMessages.retry)}
          </Button>
        </div>
      )}

      {/* Main Facilities Table */}
      <FacilityTable
        facilities={facilities}
        isLoading={isLoading}
        searchQuery={searchInput}
        categoryFilter={categoryFilter}
        pageNumber={pageNumber}
        pageSize={pageSize}
        totalCount={totalCount}
        onSearchChange={setSearchInput}
        onCategoryChange={handleCategoryChange}
        onPageChange={handlePageChange}
        onPageSizeChange={handlePageSizeChange}
        onClickCreateFacility={() => {
          setFacilityToEdit(null);
          setIsFormOpen(true);
        }}
        onClickEditFacility={(fac) => {
          setFacilityToEdit(fac);
          setIsFormOpen(true);
        }}
        onClickDeleteFacility={(fac) => {
          setFacilityToDelete(fac);
        }}
      />

      {/* Create / Edit Facility Dialog */}
      <FacilityDialog
        open={isFormOpen}
        onOpenChange={(open) => {
          setIsFormOpen(open);
          if (!open) setFacilityToEdit(null);
        }}
        facility={facilityToEdit}
        onCreate={handleCreate}
        onUpdate={handleUpdate}
      />

      {/* Delete Confirmation Alert Dialog */}
      <DeleteFacilityDialog
        open={!!facilityToDelete}
        onOpenChange={(open) => !open && setFacilityToDelete(null)}
        facility={facilityToDelete}
        onConfirm={handleDelete}
      />
    </div>
  );
}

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
  AdminFacilityCategoryFilter,
} from "@/components/admin";
import {
  AdminDeleteFacilityDialog,
  AdminFacilityDialog,
  AdminFacilityTable,
} from "@/components/admin";
import { Button } from "@/components/ui/button";
import { toast } from "@/components/ui/toast";
import { useDebounceValue } from "@/hooks";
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
});

export const Route = createFileRoute(
  "/_authenticated/_admin/admin/facilities/",
)({
  validateSearch: facilitySearchSchema,
  component: AdminFacilitiesPage,
});

function AdminFacilitiesPage() {
  const queryClient = useQueryClient();
  const searchParams = Route.useSearch();
  const navigate = Route.useNavigate();

  const activeSearch = searchParams.search ?? "";
  const categoryFilter: AdminFacilityCategoryFilter =
    searchParams.category ?? "all";
  const pageNumber = searchParams.page ?? 1;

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
        title: "Fasilitas Ditambahkan",
        description: `Fasilitas "${created?.name ?? ""}" berhasil ditambahkan ke master data.`,
        type: "success",
      });
    },
    onError: (mutationError) => {
      toast.add({
        title: "Gagal Menambahkan Fasilitas",
        description: getErrorMessage(
          mutationError,
          "Terjadi kesalahan saat menambahkan fasilitas.",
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
        title: "Fasilitas Diperbarui",
        description: `Fasilitas "${updated?.name ?? ""}" berhasil diperbarui.`,
        type: "success",
      });
    },
    onError: (mutationError) => {
      toast.add({
        title: "Gagal Memperbarui Fasilitas",
        description: getErrorMessage(
          mutationError,
          "Terjadi kesalahan saat memperbarui fasilitas.",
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
        title: "Fasilitas Dihapus",
        description: "Fasilitas telah dihapus dari master data.",
        type: "success",
      });
    },
    onError: (mutationError) => {
      toast.add({
        title: "Gagal Menghapus Fasilitas",
        description: getErrorMessage(
          mutationError,
          "Terjadi kesalahan saat menghapus fasilitas.",
        ),
        type: "error",
      });
    },
  });

  const handleCategoryChange = (value: AdminFacilityCategoryFilter) => {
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
  const pageSize = data?.pageSize ?? 0;

  return (
    <div className="flex flex-col gap-6">
      {/* Page Header */}
      <div className="flex flex-col gap-1">
        <h1 className="text-2xl font-bold tracking-tight text-foreground">
          Master Fasilitas
        </h1>
        <p className="text-xs text-muted-foreground">
          Kelola master data fasilitas kamar, fasilitas bersama, keamanan
          sekitar, dan kebijakan kost.
        </p>
      </div>

      {/* Error Banner */}
      {isError && (
        <div className="flex items-center justify-between p-4 bg-destructive/10 border border-destructive/20 rounded-lg text-sm text-destructive gap-3">
          <div className="flex items-center gap-2">
            <AlertCircle className="size-4 shrink-0" />
            <span>
              Gagal memuat data fasilitas:{" "}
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

      {/* Main Facilities Table */}
      <AdminFacilityTable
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
      <AdminFacilityDialog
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
      <AdminDeleteFacilityDialog
        open={!!facilityToDelete}
        onOpenChange={(open) => !open && setFacilityToDelete(null)}
        facility={facilityToDelete}
        onConfirm={handleDelete}
      />
    </div>
  );
}

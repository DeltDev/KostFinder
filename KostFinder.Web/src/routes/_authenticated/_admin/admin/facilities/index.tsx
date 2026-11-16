import {
  deleteApiFacilitiesByIdMutation,
  getApiFacilitiesOptions,
  getApiFacilitiesQueryKey,
  postApiFacilitiesMutation,
  putApiFacilitiesByIdMutation,
} from "@/api/@tanstack/react-query.gen";
import type { CreateFacilityDto, UpdateFacilityDto } from "@/api/types.gen";
import { AdminFacilityTable } from "@/components/admin";
import type { AdminFacility, AdminFacilityCategoryFilter } from "@/components/admin";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { toast } from "@/components/ui/toast";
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

export const Route = createFileRoute(
  "/_authenticated/_admin/admin/facilities/"
)({
  component: AdminFacilitiesPage,
});

/** Search is debounced so typing does not fire a request per keystroke. */
const SEARCH_DEBOUNCE_MS = 300;

function AdminFacilitiesPage() {
  const queryClient = useQueryClient();

  // Search, category and page live here because they are sent to the backend, which owns
  // the filtering and the pagination.
  const [searchInput, setSearchInput] = useState("");
  const [searchTerm, setSearchTerm] = useState("");
  const [categoryFilter, setCategoryFilter] =
    useState<AdminFacilityCategoryFilter>("all");
  const [pageNumber, setPageNumber] = useState(1);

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

  const { data, isLoading, isError, error, isFetching, refetch } = useQuery({
    ...getApiFacilitiesOptions({
      query: {
        SearchTerm: searchTerm || undefined,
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

  const handleDelete = async (id: number) => {
    await deleteFacilityMutation.mutateAsync({ path: { id } });

    // Removing the last row of a page leaves it empty; step back to the previous page.
    if ((data?.items?.length ?? 0) === 1 && pageNumber > 1) {
      setPageNumber(pageNumber - 1);
    }
  };

  const handleCategoryChange = (value: AdminFacilityCategoryFilter) => {
    setCategoryFilter(value);
    setPageNumber(1);
  };

  const handlePageChange = (page: number) => {
    setPageNumber(page);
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
  const totalPages = data?.totalPages ?? 0;

  return (
    <div className="flex flex-col gap-6">
      {/* Page Header */}
      <div className="flex flex-col gap-1">
        <h1 className="text-2xl font-bold tracking-tight text-foreground">
          Master Fasilitas
        </h1>
        <p className="text-xs text-muted-foreground">
          Kelola master data fasilitas kamar, fasilitas bersama, keamanan sekitar, dan kebijakan kost.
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

      {/* Summary KPIs (counts come from the backend, so they follow the active search) */}
      <div className="grid grid-cols-2 sm:grid-cols-3 gap-3">
        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Total Fasilitas
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {totalCount}
            </div>
            <span className="text-[11px] text-muted-foreground">
              {searchTerm || categoryFilter !== "all"
                ? "Sesuai pencarian dan filter"
                : "Seluruh master data"}
            </span>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Halaman
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {totalPages === 0 ? 0 : pageNumber} / {totalPages}
            </div>
            <span className="text-[11px] text-muted-foreground">
              {pageSize > 0 ? `${pageSize} fasilitas per halaman` : "—"}
            </span>
          </CardContent>
        </Card>

        <Card className="p-4 col-span-2 sm:col-span-1">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Filter Kategori
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {categoryFilter === "all" ? "Semua" : categoryFilter}
            </div>
            <span className="text-[11px] text-muted-foreground">
              Diterapkan oleh server
            </span>
          </CardContent>
        </Card>
      </div>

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
        onCreate={handleCreate}
        onUpdate={handleUpdate}
        onDelete={handleDelete}
      />
    </div>
  );
}

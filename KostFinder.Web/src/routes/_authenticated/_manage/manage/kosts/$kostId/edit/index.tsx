import { getApiKostsByIdOptions } from "@/api/@tanstack/react-query.gen";
import { KostForm } from "@/components/manage/kosts";
import { Button } from "@/components/ui/button";
import { Skeleton } from "@/components/ui/skeleton";
import { useQuery } from "@tanstack/react-query";
import { createFileRoute, Link } from "@tanstack/react-router";

export const Route = createFileRoute(
  "/_authenticated/_manage/manage/kosts/$kostId/edit/",
)({
  component: EditKostPage,
});

function EditKostPage() {
  const { kostId } = Route.useParams();

  const {
    data: existing,
    isLoading,
    isError,
  } = useQuery(getApiKostsByIdOptions({ path: { id: kostId } }));

  if (isLoading) {
    return (
      <div className="container mx-auto p-4 py-8 md:p-8 space-y-6">
        <Skeleton className="h-10 w-48" />
        <Skeleton className="h-96 w-full rounded-xl" />
      </div>
    );
  }

  if (isError || !existing) {
    return (
      <div className="container mx-auto p-4 py-8 md:p-8 text-center space-y-4">
        <h2 className="text-xl font-bold text-foreground">
          Properti Tidak Ditemukan
        </h2>
        <p className="text-sm text-muted-foreground">
          Properti kost dengan ID tersebut tidak dapat ditemukan atau telah
          dihapus.
        </p>
        <Button render={<Link to="/manage/kosts" />}>
          Kembali ke Kelola Kost
        </Button>
      </div>
    );
  }

  return (
    <div className="container mx-auto p-4 py-8 md:p-8">
      <KostForm
        isEditing
        kostId={kostId}
        initialData={{
          id: existing.id,
          name: existing.name ?? "",
          type: existing.type,
          address: existing.address ?? "",
          latitude: existing.latitude,
          longitude: existing.longitude,
          gmapsUrl: existing.gmapsUrl ?? "",
          description: existing.description ?? "",
          contactName: existing.contactName ?? "",
          contactNumber: existing.contactNumber ?? "",
          facilityIds:
            existing.facilities
              ?.map((f) => f.id)
              .filter((id): id is number => typeof id === "number") ?? [],
          kostImages:
            existing.images?.map((img, idx) => ({
              url: img.imagePath ?? "",
              thumbnailUrl: img.thumbnailPath ?? undefined,
              caption: img.caption ?? "",
              displayOrder: img.displayOrder ?? idx,
            })) ?? [],
        }}
      />
    </div>
  );
}

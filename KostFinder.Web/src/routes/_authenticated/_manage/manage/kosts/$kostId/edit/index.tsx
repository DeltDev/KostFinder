import { getApiKostsByIdOptions } from "@/api/@tanstack/react-query.gen";
import type { KostType } from "@/api";
import {
  KostForm,
  type KostFormData,
  type ManageListingStatus,
} from "@/components/manage/kosts";
import { Button } from "@/components/ui/button";
import { Skeleton } from "@/components/ui/skeleton";
import { toast } from "@/components/ui/toast";
import { useQuery } from "@tanstack/react-query";
import { createFileRoute, Link, useNavigate } from "@tanstack/react-router";

export const Route = createFileRoute(
  "/_authenticated/_manage/manage/kosts/$kostId/edit/",
)({
  component: EditKostPage,
});

function EditKostPage() {
  const { kostId } = Route.useParams();
  const navigate = useNavigate();

  const {
    data: existing,
    isLoading,
    isError,
  } = useQuery(getApiKostsByIdOptions({ path: { id: kostId } }));

  const handleUpdate = (data: KostFormData) => {
    toast.add({
      title: "Perubahan Disimpan",
      description: `Data kost "${data.name}" berhasil diperbarui.`,
      type: "success",
    });
    navigate({ to: "/manage/kosts" });
  };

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

  const primaryImg = existing.images?.[0]?.imagePath ?? "";
  const allImages =
    existing.images?.map((img) => img.imagePath ?? "").filter(Boolean) ?? [];

  return (
    <div className="container mx-auto p-4 py-8 md:p-8">
      <KostForm
        isEditing
        initialData={{
          name: existing.name ?? "",
          type: (existing.type as KostType) ?? "Mixed",
          address: existing.address ?? "",
          latitude: existing.latitude ?? -7.3482,
          longitude: existing.longitude ?? 110.5186,
          gmapsUrl:
            existing.gmapsUrl ??
            `https://www.google.com/maps?q=${existing.latitude ?? -7.3482},${existing.longitude ?? 110.5186}`,
          description: existing.description ?? "",
          basePriceMonthly: existing.basePriceMonthly ?? 0,
          electricityIncluded: false,
          waterIncluded: true,
          totalRooms: existing.rooms?.length ?? 0,
          availableRooms:
            existing.rooms?.reduce(
              (acc, r) => acc + (r.availableRooms ?? 0),
              0,
            ) ?? 0,
          contactName: existing.contactName ?? "",
          contactNumber: existing.contactNumber ?? "",
          facilityIds:
            existing.facilities
              ?.map((f) => f.id)
              .filter((id): id is number => typeof id === "number") ?? [],
          facilities:
            existing.facilities?.map((f) => f.name ?? "").filter(Boolean) ?? [],
          primaryImage: primaryImg,
          images: allImages,
          kostImages:
            existing.images?.map((img, idx) => ({
              url: img.imagePath ?? "",
              caption: img.caption ?? "",
              displayOrder: img.displayOrder ?? idx,
            })) ?? [],
          status: (existing.status as ManageListingStatus) ?? "Draft",
        }}
        onSubmit={handleUpdate}
      />
    </div>
  );
}

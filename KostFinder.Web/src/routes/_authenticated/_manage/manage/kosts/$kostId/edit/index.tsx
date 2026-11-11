import { KostForm, MOCK_MANAGED_KOSTS } from "@/components/manage";
import type { KostFormData } from "@/components/manage";
import { toast } from "@/components/ui/toast";
import { createFileRoute, useNavigate } from "@tanstack/react-router";

export const Route = createFileRoute(
  "/_authenticated/_manage/manage/kosts/$kostId/edit/"
)({
  component: EditKostPage,
});

function EditKostPage() {
  const { kostId } = Route.useParams();
  const navigate = useNavigate();

  // Find existing kost or use fallback
  const existing =
    MOCK_MANAGED_KOSTS.find((k) => k.id === kostId) || MOCK_MANAGED_KOSTS[0];

  const handleUpdate = (data: KostFormData) => {
    toast.add({
      title: "Perubahan Disimpan",
      description: `Data kost "${data.name}" berhasil diperbarui.`,
      type: "success",
    });
    navigate({ to: "/manage/kosts" });
  };

  return (
    <div className="container mx-auto p-4 py-8 md:p-8">
      <KostForm
        isEditing
        initialData={{
          name: existing.name,
          type: existing.type,
          address: existing.address,
          area: existing.area,
          latitude: existing.latitude ?? -7.3482,
          longitude: existing.longitude ?? 110.5186,
          gmapsUrl:
            existing.gmapsUrl ??
            `https://www.google.com/maps?q=${existing.latitude ?? -7.3482},${existing.longitude ?? 110.5186}`,
          basePriceMonthly: existing.basePriceMonthly,
          electricityIncluded: existing.electricityIncluded,
          waterIncluded: existing.waterIncluded,
          totalRooms: existing.totalRooms,
          availableRooms: existing.availableRooms,
          contactName: existing.contactName ?? existing.ownerName ?? "Budi Santoso",
          contactNumber: existing.contactNumber ?? existing.contactWhatsApp ?? "081234567890",
          contactWhatsApp: existing.contactWhatsApp,
          facilities: existing.facilities,
          primaryImage: existing.primaryImage,
          images: existing.images ?? (existing.primaryImage ? [existing.primaryImage] : []),
          kostImages:
            existing.kostImages ??
            (existing.images ?? [existing.primaryImage]).filter(Boolean).map((img, idx) => ({
              url: img,
              caption: idx === 0 ? "Foto Utama / Fasad Depan" : `Foto Area Kost ${idx + 1}`,
              displayOrder: idx,
            })),
          isOfficialPartner: existing.isOfficialPartner,
          status: existing.status,
        }}
        onSubmit={handleUpdate}
      />
    </div>
  );
}


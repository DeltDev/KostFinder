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
          basePriceMonthly: existing.basePriceMonthly,
          electricityIncluded: existing.electricityIncluded,
          waterIncluded: existing.waterIncluded,
          totalRooms: existing.totalRooms,
          availableRooms: existing.availableRooms,
          contactWhatsApp: existing.contactWhatsApp,
          facilities: existing.facilities,
          primaryImage: existing.primaryImage,
          isOfficialPartner: existing.isOfficialPartner,
          status: existing.status,
        }}
        onSubmit={handleUpdate}
      />
    </div>
  );
}


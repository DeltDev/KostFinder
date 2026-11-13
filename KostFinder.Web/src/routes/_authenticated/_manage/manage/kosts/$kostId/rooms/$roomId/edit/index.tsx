import {
  MOCK_MANAGED_ROOM_TIERS,
  RoomForm,
  type RoomFormData,
} from "@/components/manage/rooms";
import { MOCK_MANAGED_KOSTS } from "@/components/manage";
import { toast } from "@/components/ui/toast";
import { createFileRoute, useNavigate } from "@tanstack/react-router";

export const Route = createFileRoute(
  "/_authenticated/_manage/manage/kosts/$kostId/rooms/$roomId/edit/"
)({
  component: EditKostRoomPage,
});

function EditKostRoomPage() {
  const { kostId, roomId } = Route.useParams();
  const navigate = useNavigate();

  // Find existing kost or use fallback
  const kost =
    MOCK_MANAGED_KOSTS.find((k) => k.id === kostId) || MOCK_MANAGED_KOSTS[0];

  // Find existing room tier or fallback
  const existingRoom =
    MOCK_MANAGED_ROOM_TIERS.find((r) => r.id === roomId) ||
    MOCK_MANAGED_ROOM_TIERS[0];

  const handleUpdate = (data: RoomFormData) => {
    toast.add({
      title: "Perubahan Disimpan",
      description: `Data tipe kamar "${data.name}" berhasil diperbarui.`,
      type: "success",
    });
    navigate({
      to: "/manage/kosts/$kostId/rooms",
      params: { kostId },
    });
  };

  const handleCancel = () => {
    navigate({
      to: "/manage/kosts/$kostId/rooms",
      params: { kostId },
    });
  };

  return (
    <div className="container mx-auto p-4 py-8 md:p-8">
      <RoomForm
        isEditing
        initialData={existingRoom}
        kostName={kost.name}
        onSubmit={handleUpdate}
        onCancel={handleCancel}
      />
    </div>
  );
}


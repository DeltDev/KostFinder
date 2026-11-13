import {
  DeleteRoomDialog,
  MOCK_MANAGED_ROOM_TIERS,
  RoomFormDialog,
  RoomTable,
  type RoomFormData,
  type RoomTier,
} from "@/components/manage/rooms";
import { MOCK_MANAGED_KOSTS } from "@/components/manage";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { toast } from "@/components/ui/toast";
import { createFileRoute, useNavigate } from "@tanstack/react-router";
import { Plus } from "lucide-react";
import { useMemo, useState } from "react";

export const Route = createFileRoute(
  "/_authenticated/_manage/manage/kosts/$kostId/rooms/"
)({
  component: ManageKostRoomsPage,
});

function ManageKostRoomsPage() {
  const { kostId } = Route.useParams();
  const navigate = useNavigate();

  // Find existing kost or use fallback mock
  const kost =
    MOCK_MANAGED_KOSTS.find((k) => k.id === kostId) || MOCK_MANAGED_KOSTS[0];

  // Active rooms state for this kost
  const [rooms, setRooms] = useState<RoomTier[]>(MOCK_MANAGED_ROOM_TIERS);

  // Modal states
  const [isFormOpen, setIsFormOpen] = useState(false);

  const [isDeleteOpen, setIsDeleteOpen] = useState(false);
  const [deletingRoom, setDeletingRoom] = useState<RoomTier | null>(null);

  // Computed metrics
  const totalAvailableRooms = useMemo(
    () => rooms.reduce((acc, r) => acc + r.availableRooms, 0),
    [rooms]
  );

  const basePrice = useMemo(() => {
    if (rooms.length === 0) return 0;
    return Math.min(...rooms.map((r) => r.priceMonthly));
  }, [rooms]);

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    }).format(price);
  };

  // Handlers
  const handleOpenAdd = () => {
    setIsFormOpen(true);
  };

  const handleOpenEdit = (room: RoomTier) => {
    navigate({
      to: "/manage/kosts/$kostId/rooms/$roomId/edit",
      params: { kostId, roomId: room.id },
    });
  };

  const handleOpenDelete = (room: RoomTier) => {
    setDeletingRoom(room);
    setIsDeleteOpen(true);
  };

  const handleUpdateAvailability = (roomId: string, count: number) => {
    setRooms((prev) =>
      prev.map((r) => (r.id === roomId ? { ...r, availableRooms: count } : r))
    );
    toast.add({
      title: "Ketersediaan Diperbarui",
      description: `Kamar kosong disesuaikan menjadi ${count} unit.`,
      type: "success",
    });
  };

  const handleSaveRoom = (data: RoomFormData) => {
    const newRoom: RoomTier = {
      id: `room-${Date.now()}`,
      kostId: kost.id,
      name: data.name,
      priceMonthly: data.priceMonthly,
      availableRooms: data.availableRooms,
      length: data.length,
      width: data.width,
      description: data.description,
      facilities: [
        { id: 1, name: "Kamar Mandi Dalam", iconName: "Bath" },
        { id: 2, name: "AC", iconName: "Wind" },
      ],
      images: data.images,
      createdAt: new Date().toISOString(),
      updatedAt: null,
    };
    setRooms((prev) => [...prev, newRoom]);
    toast.add({
      title: "Tipe Kamar Ditambahkan",
      description: `"${data.name}" berhasil didaftarkan ke properti kost ini.`,
      type: "success",
    });
    setIsFormOpen(false);
  };

  const handleConfirmDelete = () => {
    if (!deletingRoom) return;
    setRooms((prev) => prev.filter((r) => r.id !== deletingRoom.id));
    toast.add({
      title: "Tipe Kamar Dihapus",
      description: `Tipe kamar "${deletingRoom.name}" berhasil dihapus.`,
      type: "success",
    });
    setIsDeleteOpen(false);
    setDeletingRoom(null);
  };

  return (
    <div className="container mx-auto flex flex-col gap-6 p-4 py-6 md:p-8">
      {/* Page Header */}
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div className="flex flex-col gap-1">
          <div className="flex items-center gap-2 flex-wrap">
            <h1 className="text-2xl font-bold tracking-tight text-foreground">
              Kelola Kamar &mdash; {kost.name}
            </h1>
            <Badge
              variant="outline"
              className="border-emerald-500/40 bg-emerald-500/10 text-emerald-700 dark:text-emerald-300 text-xs"
            >
              {kost.status}
            </Badge>
          </div>
          <p className="text-xs text-muted-foreground">
            Atur harga, foto, spesifikasi, dan sesuaikan ketersediaan unit kosong.
          </p>
        </div>

        <Button
          type="button"
          size="sm"
          onClick={handleOpenAdd}
          className="gap-2 self-start sm:self-auto shrink-0"
        >
          <Plus className="size-4" />
          <span>Tambah Tipe Kamar</span>
        </Button>
      </div>

      {/* Summary KPI Cards */}
      <div className="grid grid-cols-2 sm:grid-cols-3 gap-3">
        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Total Varian Kamar
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {rooms.length} Tipe
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Kamar Siap Huni
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {totalAvailableRooms} Unit
            </div>
          </CardContent>
        </Card>

        <Card className="p-4 col-span-2 sm:col-span-1">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Tarif Termurah (Base Price)
            </span>
            <div className="text-xl font-bold tracking-tight text-foreground truncate">
              {basePrice > 0 ? formatPrice(basePrice) : "Rp 0"}
              <span className="text-xs font-normal text-muted-foreground">
                {" "}
                /bln
              </span>
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Main Content: Room Management Table */}
      <div className="flex flex-col gap-4">
        <RoomTable
          rooms={rooms}
          onAddRoom={handleOpenAdd}
          onEditRoom={handleOpenEdit}
          onDeleteRoom={handleOpenDelete}
          onUpdateAvailability={handleUpdateAvailability}
        />
      </div>

      {/* Dialogs */}
      <RoomFormDialog
        open={isFormOpen}
        onOpenChange={setIsFormOpen}
        onSubmit={handleSaveRoom}
      />

      <DeleteRoomDialog
        open={isDeleteOpen}
        onOpenChange={setIsDeleteOpen}
        room={deletingRoom}
        isLastRoom={rooms.length === 1}
        onConfirm={handleConfirmDelete}
      />
    </div>
  );
}

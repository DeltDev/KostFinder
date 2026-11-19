import {
  getApiKostsByIdOptions,
} from "@/api/@tanstack/react-query.gen";
import type { RoomDetailResponseDto } from "@/api/types.gen";
import {
  DeleteRoomDialog,
  RoomTable,
  UpdateRoomAvailabilityDialog,
} from "@/components/manage/rooms";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import {
  manageRoomMessages,
  manageRoomValueMessages,
} from "@/i18n/messages/manage-rooms";
import { getErrorMessage } from "@/lib/error";
import { useQuery } from "@tanstack/react-query";
import { createFileRoute, useNavigate } from "@tanstack/react-router";
import { AlertCircle, ArrowLeft, Plus, RefreshCw } from "lucide-react";
import { useMemo, useState } from "react";
import { useIntl } from "react-intl";

export const Route = createFileRoute(
  "/_authenticated/_manage/manage/kosts/$kostId/rooms/"
)({
  component: ManageKostRoomsPage,
});

function ManageKostRoomsPage() {
  const { kostId } = Route.useParams();
  const navigate = useNavigate();
  const intl = useIntl();

  // Query: Fetch Parent Kost with Rooms
  const {
    data: kost,
    isLoading: isKostLoading,
    isError: isKostError,
    error: kostError,
    refetch: refetchKost,
  } = useQuery({
    ...getApiKostsByIdOptions({ path: { id: kostId } }),
  });

  // Rooms directly from API response
  const rooms: RoomDetailResponseDto[] = useMemo(() => {
    return kost?.rooms ?? [];
  }, [kost?.rooms]);

  // Modal states
  const [isDeleteOpen, setIsDeleteOpen] = useState(false);
  const [deletingRoom, setDeletingRoom] = useState<RoomDetailResponseDto | null>(null);
  const [isAvailabilityOpen, setIsAvailabilityOpen] = useState(false);
  const [availabilityRoom, setAvailabilityRoom] = useState<RoomDetailResponseDto | null>(null);

  // Computed metrics
  const totalAvailableRooms = useMemo(
    () => rooms.reduce((acc, r) => acc + (r.availableRooms ?? 0), 0),
    [rooms]
  );

  const basePrice = useMemo(() => {
    if (rooms.length === 0) return 0;
    return Math.min(...rooms.map((r) => r.priceMonthly ?? 0));
  }, [rooms]);

  const formatPrice = (price: number) => {
    return intl.formatNumber(price, {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    });
  };

  // Handlers
  const handleOpenAdd = () => {
    navigate({
      to: "/manage/kosts/$kostId/rooms/create",
      params: { kostId },
    });
  };

  const handleOpenEdit = (room: RoomDetailResponseDto) => {
    if (!room.id) return;
    navigate({
      to: "/manage/kosts/$kostId/rooms/$roomId/edit",
      params: { kostId, roomId: room.id },
    });
  };

  const handleOpenDelete = (room: RoomDetailResponseDto) => {
    setDeletingRoom(room);
    setIsDeleteOpen(true);
  };

  const handleOpenAvailabilityModal = (room: RoomDetailResponseDto) => {
    setAvailabilityRoom(room);
    setIsAvailabilityOpen(true);
  };

  if (isKostLoading) {
    return (
      <div className="container mx-auto flex flex-col gap-6 p-4 py-6 md:p-8">
        <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
          <div className="flex flex-col gap-2">
            <Skeleton className="h-8 w-72" />
            <Skeleton className="h-4 w-96" />
          </div>
          <Skeleton className="h-9 w-40" />
        </div>
        <div className="grid grid-cols-2 sm:grid-cols-3 gap-3">
          <Skeleton className="h-20 w-full rounded-xl" />
          <Skeleton className="h-20 w-full rounded-xl" />
          <Skeleton className="h-20 w-full rounded-xl" />
        </div>
        <Skeleton className="h-96 w-full rounded-xl" />
      </div>
    );
  }

  if (isKostError || !kost) {
    return (
      <div className="container mx-auto p-4 py-12 md:p-8 flex flex-col items-center justify-center min-h-[50vh]">
        <Card className="max-w-md w-full p-6 text-center flex flex-col items-center gap-4">
          <div className="flex size-12 items-center justify-center rounded-full bg-destructive/10 text-destructive">
            <AlertCircle className="size-6" />
          </div>
          <div className="flex flex-col gap-1">
            <h2 className="text-lg font-semibold text-foreground">
              {intl.formatMessage(manageRoomMessages.notFoundKostTitle)}
            </h2>
            <p className="text-xs text-muted-foreground">
              {getErrorMessage(
                kostError,
                intl.formatMessage(
                  manageRoomMessages.notFoundKostDescription,
                ),
              )}
            </p>
          </div>
          <div className="flex items-center gap-2 pt-2">
            <Button
              variant="outline"
              size="sm"
              onClick={() => navigate({ to: "/manage/kosts" })}
              className="gap-1.5"
            >
              <ArrowLeft className="size-4" />
              <span>
                {intl.formatMessage(manageRoomMessages.backToKostManagement)}
              </span>
            </Button>
            <Button
              size="sm"
              onClick={() => refetchKost()}
              className="gap-1.5"
            >
              <RefreshCw className="size-4" />
              <span>{intl.formatMessage(manageRoomMessages.retry)}</span>
            </Button>
          </div>
        </Card>
      </div>
    );
  }

  return (
    <div className="container mx-auto flex flex-col gap-6 p-4 py-6 md:p-8">
      {/* Page Header */}
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div className="flex flex-col gap-1">
          <div className="flex items-center gap-2 flex-wrap">
            <h1 className="text-2xl font-bold tracking-tight text-foreground">
              {intl.formatMessage(manageRoomValueMessages.pageTitle, {
                kostName: kost.name ?? "",
              })}
            </h1>
            {kost.status && (
              <Badge
                variant="outline"
                className="border-emerald-500/40 bg-emerald-500/10 text-emerald-700 dark:text-emerald-300 text-xs"
              >
                {kost.status}
              </Badge>
            )}
          </div>
          <p className="text-xs text-muted-foreground">
            {intl.formatMessage(manageRoomMessages.pageDescription)}
          </p>
        </div>

        <Button
          type="button"
          size="sm"
          onClick={handleOpenAdd}
          className="gap-2 self-start sm:self-auto shrink-0"
        >
          <Plus className="size-4" />
          <span>{intl.formatMessage(manageRoomMessages.addRoom)}</span>
        </Button>
      </div>

      {/* Summary KPI Cards */}
      <div className="grid grid-cols-2 sm:grid-cols-3 gap-3">
        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              {intl.formatMessage(manageRoomMessages.metricsTotalTypes)}
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {intl.formatMessage(manageRoomValueMessages.metricsTypesCount, {
                count: rooms.length,
              })}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              {intl.formatMessage(manageRoomMessages.metricsAvailableRooms)}
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {intl.formatMessage(manageRoomValueMessages.metricsUnits, {
                count: totalAvailableRooms,
              })}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4 col-span-2 sm:col-span-1">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              {intl.formatMessage(manageRoomMessages.metricsLowestPrice)}
            </span>
            <div className="text-xl font-bold tracking-tight text-foreground truncate">
              {formatPrice(basePrice)}
              <span className="text-xs font-normal text-muted-foreground">
                {" "}
                {intl.formatMessage(manageRoomMessages.perMonth)}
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
          onUpdateAvailabilityClick={handleOpenAvailabilityModal}
        />
      </div>

      {/* Dialogs */}
      <UpdateRoomAvailabilityDialog
        open={isAvailabilityOpen}
        onOpenChange={setIsAvailabilityOpen}
        room={availabilityRoom}
        kostId={kostId}
      />

      <DeleteRoomDialog
        open={isDeleteOpen}
        onOpenChange={setIsDeleteOpen}
        room={deletingRoom}
        kostId={kostId}
        isLastRoom={rooms.length === 1}
      />
    </div>
  );
}

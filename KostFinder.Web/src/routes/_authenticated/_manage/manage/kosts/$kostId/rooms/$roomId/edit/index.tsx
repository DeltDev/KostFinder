import {
  getApiFacilitiesOptions,
  getApiKostsByIdOptions,
  getApiRoomsByIdOptions,
} from "@/api/@tanstack/react-query.gen";
import type { FacilityDto } from "@/api/types.gen";
import { RoomForm } from "@/components/manage/rooms";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import { getErrorMessage } from "@/lib/error";
import { useQuery } from "@tanstack/react-query";
import { createFileRoute, useNavigate } from "@tanstack/react-router";
import { AlertCircle, ArrowLeft, RefreshCw } from "lucide-react";
import { useMemo } from "react";

export const Route = createFileRoute(
  "/_authenticated/_manage/manage/kosts/$kostId/rooms/$roomId/edit/"
)({
  component: EditKostRoomPage,
});

function EditKostRoomPage() {
  const { kostId, roomId } = Route.useParams();
  const navigate = useNavigate();

  // Query 1: Fetch Room Details
  const {
    data: roomDto,
    isLoading: isRoomLoading,
    isError: isRoomError,
    error: roomError,
    refetch: refetchRoom,
  } = useQuery({
    ...getApiRoomsByIdOptions({ path: { id: roomId } }),
  });

  // Query 2: Fetch Parent Kost Details
  const { data: kost, isLoading: isKostLoading } = useQuery({
    ...getApiKostsByIdOptions({ path: { id: kostId } }),
  });

  // Query 3: Fetch Master Facilities
  const { data: facilitiesGroups } = useQuery({
    ...getApiFacilitiesOptions(),
  });

  const roomFacilities = useMemo<FacilityDto[]>(() => {
    const group = facilitiesGroups?.find(
      (g) => g.category?.toLowerCase() === "room"
    );
    if (group?.facilities && group.facilities.length > 0) {
      return group.facilities;
    }
    return [];
  }, [facilitiesGroups]);

  const handleCancel = () => {
    navigate({
      to: "/manage/kosts/$kostId/rooms",
      params: { kostId },
    });
  };

  if (isRoomLoading || isKostLoading) {
    return (
      <div className="container mx-auto p-4 py-8 md:p-8 flex flex-col gap-6 max-w-4xl">
        <div className="flex flex-col gap-2">
          <Skeleton className="h-8 w-64" />
          <Skeleton className="h-4 w-96" />
        </div>
        <Card className="p-6">
          <CardContent className="p-0 flex flex-col gap-6">
            <Skeleton className="h-10 w-full" />
            <Skeleton className="h-10 w-full" />
            <Skeleton className="h-24 w-full" />
          </CardContent>
        </Card>
      </div>
    );
  }

  if (isRoomError || !roomDto) {
    return (
      <div className="container mx-auto p-4 py-8 md:p-8 flex flex-col items-center justify-center min-h-[50vh]">
        <Card className="max-w-md w-full p-6 text-center flex flex-col items-center gap-4">
          <div className="flex size-12 items-center justify-center rounded-full bg-destructive/10 text-destructive">
            <AlertCircle className="size-6" />
          </div>
          <div className="flex flex-col gap-1">
            <h2 className="text-lg font-semibold text-foreground">
              Tipe Kamar Tidak Ditemukan
            </h2>
            <p className="text-xs text-muted-foreground">
              {getErrorMessage(
                roomError,
                "Data tipe kamar tidak ditemukan atau gagal dimuat dari server."
              )}
            </p>
          </div>
          <div className="flex items-center gap-2 pt-2">
            <Button
              variant="outline"
              size="sm"
              onClick={handleCancel}
              className="gap-1.5"
            >
              <ArrowLeft className="size-4" />
              <span>Kembali</span>
            </Button>
            <Button
              size="sm"
              onClick={() => refetchRoom()}
              className="gap-1.5"
            >
              <RefreshCw className="size-4" />
              <span>Coba Lagi</span>
            </Button>
          </div>
        </Card>
      </div>
    );
  }

  return (
    <div className="container mx-auto p-4 py-8 md:p-8">
      <RoomForm
        roomId={roomId}
        kostId={kostId}
        initialData={roomDto}
        kostName={kost?.name ?? undefined}
        availableFacilities={roomFacilities}
        onCancel={handleCancel}
      />
    </div>
  );
}

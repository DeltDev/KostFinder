import { Button } from "@/components/ui/button";
import {
  kostDetailMessages,
  kostDetailValueMessages,
} from "@/i18n/messages/kost-detail";
import { Bed } from "lucide-react";
import { useMemo, useState } from "react";
import { useIntl } from "react-intl";
import { PublicRoomCard } from "./public-room-card";
import { RoomDetailModal } from "./room-detail-modal";
import type { PublicRoomTier } from "./types";

export interface PublicRoomListProps {
  rooms: PublicRoomTier[];
  contactWhatsApp?: string;
  className?: string;
}

export function PublicRoomList({
  rooms,
  contactWhatsApp = "081234567890",
  className = "",
}: PublicRoomListProps) {
  const intl = useIntl();
  const [selectedRoom, setSelectedRoom] = useState<PublicRoomTier | null>(null);
  const [isDetailOpen, setIsDetailOpen] = useState(false);
  const [onlyAvailable, setOnlyAvailable] = useState(false);

  const filteredRooms = useMemo(() => {
    if (!onlyAvailable) return rooms;
    return rooms.filter((r) => r.availableRooms > 0);
  }, [rooms, onlyAvailable]);

  const handleViewDetail = (room: PublicRoomTier) => {
    setSelectedRoom(room);
    setIsDetailOpen(true);
  };

  const totalAvailable = rooms.reduce((acc, r) => acc + r.availableRooms, 0);

  return (
    <div className={`flex flex-col gap-4 ${className}`}>
      {/* Header and Filter */}
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3 pb-2 border-b">
        <div>
          <h2 className="text-lg font-bold text-foreground">
            {intl.formatMessage(kostDetailMessages.roomListTitle)}
          </h2>
          <p className="text-xs text-muted-foreground mt-0.5">
            {intl.formatMessage(kostDetailValueMessages.roomListSummary, {
              types: rooms.length,
              rooms: totalAvailable,
            })}
          </p>
        </div>

        <div className="flex items-center gap-1.5 self-start sm:self-auto">
          <Button
            type="button"
            variant={!onlyAvailable ? "secondary" : "outline"}
            size="sm"
            onClick={() => setOnlyAvailable(false)}
            className="text-xs h-7 px-2.5"
          >
            {intl.formatMessage(kostDetailValueMessages.roomListAll, {
              count: rooms.length,
            })}
          </Button>
          <Button
            type="button"
            variant={onlyAvailable ? "secondary" : "outline"}
            size="sm"
            onClick={() => setOnlyAvailable(true)}
            className="text-xs h-7 px-2.5"
          >
            {intl.formatMessage(kostDetailValueMessages.roomListOnlyAvailable, {
              count: rooms.filter((r) => r.availableRooms > 0).length,
            })}
          </Button>
        </div>
      </div>

      {/* Grid of rooms */}
      {filteredRooms.length === 0 ? (
        <div className="flex flex-col items-center justify-center p-8 rounded-lg border border-dashed text-center">
          <Bed className="size-8 text-muted-foreground/60 mb-2" />
          <p className="text-xs font-semibold text-foreground">
            {intl.formatMessage(kostDetailMessages.roomListEmptyTitle)}
          </p>
          <p className="text-[11px] text-muted-foreground mt-0.5">
            {intl.formatMessage(kostDetailMessages.roomListEmptyDescription)}
          </p>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {filteredRooms.map((room) => (
            <PublicRoomCard
              key={room.id}
              room={room}
              onViewDetail={handleViewDetail}
              contactWhatsApp={contactWhatsApp}
            />
          ))}
        </div>
      )}

      {/* Modal Dialog */}
      <RoomDetailModal
        open={isDetailOpen}
        onOpenChange={setIsDetailOpen}
        room={selectedRoom}
        contactWhatsApp={contactWhatsApp}
      />
    </div>
  );
}


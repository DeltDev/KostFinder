import type { RoomDetailResponseDto } from "@/api/types.gen";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import {
  manageRoomMessages,
  manageRoomValueMessages,
} from "@/i18n/messages/manage-rooms";
import { getImageUrl } from "@/lib/image";
import { Edit2, Image as ImageIcon, Layers, MoreVertical, SlidersHorizontal, Trash2 } from "lucide-react";
import { useIntl } from "react-intl";

export interface RoomCardProps {
  room: RoomDetailResponseDto;
  onEdit: (room: RoomDetailResponseDto) => void;
  onDelete: (room: RoomDetailResponseDto) => void;
  onUpdateAvailabilityClick: (room: RoomDetailResponseDto) => void;
}

export function RoomCard({
  room,
  onEdit,
  onDelete,
  onUpdateAvailabilityClick,
}: RoomCardProps) {
  const intl = useIntl();
  const primaryImage = room.images?.[0]?.thumbnailPath || room.images?.[0]?.imagePath;

  return (
    <Card className="overflow-hidden border border-border/80 shadow-xs flex flex-col justify-between hover:border-primary/40 transition-colors">
      <div>
        {/* Thumbnail Image Header */}
        <div className="relative aspect-video w-full bg-muted flex items-center justify-center overflow-hidden">
          {primaryImage ? (
            <img
              src={getImageUrl(primaryImage)}
              alt={room.name ?? intl.formatMessage(manageRoomMessages.photoFallback)}
              className="size-full object-cover"
            />
          ) : (
            <div className="flex flex-col items-center gap-1 text-muted-foreground">
              <ImageIcon className="size-8 stroke-1" />
              <span className="text-[11px]">
                {intl.formatMessage(manageRoomMessages.noPhoto)}
              </span>
            </div>
          )}

          {/* Price badge */}
          <div className="absolute bottom-2 left-2">
            <span className="rounded-md bg-background/90 backdrop-blur-xs px-2 py-1 text-xs font-bold text-foreground shadow-xs">
              {intl.formatNumber(room.priceMonthly ?? 0, {
                style: "currency",
                currency: "IDR",
                maximumFractionDigits: 0,
              })}
              <span className="text-[10px] font-normal text-muted-foreground">
                {" "}
                {intl.formatMessage(manageRoomMessages.perMonth)}
              </span>
            </span>
          </div>

          {/* Quick Actions Dropdown */}
          <div className="absolute top-2 right-2">
            <DropdownMenu>
              <DropdownMenuTrigger
                render={
                  <Button
                    variant="secondary"
                    size="icon"
                    className="size-7 rounded-full bg-background/80 backdrop-blur-xs shadow-xs hover:bg-background"
                  />
                }
              >
                <MoreVertical className="size-3.5" />
              </DropdownMenuTrigger>
              <DropdownMenuContent align="end" className="text-xs min-w-[170px]">
                <DropdownMenuItem
                  onClick={() => onUpdateAvailabilityClick(room)}
                  className="cursor-pointer gap-2 whitespace-nowrap"
                >
                  <SlidersHorizontal className="size-3.5" />
                  <span>
                    {intl.formatMessage(manageRoomMessages.updateAvailability)}
                  </span>
                </DropdownMenuItem>
                <DropdownMenuItem
                  onClick={() => onEdit(room)}
                  className="cursor-pointer gap-2 whitespace-nowrap"
                >
                  <Edit2 className="size-3.5" />
                  <span>
                    {intl.formatMessage(manageRoomMessages.editRoomType)}
                  </span>
                </DropdownMenuItem>
                <DropdownMenuItem
                  onClick={() => onDelete(room)}
                  className="cursor-pointer gap-2 text-destructive focus:text-destructive whitespace-nowrap"
                >
                  <Trash2 className="size-3.5" />
                  <span>
                    {intl.formatMessage(manageRoomMessages.deleteRoomType)}
                  </span>
                </DropdownMenuItem>
              </DropdownMenuContent>
            </DropdownMenu>
          </div>
        </div>

        {/* Content Body */}
        <CardContent className="p-3.5 flex flex-col gap-2.5">
          <div className="flex items-start justify-between gap-2">
            <div>
              <button
                type="button"
                onClick={() => onEdit(room)}
                className="font-semibold text-sm text-foreground leading-snug hover:text-primary hover:underline text-left cursor-pointer transition-colors"
              >
                {room.name}
              </button>
              {(room.length || room.width) && (
                <div className="flex items-center gap-1 text-[11px] text-muted-foreground mt-0.5">
                  <Layers className="size-3" />
                  <span>
                    {intl.formatMessage(manageRoomValueMessages.roomSize, {
                      length: room.length ?? "-",
                      width: room.width ?? "-",
                    })}
                  </span>
                </div>
              )}
            </div>

            {(room.availableRooms ?? 0) > 0 ? (
              <Badge
                variant="outline"
                className="border-emerald-500/40 bg-emerald-500/10 text-emerald-700 dark:text-emerald-300 text-[10px] shrink-0 font-medium"
              >
                {intl.formatMessage(
                  manageRoomValueMessages.roomAvailableCount,
                  { count: room.availableRooms ?? 0 },
                )}
              </Badge>
            ) : (
              <Badge
                variant="secondary"
                className="text-muted-foreground text-[10px] shrink-0 font-medium"
              >
                {intl.formatMessage(manageRoomMessages.full)}
              </Badge>
            )}
          </div>

          {room.description && (
            <p className="text-xs text-muted-foreground line-clamp-2">
              {room.description}
            </p>
          )}

          {/* Facility Badges */}
          {room.facilities && room.facilities.length > 0 && (
            <div className="flex flex-wrap gap-1 pt-1">
              {room.facilities.slice(0, 4).map((facility) => (
                <Badge
                  key={facility.id}
                  variant="secondary"
                  className="text-[10px] font-normal px-1.5 py-0.5"
                >
                  {facility.name}
                </Badge>
              ))}
              {room.facilities.length > 4 && (
                <Badge
                  variant="outline"
                  className="text-[10px] font-normal px-1.5 py-0.5 text-muted-foreground"
                >
                  {intl.formatMessage(manageRoomValueMessages.roomMoreFacilities, {
                    count: room.facilities.length - 4,
                  })}
                </Badge>
              )}
            </div>
          )}
        </CardContent>
      </div>

      {/* Availability Footer */}
      <div className="p-3.5 pt-0 border-t border-border/40 mt-2 flex items-center justify-between">
        <span className="text-[11px] font-medium text-muted-foreground">
          {intl.formatMessage(manageRoomMessages.vacantRooms)}
        </span>
        <Button
          type="button"
          variant="outline"
          size="sm"
          onClick={() => onUpdateAvailabilityClick(room)}
          className="h-7 text-xs gap-1.5"
        >
          <SlidersHorizontal className="size-3" />
          <span>
            {intl.formatMessage(manageRoomValueMessages.metricsUnits, {
              count: room.availableRooms ?? 0,
            })}
          </span>
        </Button>
      </div>
    </Card>
  );
}


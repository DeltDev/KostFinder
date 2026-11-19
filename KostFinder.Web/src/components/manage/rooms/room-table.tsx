import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuGroup,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuRadioGroup,
  DropdownMenuRadioItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import {
  InputGroup,
  InputGroupAddon,
  InputGroupButton,
  InputGroupInput,
} from "@/components/ui/input-group";
import { formatPrice } from "@/lib/format";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import {
  Bed,
  Edit2,
  Filter,
  Image as ImageIcon,
  LayoutGrid,
  LayoutList,
  Layers,
  MoreVertical,
  Plus,
  Search,
  SlidersHorizontal,
  Trash2,
  X,
} from "lucide-react";
import { useMemo, useState } from "react";
import { useIntl } from "react-intl";
import type { RoomDetailResponseDto } from "@/api/types.gen";
import {
  manageRoomMessages,
  manageRoomValueMessages,
} from "@/i18n/messages/manage-rooms";
import { getImageUrl } from "@/lib/image";
import { RoomCard } from "./room-card";

export interface RoomTableProps {
  rooms: RoomDetailResponseDto[];
  onAddRoom: () => void;
  onEditRoom: (room: RoomDetailResponseDto) => void;
  onDeleteRoom: (room: RoomDetailResponseDto) => void;
  onUpdateAvailabilityClick: (room: RoomDetailResponseDto) => void;
  className?: string;
}

export function RoomTable({
  rooms,
  onAddRoom,
  onEditRoom,
  onDeleteRoom,
  onUpdateAvailabilityClick,
  className = "",
}: RoomTableProps) {
  const intl = useIntl();
  const [searchQuery, setSearchQuery] = useState("");
  const [availabilityFilter, setAvailabilityFilter] = useState<
    "All" | "Available" | "Full"
  >("All");
  const [viewMode, setViewMode] = useState<"table" | "grid">("table");

  const isFilterActive =
    availabilityFilter !== "All" || searchQuery.trim() !== "";

  const handleResetFilter = () => {
    setSearchQuery("");
    setAvailabilityFilter("All");
  };

  const filteredRooms = useMemo(() => {
    return rooms.filter((room) => {
      const q = searchQuery.toLowerCase().trim();
      const matchesSearch =
        !q ||
        (room.name ?? "").toLowerCase().includes(q) ||
        (room.facilities ?? []).some((f) =>
          (f.name ?? "").toLowerCase().includes(q),
        ) ||
        (room.description && room.description.toLowerCase().includes(q));

      if (!matchesSearch) return false;

      const avail = room.availableRooms ?? 0;
      if (availabilityFilter === "Available" && avail === 0) {
        return false;
      }
      if (availabilityFilter === "Full" && avail > 0) {
        return false;
      }

      return true;
    });
  }, [rooms, searchQuery, availabilityFilter]);

  return (
    <div className={`flex flex-col gap-4 ${className}`}>
      {/* Search, Filter & View Mode Toolbar */}
      <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-3">
        <div className="flex items-center gap-2 flex-wrap flex-1">
          {/* Search Input */}
          <InputGroup className="w-full sm:w-80">
            <InputGroupAddon align="inline-start">
              <Search className="size-4" />
            </InputGroupAddon>
            <InputGroupInput
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              placeholder={intl.formatMessage(
                manageRoomMessages.searchPlaceholder,
              )}
            />
            {searchQuery && (
              <InputGroupAddon align="inline-end">
                <InputGroupButton
                  size="icon-xs"
                  onClick={() => setSearchQuery("")}
                >
                  <X className="size-3.5" />
                  <span className="sr-only">
                    {intl.formatMessage(manageRoomMessages.clearSearch)}
                  </span>
                </InputGroupButton>
              </InputGroupAddon>
            )}
          </InputGroup>

          {/* Grouped Filter Dropdown */}
          <DropdownMenu>
            <DropdownMenuTrigger
              render={
                <Button
                  variant={isFilterActive ? "default" : "outline"}
                  size="icon"
                  className="shrink-0 relative size-8"
                  title={intl.formatMessage(manageRoomMessages.filterTitle)}
                />
              }
            >
              <Filter className="size-4" />
              {isFilterActive && (
                <span className="absolute -top-1 -right-1 size-2 rounded-full bg-primary ring-2 ring-background" />
              )}
              <span className="sr-only">
                {intl.formatMessage(manageRoomMessages.filter)}
              </span>
            </DropdownMenuTrigger>
            <DropdownMenuContent align="start" className="w-56">
              <DropdownMenuGroup>
                <DropdownMenuLabel>
                  {intl.formatMessage(manageRoomMessages.availabilityLabel)}
                </DropdownMenuLabel>
                <DropdownMenuRadioGroup
                  value={availabilityFilter}
                  onValueChange={(val) =>
                    setAvailabilityFilter(val as "All" | "Available" | "Full")
                  }
                >
                  <DropdownMenuRadioItem value="All">
                    {intl.formatMessage(manageRoomMessages.availabilityAll)}
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Available">
                    {intl.formatMessage(
                      manageRoomMessages.availabilityAvailable,
                    )}
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Full">
                    {intl.formatMessage(manageRoomMessages.availabilityFull)}
                  </DropdownMenuRadioItem>
                </DropdownMenuRadioGroup>
              </DropdownMenuGroup>

              {isFilterActive && (
                <>
                  <DropdownMenuSeparator />
                  <DropdownMenuItem
                    onClick={handleResetFilter}
                    className="cursor-pointer justify-center text-xs text-muted-foreground"
                  >
                    {intl.formatMessage(manageRoomMessages.resetFilter)}
                  </DropdownMenuItem>
                </>
              )}
            </DropdownMenuContent>
          </DropdownMenu>

          {/* Reset Filter Button */}
          {isFilterActive && (
            <Button
              variant="ghost"
              size="sm"
              onClick={handleResetFilter}
              className="text-xs text-muted-foreground h-8 px-2.5 gap-1 hover:text-foreground"
            >
              <X className="size-3.5" />
              <span>{intl.formatMessage(manageRoomMessages.reset)}</span>
            </Button>
          )}
        </div>

        <div className="flex items-center gap-2 self-end sm:self-auto">
          {/* View mode toggle */}
          <div className="flex items-center border rounded-lg p-0.5 bg-muted/30">
            <Button
              type="button"
              variant={viewMode === "table" ? "secondary" : "ghost"}
              size="icon"
              className="size-7"
              onClick={() => setViewMode("table")}
              title={intl.formatMessage(manageRoomMessages.viewTable)}
            >
              <LayoutList className="size-3.5" />
            </Button>
            <Button
              type="button"
              variant={viewMode === "grid" ? "secondary" : "ghost"}
              size="icon"
              className="size-7"
              onClick={() => setViewMode("grid")}
              title={intl.formatMessage(manageRoomMessages.viewGrid)}
            >
              <LayoutGrid className="size-3.5" />
            </Button>
          </div>
        </div>
      </div>

      {/* Main Content: Table or Grid */}
      {filteredRooms.length === 0 ? (
        <Card className="flex flex-col items-center justify-center p-8 text-center border-dashed">
          <div className="flex size-12 items-center justify-center rounded-full bg-muted text-muted-foreground mb-3">
            <Bed className="size-6 stroke-1" />
          </div>
          <h3 className="font-semibold text-sm text-foreground mb-1">
            {rooms.length === 0
              ? intl.formatMessage(manageRoomMessages.emptyTitle)
              : intl.formatMessage(manageRoomMessages.emptyNoMatchTitle)}
          </h3>
          <p className="text-xs text-muted-foreground max-w-sm mb-4">
            {rooms.length === 0
              ? intl.formatMessage(manageRoomMessages.emptyDescription)
              : intl.formatMessage(manageRoomMessages.emptyNoMatchDescription)}
          </p>
          {rooms.length === 0 && (
            <Button size="sm" onClick={onAddRoom} className="gap-1.5 text-xs">
              <Plus className="size-3.5" />
              <span>{intl.formatMessage(manageRoomMessages.emptyAddFirst)}</span>
            </Button>
          )}
        </Card>
      ) : viewMode === "grid" ? (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
          {filteredRooms.map((room) => (
            <RoomCard
              key={room.id}
              room={room}
              onEdit={onEditRoom}
              onDelete={onDeleteRoom}
              onUpdateAvailabilityClick={onUpdateAvailabilityClick}
            />
          ))}
        </div>
      ) : (
        <Card className="p-0 gap-0 overflow-hidden">
          <Table>
            <TableHeader>
              <TableRow className="bg-muted/40 hover:bg-muted/40">
                <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                  {intl.formatMessage(manageRoomMessages.tableRoomType)}
                </TableHead>
                <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                  {intl.formatMessage(manageRoomMessages.tableFacilities)}
                </TableHead>
                <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                  {intl.formatMessage(manageRoomMessages.tablePrice)}
                </TableHead>
                <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                  {intl.formatMessage(manageRoomMessages.tableAvailability)}
                </TableHead>
                <TableHead className="px-4 py-3 text-right text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                  {intl.formatMessage(manageRoomMessages.tableActions)}
                </TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {filteredRooms.map((room) => {
                const primaryImage =
                  room.images?.[0]?.thumbnailPath || room.images?.[0]?.imagePath;

                return (
                  <TableRow
                    key={room.id}
                    className="hover:bg-muted/30 transition-colors"
                  >
                    {/* Room Info with Thumbnail */}
                    <TableCell className="px-4 py-3">
                      <div className="flex items-center gap-3">
                        {primaryImage ? (
                          <img
                            src={getImageUrl(primaryImage)}
                            alt={
                              room.name ||
                              intl.formatMessage(
                                manageRoomMessages.photoFallback,
                              )
                            }
                            className="h-10 w-14 rounded-md object-cover border shrink-0 bg-muted"
                          />
                        ) : (
                          <div className="h-10 w-14 rounded-md border shrink-0 bg-muted flex items-center justify-center text-muted-foreground/60">
                            <ImageIcon className="size-5" />
                          </div>
                        )}
                        <div className="flex flex-col min-w-0 max-w-xs">
                          <span className="font-semibold text-sm text-foreground truncate">
                            {room.name}
                          </span>
                          {(room.length || room.width) && (
                            <span className="flex items-center gap-1 text-xs text-muted-foreground truncate">
                              <Layers className="size-3 shrink-0" />
                              {room.length ?? "-"} x {room.width ?? "-"} m
                            </span>
                          )}
                          {room.description && (
                            <span className="text-[11px] text-muted-foreground line-clamp-1 truncate">
                              {room.description}
                            </span>
                          )}
                        </div>
                      </div>
                    </TableCell>

                    {/* Facilities */}
                    <TableCell className="px-4 py-3">
                      <div className="flex flex-wrap gap-1 max-w-xs">
                        {(room.facilities ?? []).slice(0, 3).map((f) => (
                          <Badge
                            key={f.id}
                            variant="secondary"
                            className="text-[10px] font-normal px-1.5 py-0.5"
                          >
                            {f.name}
                          </Badge>
                        ))}
                        {(room.facilities?.length ?? 0) > 3 && (
                          <Badge
                            variant="outline"
                            className="text-[10px] font-normal px-1.5 py-0.5 text-muted-foreground"
                          >
                            +{(room.facilities?.length ?? 0) - 3}
                          </Badge>
                        )}
                      </div>
                    </TableCell>

                    {/* Monthly Price */}
                    <TableCell className="px-4 py-3 whitespace-nowrap">
                      <span className="text-sm font-semibold text-foreground">
                        {formatPrice(room.priceMonthly ?? 0)}
                      </span>
                      <span className="text-xs text-muted-foreground">
                        {" "}
                        {intl.formatMessage(manageRoomMessages.perMonth)}
                      </span>
                    </TableCell>

                    {/* Availability Unit Text */}
                    <TableCell className="px-4 py-3 whitespace-nowrap">
                      <span className="text-sm font-medium text-foreground">
                        {intl.formatMessage(
                          manageRoomValueMessages.metricsUnits,
                          { count: room.availableRooms ?? 0 },
                        )}
                      </span>
                    </TableCell>

                    {/* Actions Menu */}
                    <TableCell className="px-4 py-3 text-right whitespace-nowrap">
                      <DropdownMenu>
                        <DropdownMenuTrigger
                          render={
                            <Button
                              variant="ghost"
                              size="icon"
                              className="size-8"
                            />
                          }
                        >
                          <MoreVertical className="size-4" />
                          <span className="sr-only">
                            {intl.formatMessage(manageRoomMessages.actionsMenu)}
                          </span>
                        </DropdownMenuTrigger>
                        <DropdownMenuContent align="end" className="w-48">
                          <DropdownMenuGroup>
                            <DropdownMenuLabel>
                              {intl.formatMessage(manageRoomMessages.actionsLabel)}
                            </DropdownMenuLabel>
                            <DropdownMenuItem
                              onClick={() => onUpdateAvailabilityClick(room)}
                              className="cursor-pointer gap-2 whitespace-nowrap"
                            >
                              <SlidersHorizontal className="size-4" />
                              <span>
                                {intl.formatMessage(
                                  manageRoomMessages.updateAvailability,
                                )}
                              </span>
                            </DropdownMenuItem>
                            <DropdownMenuItem
                              onClick={() => onEditRoom(room)}
                              className="cursor-pointer gap-2 whitespace-nowrap"
                            >
                              <Edit2 className="size-4" />
                              <span>
                                {intl.formatMessage(
                                  manageRoomMessages.editRoomType,
                                )}
                              </span>
                            </DropdownMenuItem>
                            <DropdownMenuSeparator />
                            <DropdownMenuItem
                              onClick={() => onDeleteRoom(room)}
                              className="cursor-pointer gap-2 text-destructive focus:text-destructive whitespace-nowrap"
                            >
                              <Trash2 className="size-4" />
                              <span>
                                {intl.formatMessage(
                                  manageRoomMessages.deleteRoomType,
                                )}
                              </span>
                            </DropdownMenuItem>
                          </DropdownMenuGroup>
                        </DropdownMenuContent>
                      </DropdownMenu>
                    </TableCell>
                  </TableRow>
                );
              })}
            </TableBody>
          </Table>
        </Card>
      )}
    </div>
  );
}

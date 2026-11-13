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
  Trash2,
  X,
} from "lucide-react";
import { useMemo, useState } from "react";
import { RoomAvailabilityStepper } from "./room-availability-stepper";
import type { RoomDetailResponseDto } from "@/api/types.gen";
import { RoomCard } from "./room-card";

export interface RoomTableProps {
  rooms: RoomDetailResponseDto[];
  onAddRoom: () => void;
  onEditRoom: (room: RoomDetailResponseDto) => void;
  onDeleteRoom: (room: RoomDetailResponseDto) => void;
  onUpdateAvailability: (roomId: string, count: number) => void;
  isUpdatingAvailability?: boolean;
  className?: string;
}

export function RoomTable({
  rooms,
  onAddRoom,
  onEditRoom,
  onDeleteRoom,
  onUpdateAvailability,
  isUpdatingAvailability = false,
  className = "",
}: RoomTableProps) {
  const [searchQuery, setSearchQuery] = useState("");
  const [availabilityFilter, setAvailabilityFilter] = useState<
    "All" | "Available" | "Full"
  >("All");
  const [priceFilter, setPriceFilter] = useState<
    "All" | "Under15" | "15To20" | "Above20"
  >("All");
  const [viewMode, setViewMode] = useState<"table" | "grid">("table");

  const isFilterActive =
    availabilityFilter !== "All" ||
    priceFilter !== "All" ||
    searchQuery.trim() !== "";

  const handleResetFilter = () => {
    setSearchQuery("");
    setAvailabilityFilter("All");
    setPriceFilter("All");
  };

  const filteredRooms = useMemo(() => {
    return rooms.filter((room) => {
      const q = searchQuery.toLowerCase().trim();
      const matchesSearch =
        !q ||
        (room.name ?? "").toLowerCase().includes(q) ||
        (room.facilities ?? []).some((f) =>
          (f.name ?? "").toLowerCase().includes(q)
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

      const price = room.priceMonthly ?? 0;
      if (priceFilter === "Under15" && price >= 1500000) {
        return false;
      }
      if (
        priceFilter === "15To20" &&
        (price < 1500000 || price > 2000000)
      ) {
        return false;
      }
      if (priceFilter === "Above20" && price <= 2000000) {
        return false;
      }

      return true;
    });
  }, [rooms, searchQuery, availabilityFilter, priceFilter]);

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    }).format(price);
  };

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
              placeholder="Cari tipe kamar atau fasilitas..."
            />
            {searchQuery && (
              <InputGroupAddon align="inline-end">
                <InputGroupButton
                  size="icon-xs"
                  onClick={() => setSearchQuery("")}
                >
                  <X className="size-3.5" />
                  <span className="sr-only">Hapus pencarian</span>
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
                  title="Filter Tipe Kamar"
                />
              }
            >
              <Filter className="size-4" />
              {isFilterActive && (
                <span className="absolute -top-1 -right-1 size-2 rounded-full bg-primary ring-2 ring-background" />
              )}
              <span className="sr-only">Filter</span>
            </DropdownMenuTrigger>
            <DropdownMenuContent align="start" className="w-56">
              <DropdownMenuGroup>
                <DropdownMenuLabel>Ketersediaan Kamar</DropdownMenuLabel>
                <DropdownMenuRadioGroup
                  value={availabilityFilter}
                  onValueChange={(val) =>
                    setAvailabilityFilter(val as "All" | "Available" | "Full")
                  }
                >
                  <DropdownMenuRadioItem value="All">
                    Semua Ketersediaan
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Available">
                    Kamar Kosong (Tersedia)
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Full">
                    Kamar Penuh
                  </DropdownMenuRadioItem>
                </DropdownMenuRadioGroup>
              </DropdownMenuGroup>

              <DropdownMenuSeparator />

              <DropdownMenuGroup>
                <DropdownMenuLabel>Kisaran Tarif Sewa</DropdownMenuLabel>
                <DropdownMenuRadioGroup
                  value={priceFilter}
                  onValueChange={(val) =>
                    setPriceFilter(
                      val as "All" | "Under15" | "15To20" | "Above20"
                    )
                  }
                >
                  <DropdownMenuRadioItem value="All">
                    Semua Tarif
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Under15">
                    &lt; Rp 1.500.000 / bln
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="15To20">
                    Rp 1.5 - 2.0 Jt / bln
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Above20">
                    &gt; Rp 2.000.000 / bln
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
                    Reset Filter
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
              <span>Reset</span>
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
              title="Tampilan Tabel"
            >
              <LayoutList className="size-3.5" />
            </Button>
            <Button
              type="button"
              variant={viewMode === "grid" ? "secondary" : "ghost"}
              size="icon"
              className="size-7"
              onClick={() => setViewMode("grid")}
              title="Tampilan Grid Kartu"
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
              ? "Belum ada tipe kamar yang didaftarkan"
              : "Tidak ada tipe kamar yang cocok"}
          </h3>
          <p className="text-xs text-muted-foreground max-w-sm mb-4">
            {rooms.length === 0
              ? "Daftarkan tipe kamar pertama kost ini agar tarif termurah dapat dihitung dan listing siap ditayangkan."
              : "Coba ubah kata kunci pencarian atau sesuaikan filter ketersediaan kamar."}
          </p>
          {rooms.length === 0 && (
            <Button size="sm" onClick={onAddRoom} className="gap-1.5 text-xs">
              <Plus className="size-3.5" />
              <span>Tambah Tipe Kamar Pertama</span>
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
              onUpdateAvailability={onUpdateAvailability}
              isUpdatingAvailability={isUpdatingAvailability}
            />
          ))}
        </div>
      ) : (
        <div className="rounded-lg border bg-card overflow-hidden">
          <Table>
            <TableHeader>
              <TableRow className="bg-muted/40 text-[11px]">
                <TableHead className="w-20">Foto</TableHead>
                <TableHead>Tipe Kamar</TableHead>
                <TableHead>Fasilitas</TableHead>
                <TableHead>Tarif Sewa</TableHead>
                <TableHead className="text-center">Ketersediaan Unit</TableHead>
                <TableHead className="w-12 text-right">Aksi</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {filteredRooms.map((room) => {
                const primaryImage =
                  room.images?.[0]?.thumbnailPath || room.images?.[0]?.imagePath;

                return (
                  <TableRow key={room.id} className="text-xs">
                    {/* Thumbnail */}
                    <TableCell>
                      <div className="relative size-12 rounded-md bg-muted overflow-hidden flex items-center justify-center border shrink-0">
                        {primaryImage ? (
                          <img
                            src={primaryImage}
                            alt={room.name ?? "Foto kamar"}
                            className="size-full object-cover"
                          />
                        ) : (
                          <ImageIcon className="size-5 text-muted-foreground/60" />
                        )}
                      </div>
                    </TableCell>

                    {/* Room Name & Dimensions */}
                    <TableCell>
                      <div className="flex flex-col gap-0.5">
                        <button
                          type="button"
                          onClick={() => onEditRoom(room)}
                          className="font-semibold text-foreground hover:text-primary hover:underline text-left cursor-pointer transition-colors"
                        >
                          {room.name}
                        </button>
                        {(room.length || room.width) && (
                          <div className="flex items-center gap-1 text-[11px] text-muted-foreground">
                            <Layers className="size-3" />
                            <span>
                              {room.length ?? "-"} x {room.width ?? "-"} m
                            </span>
                          </div>
                        )}
                        {room.description && (
                          <span className="text-[11px] text-muted-foreground line-clamp-1 max-w-xs">
                            {room.description}
                          </span>
                        )}
                      </div>
                    </TableCell>

                    {/* Facilities */}
                    <TableCell>
                      <div className="flex flex-wrap gap-1 max-w-xs">
                        {(room.facilities ?? []).slice(0, 3).map((f) => (
                          <Badge
                            key={f.id}
                            variant="secondary"
                            className="text-[10px] font-normal px-1.5 py-0.2"
                          >
                            {f.name}
                          </Badge>
                        ))}
                        {(room.facilities?.length ?? 0) > 3 && (
                          <Badge
                            variant="outline"
                            className="text-[10px] font-normal px-1 py-0.2 text-muted-foreground"
                          >
                            +{(room.facilities?.length ?? 0) - 3}
                          </Badge>
                        )}
                      </div>
                    </TableCell>

                    {/* Monthly Price */}
                    <TableCell>
                      <div className="flex flex-col">
                        <span className="font-semibold text-foreground">
                          {formatPrice(room.priceMonthly ?? 0)}
                        </span>
                        <span className="text-[10px] text-muted-foreground">
                          per bulan
                        </span>
                      </div>
                    </TableCell>

                    {/* Availability Stepper */}
                    <TableCell>
                      <div className="flex flex-col items-center gap-1">
                        <RoomAvailabilityStepper
                          value={room.availableRooms ?? 0}
                          onChange={(newVal) => onUpdateAvailability(room.id ?? "", newVal)}
                          disabled={isUpdatingAvailability}
                        />
                        <span className="text-[10px] text-muted-foreground">
                          {(room.availableRooms ?? 0) > 0
                            ? `${room.availableRooms} unit kosong`
                            : "Unit penuh"}
                        </span>
                      </div>
                    </TableCell>

                    {/* Actions */}
                    <TableCell className="text-right">
                      <DropdownMenu>
                        <DropdownMenuTrigger
                          render={
                            <Button
                              variant="ghost"
                              size="icon"
                              className="size-7"
                            />
                          }
                        >
                          <MoreVertical className="size-3.5" />
                        </DropdownMenuTrigger>
                        <DropdownMenuContent align="end" className="text-xs">
                          <DropdownMenuItem
                            onClick={() => onEditRoom(room)}
                            className="cursor-pointer gap-2"
                          >
                            <Edit2 className="size-3.5" />
                            <span>Ubah Tipe Kamar</span>
                          </DropdownMenuItem>
                          <DropdownMenuItem
                            onClick={() => onDeleteRoom(room)}
                            className="cursor-pointer gap-2 text-destructive focus:text-destructive"
                          >
                            <Trash2 className="size-3.5" />
                            <span>Hapus Tipe Kamar</span>
                          </DropdownMenuItem>
                        </DropdownMenuContent>
                      </DropdownMenu>
                    </TableCell>
                  </TableRow>
                );
              })}
            </TableBody>
          </Table>
        </div>
      )}
    </div>
  );
}


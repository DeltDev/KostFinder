import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from "@/components/ui/alert-dialog";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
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
import { Field, FieldGroup, FieldLabel } from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import {
  InputGroup,
  InputGroupAddon,
  InputGroupButton,
  InputGroupInput,
} from "@/components/ui/input-group";
import {
  Pagination,
  PaginationContent,
  PaginationItem,
  PaginationLink,
  PaginationNext,
  PaginationPrevious,
} from "@/components/ui/pagination";
import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import {
  Bath,
  Bike,
  Car,
  Clock,
  Edit2,
  Filter,
  MoreVertical,
  Plus,
  Search,
  ShieldAlert,
  Sparkles,
  Trash2,
  Utensils,
  Video,
  Wifi,
  Wind,
  X,
  Loader2,
} from "lucide-react";
import { useEffect, useMemo, useState } from "react";
import type { CreateFacilityDto, UpdateFacilityDto } from "@/api/types.gen";
import type { AdminFacility } from "./types";

export interface AdminFacilityTableProps {
  facilities: AdminFacility[];
  isLoading?: boolean;
  onCreate: (input: CreateFacilityDto) => Promise<void>;
  onUpdate: (id: number, input: UpdateFacilityDto) => Promise<void>;
  onDelete: (id: number) => Promise<void>;
  className?: string;
}

const AVAILABLE_ICONS = [
  { name: "Sparkles", label: "Fitur", icon: Sparkles },
  { name: "Bath", label: "K. Mandi", icon: Bath },
  { name: "Wind", label: "AC / Kipas", icon: Wind },
  { name: "Wifi", label: "WiFi", icon: Wifi },
  { name: "Car", label: "Mobil", icon: Car },
  { name: "Bike", label: "Motor", icon: Bike },
  { name: "Utensils", label: "Dapur", icon: Utensils },
  { name: "Clock", label: "24 Jam", icon: Clock },
  { name: "ShieldAlert", label: "Keamanan", icon: ShieldAlert },
  { name: "Video", label: "CCTV", icon: Video },
];

const FACILITY_CATEGORY_LABELS: Record<AdminFacility["category"], string> = {
  Room: "Kamar (Room) - Pribadi dalam kamar",
  Shared: "Fasilitas Bersama (Shared) - Digunakan bersama",
  Policy: "Kebijakan & Akses (Policy) - Jam malam, akses 24 jam",
  Environment: "Keamanan & Sekitar (Environment) - CCTV, portal",
};

export function AdminFacilityTable({
  facilities,
  isLoading = false,
  onCreate,
  onUpdate,
  onDelete,
  className,
}: AdminFacilityTableProps) {
  const [isOpen, setIsOpen] = useState(false);
  const [editingFacilityId, setEditingFacilityId] = useState<number | null>(
    null
  );
  const [facilityName, setFacilityName] = useState("");
  const [category, setCategory] = useState<AdminFacility["category"]>("Room");
  const [icon, setIcon] = useState<string>("Sparkles");

  // Filtering states
  const [searchQuery, setSearchQuery] = useState("");
  const [categoryFilter, setCategoryFilter] = useState<string>("all");

  // Delete dialog state
  const [facilityToDelete, setFacilityToDelete] =
    useState<AdminFacility | null>(null);
  const [isSaving, setIsSaving] = useState(false);
  const [isDeleting, setIsDeleting] = useState(false);

  const filteredFacilities = useMemo(() => {
    return facilities.filter((f) => {
      const matchesSearch = f.name
        .toLowerCase()
        .includes(searchQuery.toLowerCase().trim());
      const matchesCategory =
        categoryFilter === "all" || f.category === categoryFilter;
      return matchesSearch && matchesCategory;
    });
  }, [facilities, searchQuery, categoryFilter]);

  // Pagination states
  const [currentPage, setCurrentPage] = useState(1);
  const itemsPerPage = 5;

  const totalPages = Math.max(
    1,
    Math.ceil(filteredFacilities.length / itemsPerPage)
  );

  useEffect(() => {
    setCurrentPage(1);
  }, [searchQuery, categoryFilter]);

  const paginatedFacilities = useMemo(() => {
    const start = (currentPage - 1) * itemsPerPage;
    return filteredFacilities.slice(start, start + itemsPerPage);
  }, [filteredFacilities, currentPage, itemsPerPage]);

  const handleOpenCreate = () => {
    setEditingFacilityId(null);
    setFacilityName("");
    setCategory("Room");
    setIcon("Sparkles");
    setIsOpen(true);
  };

  const handleOpenEdit = (fac: AdminFacility) => {
    setEditingFacilityId(fac.id);
    setFacilityName(fac.name);
    setCategory(fac.category);
    setIcon(fac.iconName);
    setIsOpen(true);
  };

  const handleSaveFacility = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!facilityName.trim() || isSaving) return;

    if (editingFacilityId !== null) {
      try {
        setIsSaving(true);
        await onUpdate(editingFacilityId, {
          name: facilityName.trim(),
          iconName: icon,
          facilityCategory: category,
        });

        setFacilityName("");
        setCategory("Room");
        setIcon("Sparkles");
        setEditingFacilityId(null);
        setIsOpen(false);
      } catch {
        // Failure is reported by the page-level mutation toast; keep the dialog open.
      } finally {
        setIsSaving(false);
      }
      return;
    }

    try {
      setIsSaving(true);
      await onCreate({
        name: facilityName.trim(),
        iconName: icon,
        facilityCategory: category,
      });

      setFacilityName("");
      setCategory("Room");
      setIcon("Sparkles");
      setEditingFacilityId(null);
      setIsOpen(false);
    } catch {
      // Failure is reported by the page-level mutation toast; keep the dialog open.
    } finally {
      setIsSaving(false);
    }
  };

  const confirmDeleteFacility = async () => {
    if (!facilityToDelete || isDeleting) return;

    try {
      setIsDeleting(true);
      await onDelete(facilityToDelete.id);
      setFacilityToDelete(null);
    } catch {
      // Failure is reported by the page-level mutation toast; keep the dialog open.
    } finally {
      setIsDeleting(false);
    }
  };

  const getCategoryBadge = (cat: AdminFacility["category"]) => {
    switch (cat) {
      case "Room":
        return <Badge variant="outline">Kamar Pribadi</Badge>;
      case "Shared":
        return <Badge variant="secondary">Fasilitas Bersama</Badge>;
      case "Environment":
        return <Badge variant="default">Keamanan Sekitar</Badge>;
      case "Policy":
      default:
        return <Badge variant="outline">Aturan & Akses</Badge>;
    }
  };

  const getIcon = (name: string) => {
    switch (name) {
      case "bath":
      case "Bath":
        return <Bath className="size-3.5" />;
      case "air-vent":
      case "Wind":
        return <Wind className="size-3.5" />;
      case "wifi":
      case "Wifi":
        return <Wifi className="size-3.5" />;
      case "car":
      case "Car":
        return <Car className="size-3.5" />;
      case "bike":
      case "Bike":
        return <Bike className="size-3.5" />;
      case "cooking-pot":
      case "utensils":
      case "Utensils":
        return <Utensils className="size-3.5" />;
      case "clock":
      case "Clock":
        return <Clock className="size-3.5" />;
      case "shield-check":
      case "paw-print":
      case "ShieldAlert":
        return <ShieldAlert className="size-3.5" />;
      case "cctv":
      case "Video":
        return <Video className="size-3.5" />;
      default:
        return <Sparkles className="size-3.5" />;
    }
  };

  return (
    <div className={`flex flex-col gap-4 ${className ?? ""}`}>
      {/* Search, Filter & Actions Toolbar (Outside Card) */}
      <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-3">
        <div className="flex items-center gap-2">
          {/* Search */}
          <InputGroup className="w-full sm:w-80">
            <InputGroupAddon align="inline-start">
              <Search />
            </InputGroupAddon>
            <InputGroupInput
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              placeholder="Cari nama fasilitas..."
            />
            {searchQuery && (
              <InputGroupAddon align="inline-end">
                <InputGroupButton
                  size="icon-xs"
                  onClick={() => setSearchQuery("")}
                >
                  <X />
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
                  variant={categoryFilter !== "all" ? "default" : "outline"}
                  size="icon"
                  className="shrink-0"
                />
              }
            >
              <Filter />
              <span className="sr-only">Filter</span>
            </DropdownMenuTrigger>
            <DropdownMenuContent align="start" className="w-48">
              <DropdownMenuGroup>
                <DropdownMenuLabel>Filter Kategori</DropdownMenuLabel>
                <DropdownMenuRadioGroup
                  value={categoryFilter}
                  onValueChange={(val) => setCategoryFilter(val)}
                >
                  <DropdownMenuRadioItem value="all">
                    Semua Kategori
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Room">
                    Kamar Pribadi
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Shared">
                    Fasilitas Bersama
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Environment">
                    Keamanan Sekitar
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Policy">
                    Aturan & Akses
                  </DropdownMenuRadioItem>
                </DropdownMenuRadioGroup>
              </DropdownMenuGroup>
              {categoryFilter !== "all" && (
                <>
                  <DropdownMenuSeparator />
                  <DropdownMenuItem
                    onClick={() => setCategoryFilter("all")}
                    className="cursor-pointer justify-center text-xs text-muted-foreground"
                  >
                    Reset Filter
                  </DropdownMenuItem>
                </>
              )}
            </DropdownMenuContent>
          </DropdownMenu>
        </div>

        {/* Create Facility Button */}
        <Button onClick={handleOpenCreate}>
          <Plus />
          <span>Tambah Fasilitas</span>
        </Button>
      </div>

      {/* Card containing only the Table */}
      <Card className="p-0 gap-0 overflow-hidden">
        <Table>
          <TableHeader>
            <TableRow className="bg-muted/40 hover:bg-muted/40">
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Nama Fasilitas
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Kategori
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Digunakan Pada
              </TableHead>
              <TableHead className="px-4 py-3 text-right text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Aksi
              </TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {isLoading ? (
              <TableRow>
                <TableCell
                  colSpan={4}
                  className="p-8 text-center text-xs text-muted-foreground"
                >
                  Memuat data fasilitas...
                </TableCell>
              </TableRow>
            ) : filteredFacilities.length === 0 ? (
              <TableRow>
                <TableCell
                  colSpan={4}
                  className="p-8 text-center text-xs text-muted-foreground"
                >
                  Tidak ada fasilitas yang cocok dengan pencarian atau filter.
                </TableCell>
              </TableRow>
            ) : (
              paginatedFacilities.map((fac) => (
                <TableRow
                  key={fac.id}
                  className="hover:bg-muted/30 transition-colors"
                >
                  {/* Name with Icon */}
                  <TableCell className="px-4 py-3.5 font-semibold text-foreground whitespace-nowrap text-sm">
                    <span className="flex items-center gap-2.5">
                      <span className="flex size-6 items-center justify-center rounded-md bg-muted text-foreground shrink-0">
                        {getIcon(fac.iconName)}
                      </span>
                      <span>{fac.name}</span>
                    </span>
                  </TableCell>

                  {/* Category */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap">
                    {getCategoryBadge(fac.category)}
                  </TableCell>

                  {/* Used On */}
                  <TableCell className="px-4 py-3.5 text-muted-foreground whitespace-nowrap text-xs">
                    {fac.kostCount !== undefined
                      ? `${fac.kostCount} properti kost`
                      : "—"}
                  </TableCell>

                  {/* Actions Dropdown */}
                  <TableCell className="px-4 py-3.5 text-right whitespace-nowrap">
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
                        <MoreVertical />
                        <span className="sr-only">Menu Aksi</span>
                      </DropdownMenuTrigger>
                      <DropdownMenuContent align="end" className="w-40">
                        <DropdownMenuGroup>
                          <DropdownMenuLabel>Aksi Fasilitas</DropdownMenuLabel>
                          <DropdownMenuItem
                            onClick={() => handleOpenEdit(fac)}
                            className="cursor-pointer"
                          >
                            <Edit2 />
                            <span>Ubah Fasilitas</span>
                          </DropdownMenuItem>
                          <DropdownMenuSeparator />
                          <DropdownMenuItem
                            variant="destructive"
                            onClick={() => setFacilityToDelete(fac)}
                            className="cursor-pointer"
                          >
                            <Trash2 />
                            <span>Hapus Fasilitas</span>
                          </DropdownMenuItem>
                        </DropdownMenuGroup>
                      </DropdownMenuContent>
                    </DropdownMenu>
                  </TableCell>
                </TableRow>
              ))
            )}
          </TableBody>
        </Table>
      </Card>

      {/* Pagination (Below Card) */}
      <div className="flex flex-col sm:flex-row items-center justify-between gap-3 text-xs text-muted-foreground px-1">
        <div>
          Menampilkan{" "}
          <span className="font-medium text-foreground">
            {filteredFacilities.length === 0
              ? 0
              : (currentPage - 1) * itemsPerPage + 1}
          </span>
          {" - "}
          <span className="font-medium text-foreground">
            {Math.min(currentPage * itemsPerPage, filteredFacilities.length)}
          </span>
          {" dari "}
          <span className="font-medium text-foreground">
            {filteredFacilities.length}
          </span>{" "}
          fasilitas
        </div>

        {totalPages > 1 && (
          <Pagination className="mx-0 w-auto justify-end">
            <PaginationContent>
              <PaginationItem>
                <PaginationPrevious
                  onClick={(e) => {
                    e.preventDefault();
                    if (currentPage > 1) setCurrentPage((p) => p - 1);
                  }}
                  className={
                    currentPage === 1
                      ? "pointer-events-none opacity-50"
                      : "cursor-pointer"
                  }
                />
              </PaginationItem>

              {Array.from({ length: totalPages }, (_, i) => i + 1).map(
                (page) => (
                  <PaginationItem key={page}>
                    <PaginationLink
                      isActive={currentPage === page}
                      onClick={(e) => {
                        e.preventDefault();
                        setCurrentPage(page);
                      }}
                      className="cursor-pointer"
                    >
                      {page}
                    </PaginationLink>
                  </PaginationItem>
                )
              )}

              <PaginationItem>
                <PaginationNext
                  onClick={(e) => {
                    e.preventDefault();
                    if (currentPage < totalPages)
                      setCurrentPage((p) => p + 1);
                  }}
                  className={
                    currentPage === totalPages
                      ? "pointer-events-none opacity-50"
                      : "cursor-pointer"
                  }
                />
              </PaginationItem>
            </PaginationContent>
          </Pagination>
        )}
      </div>

      {/* Create / Edit Facility Dialog */}
      <Dialog open={isOpen} onOpenChange={setIsOpen}>
        <DialogContent className="sm:max-w-md">
          <form onSubmit={handleSaveFacility} className="flex flex-col gap-4">
            <DialogHeader>
              <DialogTitle>
                {editingFacilityId ? "Ubah Fasilitas" : "Tambah Fasilitas Baru"}
              </DialogTitle>
              <DialogDescription>
                {editingFacilityId
                  ? "Perbarui informasi fasilitas master yang digunakan pada filter dan profil kost."
                  : "Tambahkan opsi fasilitas master yang dapat dipilih oleh pemilik kost dan menjadi opsi filter pencarian."}
              </DialogDescription>
            </DialogHeader>

            <FieldGroup>
              <Field>
                <FieldLabel htmlFor="facility-name">Nama Fasilitas</FieldLabel>
                <Input
                  id="facility-name"
                  value={facilityName}
                  onChange={(e) => setFacilityName(e.target.value)}
                  placeholder="Contoh: Mesin Cuci Bersama, Water Heater, dll."
                  required
                />
              </Field>

              <Field>
                <FieldLabel htmlFor="facility-category">
                  Kategori Fasilitas
                </FieldLabel>
                <Select
                  items={FACILITY_CATEGORY_LABELS}
                  value={category}
                  onValueChange={(val) => {
                    if (val) {
                      setCategory(val as AdminFacility["category"]);
                    }
                  }}
                >
                  <SelectTrigger id="facility-category" className="w-full">
                    <SelectValue placeholder="Pilih kategori...">
                      {(value: string | null) =>
                        value
                          ? FACILITY_CATEGORY_LABELS[
                              value as AdminFacility["category"]
                            ]
                          : "Pilih kategori..."
                      }
                    </SelectValue>
                  </SelectTrigger>
                  <SelectContent>
                    <SelectGroup>
                      <SelectItem value="Room">
                        Kamar (Room) - Pribadi dalam kamar
                      </SelectItem>
                      <SelectItem value="Shared">
                        Fasilitas Bersama (Shared) - Digunakan bersama
                      </SelectItem>
                      <SelectItem value="Environment">
                        Keamanan & Sekitar (Environment) - CCTV, portal
                      </SelectItem>
                      <SelectItem value="Policy">
                        Kebijakan & Akses (Policy) - Jam malam, akses 24 jam
                      </SelectItem>
                    </SelectGroup>
                  </SelectContent>
                </Select>
              </Field>

              <Field>
                <FieldLabel>Pilih Ikon Representatif</FieldLabel>
                <div className="grid grid-cols-5 gap-2">
                  {AVAILABLE_ICONS.map(
                    ({ name, label, icon: IconComponent }) => {
                      const isSelected = icon === name;
                      return (
                        <button
                          key={name}
                          type="button"
                          onClick={() => setIcon(name)}
                          title={label}
                          className={`flex flex-col items-center justify-center gap-1 p-2 rounded-lg border text-xs transition-colors ${
                            isSelected
                              ? "border-primary bg-primary text-primary-foreground font-medium"
                              : "border-border hover:bg-muted text-muted-foreground hover:text-foreground"
                          }`}
                        >
                          <IconComponent className="size-4" />
                          <span className="text-[10px] truncate max-w-full">
                            {label}
                          </span>
                        </button>
                      );
                    }
                  )}
                </div>
              </Field>
            </FieldGroup>

            <DialogFooter>
              <Button
                type="button"
                variant="outline"
                onClick={() => setIsOpen(false)}
              >
                Batal
              </Button>
              <Button type="submit" disabled={isSaving}>
                {isSaving && (
                  <Loader2 className="animate-spin" data-icon="inline-start" />
                )}
                {editingFacilityId ? "Simpan Perubahan" : "Simpan Fasilitas"}
              </Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>

      {/* Delete Confirmation Alert Dialog */}
      <AlertDialog
        open={!!facilityToDelete}
        onOpenChange={(open) => !open && setFacilityToDelete(null)}
      >
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>Hapus Fasilitas?</AlertDialogTitle>
            <AlertDialogDescription>
              Apakah Anda yakin ingin menghapus fasilitas &quot;
              {facilityToDelete?.name}&quot; dari master data? Tindakan ini
              tidak dapat dibatalkan.
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>Batal</AlertDialogCancel>
            <AlertDialogAction
              onClick={confirmDeleteFacility}
              disabled={isDeleting}
            >
              {isDeleting && (
                <Loader2 className="animate-spin" data-icon="inline-start" />
              )}
              Hapus
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}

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
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import {
  Combobox,
  ComboboxContent,
  ComboboxEmpty,
  ComboboxInput,
  ComboboxItem,
  ComboboxList,
} from "@/components/ui/combobox";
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
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import { Field, FieldGroup, FieldLabel } from "@/components/ui/field";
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
import { cn } from "@/lib/utils";
import {
  Building2,
  Calendar,
  Eye,
  Filter,
  Image as ImageIcon,
  MoreVertical,
  Search,
  Star,
  Trash2,
  User,
  X,
} from "lucide-react";
import { useEffect, useMemo, useState } from "react";
import type { KostReview } from "./types";

export interface ManageReviewTableProps {
  reviews: KostReview[];
  onDeleteReview?: (id: string) => void;
  canModerate?: boolean; // Admin and HR can delete; Kost Owner is read-only
  availableKosts?: { id: string; name: string }[];
  className?: string;
}

interface KostOption {
  value: string;
  label: string;
}

const RATING_FILTER_LABELS: Record<string, string> = {
  all: "Semua Rating",
  "5": "Bintang 5",
  "4": "Bintang 4",
  "3": "Bintang 3",
  low: "Bintang 1 - 2 (Rendah)",
};

export function ManageReviewTable({
  reviews,
  onDeleteReview,
  canModerate = false,
  availableKosts = [],
  className,
}: ManageReviewTableProps) {
  const [searchQuery, setSearchQuery] = useState("");
  const [ratingFilter, setRatingFilter] = useState<
    "all" | "5" | "4" | "3" | "low"
  >("all");
  const [kostFilter, setKostFilter] = useState<string>("all");
  const [currentPage, setCurrentPage] = useState(1);
  const itemsPerPage = 5;

  // Filter Dialog States
  const [isFilterDialogOpen, setIsFilterDialogOpen] = useState(false);
  const [draftRating, setDraftRating] = useState<
    "all" | "5" | "4" | "3" | "low"
  >("all");
  const [draftKost, setDraftKost] = useState<string>("all");

  // Review Detail and Delete States
  const [selectedReviewForDetail, setSelectedReviewForDetail] =
    useState<KostReview | null>(null);
  const [reviewToDelete, setReviewToDelete] = useState<KostReview | null>(null);

  const isFilterActive = ratingFilter !== "all" || kostFilter !== "all";

  // Available kost options for Combobox in { value, label } shape for Base UI
  const kostOptions: KostOption[] = useMemo(
    () => [
      { value: "all", label: "Semua Properti Kos" },
      ...availableKosts.map((k) => ({ value: k.id, label: k.name })),
    ],
    [availableKosts],
  );

  const selectedDraftKostOption = useMemo(() => {
    return kostOptions.find((k) => k.value === draftKost) ?? kostOptions[0];
  }, [kostOptions, draftKost]);

  const handleOpenFilterDialog = () => {
    setDraftRating(ratingFilter);
    setDraftKost(kostFilter);
    setIsFilterDialogOpen(true);
  };

  const handleApplyFilter = () => {
    setRatingFilter(draftRating);
    setKostFilter(draftKost);
    setIsFilterDialogOpen(false);
  };

  const handleResetFilter = () => {
    setDraftRating("all");
    setDraftKost("all");
    setRatingFilter("all");
    setKostFilter("all");
    setIsFilterDialogOpen(false);
  };

  const filteredReviews = useMemo(() => {
    return reviews.filter((r) => {
      const q = searchQuery.toLowerCase().trim();
      const matchSearch =
        q === "" ||
        r.userName.toLowerCase().includes(q) ||
        r.userEmail.toLowerCase().includes(q) ||
        r.kostName.toLowerCase().includes(q) ||
        r.comment.toLowerCase().includes(q);

      const matchKost = kostFilter === "all" || r.kostId === kostFilter;

      let matchRating = true;
      if (ratingFilter === "5") matchRating = r.rating === 5;
      else if (ratingFilter === "4") matchRating = r.rating === 4;
      else if (ratingFilter === "3") matchRating = r.rating === 3;
      else if (ratingFilter === "low") matchRating = r.rating <= 2;

      return matchSearch && matchKost && matchRating;
    });
  }, [reviews, searchQuery, kostFilter, ratingFilter]);

  const totalPages = Math.max(
    1,
    Math.ceil(filteredReviews.length / itemsPerPage),
  );

  useEffect(() => {
    setCurrentPage(1);
  }, [searchQuery, kostFilter, ratingFilter]);

  const paginatedReviews = useMemo(() => {
    const start = (currentPage - 1) * itemsPerPage;
    return filteredReviews.slice(start, start + itemsPerPage);
  }, [filteredReviews, currentPage, itemsPerPage]);

  const formatDate = (dateString: string) => {
    try {
      return new Intl.DateTimeFormat("id-ID", {
        day: "numeric",
        month: "short",
        year: "numeric",
      }).format(new Date(dateString));
    } catch {
      return dateString;
    }
  };

  const handleConfirmDelete = () => {
    if (!reviewToDelete || !onDeleteReview) return;
    onDeleteReview(reviewToDelete.id);
    setReviewToDelete(null);
  };

  return (
    <div className={`flex flex-col gap-4 ${className ?? ""}`}>
      {/* Search & Filter Toolbar */}
      <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-3">
        <div className="flex items-center gap-2">
          {/* Search Input */}
          <InputGroup className="w-full sm:w-80">
            <InputGroupAddon align="inline-start">
              <Search />
            </InputGroupAddon>
            <InputGroupInput
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              placeholder="Cari berdasarkan nama, kost, atau ulasan..."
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

          {/* Filter Dialog Trigger (Icon Button) */}
          <Button
            variant={isFilterActive ? "default" : "outline"}
            size="icon"
            onClick={handleOpenFilterDialog}
            className="shrink-0 relative"
            title="Filter Ulasan"
          >
            <Filter />
            {isFilterActive && (
              <span className="absolute -top-1 -right-1 size-2 rounded-full bg-primary ring-2 ring-background" />
            )}
            <span className="sr-only">Filter</span>
          </Button>

          {/* Inline Reset Button when filter is active */}
          {isFilterActive && (
            <Button
              variant="ghost"
              size="sm"
              onClick={handleResetFilter}
              className="text-xs text-muted-foreground h-9 px-2.5 gap-1 hover:text-foreground"
            >
              <X className="size-3.5" />
              <span>Reset</span>
            </Button>
          )}
        </div>
      </div>

      {/* Card containing only the Table */}
      <Card className="p-0 gap-0 overflow-hidden">
        <Table>
          <TableHeader>
            <TableRow className="bg-muted/40 hover:bg-muted/40">
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Pengulas
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Properti Kost
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Rating
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Isi Ulasan
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Tanggal
              </TableHead>
              <TableHead className="px-4 py-3 text-right text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Aksi
              </TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {paginatedReviews.length === 0 ? (
              <TableRow>
                <TableCell
                  colSpan={6}
                  className="p-8 text-center text-xs text-muted-foreground"
                >
                  Tidak ada ulasan yang cocok dengan kriteria.
                </TableCell>
              </TableRow>
            ) : (
              paginatedReviews.map((review) => (
                <TableRow
                  key={review.id}
                  className="hover:bg-muted/30 transition-colors"
                >
                  {/* Reviewer */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap">
                    <div className="flex flex-col">
                      <span className="font-semibold text-foreground text-sm">
                        {review.userName}
                      </span>
                      <span className="text-muted-foreground text-xs">
                        {review.userEmail}
                      </span>
                    </div>
                  </TableCell>

                  {/* Kost Name */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap text-xs text-foreground font-medium">
                    <div className="flex items-center gap-1.5">
                      <Building2 className="size-3.5 text-muted-foreground shrink-0" />
                      <span>{review.kostName}</span>
                    </div>
                  </TableCell>

                  {/* Rating */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap">
                    <div className="flex flex-col gap-1">
                      <div className="flex items-center gap-1.5">
                        <div className="flex items-center gap-0.5">
                          {[1, 2, 3, 4, 5].map((star) => (
                            <Star
                              key={star}
                              className={cn(
                                "size-3",
                                star <= review.rating
                                  ? "fill-foreground text-foreground"
                                  : "text-muted-foreground/25",
                              )}
                            />
                          ))}
                        </div>
                        <span className="text-xs font-semibold text-foreground">
                          {review.rating}.0
                        </span>
                      </div>
                      <div className="flex items-center gap-1.5 text-[11px] text-muted-foreground">
                        <span>Bersih {review.cleanlinessRating}/5</span>
                        <span className="text-muted-foreground/40">•</span>
                        <span>Aman {review.safetyRating}/5</span>
                      </div>
                    </div>
                  </TableCell>

                  {/* Comment */}
                  <TableCell className="px-4 py-3.5 max-w-[280px] text-xs">
                    <div className="flex flex-col gap-1">
                      <p className="line-clamp-2 text-foreground">
                        {review.comment}
                      </p>
                      {review.images && review.images.length > 0 && (
                        <span className="inline-flex items-center gap-1 text-[10px] text-muted-foreground font-medium">
                          <ImageIcon className="size-3" />
                          {review.images.length} Foto Terlampir
                        </span>
                      )}
                    </div>
                  </TableCell>

                  {/* Date */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap text-xs text-muted-foreground">
                    <div className="flex items-center gap-1">
                      <Calendar className="size-3" />
                      {formatDate(review.createdAt)}
                    </div>
                  </TableCell>

                  {/* Action Menu */}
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
                      <DropdownMenuContent align="end" className="w-44">
                        <DropdownMenuGroup>
                          <DropdownMenuLabel>Aksi</DropdownMenuLabel>
                          <DropdownMenuItem
                            onClick={() => setSelectedReviewForDetail(review)}
                            className="cursor-pointer"
                          >
                            <Eye />
                            <span>Lihat Detail</span>
                          </DropdownMenuItem>
                          {canModerate && (
                            <>
                              <DropdownMenuSeparator />
                              <DropdownMenuItem
                                onClick={() => setReviewToDelete(review)}
                                className="cursor-pointer text-destructive focus:text-destructive"
                              >
                                <Trash2 />
                                <span>Hapus Ulasan</span>
                              </DropdownMenuItem>
                            </>
                          )}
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

      {/* Pagination */}
      <div className="flex flex-col sm:flex-row items-center justify-between gap-3 text-xs text-muted-foreground px-1">
        <div>
          Menampilkan{" "}
          <span className="font-medium text-foreground">
            {filteredReviews.length === 0
              ? 0
              : (currentPage - 1) * itemsPerPage + 1}
          </span>
          {" - "}
          <span className="font-medium text-foreground">
            {Math.min(currentPage * itemsPerPage, filteredReviews.length)}
          </span>
          {" dari "}
          <span className="font-medium text-foreground">
            {filteredReviews.length}
          </span>{" "}
          ulasan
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
                ),
              )}

              <PaginationItem>
                <PaginationNext
                  onClick={(e) => {
                    e.preventDefault();
                    if (currentPage < totalPages) setCurrentPage((p) => p + 1);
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

      {/* Filter Modal Dialog */}
      <Dialog open={isFilterDialogOpen} onOpenChange={setIsFilterDialogOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Filter Ulasan</DialogTitle>
            <DialogDescription>
              Saring daftar ulasan berdasarkan rating bintang dan properti kost.
            </DialogDescription>
          </DialogHeader>

          <FieldGroup>
            {/* Rating Filter */}
            <Field>
              <FieldLabel htmlFor="rating-filter">Rating Bintang</FieldLabel>
              <Select
                items={RATING_FILTER_LABELS}
                value={draftRating}
                onValueChange={(val) => {
                  if (val) {
                    setDraftRating(val as "all" | "5" | "4" | "3" | "low");
                  }
                }}
              >
                <SelectTrigger id="rating-filter" className="w-full">
                  <SelectValue placeholder="Pilih Rating Bintang">
                    {(value: string | null) =>
                      value
                        ? (RATING_FILTER_LABELS[value] ?? value)
                        : "Semua Rating"
                    }
                  </SelectValue>
                </SelectTrigger>
                <SelectContent>
                  <SelectGroup>
                    <SelectItem value="all">Semua Rating</SelectItem>
                    <SelectItem value="5">Bintang 5</SelectItem>
                    <SelectItem value="4">Bintang 4</SelectItem>
                    <SelectItem value="3">Bintang 3</SelectItem>
                    <SelectItem value="low">Bintang 1 - 2 (Rendah)</SelectItem>
                  </SelectGroup>
                </SelectContent>
              </Select>
            </Field>

            {/* Kost Filter via Official Shadcn Base UI Combobox */}
            {availableKosts.length > 1 && (
              <Field>
                <FieldLabel htmlFor="kost-filter">Properti Kost</FieldLabel>
                <Combobox
                  items={kostOptions}
                  value={selectedDraftKostOption}
                  onValueChange={(item: KostOption | null) => {
                    setDraftKost(item?.value ?? "all");
                  }}
                >
                  <ComboboxInput
                    id="kost-filter"
                    placeholder="Cari atau pilih properti kost..."
                  />
                  <ComboboxContent>
                    <ComboboxEmpty>Properti tidak ditemukan.</ComboboxEmpty>
                    <ComboboxList>
                      {kostOptions.map((item) => (
                        <ComboboxItem key={item.value} value={item}>
                          {item.label}
                        </ComboboxItem>
                      ))}
                    </ComboboxList>
                  </ComboboxContent>
                </Combobox>
              </Field>
            )}
          </FieldGroup>

          <DialogFooter>
            <Button
              variant="outline"
              onClick={handleResetFilter}
              disabled={
                !isFilterActive && draftRating === "all" && draftKost === "all"
              }
            >
              Reset
            </Button>
            <Button onClick={handleApplyFilter}>Terapkan Filter</Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Review Detail Dialog */}
      <Dialog
        open={!!selectedReviewForDetail}
        onOpenChange={(open) => !open && setSelectedReviewForDetail(null)}
      >
        <DialogContent className="sm:max-w-md">
          <DialogHeader>
            <DialogTitle>Detail Ulasan Penghuni</DialogTitle>
            <DialogDescription>
              {selectedReviewForDetail?.kostName}
            </DialogDescription>
          </DialogHeader>

          {selectedReviewForDetail && (
            <div className="flex flex-col gap-4 text-xs pt-2">
              {/* Reviewer Header */}
              <div className="flex items-center justify-between p-3 rounded-lg bg-muted/40 border">
                <div className="flex items-center gap-2.5">
                  <div className="size-9 rounded-full bg-background flex items-center justify-center font-bold text-xs border">
                    <User className="size-4 text-muted-foreground" />
                  </div>
                  <div className="flex flex-col">
                    <span className="font-semibold text-foreground text-sm">
                      {selectedReviewForDetail.userName}
                    </span>
                    <span className="text-muted-foreground text-xs">
                      {selectedReviewForDetail.userEmail}
                    </span>
                  </div>
                </div>
                <div className="text-right text-[11px] text-muted-foreground">
                  {formatDate(selectedReviewForDetail.createdAt)}
                </div>
              </div>

              {/* Ratings Grid */}
              <div className="grid grid-cols-3 gap-2">
                <div className="flex flex-col items-center justify-center p-2.5 rounded-lg border bg-card">
                  <span className="text-[10px] text-muted-foreground mb-1">
                    Skor Utama
                  </span>
                  <div className="flex items-center gap-1 font-bold text-sm text-foreground">
                    <Star className="size-3.5 fill-current" />
                    {selectedReviewForDetail.rating}.0 / 5
                  </div>
                </div>
                <div className="flex flex-col items-center justify-center p-2.5 rounded-lg border bg-card">
                  <span className="text-[10px] text-muted-foreground mb-1">
                    Kebersihan
                  </span>
                  <div className="font-bold text-sm text-foreground">
                    {selectedReviewForDetail.cleanlinessRating} / 5
                  </div>
                </div>
                <div className="flex flex-col items-center justify-center p-2.5 rounded-lg border bg-card">
                  <span className="text-[10px] text-muted-foreground mb-1">
                    Keamanan
                  </span>
                  <div className="font-bold text-sm text-foreground">
                    {selectedReviewForDetail.safetyRating} / 5
                  </div>
                </div>
              </div>

              {/* Full Comment */}
              <div className="flex flex-col gap-1.5">
                <span className="font-semibold text-foreground">
                  Isi Ulasan:
                </span>
                <p className="p-3 rounded-lg border bg-muted/20 text-foreground leading-relaxed">
                  {selectedReviewForDetail.comment}
                </p>
              </div>

              {/* Photos if any */}
              {selectedReviewForDetail.images &&
                selectedReviewForDetail.images.length > 0 && (
                  <div className="flex flex-col gap-1.5">
                    <span className="font-semibold text-foreground">
                      Foto Lampiran ({selectedReviewForDetail.images.length})
                    </span>
                    <div className="grid grid-cols-2 gap-2">
                      {selectedReviewForDetail.images.map((img, idx) => (
                        <img
                          key={idx}
                          src={img}
                          alt={`Foto lampiran ${idx + 1}`}
                          className="h-28 w-full rounded-md object-cover border bg-muted"
                        />
                      ))}
                    </div>
                  </div>
                )}
            </div>
          )}
        </DialogContent>
      </Dialog>

      {/* Delete Confirmation Alert Dialog */}
      <AlertDialog
        open={!!reviewToDelete}
        onOpenChange={(open) => !open && setReviewToDelete(null)}
      >
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>Hapus Ulasan Bermasalah?</AlertDialogTitle>
            <AlertDialogDescription>
              Apakah Anda yakin ingin menghapus ulasan dari{" "}
              <strong className="text-foreground">
                "{reviewToDelete?.userName}"
              </strong>{" "}
              pada properti{" "}
              <strong className="text-foreground">
                "{reviewToDelete?.kostName}"
              </strong>
              ? Tindakan ini tidak dapat dibatalkan.
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>Batal</AlertDialogCancel>
            <AlertDialogAction
              onClick={handleConfirmDelete}
              className="bg-destructive text-destructive-foreground hover:bg-destructive/90"
            >
              Hapus Ulasan
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}

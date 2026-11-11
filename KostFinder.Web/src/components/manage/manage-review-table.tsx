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
  Building2,
  Calendar,
  Eye,
  Filter,
  Image as ImageIcon,
  Mail,
  MoreVertical,
  Search,
  Shield,
  Sparkles,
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

export function ManageReviewTable({
  reviews,
  onDeleteReview,
  canModerate = false,
  availableKosts = [],
  className,
}: ManageReviewTableProps) {
  const [searchQuery, setSearchQuery] = useState("");
  const [ratingFilter, setRatingFilter] = useState<"all" | "5" | "4" | "3" | "low">("all");
  const [kostFilter, setKostFilter] = useState<string>("all");
  const [currentPage, setCurrentPage] = useState(1);
  const itemsPerPage = 5;

  // Dialog States
  const [selectedReviewForDetail, setSelectedReviewForDetail] = useState<KostReview | null>(null);
  const [reviewToDelete, setReviewToDelete] = useState<KostReview | null>(null);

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

  const totalPages = Math.max(1, Math.ceil(filteredReviews.length / itemsPerPage));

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
        <div className="flex flex-wrap items-center gap-2">
          {/* Search Box */}
          <InputGroup className="w-full sm:w-80">
            <InputGroupAddon align="inline-start">
              <Search />
            </InputGroupAddon>
            <InputGroupInput
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              placeholder="Cari pengulas, kost, atau ulasan..."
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

          {/* Rating Filter Dropdown Menu (Icon button) */}
          <DropdownMenu>
            <DropdownMenuTrigger
              render={
                <Button
                  variant={ratingFilter !== "all" ? "default" : "outline"}
                  size="icon"
                  className="shrink-0"
                />
              }
            >
              <Filter />
              <span className="sr-only">Filter Rating</span>
            </DropdownMenuTrigger>
            <DropdownMenuContent align="start" className="w-48">
              <DropdownMenuGroup>
                <DropdownMenuLabel>Filter Rating Bintang</DropdownMenuLabel>
                <DropdownMenuRadioGroup
                  value={ratingFilter}
                  onValueChange={(v) =>
                    setRatingFilter(v as "all" | "5" | "4" | "3" | "low")
                  }
                >
                  <DropdownMenuRadioItem value="all">
                    Semua Rating
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="5">
                    ⭐⭐⭐⭐⭐ Bintang 5
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="4">
                    ⭐⭐⭐⭐ Bintang 4
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="3">
                    ⭐⭐⭐ Bintang 3
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="low">
                    ⚠️ Bintang 1 - 2 (Rendah)
                  </DropdownMenuRadioItem>
                </DropdownMenuRadioGroup>
              </DropdownMenuGroup>
              {ratingFilter !== "all" && (
                <>
                  <DropdownMenuSeparator />
                  <DropdownMenuItem
                    onClick={() => setRatingFilter("all")}
                    className="cursor-pointer justify-center text-xs text-muted-foreground"
                  >
                    Reset Filter
                  </DropdownMenuItem>
                </>
              )}
            </DropdownMenuContent>
          </DropdownMenu>

          {/* Kost Filter Select (If multiple kosts available) */}
          {availableKosts.length > 1 && (
            <Select
              value={kostFilter}
              onValueChange={(val) => setKostFilter(val ?? "all")}
            >
              <SelectTrigger className="w-[180px] sm:w-[220px] text-xs">
                <SelectValue placeholder="Semua Properti Kos" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">Semua Properti Kos</SelectItem>
                {availableKosts.map((kost) => (
                  <SelectItem key={kost.id} value={kost.id}>
                    {kost.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          )}
        </div>
      </div>

      {/* Table Card */}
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
                Isi Komentar
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Tanggal
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground text-right">
                Aksi
              </TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {paginatedReviews.length === 0 ? (
              <TableRow>
                <TableCell
                  colSpan={6}
                  className="h-32 text-center text-xs text-muted-foreground"
                >
                  Tidak ada ulasan yang sesuai dengan pencarian atau filter.
                </TableCell>
              </TableRow>
            ) : (
              paginatedReviews.map((review) => (
                <TableRow
                  key={review.id}
                  className="hover:bg-muted/50 transition-colors"
                >
                  {/* Reviewer Info */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap">
                    <div className="flex items-center gap-2.5">
                      <div className="size-8 rounded-full bg-muted flex items-center justify-center font-semibold text-xs text-muted-foreground shrink-0 border">
                        {review.userName.slice(0, 2).toUpperCase()}
                      </div>
                      <div className="flex flex-col min-w-0">
                        <span className="font-semibold text-foreground text-xs truncate">
                          {review.userName}
                        </span>
                        <span className="text-muted-foreground text-[11px] truncate flex items-center gap-1">
                          <Mail className="size-3 shrink-0" />
                          {review.userEmail}
                        </span>
                      </div>
                    </div>
                  </TableCell>

                  {/* Kost Name */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap text-xs">
                    <div className="flex items-center gap-1.5 font-medium text-foreground">
                      <Building2 className="size-3.5 text-muted-foreground shrink-0" />
                      <span className="truncate max-w-[180px]">
                        {review.kostName}
                      </span>
                    </div>
                  </TableCell>

                  {/* Rating Breakdown */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap text-xs">
                    <div className="flex flex-col gap-1">
                      <div className="flex items-center gap-1">
                        <Badge
                          variant={
                            review.rating >= 4
                              ? "default"
                              : review.rating === 3
                              ? "outline"
                              : "destructive"
                          }
                          className="gap-1 py-0 px-1.5 text-[11px]"
                        >
                          <Star className="size-3 fill-current" />
                          {review.rating}.0
                        </Badge>
                      </div>
                      <div className="flex items-center gap-2 text-[10px] text-muted-foreground">
                        <span title="Rating Kebersihan" className="flex items-center gap-0.5">
                          <Sparkles className="size-2.5" />
                          {review.cleanlinessRating}/5
                        </span>
                        <span>•</span>
                        <span title="Rating Keamanan" className="flex items-center gap-0.5">
                          <Shield className="size-2.5" />
                          {review.safetyRating}/5
                        </span>
                      </div>
                    </div>
                  </TableCell>

                  {/* Comment Preview */}
                  <TableCell className="px-4 py-3.5 max-w-[260px] text-xs">
                    <div className="flex flex-col gap-1">
                      <p className="line-clamp-2 text-foreground/90 text-xs">
                        {review.comment}
                      </p>
                      {review.images && review.images.length > 0 && (
                        <span className="inline-flex items-center gap-1 text-[10px] text-muted-foreground font-medium">
                          <ImageIcon className="size-3" />
                          {review.images.length} Foto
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
                      <DropdownMenuContent align="end" className="w-48">
                        <DropdownMenuGroup>
                          <DropdownMenuLabel>Aksi Ulasan</DropdownMenuLabel>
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

              {Array.from({ length: totalPages }, (_, i) => i + 1).map((page) => (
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
              ))}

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
                    <Star className="size-3.5 fill-current text-foreground" />
                    {selectedReviewForDetail.rating}.0 / 5
                  </div>
                </div>
                <div className="flex flex-col items-center justify-center p-2.5 rounded-lg border bg-card">
                  <span className="text-[10px] text-muted-foreground mb-1">
                    Kebersihan
                  </span>
                  <div className="flex items-center gap-1 font-bold text-sm text-foreground">
                    <Sparkles className="size-3.5 text-muted-foreground" />
                    {selectedReviewForDetail.cleanlinessRating} / 5
                  </div>
                </div>
                <div className="flex flex-col items-center justify-center p-2.5 rounded-lg border bg-card">
                  <span className="text-[10px] text-muted-foreground mb-1">
                    Keamanan
                  </span>
                  <div className="flex items-center gap-1 font-bold text-sm text-foreground">
                    <Shield className="size-3.5 text-muted-foreground" />
                    {selectedReviewForDetail.safetyRating} / 5
                  </div>
                </div>
              </div>

              {/* Full Comment */}
              <div className="flex flex-col gap-1.5">
                <span className="font-semibold text-foreground">
                  Isi Ulasan & Masukan:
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
                      Foto Lampiran ({selectedReviewForDetail.images.length}):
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
              ? Ulasan yang dihapus tidak dapat dipulihkan kembali.
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>Batal</AlertDialogCancel>
            <AlertDialogAction
              onClick={handleConfirmDelete}
              className="bg-destructive text-destructive-foreground hover:bg-destructive/90"
            >
              Ya, Hapus Ulasan
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}

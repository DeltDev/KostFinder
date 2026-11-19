import { PageSizeSelect } from "@/components/pagination";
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
import {
  manageReviewMessages,
  manageReviewValueMessages,
} from "@/i18n/messages/manage-reviews";
import { getImageUrl } from "@/lib/image";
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
import { useMemo, useState } from "react";
import { useIntl } from "react-intl";
import type { KostReview } from "./types";

export type ManageReviewRatingFilter = "all" | "5" | "4" | "3" | "low";

export interface ManageReviewTableProps {
  reviews: KostReview[];
  searchQuery: string;
  ratingFilter: ManageReviewRatingFilter;
  kostFilter: string;
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  isLoading?: boolean;
  onSearchChange: (value: string) => void;
  onRatingFilterChange: (value: ManageReviewRatingFilter) => void;
  onKostFilterChange: (value: string) => void;
  onPageChange: (page: number) => void;
  onPageSizeChange: (size: number) => void;
  onDeleteReview?: (id: string) => void;
  canModerate?: boolean; // Admin and HR can delete; Kost Owner is read-only
  availableKosts?: { id: string; name: string }[];
  className?: string;
}

interface KostOption {
  value: string;
  label: string;
}

export function ManageReviewTable({
  reviews,
  searchQuery,
  ratingFilter,
  kostFilter,
  pageNumber,
  pageSize,
  totalCount,
  isLoading = false,
  onSearchChange,
  onRatingFilterChange,
  onKostFilterChange,
  onPageChange,
  onPageSizeChange,
  onDeleteReview,
  canModerate = false,
  availableKosts = [],
  className,
}: ManageReviewTableProps) {
  const intl = useIntl();

  const ratingFilterLabels: Record<string, string> = {
    all: intl.formatMessage(manageReviewMessages.allRatings),
    "5": intl.formatMessage(manageReviewMessages.rating5),
    "4": intl.formatMessage(manageReviewMessages.rating4),
    "3": intl.formatMessage(manageReviewMessages.rating3),
    low: intl.formatMessage(manageReviewMessages.ratingLow),
  };

  // Filter Dialog States
  const [isFilterDialogOpen, setIsFilterDialogOpen] = useState(false);
  const [draftRating, setDraftRating] =
    useState<ManageReviewRatingFilter>(ratingFilter);
  const [draftKost, setDraftKost] = useState<string>(kostFilter);

  // Review Detail and Delete States
  const [selectedReviewForDetail, setSelectedReviewForDetail] =
    useState<KostReview | null>(null);
  const [reviewToDelete, setReviewToDelete] = useState<KostReview | null>(null);

  const isFilterActive = ratingFilter !== "all" || kostFilter !== "all";

  const totalPages =
    pageSize > 0 ? Math.max(1, Math.ceil(totalCount / pageSize)) : 1;

  // Available kost options for Combobox in { value, label } shape for Base UI
  const kostOptions: KostOption[] = useMemo(
    () => [
      { value: "all", label: intl.formatMessage(manageReviewMessages.allKosts) },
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
    onRatingFilterChange(draftRating);
    onKostFilterChange(draftKost);
    setIsFilterDialogOpen(false);
  };

  const handleResetFilter = () => {
    setDraftRating("all");
    setDraftKost("all");
    onRatingFilterChange("all");
    onKostFilterChange("all");
    setIsFilterDialogOpen(false);
  };

  const formatDate = (dateString?: string) => {
    if (!dateString) return "—";
    try {
      return new Intl.DateTimeFormat(intl.locale, {
        day: "numeric",
        month: "short",
        year: "numeric",
      }).format(new Date(dateString));
    } catch {
      return dateString;
    }
  };

  const handleConfirmDelete = () => {
    if (!reviewToDelete?.id || !onDeleteReview) return;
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
              onChange={(e) => onSearchChange(e.target.value)}
              placeholder={intl.formatMessage(
                manageReviewMessages.searchPlaceholder,
              )}
            />
            {searchQuery && (
              <InputGroupAddon align="inline-end">
                <InputGroupButton
                  size="icon-xs"
                  onClick={() => onSearchChange("")}
                >
                  <X />
                  <span className="sr-only">
                    {intl.formatMessage(manageReviewMessages.clearSearch)}
                  </span>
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
            title={intl.formatMessage(manageReviewMessages.filterTooltip)}
          >
            <Filter />
            {isFilterActive && (
              <span className="absolute -top-1 -right-1 size-2 rounded-full bg-primary ring-2 ring-background" />
            )}
            <span className="sr-only">
              {intl.formatMessage(manageReviewMessages.filter)}
            </span>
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
              <span>{intl.formatMessage(manageReviewMessages.reset)}</span>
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
                {intl.formatMessage(manageReviewMessages.tableReviewer)}
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                {intl.formatMessage(manageReviewMessages.tableKost)}
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                {intl.formatMessage(manageReviewMessages.tableRating)}
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                {intl.formatMessage(manageReviewMessages.tableComment)}
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                {intl.formatMessage(manageReviewMessages.tableDate)}
              </TableHead>
              <TableHead className="px-4 py-3 text-right text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                {intl.formatMessage(manageReviewMessages.tableActions)}
              </TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {reviews.length === 0 ? (
              <TableRow>
                <TableCell
                  colSpan={6}
                  className="p-8 text-center text-xs text-muted-foreground"
                >
                  {isLoading
                    ? intl.formatMessage(manageReviewMessages.loading)
                    : intl.formatMessage(manageReviewMessages.empty)}
                </TableCell>
              </TableRow>
            ) : (
              reviews.map((review) => (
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
                                star <= (review.rating ?? 0)
                                  ? "fill-foreground text-foreground"
                                  : "text-muted-foreground/25",
                              )}
                            />
                          ))}
                        </div>
                        <span className="text-xs font-semibold text-foreground">
                          {(review.rating ?? 0).toFixed(1)}
                        </span>
                      </div>
                      <div className="flex items-center gap-1.5 text-[11px] text-muted-foreground">
                        <span>
                          {intl.formatMessage(
                            manageReviewValueMessages.ratingCleanliness,
                            { value: review.cleanlinessRating ?? "—" },
                          )}
                        </span>
                        <span className="text-muted-foreground/40">•</span>
                        <span>
                          {intl.formatMessage(
                            manageReviewValueMessages.ratingSafety,
                            { value: review.safetyRating ?? "—" },
                          )}
                        </span>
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
                          {intl.formatMessage(
                            manageReviewValueMessages.photosAttached,
                            { count: review.images.length },
                          )}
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
                        <span className="sr-only">
                          {intl.formatMessage(manageReviewMessages.actionsMenu)}
                        </span>
                      </DropdownMenuTrigger>
                      <DropdownMenuContent align="end" className="w-44">
                        <DropdownMenuGroup>
                          <DropdownMenuLabel>
                            {intl.formatMessage(
                              manageReviewMessages.tableActions,
                            )}
                          </DropdownMenuLabel>
                          <DropdownMenuItem
                            onClick={() => setSelectedReviewForDetail(review)}
                            className="cursor-pointer"
                          >
                            <Eye />
                            <span>
                              {intl.formatMessage(
                                manageReviewMessages.viewDetail,
                              )}
                            </span>
                          </DropdownMenuItem>
                          {canModerate && (
                            <>
                              <DropdownMenuSeparator />
                              <DropdownMenuItem
                                onClick={() => setReviewToDelete(review)}
                                className="cursor-pointer text-destructive focus:text-destructive"
                              >
                                <Trash2 />
                                <span>
                                  {intl.formatMessage(
                                    manageReviewMessages.deleteReview,
                                  )}
                                </span>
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
        <div className="flex flex-wrap items-center gap-x-3 gap-y-2">
          <PageSizeSelect
            label={intl.formatMessage(manageReviewMessages.rowsPerPage)}
            value={pageSize}
            onValueChange={onPageSizeChange}
          />
          <div>
            {intl.formatMessage(manageReviewMessages.paginationShowing)}{" "}
            <span className="font-medium text-foreground">
              {totalCount === 0 ? 0 : (pageNumber - 1) * pageSize + 1}
            </span>
            {" - "}
            <span className="font-medium text-foreground">
              {(pageNumber - 1) * pageSize + reviews.length}
            </span>{" "}
            {intl.formatMessage(manageReviewMessages.paginationOf)}{" "}
            <span className="font-medium text-foreground">{totalCount}</span>{" "}
            {intl.formatMessage(manageReviewMessages.paginationUnit)}
          </div>
        </div>

        {totalPages > 1 && (
          <Pagination className="mx-0 w-auto justify-end">
            <PaginationContent>
              <PaginationItem>
                <PaginationPrevious
                  onClick={(e) => {
                    e.preventDefault();
                    if (pageNumber > 1) onPageChange(pageNumber - 1);
                  }}
                  className={
                    pageNumber === 1
                      ? "pointer-events-none opacity-50"
                      : "cursor-pointer"
                  }
                />
              </PaginationItem>

              {Array.from({ length: totalPages }, (_, i) => i + 1).map(
                (page) => (
                  <PaginationItem key={page}>
                    <PaginationLink
                      isActive={pageNumber === page}
                      onClick={(e) => {
                        e.preventDefault();
                        onPageChange(page);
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
                    if (pageNumber < totalPages) onPageChange(pageNumber + 1);
                  }}
                  className={
                    pageNumber === totalPages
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
            <DialogTitle>
              {intl.formatMessage(manageReviewMessages.filterTitle)}
            </DialogTitle>
            <DialogDescription>
              {intl.formatMessage(manageReviewMessages.filterDescription)}
            </DialogDescription>
          </DialogHeader>

          <FieldGroup>
            {/* Rating Filter */}
            <Field>
              <FieldLabel htmlFor="rating-filter">
                {intl.formatMessage(manageReviewMessages.ratingLabel)}
              </FieldLabel>
              <Select
                items={ratingFilterLabels}
                value={draftRating}
                onValueChange={(val) => {
                  if (val) {
                    setDraftRating(val as ManageReviewRatingFilter);
                  }
                }}
              >
                <SelectTrigger id="rating-filter" className="w-full">
                  <SelectValue
                    placeholder={intl.formatMessage(
                      manageReviewMessages.ratingPlaceholder,
                    )}
                  >
                    {(value: string | null) =>
                      value
                        ? (ratingFilterLabels[value] ?? value)
                        : intl.formatMessage(manageReviewMessages.allRatings)
                    }
                  </SelectValue>
                </SelectTrigger>
                <SelectContent>
                  <SelectGroup>
                    <SelectItem value="all">
                      {intl.formatMessage(manageReviewMessages.allRatings)}
                    </SelectItem>
                    <SelectItem value="5">
                      {intl.formatMessage(manageReviewMessages.rating5)}
                    </SelectItem>
                    <SelectItem value="4">
                      {intl.formatMessage(manageReviewMessages.rating4)}
                    </SelectItem>
                    <SelectItem value="3">
                      {intl.formatMessage(manageReviewMessages.rating3)}
                    </SelectItem>
                    <SelectItem value="low">
                      {intl.formatMessage(manageReviewMessages.ratingLow)}
                    </SelectItem>
                  </SelectGroup>
                </SelectContent>
              </Select>
            </Field>

            {/* Kost Filter via Official Shadcn Base UI Combobox */}
            {availableKosts.length > 0 && (
              <Field>
                <FieldLabel htmlFor="kost-filter">
                  {intl.formatMessage(manageReviewMessages.kostLabel)}
                </FieldLabel>
                <Combobox
                  items={kostOptions}
                  value={selectedDraftKostOption}
                  onValueChange={(item: KostOption | null) => {
                    setDraftKost(item?.value ?? "all");
                  }}
                >
                  <ComboboxInput
                    id="kost-filter"
                    placeholder={intl.formatMessage(
                      manageReviewMessages.kostPlaceholder,
                    )}
                  />
                  <ComboboxContent>
                    <ComboboxEmpty>
                      {intl.formatMessage(manageReviewMessages.kostEmpty)}
                    </ComboboxEmpty>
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
              {intl.formatMessage(manageReviewMessages.reset)}
            </Button>
            <Button onClick={handleApplyFilter}>
              {intl.formatMessage(manageReviewMessages.apply)}
            </Button>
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
            <DialogTitle>
              {intl.formatMessage(manageReviewMessages.detailTitle)}
            </DialogTitle>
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
                    {intl.formatMessage(manageReviewMessages.scoreMain)}
                  </span>
                  <div className="flex items-center gap-1 font-bold text-sm text-foreground">
                    <Star className="size-3.5 fill-current" />
                    {(selectedReviewForDetail.rating ?? 0).toFixed(1)} / 5
                  </div>
                </div>
                <div className="flex flex-col items-center justify-center p-2.5 rounded-lg border bg-card">
                  <span className="text-[10px] text-muted-foreground mb-1">
                    {intl.formatMessage(manageReviewMessages.cleanliness)}
                  </span>
                  <div className="font-bold text-sm text-foreground">
                    {selectedReviewForDetail.cleanlinessRating ?? "—"} / 5
                  </div>
                </div>
                <div className="flex flex-col items-center justify-center p-2.5 rounded-lg border bg-card">
                  <span className="text-[10px] text-muted-foreground mb-1">
                    {intl.formatMessage(manageReviewMessages.safety)}
                  </span>
                  <div className="font-bold text-sm text-foreground">
                    {selectedReviewForDetail.safetyRating ?? "—"} / 5
                  </div>
                </div>
              </div>

              {/* Full Comment */}
              <div className="flex flex-col gap-1.5">
                <span className="font-semibold text-foreground">
                  {intl.formatMessage(manageReviewMessages.commentLabel)}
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
                      {intl.formatMessage(manageReviewValueMessages.photosLabel, {
                        count: selectedReviewForDetail.images.length,
                      })}
                    </span>
                    <div className="grid grid-cols-2 gap-2">
                      {selectedReviewForDetail.images.map((image) => (
                        <figure
                          key={image.id ?? image.imagePath}
                          className="flex flex-col gap-1"
                        >
                          <img
                            src={getImageUrl(image.imagePath)}
                            alt={
                              image.caption ||
                              intl.formatMessage(
                                manageReviewMessages.photoAlt,
                              )
                            }
                            className="h-28 w-full rounded-md object-cover border bg-muted"
                          />
                          {image.caption && (
                            <figcaption className="text-[10px] text-muted-foreground">
                              {image.caption}
                            </figcaption>
                          )}
                        </figure>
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
            <AlertDialogTitle>
              {intl.formatMessage(manageReviewMessages.deleteTitle)}
            </AlertDialogTitle>
            <AlertDialogDescription>
              {intl.formatMessage(
                manageReviewValueMessages.deleteDescription,
                {
                  user: reviewToDelete?.userName ?? "-",
                  kost: reviewToDelete?.kostName ?? "-",
                },
              )}
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>
              {intl.formatMessage(manageReviewMessages.cancel)}
            </AlertDialogCancel>
            <AlertDialogAction
              onClick={handleConfirmDelete}
              className="bg-destructive text-destructive-foreground hover:bg-destructive/90"
            >
              {intl.formatMessage(manageReviewMessages.deleteReview)}
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}

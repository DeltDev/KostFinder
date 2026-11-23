import { TablePagination } from "@/components/pagination";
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
import { formatDistance } from "@/lib/format";
import { getImageUrl } from "@/lib/image";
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
import { commonMessages } from "@/i18n/messages";
import { hrMessages, hrValueMessages } from "@/i18n/messages/hr";
import { publicKostValueMessages } from "@/i18n/messages/public-kosts";
import {
  Building2,
  Compass,
  Filter,
  MapPin,
  MoreVertical,
  User,
  Search,
  Sparkles,
  X,
  XCircle,
} from "lucide-react";
import { useState } from "react";
import { FormattedMessage, useIntl } from "react-intl";
import type { HrKostListing } from "./types";

export type HrRecommendationStatusFilter = "all" | "recommended" | "regular";

export interface HrRecommendationTableProps {
  listings: HrKostListing[];
  searchQuery: string;
  statusFilter: HrRecommendationStatusFilter;
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  onSearchChange: (value: string) => void;
  onStatusFilterChange: (value: HrRecommendationStatusFilter) => void;
  onPageChange: (page: number) => void;
  onPageSizeChange: (size: number) => void;
  onToggleRecommend: (id: string) => void;
  className?: string;
}

export function HrRecommendationTable({
  listings,
  searchQuery,
  statusFilter,
  pageNumber,
  pageSize,
  totalCount,
  onSearchChange,
  onStatusFilterChange,
  onPageChange,
  onPageSizeChange,
  onToggleRecommend,
  className,
}: HrRecommendationTableProps) {
  const intl = useIntl();

  // Confirmation Alert Dialog State
  const [kostToConfirm, setKostToConfirm] = useState<HrKostListing | null>(null);

  const formatPrice = (price: number) => {
    return intl.formatNumber(price, {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    });
  };

  const handleConfirmToggle = () => {
    if (!kostToConfirm) return;
    onToggleRecommend(kostToConfirm.id);
    setKostToConfirm(null);
  };

  const range = (
    <FormattedMessage
      {...hrValueMessages.tablePaginationRange}
      values={{
        start: totalCount === 0 ? 0 : (pageNumber - 1) * pageSize + 1,
        end: Math.min(pageNumber * pageSize, totalCount),
        total: totalCount,
        strong: (chunks) => (
          <span className="font-medium text-foreground">{chunks}</span>
        ),
      }}
    />
  );

  return (
    <div className={`flex flex-col gap-4 ${className ?? ""}`}>
      {/* Search & Filter Toolbar */}
      <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-3">
        <div className="flex items-center gap-2">
          <InputGroup className="w-full sm:w-80">
            <InputGroupAddon align="inline-start">
              <Search />
            </InputGroupAddon>
            <InputGroupInput
              value={searchQuery}
              onChange={(e) => onSearchChange(e.target.value)}
              placeholder={intl.formatMessage(hrMessages.tableSearchPlaceholder)}
            />
            {searchQuery && (
              <InputGroupAddon align="inline-end">
                <InputGroupButton
                  size="icon-xs"
                  onClick={() => onSearchChange("")}
                >
                  <X />
                  <span className="sr-only">
                    {intl.formatMessage(hrMessages.tableClearSearch)}
                  </span>
                </InputGroupButton>
              </InputGroupAddon>
            )}
          </InputGroup>

          {/* Status Filter as Icon Button */}
          <DropdownMenu>
            <DropdownMenuTrigger
              render={
                <Button
                  variant={statusFilter !== "all" ? "default" : "outline"}
                  size="icon"
                  className="shrink-0"
                />
              }
            >
              <Filter />
              <span className="sr-only">
                {intl.formatMessage(hrMessages.tableFilter)}
              </span>
            </DropdownMenuTrigger>
            <DropdownMenuContent align="start" className="w-48">
              <DropdownMenuGroup>
                <DropdownMenuLabel>
                  {intl.formatMessage(hrMessages.tableFilterTitle)}
                </DropdownMenuLabel>
                <DropdownMenuRadioGroup
                  value={statusFilter}
                  onValueChange={(v) =>
                    onStatusFilterChange(v as HrRecommendationStatusFilter)
                  }
                >
                  <DropdownMenuRadioItem value="all">
                    {intl.formatMessage(hrMessages.tableFilterAll)}
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="recommended">
                    {intl.formatMessage(hrMessages.statusRecommended)}
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="regular">
                    {intl.formatMessage(hrMessages.statusRegular)}
                  </DropdownMenuRadioItem>
                </DropdownMenuRadioGroup>
              </DropdownMenuGroup>
              {statusFilter !== "all" && (
                <>
                  <DropdownMenuSeparator />
                  <DropdownMenuItem
                    onClick={() => onStatusFilterChange("all")}
                    className="cursor-pointer justify-center text-xs text-muted-foreground"
                  >
                    {intl.formatMessage(hrMessages.tableResetFilter)}
                  </DropdownMenuItem>
                </>
              )}
            </DropdownMenuContent>
          </DropdownMenu>
        </div>
      </div>

      {/* Table Card */}
      <Card className="p-0 gap-0 overflow-hidden">
        <Table>
          <TableHeader>
            <TableRow className="bg-muted/40 hover:bg-muted/40">
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                {intl.formatMessage(hrMessages.tableColumnProperty)}
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                {intl.formatMessage(hrMessages.tableColumnDistance)}
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                {intl.formatMessage(hrMessages.tableColumnPrice)}
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                {intl.formatMessage(hrMessages.tableColumnContact)}
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                {intl.formatMessage(hrMessages.tableColumnStatus)}
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground text-right">
                {intl.formatMessage(hrMessages.tableColumnActions)}
              </TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {listings.length === 0 ? (
              <TableRow>
                <TableCell
                  colSpan={6}
                  className="h-32 text-center text-xs text-muted-foreground"
                >
                  {intl.formatMessage(hrMessages.tableEmpty)}
                </TableCell>
              </TableRow>
            ) : (
              listings.map((kost) => (
                <TableRow
                  key={kost.id}
                  className="hover:bg-muted/50 transition-colors"
                >
                  {/* Property Info */}
                  <TableCell className="px-4 py-3.5">
                    <div className="flex items-center gap-3">
                      <div className="size-10 rounded-lg shrink-0 bg-muted flex items-center justify-center text-muted-foreground">
                        {kost.primaryImage ? (
                          <img
                            src={getImageUrl(kost.primaryImage)}
                            alt={kost.name}
                            className="size-full rounded-lg object-cover"
                            loading="lazy"
                          />
                        ) : (
                          <Building2 className="size-5 opacity-30" />
                        )}
                      </div>
                      <div className="flex flex-col min-w-0 max-w-xs">
                        <span className="font-semibold text-foreground text-sm truncate">
                          {kost.name}
                        </span>
                        <div className="flex items-center gap-1.5 mt-0.5 min-w-0">
                          <Badge
                            variant="outline"
                            className="text-[10px] py-0 px-1 shrink-0"
                          >
                            {kost.type}
                          </Badge>
                          <span className="text-muted-foreground text-[11px] truncate min-w-0">
                            {kost.address}
                          </span>
                        </div>
                      </div>
                    </div>
                  </TableCell>

                  {/* Distance */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap text-xs">
                    <div className="flex flex-col gap-0.5">
                      <span className="font-medium text-foreground flex items-center gap-1">
                        <Compass className="size-3 text-muted-foreground" />
                        {kost.distanceMeters != null
                          ? formatDistance(kost.distanceMeters)
                          : "—"}
                      </span>
                      <span className="text-muted-foreground text-[11px] flex items-center gap-1 min-w-0">
                        <MapPin className="size-3 text-muted-foreground shrink-0" />
                        <span
                          className="truncate"
                          title={kost.officeName || undefined}
                        >
                          {kost.officeName || "—"}
                        </span>
                      </span>
                    </div>
                  </TableCell>

                  {/* Price & Room */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap text-xs">
                    <div className="flex flex-col">
                      <span className="font-bold text-foreground">
                        {formatPrice(kost.basePriceMonthly)}
                      </span>
                      <span className="text-[11px] text-muted-foreground">
                        {intl.formatMessage(
                          publicKostValueMessages.commonRoomsAvailable,
                          { count: kost.availableRooms }
                        )}
                      </span>
                    </div>
                  </TableCell>

                  {/* Contact */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap text-xs">
                    <div className="flex items-center gap-1 text-foreground">
                      <User className="size-3 text-muted-foreground" />
                      <span>{kost.ownerName ?? "—"}</span>
                    </div>
                  </TableCell>

                  {/* Status Badge */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap text-xs">
                    {kost.isRecommended ? (
                      <Badge variant="default" className="gap-1 text-[11px]">
                        <Sparkles className="size-3" />
                        {intl.formatMessage(hrMessages.statusRecommended)}
                      </Badge>
                    ) : (
                      <Badge variant="outline" className="text-muted-foreground text-[11px]">
                        {intl.formatMessage(hrMessages.statusRegular)}
                      </Badge>
                    )}
                  </TableCell>

                  {/* Action Dropdown Menu */}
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
                          {intl.formatMessage(hrMessages.tableActionMenu)}
                        </span>
                      </DropdownMenuTrigger>
                      <DropdownMenuContent align="end" className="w-52">
                        <DropdownMenuGroup>
                          <DropdownMenuLabel>
                            {intl.formatMessage(hrMessages.tableActionTitle)}
                          </DropdownMenuLabel>
                          {kost.isRecommended ? (
                            <DropdownMenuItem
                              onClick={() => setKostToConfirm(kost)}
                              className="cursor-pointer text-destructive focus:text-destructive"
                            >
                              <XCircle />
                              <span>
                                {intl.formatMessage(
                                  hrMessages.actionUnrecommend
                                )}
                              </span>
                            </DropdownMenuItem>
                          ) : (
                            <DropdownMenuItem
                              onClick={() => setKostToConfirm(kost)}
                              className="cursor-pointer"
                            >
                              <Sparkles />
                              <span>
                                {intl.formatMessage(
                                  hrMessages.actionMarkRecommended
                                )}
                              </span>
                            </DropdownMenuItem>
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
      <TablePagination
        pageNumber={pageNumber}
        pageSize={pageSize}
        totalCount={totalCount}
        onPageChange={onPageChange}
        onPageSizeChange={onPageSizeChange}
        rowsPerPageLabel={intl.formatMessage(hrMessages.tableRowsPerPage)}
        range={range}
        previousText={intl.formatMessage(hrMessages.tablePaginationPrevious)}
        nextText={intl.formatMessage(hrMessages.tablePaginationNext)}
      />

      {/* Confirmation Alert Dialog */}
      <AlertDialog
        open={!!kostToConfirm}
        onOpenChange={(open) => !open && setKostToConfirm(null)}
      >
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>
              {intl.formatMessage(
                kostToConfirm?.isRecommended
                  ? hrMessages.dialogUnrecommendTitle
                  : hrMessages.dialogRecommendTitle
              )}
            </AlertDialogTitle>
            <AlertDialogDescription>
              {intl.formatMessage(
                kostToConfirm?.isRecommended
                  ? hrValueMessages.dialogUnrecommendDescription
                  : hrValueMessages.dialogRecommendDescription,
                { name: kostToConfirm?.name ?? "" }
              )}
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>
              {intl.formatMessage(commonMessages.cancel)}
            </AlertDialogCancel>
            <AlertDialogAction onClick={handleConfirmToggle}>
              {intl.formatMessage(
                kostToConfirm?.isRecommended
                  ? hrMessages.actionUnrecommend
                  : hrMessages.actionRecommend
              )}
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}

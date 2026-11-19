import { PageSizeSelect } from "@/components/pagination";
import { Button } from "@/components/ui/button";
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
  PaginationEllipsis,
  PaginationItem,
  PaginationLink,
  PaginationNext,
  PaginationPrevious,
} from "@/components/ui/pagination";
import { manageKostMessages } from "@/i18n/messages/manage-kosts";
import { getRouteApi } from "@tanstack/react-router";
import { Filter, LayoutGrid, LayoutList, Search, X } from "lucide-react";
import { useEffect, useState } from "react";
import { useIntl } from "react-intl";
import { ManageKostGridView } from "./manage-kost-grid-view";
import { ManageKostTableView } from "./manage-kost-table-view";
import type { ManagedKost, ManageListingStatus } from "./types";

const routeApi = getRouteApi("/_authenticated/_manage/manage/kosts/");

const getVisiblePages = (
  current: number,
  total: number,
): (number | "ellipsis")[] => {
  if (total <= 7) {
    return Array.from({ length: total }, (_, i) => i + 1);
  }
  if (current <= 4) {
    return [1, 2, 3, 4, 5, "ellipsis", total];
  }
  if (current >= total - 3) {
    return [1, "ellipsis", total - 4, total - 3, total - 2, total - 1, total];
  }
  return [1, "ellipsis", current - 1, current, current + 1, "ellipsis", total];
};

export interface ManageKostListProps {
  kosts: ManagedKost[];
  totalCount?: number;
  totalPages?: number;
  canAssignOwner?: boolean;
  onAssignOwner?: (kost: ManagedKost) => void;
  onToggleStatus?: (id: string, currentStatus?: ManageListingStatus) => void;
  onDeleteKost?: (kost: ManagedKost) => void;
  canDeleteKost?: (kost: ManagedKost) => boolean;
  isLoading?: boolean;
  className?: string;
}

export function ManageKostList({
  kosts,
  totalCount,
  totalPages,
  canAssignOwner = false,
  onAssignOwner,
  onToggleStatus,
  onDeleteKost,
  canDeleteKost,
  isLoading = false,
  className,
}: ManageKostListProps) {
  const intl = useIntl();
  const search = routeApi.useSearch();
  const navigate = routeApi.useNavigate();

  const activeSearch = search.search ?? "";
  const statusFilter = search.status ?? "All";
  const typeFilter = search.type ?? "All";
  const assignmentFilter = search.assigned ?? "All";
  const currentPage = search.page ?? 1;
  const pageSize = search.pageSize ?? 10;

  const [searchInput, setSearchInput] = useState(activeSearch);
  const viewMode: "table" | "grid" = search.view ?? "table";

  const handleViewModeChange = (mode: "table" | "grid") => {
    navigate({
      search: (prev) => ({
        ...prev,
        view: mode === "table" ? undefined : mode,
      }),
      replace: true,
    });
  };

  // Synchronize local search input when URL search param changes
  useEffect(() => {
    setSearchInput(activeSearch);
  }, [activeSearch]);

  // Debounced search param updater
  useEffect(() => {
    const handler = setTimeout(() => {
      const trimmed = searchInput.trim();
      if (trimmed !== activeSearch) {
        navigate({
          search: (prev) => ({
            ...prev,
            search: trimmed || undefined,
            page: undefined,
          }),
          replace: true,
        });
      }
    }, 350);

    return () => clearTimeout(handler);
  }, [searchInput, activeSearch, navigate]);

  const handleClearSearch = () => {
    setSearchInput("");
    navigate({
      search: (prev) => ({
        ...prev,
        search: undefined,
        page: undefined,
      }),
      replace: true,
    });
  };

  const isFilterActive =
    activeSearch !== "" ||
    statusFilter !== "All" ||
    typeFilter !== "All" ||
    (canAssignOwner && assignmentFilter !== "All");

  const handleResetFilter = () => {
    setSearchInput("");
    navigate({
      search: (prev) => ({
        ...prev,
        search: undefined,
        status: undefined,
        type: undefined,
        assigned: undefined,
        page: undefined,
      }),
      replace: true,
    });
  };

  const handleStatusFilterChange = (val: string) => {
    const nextStatus = val as ManageListingStatus | "All";
    navigate({
      search: (prev) => ({
        ...prev,
        status: nextStatus === "All" ? undefined : nextStatus,
        page: undefined,
      }),
      replace: true,
    });
  };

  const handleTypeFilterChange = (val: string) => {
    const nextType = val as "Male" | "Female" | "Mixed" | "All";
    navigate({
      search: (prev) => ({
        ...prev,
        type: nextType === "All" ? undefined : nextType,
        page: undefined,
      }),
      replace: true,
    });
  };

  const handleAssignmentFilterChange = (val: string) => {
    const nextAssignment = val as "All" | "Assigned" | "Unassigned";
    navigate({
      search: (prev) => ({
        ...prev,
        assigned: nextAssignment === "All" ? undefined : nextAssignment,
        page: undefined,
      }),
      replace: true,
    });
  };

  const handlePageChange = (newPage: number) => {
    navigate({
      search: (prev) => ({
        ...prev,
        page: newPage === 1 ? undefined : newPage,
      }),
    });
  };

  const handlePageSizeChange = (newPageSize: number) => {
    navigate({
      search: (prev) => ({
        ...prev,
        pageSize: newPageSize === 10 ? undefined : newPageSize,
        page: undefined,
      }),
    });
  };

  const resolvedTotalCount = totalCount ?? kosts.length;
  const resolvedTotalPages = Math.max(
    1,
    totalPages ?? Math.ceil(resolvedTotalCount / pageSize),
  );
  const safeCurrentPage = Math.min(
    Math.max(1, currentPage),
    resolvedTotalPages,
  );

  return (
    <div className={`flex flex-col gap-4 ${className ?? ""}`}>
      {/* Search, Filter & View Mode Toolbar (Outside Card) */}
      <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-3">
        <div className="flex items-center gap-2 flex-wrap">
          {/* Search Input */}
          <InputGroup className="w-full sm:w-80">
            <InputGroupAddon align="inline-start">
              <Search />
            </InputGroupAddon>
            <InputGroupInput
              value={searchInput}
              onChange={(e) => setSearchInput(e.target.value)}
              placeholder={intl.formatMessage(
                manageKostMessages.listSearchPlaceholder,
              )}
            />
            {searchInput && (
              <InputGroupAddon align="inline-end">
                <InputGroupButton
                  size="icon-xs"
                  onClick={handleClearSearch}
                >
                  <X />
                  <span className="sr-only">
                    {intl.formatMessage(manageKostMessages.listClearSearch)}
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
                  className="shrink-0 relative"
                  title={intl.formatMessage(manageKostMessages.listFilterTitle)}
                />
              }
            >
              <Filter />
              {isFilterActive && (
                <span className="absolute -top-1 -right-1 size-2 rounded-full bg-primary ring-2 ring-background" />
              )}
              <span className="sr-only">
                {intl.formatMessage(manageKostMessages.listFilter)}
              </span>
            </DropdownMenuTrigger>
            <DropdownMenuContent align="start" className="w-52">
              <DropdownMenuGroup>
                <DropdownMenuLabel>
                  {intl.formatMessage(manageKostMessages.listStatusLabel)}
                </DropdownMenuLabel>
                <DropdownMenuRadioGroup
                  value={statusFilter}
                  onValueChange={handleStatusFilterChange}
                >
                  <DropdownMenuRadioItem value="All">
                    {intl.formatMessage(manageKostMessages.listAllStatuses)}
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Public">
                    {intl.formatMessage(manageKostMessages.statusPublic)}
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Private">
                    {intl.formatMessage(manageKostMessages.statusPrivate)}
                  </DropdownMenuRadioItem>
                </DropdownMenuRadioGroup>
              </DropdownMenuGroup>

              <DropdownMenuSeparator />

              <DropdownMenuGroup>
                <DropdownMenuLabel>
                  {intl.formatMessage(manageKostMessages.listTypeLabel)}
                </DropdownMenuLabel>
                <DropdownMenuRadioGroup
                  value={typeFilter}
                  onValueChange={handleTypeFilterChange}
                >
                  <DropdownMenuRadioItem value="All">
                    {intl.formatMessage(manageKostMessages.listAllTypes)}
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Male">
                    {intl.formatMessage(manageKostMessages.kostTypeMale)}
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Female">
                    {intl.formatMessage(manageKostMessages.kostTypeFemale)}
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Mixed">
                    {intl.formatMessage(manageKostMessages.kostTypeMixed)}
                  </DropdownMenuRadioItem>
                </DropdownMenuRadioGroup>
              </DropdownMenuGroup>

              {canAssignOwner && (
                <>
                  <DropdownMenuSeparator />
                  <DropdownMenuGroup>
                    <DropdownMenuLabel>
                      {intl.formatMessage(
                        manageKostMessages.listOwnershipLabel,
                      )}
                    </DropdownMenuLabel>
                    <DropdownMenuRadioGroup
                      value={assignmentFilter}
                      onValueChange={handleAssignmentFilterChange}
                    >
                      <DropdownMenuRadioItem value="All">
                        {intl.formatMessage(
                          manageKostMessages.listAllProperties,
                        )}
                      </DropdownMenuRadioItem>
                      <DropdownMenuRadioItem value="Assigned">
                        {intl.formatMessage(manageKostMessages.listAssigned)}
                      </DropdownMenuRadioItem>
                      <DropdownMenuRadioItem value="Unassigned">
                        {intl.formatMessage(manageKostMessages.notAssigned)}
                      </DropdownMenuRadioItem>
                    </DropdownMenuRadioGroup>
                  </DropdownMenuGroup>
                </>
              )}

              {isFilterActive && (
                <>
                  <DropdownMenuSeparator />
                  <DropdownMenuItem
                    onClick={handleResetFilter}
                    className="cursor-pointer justify-center text-xs text-muted-foreground"
                  >
                    {intl.formatMessage(manageKostMessages.listResetFilter)}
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
              className="text-xs text-muted-foreground h-9 px-2.5 gap-1 hover:text-foreground"
            >
              <X className="size-3.5" />
              <span>{intl.formatMessage(manageKostMessages.listReset)}</span>
            </Button>
          )}
        </div>

        {/* View Mode Switcher (Table vs Grid) */}
        <div className="flex items-center gap-1.5 self-end sm:self-auto">
          <div className="flex items-center rounded-lg border bg-muted/40 p-0.5">
            <Button
              variant={viewMode === "table" ? "secondary" : "ghost"}
              size="icon"
              className="size-7 rounded-md"
              onClick={() => handleViewModeChange("table")}
              title={intl.formatMessage(manageKostMessages.listTableView)}
            >
              <LayoutList className="size-3.5" />
              <span className="sr-only">
                {intl.formatMessage(manageKostMessages.listTableView)}
              </span>
            </Button>
            <Button
              variant={viewMode === "grid" ? "secondary" : "ghost"}
              size="icon"
              className="size-7 rounded-md"
              onClick={() => handleViewModeChange("grid")}
              title={intl.formatMessage(manageKostMessages.listGridView)}
            >
              <LayoutGrid className="size-3.5" />
              <span className="sr-only">
                {intl.formatMessage(manageKostMessages.listGridView)}
              </span>
            </Button>
          </div>
        </div>
      </div>

      {/* Main Content: Table or Grid */}
      {viewMode === "table" ? (
        <ManageKostTableView
          kosts={kosts}
          isLoading={isLoading}
          canAssignOwner={canAssignOwner}
          onAssignOwner={onAssignOwner}
          onToggleStatus={onToggleStatus}
          onDeleteKost={onDeleteKost}
          canDeleteKost={canDeleteKost}
        />
      ) : (
        <ManageKostGridView
          kosts={kosts}
          isLoading={isLoading}
          canAssignOwner={canAssignOwner}
          onAssignOwner={onAssignOwner}
          onToggleStatus={onToggleStatus}
          onDeleteKost={onDeleteKost}
          canDeleteKost={canDeleteKost}
        />
      )}

      {/* Pagination (Below Card / Grid) */}
      <div className="flex flex-col sm:flex-row items-center justify-between gap-3 text-xs text-muted-foreground px-1">
        <div className="flex flex-wrap items-center gap-x-3 gap-y-2">
          <PageSizeSelect
            label={intl.formatMessage(manageKostMessages.rowsPerPage)}
            value={pageSize}
            onValueChange={handlePageSizeChange}
          />
          <div>
            {intl.formatMessage(manageKostMessages.paginationShowing)}{" "}
            <span className="font-medium text-foreground">
              {resolvedTotalCount === 0
                ? 0
                : (safeCurrentPage - 1) * pageSize + 1}
            </span>
            {" - "}
            <span className="font-medium text-foreground">
              {Math.min(safeCurrentPage * pageSize, resolvedTotalCount)}
            </span>{" "}
            {intl.formatMessage(manageKostMessages.paginationOf)}{" "}
            <span className="font-medium text-foreground">
              {resolvedTotalCount}
            </span>{" "}
            {intl.formatMessage(manageKostMessages.paginationProperties)}
          </div>
        </div>

        {resolvedTotalPages > 1 && (
          <Pagination className="mx-0 w-auto justify-end">
            <PaginationContent>
              <PaginationItem>
                <PaginationPrevious
                  onClick={(e) => {
                    e.preventDefault();
                    if (safeCurrentPage > 1)
                      handlePageChange(safeCurrentPage - 1);
                  }}
                  className={
                    safeCurrentPage === 1
                      ? "pointer-events-none opacity-50"
                      : "cursor-pointer"
                  }
                />
              </PaginationItem>

              {getVisiblePages(safeCurrentPage, resolvedTotalPages).map(
                (p, idx) =>
                  p === "ellipsis" ? (
                    <PaginationItem key={`ellipsis-${idx}`}>
                      <PaginationEllipsis />
                    </PaginationItem>
                  ) : (
                    <PaginationItem key={p}>
                      <PaginationLink
                        isActive={safeCurrentPage === p}
                        onClick={(e) => {
                          e.preventDefault();
                          handlePageChange(p);
                        }}
                        className="cursor-pointer"
                      >
                        {p}
                      </PaginationLink>
                    </PaginationItem>
                  ),
              )}

              <PaginationItem>
                <PaginationNext
                  onClick={(e) => {
                    e.preventDefault();
                    if (safeCurrentPage < resolvedTotalPages)
                      handlePageChange(safeCurrentPage + 1);
                  }}
                  className={
                    safeCurrentPage === resolvedTotalPages
                      ? "pointer-events-none opacity-50"
                      : "cursor-pointer"
                  }
                />
              </PaginationItem>
            </PaginationContent>
          </Pagination>
        )}
      </div>
    </div>
  );
}

import type { OfficeResponseDto } from "@/api/types.gen";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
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
import { Skeleton } from "@/components/ui/skeleton";
import { adminMessages } from "@/i18n/messages/admin";
import { cn } from "@/lib/utils";
import { useNavigate, useSearch } from "@tanstack/react-router";
import {
  Edit2,
  ExternalLink,
  Filter,
  MapPin,
  MoreVertical,
  Plus,
  Search,
  Trash2,
  X,
} from "lucide-react";
import { useEffect, useState } from "react";
import { useIntl } from "react-intl";

type StatusFilter = "all" | "active" | "inactive";

export interface OfficeListProps {
  offices: OfficeResponseDto[];
  isLoading?: boolean;
  onClickCreateOffice?: () => void;
  onClickEditOffice?: (office: OfficeResponseDto) => void;
  onClickDeleteOffice?: (office: OfficeResponseDto) => void;
  className?: string;
}

export function OfficeList({
  offices,
  isLoading,
  onClickCreateOffice,
  onClickEditOffice,
  onClickDeleteOffice,
  className,
}: OfficeListProps) {
  const intl = useIntl();
  const search = useSearch({ from: "/_authenticated/_admin/admin/office/" });
  const navigate = useNavigate({ from: "/admin/office/" });

  const statusFilter: StatusFilter = search.status ?? "all";
  const activeSearch = search.search ?? "";

  const [searchInput, setSearchInput] = useState(activeSearch);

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
          }),
          replace: true,
        });
      }
    }, 350);

    return () => clearTimeout(handler);
  }, [searchInput, activeSearch, navigate]);

  const handleStatusFilterChange = (val: string) => {
    const nextStatus = val as StatusFilter;
    navigate({
      search: (prev) => ({
        ...prev,
        status: nextStatus === "all" ? undefined : nextStatus,
      }),
      replace: true,
    });
  };

  const handleResetFilters = () => {
    setSearchInput("");
    navigate({
      search: (prev) => ({
        ...prev,
        search: undefined,
        status: undefined,
      }),
      replace: true,
    });
  };

  const handleClearSearch = () => {
    setSearchInput("");
    navigate({
      search: (prev) => ({
        ...prev,
        search: undefined,
      }),
      replace: true,
    });
  };

  const isFilterActive = statusFilter !== "all" || !!activeSearch;

  return (
    <div className={cn("flex flex-col gap-4", className)}>
      {/* Search, Filter & Actions Toolbar */}
      <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-3">
        <div className="flex items-center gap-2">
          {/* Search */}
          <InputGroup className="w-full sm:w-80">
            <InputGroupAddon align="inline-start">
              <Search />
            </InputGroupAddon>
            <InputGroupInput
              value={searchInput}
              onChange={(e) => setSearchInput(e.target.value)}
              placeholder={intl.formatMessage(
                adminMessages.officesSearchPlaceholder,
              )}
              aria-label={intl.formatMessage(adminMessages.officesSearchAria)}
            />
            {searchInput && (
              <InputGroupAddon align="inline-end">
                <InputGroupButton size="icon-xs" onClick={handleClearSearch}>
                  <X />
                  <span className="sr-only">
                    {intl.formatMessage(adminMessages.clearSearch)}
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
                  className="shrink-0"
                />
              }
            >
              <Filter />
              <span className="sr-only">
                {intl.formatMessage(adminMessages.filter)}
              </span>
            </DropdownMenuTrigger>
            <DropdownMenuContent align="start" className="w-48">
              <DropdownMenuGroup>
                <DropdownMenuLabel>
                  {intl.formatMessage(adminMessages.officesFilterLabel)}
                </DropdownMenuLabel>
                <DropdownMenuRadioGroup
                  value={statusFilter}
                  onValueChange={handleStatusFilterChange}
                >
                  <DropdownMenuRadioItem value="all">
                    {intl.formatMessage(adminMessages.officesFilterAll)}
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="active">
                    {intl.formatMessage(adminMessages.officesStatusActive)}
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="inactive">
                    {intl.formatMessage(adminMessages.officesStatusInactive)}
                  </DropdownMenuRadioItem>
                </DropdownMenuRadioGroup>
              </DropdownMenuGroup>

              {isFilterActive && (
                <>
                  <DropdownMenuSeparator />
                  <DropdownMenuItem
                    onClick={handleResetFilters}
                    className="cursor-pointer justify-center text-xs text-muted-foreground"
                  >
                    {intl.formatMessage(adminMessages.resetFilter)}
                  </DropdownMenuItem>
                </>
              )}
            </DropdownMenuContent>
          </DropdownMenu>
        </div>

        {/* Create Branch Button */}
        <Button onClick={onClickCreateOffice}>
          <Plus data-icon="inline-start" />
          <span>{intl.formatMessage(adminMessages.officesAddButton)}</span>
        </Button>
      </div>

      {/* Loading Skeletons */}
      {isLoading ? (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {Array.from({ length: 3 }).map((_, idx) => (
            <Card key={idx} className="justify-between">
              <CardHeader>
                <div className="flex items-center justify-between gap-2">
                  <Skeleton className="h-5 w-20" />
                  <Skeleton className="h-5 w-14" />
                </div>
                <Skeleton className="h-6 w-3/4 mt-1" />
                <Skeleton className="h-8 w-full mt-1" />
              </CardHeader>
              <CardContent className="flex flex-col gap-2">
                <div className="flex flex-col gap-2 border-t pt-3">
                  <Skeleton className="h-4 w-full" />
                  <Skeleton className="h-4 w-full" />
                  <Skeleton className="h-4 w-full" />
                </div>
              </CardContent>
              <CardFooter className="justify-between">
                <Skeleton className="h-7 w-20" />
                <Skeleton className="size-8 rounded-lg" />
              </CardFooter>
            </Card>
          ))}
        </div>
      ) : offices.length === 0 ? (
        <Card className="p-12 text-center text-xs text-muted-foreground">
          {isFilterActive
            ? intl.formatMessage(adminMessages.officesEmptyFiltered)
            : intl.formatMessage(adminMessages.officesEmpty)}
        </Card>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {offices.map((office) => {
            const name =
              office.name || intl.formatMessage(adminMessages.officesUnnamed);
            const city = office.city || "-";
            const address = office.address || "-";
            const latitude = office.latitude ?? 0;
            const longitude = office.longitude ?? 0;
            const isActive = Boolean(office.isActive);

            return (
              <Card key={office.id ?? name} className="justify-between">
                <CardHeader>
                  <div className="flex items-center justify-between gap-2">
                    <Badge variant="outline">{city}</Badge>
                    <Badge variant={isActive ? "default" : "secondary"}>
                      {isActive
                        ? intl.formatMessage(adminMessages.officesStatusActive)
                        : intl.formatMessage(
                            adminMessages.officesStatusInactive,
                          )}
                    </Badge>
                  </div>
                  <CardTitle className="pt-1">{name}</CardTitle>
                  <CardDescription className="flex items-start gap-1.5 pt-1">
                    <MapPin className="size-3.5 shrink-0 mt-0.5 text-foreground/70" />
                    <span className="line-clamp-2">{address}</span>
                  </CardDescription>
                </CardHeader>

                <CardContent className="flex flex-col gap-2 text-xs">
                  <div className="flex flex-col gap-1.5 border-t pt-3 text-muted-foreground">
                    <div className="flex items-center justify-between gap-2">
                      <span>{intl.formatMessage(adminMessages.officesCardCity)}</span>
                      <span className="font-medium text-foreground truncate">
                        {city}
                      </span>
                    </div>

                    <div className="flex items-center justify-between gap-2">
                      <span>
                        {intl.formatMessage(adminMessages.officesCardCoordinates)}
                      </span>
                      <span className="font-mono text-[11px] text-foreground">
                        {latitude.toFixed(4)}, {longitude.toFixed(4)}
                      </span>
                    </div>

                    <div className="flex items-center justify-between gap-2">
                      <span>
                        {intl.formatMessage(adminMessages.officesCardStatus)}
                      </span>
                      <span className="font-medium text-foreground">
                        {isActive
                          ? intl.formatMessage(
                              adminMessages.officesCardOperating,
                            )
                          : intl.formatMessage(
                              adminMessages.officesCardNotOperating,
                            )}
                      </span>
                    </div>
                  </div>
                </CardContent>

                <CardFooter className="justify-between">
                  <Button
                    variant="outline"
                    size="sm"
                    render={
                      <a
                        href={`https://www.google.com/maps/search/?api=1&query=${latitude},${longitude}`}
                        target="_blank"
                        rel="noreferrer"
                      />
                    }
                  >
                    <ExternalLink data-icon="inline-start" />
                    <span>
                      {intl.formatMessage(adminMessages.officesCardMaps)}
                    </span>
                  </Button>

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
                        {intl.formatMessage(adminMessages.actionsMenu)}
                      </span>
                    </DropdownMenuTrigger>
                    <DropdownMenuContent align="end" className="w-44">
                      <DropdownMenuGroup>
                        <DropdownMenuLabel>
                          {intl.formatMessage(adminMessages.officesActionsLabel)}
                        </DropdownMenuLabel>
                        <DropdownMenuItem
                          onClick={() => onClickEditOffice?.(office)}
                        >
                          <Edit2 />
                          <span>
                            {intl.formatMessage(
                              adminMessages.officesActionsEdit,
                            )}
                          </span>
                        </DropdownMenuItem>
                        <DropdownMenuSeparator />
                        <DropdownMenuItem
                          variant="destructive"
                          onClick={() => onClickDeleteOffice?.(office)}
                        >
                          <Trash2 />
                          <span>
                            {intl.formatMessage(
                              adminMessages.officesActionsDelete,
                            )}
                          </span>
                        </DropdownMenuItem>
                      </DropdownMenuGroup>
                    </DropdownMenuContent>
                  </DropdownMenu>
                </CardFooter>
              </Card>
            );
          })}
        </div>
      )}
    </div>
  );
}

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
import { Field, FieldLabel } from "@/components/ui/field";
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
import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { Skeleton } from "@/components/ui/skeleton";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import type { UserResponseDto, UserRole } from "@/api/types.gen";
import { toast } from "@/components/ui/toast";
import { getRouteApi } from "@tanstack/react-router";
import {
  Edit2,
  Filter,
  MoreVertical,
  Plus,
  Search,
  Shield,
  X,
} from "lucide-react";
import { useEffect, useState } from "react";
import { CreateUserDialog } from "./create-user-dialog";
import { EditUserDialog } from "./edit-user-dialog";

const routeApi = getRouteApi("/_authenticated/_admin/admin/users/");

const ROLE_FILTER_LABELS: Record<string, string> = {
  All: "Semua Role",
  User: "User",
  KostOwner: "Kost Owner",
  HumanResources: "HR Onboarding",
  Admin: "Administrator",
};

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

export interface UserTableProps {
  users: UserResponseDto[];
  isLoading?: boolean;
  totalCount?: number;
  totalPages?: number;
  className?: string;
}

export function UserTable({
  users,
  isLoading,
  totalCount,
  totalPages,
  className,
}: UserTableProps) {
  const search = routeApi.useSearch();
  const navigate = routeApi.useNavigate();

  const roleFilter: UserRole | "All" = search.role;
  const activeSearch = search.search;
  const currentPage = search.page;
  const pageSize = search.pageSize ?? 10;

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
            search: trimmed,
            page: 1,
          }),
          replace: true,
        });
      }
    }, 350);

    return () => clearTimeout(handler);
  }, [searchInput, activeSearch, navigate]);

  const handleRoleFilterChange = (val: string) => {
    const nextRole = val as UserRole | "All";
    navigate({
      search: (prev) => ({
        ...prev,
        role: nextRole,
        page: 1,
      }),
      replace: true,
    });
  };

  const handleResetFilters = () => {
    setSearchInput("");
    navigate({
      search: (prev) => ({
        ...prev,
        search: "",
        role: "All",
        page: 1,
      }),
      replace: true,
    });
  };

  const handleClearSearch = () => {
    setSearchInput("");
    navigate({
      search: (prev) => ({
        ...prev,
        search: "",
        page: 1,
      }),
      replace: true,
    });
  };

  const handlePageChange = (newPage: number) => {
    navigate({
      search: (prev) => ({
        ...prev,
        page: newPage,
      }),
      replace: true,
    });
  };

  const [isCreateDialogOpen, setIsCreateDialogOpen] = useState(false);

  const [selectedUserForRole, setSelectedUserForRole] =
    useState<UserResponseDto | null>(null);
  const [selectedRole, setSelectedRole] = useState<UserRole>("User");

  // Edit user profile state
  const [userToEdit, setUserToEdit] = useState<UserResponseDto | null>(null);

  const handleOpenEditUser = (user: UserResponseDto) => {
    setUserToEdit(user);
  };

  const handleOpenRoleDialog = (user: UserResponseDto) => {
    setSelectedUserForRole(user);
    setSelectedRole(user.role ?? "User");
  };

  const handleSaveRole = () => {
    if (!selectedUserForRole) return;
    toast.add({
      title: "Role Diperbarui",
      description: `Hak akses pengguna berhasil diubah menjadi ${selectedRole}.`,
      type: "success",
    });
    setSelectedUserForRole(null);
  };

  const resolvedTotalCount = totalCount ?? users.length;
  const resolvedTotalPages = Math.max(1, totalPages ?? 1);
  const safeCurrentPage = Math.min(
    Math.max(1, currentPage),
    resolvedTotalPages,
  );

  // Automatically reset to page 1 if current page exceeds total pages after filtering
  useEffect(() => {
    if (
      !isLoading &&
      resolvedTotalPages > 0 &&
      currentPage > resolvedTotalPages
    ) {
      navigate({
        search: (prev) => ({
          ...prev,
          page: 1,
        }),
        replace: true,
      });
    }
  }, [currentPage, resolvedTotalPages, isLoading, navigate]);

  const isFilterActive = roleFilter !== "All" || !!activeSearch;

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
              value={searchInput}
              onChange={(e) => setSearchInput(e.target.value)}
              placeholder="Cari nama atau email pengguna..."
            />
            {searchInput && (
              <InputGroupAddon align="inline-end">
                <InputGroupButton size="icon-xs" onClick={handleClearSearch}>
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
                  variant={isFilterActive ? "default" : "outline"}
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
                <DropdownMenuLabel>Filter Role</DropdownMenuLabel>
                <DropdownMenuRadioGroup
                  value={roleFilter}
                  onValueChange={handleRoleFilterChange}
                >
                  <DropdownMenuRadioItem value="All">
                    Semua Role
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="User">
                    User
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="KostOwner">
                    Kost Owner
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="HumanResources">
                    HR Onboarding
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Admin">
                    Administrator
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
                    Reset Filter
                  </DropdownMenuItem>
                </>
              )}
            </DropdownMenuContent>
          </DropdownMenu>
        </div>

        {/* Create User Button */}
        <Button onClick={() => setIsCreateDialogOpen(true)}>
          <Plus />
          <span>Tambah Pengguna</span>
        </Button>
      </div>

      {/* Card containing only the Table */}
      <Card className="p-0 gap-0 overflow-hidden">
        <Table>
          <TableHeader>
            <TableRow className="bg-muted/40 hover:bg-muted/40">
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Nama Lengkap
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Email
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Role Akses
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Bergabung
              </TableHead>
              <TableHead className="px-4 py-3 text-right text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Aksi
              </TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {isLoading ? (
              Array.from({ length: 5 }).map((_, i) => (
                <TableRow
                  key={`user-skeleton-${i}`}
                  className="hover:bg-transparent"
                >
                  <TableCell className="px-4 py-3.5">
                    <Skeleton className="h-4 w-32" />
                  </TableCell>
                  <TableCell className="px-4 py-3.5">
                    <Skeleton className="h-4 w-40" />
                  </TableCell>
                  <TableCell className="px-4 py-3.5">
                    <Skeleton className="h-5 w-24 rounded-full" />
                  </TableCell>
                  <TableCell className="px-4 py-3.5">
                    <Skeleton className="h-4 w-24" />
                  </TableCell>
                  <TableCell className="px-4 py-3.5 text-right">
                    <Skeleton className="h-8 w-8 ml-auto rounded-md" />
                  </TableCell>
                </TableRow>
              ))
            ) : users.length === 0 ? (
              <TableRow>
                <TableCell
                  colSpan={5}
                  className="p-8 text-center text-xs text-muted-foreground"
                >
                  Tidak ada pengguna yang cocok dengan pencarian atau filter.
                </TableCell>
              </TableRow>
            ) : (
              users.map((user) => (
                <TableRow
                  key={user.id}
                  className="hover:bg-muted/30 transition-colors"
                >
                  {/* Full Name */}
                  <TableCell className="px-4 py-3.5 font-semibold text-foreground whitespace-nowrap text-sm">
                    {user.fullName || "-"}
                  </TableCell>

                  {/* Email */}
                  <TableCell className="px-4 py-3.5 text-muted-foreground whitespace-nowrap text-sm">
                    {user.email || "-"}
                  </TableCell>

                  {/* Role */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap">
                    {user.role === "Admin" && (
                      <Badge variant="destructive">Administrator</Badge>
                    )}
                    {user.role === "HumanResources" && (
                      <Badge variant="secondary">HR Onboarding</Badge>
                    )}
                    {user.role === "KostOwner" && (
                      <Badge variant="default">Kost Owner</Badge>
                    )}
                    {user.role === "User" && (
                      <Badge variant="outline">User</Badge>
                    )}
                  </TableCell>

                  {/* Joined At */}
                  <TableCell className="px-4 py-3.5 text-muted-foreground whitespace-nowrap text-xs">
                    {user.createdAt
                      ? new Date(user.createdAt).toLocaleDateString("id-ID", {
                          day: "numeric",
                          month: "short",
                          year: "numeric",
                        })
                      : "-"}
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
                      <DropdownMenuContent align="end" className="w-44">
                        <DropdownMenuGroup>
                          <DropdownMenuLabel>Aksi Pengguna</DropdownMenuLabel>
                          <DropdownMenuItem
                            onClick={() => handleOpenEditUser(user)}
                            className="cursor-pointer"
                          >
                            <Edit2 />
                            <span>Ubah Profil</span>
                          </DropdownMenuItem>

                          <DropdownMenuItem
                            onClick={() => handleOpenRoleDialog(user)}
                            className="cursor-pointer"
                          >
                            <Shield />
                            <span>Ubah Role</span>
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
            {resolvedTotalCount === 0
              ? 0
              : (safeCurrentPage - 1) * pageSize + 1}
          </span>
          {" - "}
          <span className="font-medium text-foreground">
            {Math.min(safeCurrentPage * pageSize, resolvedTotalCount)}
          </span>
          {" dari "}
          <span className="font-medium text-foreground">
            {resolvedTotalCount}
          </span>{" "}
          pengguna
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

      {/* Role Change Dialog */}
      <Dialog
        open={!!selectedUserForRole}
        onOpenChange={(open) => {
          if (!open) setSelectedUserForRole(null);
        }}
      >
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Ubah Hak Akses (Role)</DialogTitle>
            <DialogDescription>
              Tentukan hak akses untuk pengguna{" "}
              <span className="font-medium text-foreground">
                {selectedUserForRole?.fullName}
              </span>
              .
            </DialogDescription>
          </DialogHeader>

          <div className="py-2">
            <Field>
              <FieldLabel htmlFor="change-role">Pilih Role Baru</FieldLabel>
              <Select
                items={ROLE_FILTER_LABELS}
                value={selectedRole}
                onValueChange={(val) => {
                  if (val) {
                    setSelectedRole(val as UserRole);
                  }
                }}
              >
                <SelectTrigger id="change-role" className="w-full">
                  <SelectValue placeholder="Pilih role...">
                    {(value: string | null) =>
                      value
                        ? (ROLE_FILTER_LABELS[value] ?? value)
                        : "Pilih role..."
                    }
                  </SelectValue>
                </SelectTrigger>
                <SelectContent>
                  <SelectGroup>
                    <SelectItem value="User">User</SelectItem>
                    <SelectItem value="KostOwner">Kost Owner</SelectItem>
                    <SelectItem value="HumanResources">
                      HR Onboarding
                    </SelectItem>
                    <SelectItem value="Admin">Administrator</SelectItem>
                  </SelectGroup>
                </SelectContent>
              </Select>
            </Field>
          </div>

          <DialogFooter>
            <Button
              variant="outline"
              type="button"
              onClick={() => setSelectedUserForRole(null)}
            >
              Batal
            </Button>
            <Button type="button" onClick={handleSaveRole}>
              Simpan Perubahan
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Create User Dialog */}
      <CreateUserDialog
        open={isCreateDialogOpen}
        onOpenChange={setIsCreateDialogOpen}
      />

      {/* Edit User Profile Dialog */}
      <EditUserDialog
        open={!!userToEdit}
        user={userToEdit}
        onOpenChange={(open) => {
          if (!open) setUserToEdit(null);
        }}
      />
    </div>
  );
}

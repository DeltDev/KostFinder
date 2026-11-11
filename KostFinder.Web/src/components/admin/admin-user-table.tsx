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
import { toast } from "@/components/ui/toast";
import {
  CheckCircle2,
  Edit2,
  Filter,
  MoreVertical,
  Plus,
  Search,
  Shield,
  ShieldAlert,
  UserCheck,
  UserX,
  X,
} from "lucide-react";
import { useEffect, useMemo, useState } from "react";
import type { AdminRole, AdminUser } from "./types";

const ROLE_FILTER_LABELS: Record<string, string> = {
  All: "Semua Role",
  User: "User",
  KostOwner: "Kost Owner",
  HumanResources: "HR Onboarding",
  Admin: "Administrator",
};

export interface AdminUserTableProps {
  users: AdminUser[];
  onUpdateUsers: (updated: AdminUser[]) => void;
  className?: string;
}

export function AdminUserTable({
  users,
  onUpdateUsers,
  className,
}: AdminUserTableProps) {
  const [searchQuery, setSearchQuery] = useState("");
  const [roleFilter, setRoleFilter] = useState<AdminRole | "All">("All");
  const [statusFilter, setStatusFilter] = useState<
    "All" | "Active" | "Suspended"
  >("All");

  const handleRoleChange = (userId: string, newRole: AdminRole) => {
    const updated = users.map((u) =>
      u.id === userId ? { ...u, role: newRole } : u
    );
    onUpdateUsers(updated);
    toast.add({
      title: "Role Diperbarui",
      description: `Hak akses pengguna berhasil diubah menjadi ${newRole}.`,
      type: "success",
    });
  };

  const handleToggleStatus = (userId: string) => {
    const updated = users.map((u) => {
      if (u.id === userId) {
        const nextStatus = u.status === "Active" ? "Suspended" : "Active";
        toast.add({
          title: "Status Akun Diubah",
          description: `Akun ${u.fullName} sekarang ${
            nextStatus === "Active" ? "Aktif" : "Dinonaktifkan (Suspended)"
          }.`,
          type: nextStatus === "Active" ? "success" : "warning",
        });
        return { ...u, status: nextStatus as "Active" | "Suspended" };
      }
      return u;
    });
    onUpdateUsers(updated);
  };

  const [selectedUserForRole, setSelectedUserForRole] =
    useState<AdminUser | null>(null);
  const [selectedRole, setSelectedRole] = useState<AdminRole>("User");

  // Edit user profile state
  const [userToEdit, setUserToEdit] = useState<AdminUser | null>(null);
  const [editFullName, setEditFullName] = useState("");
  const [editEmail, setEditEmail] = useState("");
  const [editPhoneNumber, setEditPhoneNumber] = useState("");

  const handleOpenEditUser = (user: AdminUser) => {
    setUserToEdit(user);
    setEditFullName(user.fullName);
    setEditEmail(user.email);
    setEditPhoneNumber(user.phoneNumber ?? "");
  };

  const handleSaveEditUser = (e: React.FormEvent) => {
    e.preventDefault();
    if (!userToEdit) return;

    if (!editFullName.trim() || !editEmail.trim()) {
      toast.add({
        title: "Validasi Gagal",
        description: "Nama lengkap dan email wajib diisi.",
        type: "error",
      });
      return;
    }

    const updated = users.map((u) => {
      if (u.id === userToEdit.id) {
        return {
          ...u,
          fullName: editFullName.trim(),
          email: editEmail.trim(),
          phoneNumber: editPhoneNumber.trim() || undefined,
        };
      }
      return u;
    });

    onUpdateUsers(updated);
    toast.add({
      title: "Data Pengguna Diperbarui",
      description: `Profil pengguna ${editFullName.trim()} berhasil disimpan.`,
      type: "success",
    });

    setUserToEdit(null);
  };

  const handleOpenRoleDialog = (user: AdminUser) => {
    setSelectedUserForRole(user);
    setSelectedRole(user.role);
  };

  const handleSaveRole = () => {
    if (!selectedUserForRole) return;
    handleRoleChange(selectedUserForRole.id, selectedRole);
    setSelectedUserForRole(null);
  };

  const [isCreateDialogOpen, setIsCreateDialogOpen] = useState(false);
  const [newFullName, setNewFullName] = useState("");
  const [newEmail, setNewEmail] = useState("");
  const [newPassword, setNewPassword] = useState("");
  const [newRole, setNewRole] = useState<AdminRole>("User");

  const handleCreateUser = (e: React.FormEvent) => {
    e.preventDefault();
    if (!newFullName.trim() || !newEmail.trim() || !newPassword.trim()) {
      toast.add({
        title: "Validasi Gagal",
        description: "Semua kolom wajib diisi.",
        type: "error",
      });
      return;
    }

    const newUser: AdminUser = {
      id: `usr_${Date.now()}`,
      fullName: newFullName.trim(),
      email: newEmail.trim(),
      phoneNumber: "-",
      role: newRole,
      status: "Active",
      joinedAt: new Date().toISOString(),
      propertiesCount: 0,
    };

    onUpdateUsers([newUser, ...users]);
    toast.add({
      title: "Pengguna Ditambahkan",
      description: `Akun ${newUser.fullName} berhasil dibuat.`,
      type: "success",
    });

    setNewFullName("");
    setNewEmail("");
    setNewPassword("");
    setNewRole("User");
    setIsCreateDialogOpen(false);
  };

  const filteredUsers = useMemo(() => {
    return users.filter((u) => {
      const matchesSearch =
        searchQuery === "" ||
        u.fullName.toLowerCase().includes(searchQuery.toLowerCase()) ||
        u.email.toLowerCase().includes(searchQuery.toLowerCase()) ||
        (u.phoneNumber && u.phoneNumber.includes(searchQuery));

      const matchesRole = roleFilter === "All" || u.role === roleFilter;
      const matchesStatus = statusFilter === "All" || u.status === statusFilter;

      return matchesSearch && matchesRole && matchesStatus;
    });
  }, [users, searchQuery, roleFilter, statusFilter]);

  const [currentPage, setCurrentPage] = useState(1);
  const itemsPerPage = 5;

  const totalPages = Math.max(1, Math.ceil(filteredUsers.length / itemsPerPage));

  useEffect(() => {
    setCurrentPage(1);
  }, [searchQuery, roleFilter, statusFilter]);

  const paginatedUsers = useMemo(() => {
    const start = (currentPage - 1) * itemsPerPage;
    return filteredUsers.slice(start, start + itemsPerPage);
  }, [filteredUsers, currentPage, itemsPerPage]);

  const getRoleBadge = (role: AdminRole) => {
    switch (role) {
      case "Admin":
        return <Badge variant="default">Admin</Badge>;
      case "HumanResources":
        return <Badge variant="secondary">HR Onboarding</Badge>;
      case "KostOwner":
        return <Badge variant="outline">Kost Owner</Badge>;
      case "User":
      default:
        return <Badge variant="outline">User</Badge>;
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
              placeholder="Cari berdasarkan nama atau email pengguna..."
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
                  variant={
                    roleFilter !== "All" || statusFilter !== "All"
                      ? "default"
                      : "outline"
                  }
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
                  onValueChange={(val) =>
                    setRoleFilter(val as AdminRole | "All")
                  }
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
              <DropdownMenuSeparator />
              <DropdownMenuGroup>
                <DropdownMenuLabel>Filter Status</DropdownMenuLabel>
                <DropdownMenuRadioGroup
                  value={statusFilter}
                  onValueChange={(val) =>
                    setStatusFilter(val as "All" | "Active" | "Suspended")
                  }
                >
                  <DropdownMenuRadioItem value="All">
                    Semua Status
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Active">
                    Aktif
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Suspended">
                    Dinonaktifkan
                  </DropdownMenuRadioItem>
                </DropdownMenuRadioGroup>
              </DropdownMenuGroup>
              {(roleFilter !== "All" || statusFilter !== "All") && (
                <>
                  <DropdownMenuSeparator />
                  <DropdownMenuItem
                    onClick={() => {
                      setRoleFilter("All");
                      setStatusFilter("All");
                    }}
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
                No. Telepon
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Hak Akses (Role)
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Status
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Listing Milik
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Terdaftar Sejak
              </TableHead>
              <TableHead className="px-4 py-3 text-right text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Aksi
              </TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {filteredUsers.length === 0 ? (
              <TableRow>
                <TableCell
                  colSpan={8}
                  className="p-8 text-center text-xs text-muted-foreground"
                >
                  Tidak ada pengguna yang cocok dengan kriteria.
                </TableCell>
              </TableRow>
            ) : (
              paginatedUsers.map((user) => (
                <TableRow
                  key={user.id}
                  className="hover:bg-muted/30 transition-colors"
                >
                  {/* Full Name */}
                  <TableCell className="px-4 py-3.5 font-semibold text-foreground whitespace-nowrap text-sm">
                    {user.fullName}
                  </TableCell>

                  {/* Email */}
                  <TableCell className="px-4 py-3.5 text-muted-foreground whitespace-nowrap text-xs">
                    {user.email}
                  </TableCell>

                  {/* Phone Number */}
                  <TableCell className="px-4 py-3.5 text-muted-foreground whitespace-nowrap text-xs">
                    {user.phoneNumber || "-"}
                  </TableCell>

                  {/* Role */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap">
                    {getRoleBadge(user.role)}
                  </TableCell>

                  {/* Status */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap">
                    <Badge
                      variant={user.status === "Active" ? "outline" : "destructive"}
                    >
                      {user.status === "Active" ? (
                        <>
                          <CheckCircle2 />
                          Aktif
                        </>
                      ) : (
                        <>
                          <ShieldAlert />
                          Suspended
                        </>
                      )}
                    </Badge>
                  </TableCell>

                  {/* Properties Count */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap text-muted-foreground text-xs">
                    {user.propertiesCount > 0 ? (
                      <span className="font-medium text-foreground">
                        {user.propertiesCount} listing
                      </span>
                    ) : (
                      "-"
                    )}
                  </TableCell>

                  {/* Joined At */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap text-muted-foreground text-[11px]">
                    {user.joinedAt}
                  </TableCell>

                  {/* Actions */}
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
                            <span>Ubah Data</span>
                          </DropdownMenuItem>
                          <DropdownMenuItem
                            onClick={() => handleOpenRoleDialog(user)}
                            className="cursor-pointer"
                          >
                            <Shield />
                            <span>Ubah Role</span>
                          </DropdownMenuItem>
                          <DropdownMenuSeparator />
                          <DropdownMenuItem
                            onClick={() => handleToggleStatus(user.id)}
                            className="cursor-pointer"
                          >
                            {user.status === "Active" ? (
                              <>
                                <UserX className="text-destructive" />
                                <span className="text-destructive">
                                  Nonaktifkan Akun
                                </span>
                              </>
                            ) : (
                              <>
                                <UserCheck />
                                <span>Aktifkan Akun</span>
                              </>
                            )}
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
            {filteredUsers.length === 0
              ? 0
              : (currentPage - 1) * itemsPerPage + 1}
          </span>
          {" - "}
          <span className="font-medium text-foreground">
            {Math.min(currentPage * itemsPerPage, filteredUsers.length)}
          </span>
          {" dari "}
          <span className="font-medium text-foreground">
            {filteredUsers.length}
          </span>{" "}
          pengguna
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

      {/* Role Change Dialog */}
      <Dialog
        open={!!selectedUserForRole}
        onOpenChange={(open) => {
          if (!open) setSelectedUserForRole(null);
        }}
      >
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Ubah Role Pengguna</DialogTitle>
            <DialogDescription>
              Pilih hak akses (role) baru untuk akun{" "}
              <span className="font-semibold text-foreground">
                {selectedUserForRole?.fullName}
              </span>
              .
            </DialogDescription>
          </DialogHeader>

          <div className="flex flex-col gap-2 py-2">
            <Field>
              <FieldLabel htmlFor="change-role">Hak Akses (Role)</FieldLabel>
              <Select
                items={ROLE_FILTER_LABELS}
                value={selectedRole}
                onValueChange={(val) => {
                  if (val) {
                    setSelectedRole(val);
                  }
                }}
              >
                <SelectTrigger id="change-role" className="w-full">
                  <SelectValue placeholder="Pilih role...">
                    {(value: string | null) =>
                      value ? ROLE_FILTER_LABELS[value] ?? value : "Pilih role..."
                    }
                  </SelectValue>
                </SelectTrigger>
                <SelectContent>
                  <SelectGroup>
                    <SelectItem value="User">User</SelectItem>
                    <SelectItem value="KostOwner">Kost Owner</SelectItem>
                    <SelectItem value="HumanResources">HR Onboarding</SelectItem>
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
      <Dialog open={isCreateDialogOpen} onOpenChange={setIsCreateDialogOpen}>
        <DialogContent>
          <form onSubmit={handleCreateUser} className="flex flex-col gap-4">
            <DialogHeader>
              <DialogTitle>Tambah Pengguna Baru</DialogTitle>
              <DialogDescription>
                Masukkan data pengguna untuk membuat akun baru.
              </DialogDescription>
            </DialogHeader>

            <FieldGroup>
              <Field>
                <FieldLabel htmlFor="create-fullname">Nama Lengkap</FieldLabel>
                <Input
                  id="create-fullname"
                  value={newFullName}
                  onChange={(e) => setNewFullName(e.target.value)}
                  placeholder="Contoh: Budi Santoso"
                  required
                />
              </Field>

              <Field>
                <FieldLabel htmlFor="create-email">Email</FieldLabel>
                <Input
                  id="create-email"
                  type="email"
                  value={newEmail}
                  onChange={(e) => setNewEmail(e.target.value)}
                  placeholder="Contoh: budi.santoso@formulatrix.com"
                  required
                />
              </Field>

              <Field>
                <FieldLabel htmlFor="create-password">Password</FieldLabel>
                <Input
                  id="create-password"
                  type="password"
                  value={newPassword}
                  onChange={(e) => setNewPassword(e.target.value)}
                  placeholder="Masukkan password awal..."
                  required
                />
              </Field>

              <Field>
                <FieldLabel htmlFor="create-role">Hak Akses (Role)</FieldLabel>
                <Select
                  items={ROLE_FILTER_LABELS}
                  value={newRole}
                  onValueChange={(val) => {
                    if (val) {
                      setNewRole(val);
                    }
                  }}
                >
                  <SelectTrigger id="create-role" className="w-full">
                    <SelectValue placeholder="Pilih role...">
                      {(value: string | null) =>
                        value ? ROLE_FILTER_LABELS[value] ?? value : "Pilih role..."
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
            </FieldGroup>

            <DialogFooter>
              <Button
                variant="outline"
                type="button"
                onClick={() => setIsCreateDialogOpen(false)}
              >
                Batal
              </Button>
              <Button type="submit">Simpan</Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>

      {/* Edit User Profile Dialog */}
      <Dialog
        open={!!userToEdit}
        onOpenChange={(open) => {
          if (!open) setUserToEdit(null);
        }}
      >
        <DialogContent>
          <form onSubmit={handleSaveEditUser} className="flex flex-col gap-4">
            <DialogHeader>
              <DialogTitle>Ubah Data Pengguna</DialogTitle>
              <DialogDescription>
                Perbarui profil dan kontak akun pengguna.
              </DialogDescription>
            </DialogHeader>

            <FieldGroup className="flex flex-col gap-3">
              <Field>
                <FieldLabel htmlFor="edit-fullname">Nama Lengkap</FieldLabel>
                <Input
                  id="edit-fullname"
                  value={editFullName}
                  onChange={(e) => setEditFullName(e.target.value)}
                  placeholder="Contoh: Budi Santoso"
                  required
                />
              </Field>

              <Field>
                <FieldLabel htmlFor="edit-email">Email</FieldLabel>
                <Input
                  id="edit-email"
                  type="email"
                  value={editEmail}
                  onChange={(e) => setEditEmail(e.target.value)}
                  placeholder="Contoh: budi.santoso@formulatrix.com"
                  required
                />
              </Field>

              <Field>
                <FieldLabel htmlFor="edit-phone">Nomor Telepon / WhatsApp</FieldLabel>
                <Input
                  id="edit-phone"
                  value={editPhoneNumber}
                  onChange={(e) => setEditPhoneNumber(e.target.value)}
                  placeholder="Contoh: 081234567890"
                />
              </Field>
            </FieldGroup>

            <DialogFooter>
              <Button
                variant="outline"
                type="button"
                onClick={() => setUserToEdit(null)}
              >
                Batal
              </Button>
              <Button type="submit">Simpan Perubahan</Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>
    </div>
  );
}


import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { toast } from "@/components/ui/toast";
import {
  CheckCircle2,
  Mail,
  Phone,
  Search,
  Shield,
  ShieldAlert,
  UserCheck,
  UserX,
  X,
} from "lucide-react";
import { useMemo, useState } from "react";
import type { AdminRole, AdminUser } from "./types";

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

  const filteredUsers = useMemo(() => {
    return users.filter((u) => {
      const matchesSearch =
        searchQuery === "" ||
        u.fullName.toLowerCase().includes(searchQuery.toLowerCase()) ||
        u.email.toLowerCase().includes(searchQuery.toLowerCase());

      const matchesRole = roleFilter === "All" || u.role === roleFilter;

      return matchesSearch && matchesRole;
    });
  }, [users, searchQuery, roleFilter]);

  const getRoleBadge = (role: AdminRole) => {
    switch (role) {
      case "Admin":
        return (
          <Badge
            variant="outline"
            className="border-purple-500/40 bg-purple-500/10 text-purple-700 dark:text-purple-300 font-semibold text-xs"
          >
            Admin (System)
          </Badge>
        );
      case "HumanResources":
        return (
          <Badge
            variant="outline"
            className="border-blue-500/40 bg-blue-500/10 text-blue-700 dark:text-blue-300 font-semibold text-xs"
          >
            HR Onboarding
          </Badge>
        );
      case "KostOwner":
      default:
        return (
          <Badge
            variant="outline"
            className="border-emerald-500/40 bg-emerald-500/10 text-emerald-700 dark:text-emerald-300 font-semibold text-xs"
          >
            Kost-Owner
          </Badge>
        );
    }
  };

  return (
    <Card className={`overflow-hidden ${className ?? ""}`}>
      <CardHeader className="border-b bg-card">
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
          <div>
            <CardTitle className="text-lg font-bold">
              Manajemen Pengguna & Penetapan Role
            </CardTitle>
            <CardDescription className="text-xs">
              Kelola akun terdaftar, otorisasi RBAC (Admin, HR, Kost Owner), dan
              status akun
            </CardDescription>
          </div>

          {/* Role Filter Tabs */}
          <div className="flex items-center gap-1.5 rounded-lg border bg-muted/40 p-1 text-xs self-start sm:self-auto">
            {(
              [
                { label: "Semua", value: "All" },
                { label: "Admin", value: "Admin" },
                { label: "HR", value: "HumanResources" },
                { label: "Kost Owner", value: "KostOwner" },
              ] as const
            ).map((r) => {
              const isSelected = roleFilter === r.value;
              return (
                <button
                  key={r.value}
                  type="button"
                  onClick={() => setRoleFilter(r.value)}
                  className={`rounded-md px-2.5 py-1 font-medium transition-all ${
                    isSelected
                      ? "bg-background text-foreground shadow-2xs font-semibold"
                      : "text-muted-foreground hover:text-foreground"
                  }`}
                >
                  {r.label}
                </button>
              );
            })}
          </div>
        </div>

        {/* Search */}
        <div className="relative mt-3">
          <Search className="absolute left-3 top-1/2 -translate-y-1/2 size-4 text-muted-foreground" />
          <Input
            value={searchQuery}
            onChange={(e) => setSearchQuery(e.target.value)}
            placeholder="Cari berdasarkan nama atau email pengguna..."
            className="pl-9 pr-8 text-xs h-9 bg-background"
          />
          {searchQuery && (
            <button
              onClick={() => setSearchQuery("")}
              className="absolute right-2.5 top-1/2 -translate-y-1/2 text-muted-foreground hover:text-foreground"
            >
              <X className="size-3.5" />
            </button>
          )}
        </div>
      </CardHeader>

      <CardContent className="p-0">
        <div className="overflow-x-auto">
          <table className="w-full text-left text-xs">
            <thead className="border-b bg-muted/50 text-[11px] font-semibold uppercase tracking-wider text-muted-foreground">
              <tr>
                <th className="px-4 py-3">Nama & Kontak</th>
                <th className="px-4 py-3">Hak Akses (Role)</th>
                <th className="px-4 py-3">Status</th>
                <th className="px-4 py-3">Listing Milik</th>
                <th className="px-4 py-3">Terdaftar Sejak</th>
                <th className="px-4 py-3 text-right">Ubah Role / Status</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-border/60">
              {filteredUsers.length === 0 ? (
                <tr>
                  <td
                    colSpan={6}
                    className="p-8 text-center text-muted-foreground"
                  >
                    Tidak ada pengguna yang cocok dengan kriteria.
                  </td>
                </tr>
              ) : (
                filteredUsers.map((user) => (
                  <tr
                    key={user.id}
                    className="hover:bg-muted/30 transition-colors"
                  >
                    {/* User Identity */}
                    <td className="px-4 py-3.5">
                      <div className="flex flex-col gap-0.5">
                        <span className="font-semibold text-foreground text-sm">
                          {user.fullName}
                        </span>
                        <span className="flex items-center gap-1 text-muted-foreground text-[11px]">
                          <Mail className="size-3 text-muted-foreground shrink-0" />
                          {user.email}
                        </span>
                        {user.phoneNumber && (
                          <span className="flex items-center gap-1 text-muted-foreground text-[11px]">
                            <Phone className="size-3 text-muted-foreground shrink-0" />
                            {user.phoneNumber}
                          </span>
                        )}
                      </div>
                    </td>

                    {/* Role */}
                    <td className="px-4 py-3.5 whitespace-nowrap">
                      {getRoleBadge(user.role)}
                    </td>

                    {/* Status */}
                    <td className="px-4 py-3.5 whitespace-nowrap">
                      <Badge
                        variant={user.status === "Active" ? "outline" : "destructive"}
                        className={
                          user.status === "Active"
                            ? "border-emerald-500/40 text-emerald-700 bg-emerald-500/10 gap-1 text-[11px]"
                            : "gap-1 text-[11px]"
                        }
                      >
                        {user.status === "Active" ? (
                          <>
                            <CheckCircle2 className="size-3" />
                            Aktif
                          </>
                        ) : (
                          <>
                            <ShieldAlert className="size-3" />
                            Suspended
                          </>
                        )}
                      </Badge>
                    </td>

                    {/* Properties Count */}
                    <td className="px-4 py-3.5 whitespace-nowrap text-muted-foreground">
                      {user.propertiesCount > 0 ? (
                        <span className="font-medium text-foreground">
                          {user.propertiesCount} listing
                        </span>
                      ) : (
                        "-"
                      )}
                    </td>

                    {/* Joined At */}
                    <td className="px-4 py-3.5 whitespace-nowrap text-muted-foreground text-[11px]">
                      {user.joinedAt}
                    </td>

                    {/* Actions */}
                    <td className="px-4 py-3.5 text-right whitespace-nowrap">
                      <div className="flex items-center justify-end gap-1.5">
                        {/* Quick Role Select buttons */}
                        <div className="inline-flex rounded-md border p-0.5 bg-muted/20">
                          {(
                            [
                              { label: "Admin", val: "Admin" as AdminRole },
                              { label: "HR", val: "HumanResources" as AdminRole },
                              { label: "Owner", val: "KostOwner" as AdminRole },
                            ] as const
                          ).map((btn) => (
                            <button
                              key={btn.val}
                              type="button"
                              onClick={() => handleRoleChange(user.id, btn.val)}
                              className={`px-1.5 py-0.5 text-[10px] font-medium rounded ${
                                user.role === btn.val
                                  ? "bg-primary text-primary-foreground font-semibold"
                                  : "text-muted-foreground hover:text-foreground"
                              }`}
                            >
                              {btn.label}
                            </button>
                          ))}
                        </div>

                        {/* Toggle Status */}
                        <Button
                          size="icon"
                          variant="ghost"
                          onClick={() => handleToggleStatus(user.id)}
                          className={`size-7 ${
                            user.status === "Active"
                              ? "text-muted-foreground hover:text-amber-600"
                              : "text-amber-600 hover:text-emerald-600"
                          }`}
                          title={
                            user.status === "Active"
                              ? "Nonaktifkan Akun"
                              : "Aktifkan Akun"
                          }
                        >
                          {user.status === "Active" ? (
                            <UserX className="size-3.5" />
                          ) : (
                            <UserCheck className="size-3.5" />
                          )}
                        </Button>
                      </div>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </CardContent>
    </Card>
  );
}


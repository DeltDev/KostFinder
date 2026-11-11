import {
  AdminUserTable,
  MOCK_ADMIN_USERS,
} from "@/components/admin";
import type { AdminUser } from "@/components/admin";
import { Card, CardContent } from "@/components/ui/card";
import { createFileRoute } from "@tanstack/react-router";
import { useState } from "react";

export const Route = createFileRoute("/_authenticated/_admin/admin/users/")({
  component: AdminUsersPage,
});

function AdminUsersPage() {
  const [users, setUsers] = useState<AdminUser[]>(MOCK_ADMIN_USERS);

  const userCount = users.filter((u) => u.role === "User").length;
  const ownerCount = users.filter((u) => u.role === "KostOwner").length;
  const hrCount = users.filter((u) => u.role === "HumanResources").length;
  const adminCount = users.filter((u) => u.role === "Admin").length;

  return (
    <div className="flex flex-col gap-6">
      {/* Page Header */}
      <div className="flex flex-col gap-1">
        <h1 className="text-2xl font-bold tracking-tight text-foreground">
          Manajemen Pengguna
        </h1>
        <p className="text-xs text-muted-foreground">
          Kelola akun terdaftar, otorisasi RBAC (Admin, HR, Kost Owner, User), dan status akun pengguna.
        </p>
      </div>

      {/* Quick Role Metrics */}
      <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-5 gap-3">
        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Total Akun
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {users.length}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              User
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {userCount}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Kost Owner
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {ownerCount}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              HR Onboarding
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {hrCount}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4 col-span-2 sm:col-span-1">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Administrator
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {adminCount}
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Main Users Table */}
      <AdminUserTable users={users} onUpdateUsers={setUsers} />
    </div>
  );
}


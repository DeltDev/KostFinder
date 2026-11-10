import {
  AdminUserTable,
  MOCK_ADMIN_USERS,
} from "@/components/admin";
import type { AdminUser } from "@/components/admin";
import { Badge } from "@/components/ui/badge";
import { Card, CardContent } from "@/components/ui/card";
import { createFileRoute } from "@tanstack/react-router";
import { Shield, ShieldAlert, UserCheck, Users } from "lucide-react";
import { useState } from "react";

export const Route = createFileRoute("/_authenticated/_admin/admin/users/")({
  component: AdminUsersPage,
});

function AdminUsersPage() {
  const [users, setUsers] = useState<AdminUser[]>(MOCK_ADMIN_USERS);

  const activeCount = users.filter((u) => u.status === "Active").length;
  const adminCount = users.filter((u) => u.role === "Admin").length;
  const hrCount = users.filter((u) => u.role === "HumanResources").length;
  const ownerCount = users.filter((u) => u.role === "KostOwner").length;

  return (
    <div className="flex flex-col gap-6">
      {/* Quick Role Metrics */}
      <div className="grid grid-cols-2 sm:grid-cols-4 gap-4">
        <Card className="p-4">
          <CardContent className="p-0 flex items-center justify-between">
            <div>
              <span className="text-[11px] text-muted-foreground uppercase font-semibold">
                Total Pengguna
              </span>
              <div className="text-xl font-bold">{users.length} Akun</div>
            </div>
            <div className="flex size-8 items-center justify-center rounded-lg bg-sky-500/10 text-sky-600">
              <Users className="size-4" />
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex items-center justify-between">
            <div>
              <span className="text-[11px] text-muted-foreground uppercase font-semibold">
                Kost Owner
              </span>
              <div className="text-xl font-bold text-emerald-600">
                {ownerCount} Pemilik
              </div>
            </div>
            <div className="flex size-8 items-center justify-center rounded-lg bg-emerald-500/10 text-emerald-600">
              <UserCheck className="size-4" />
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex items-center justify-between">
            <div>
              <span className="text-[11px] text-muted-foreground uppercase font-semibold">
                Tim HR FMLX
              </span>
              <div className="text-xl font-bold text-blue-600">
                {hrCount} Petugas
              </div>
            </div>
            <div className="flex size-8 items-center justify-center rounded-lg bg-blue-500/10 text-blue-600">
              <Shield className="size-4" />
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex items-center justify-between">
            <div>
              <span className="text-[11px] text-muted-foreground uppercase font-semibold">
                Administrator
              </span>
              <div className="text-xl font-bold text-purple-600">
                {adminCount} Admin
              </div>
            </div>
            <div className="flex size-8 items-center justify-center rounded-lg bg-purple-500/10 text-purple-600">
              <ShieldAlert className="size-4" />
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Main Users Table */}
      <AdminUserTable users={users} onUpdateUsers={setUsers} />
    </div>
  );
}


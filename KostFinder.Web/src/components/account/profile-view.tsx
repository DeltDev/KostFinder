import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardAction,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { Separator } from "@/components/ui/separator";
import { useAuth } from "@/hooks";
import { KeyRound, Pencil } from "lucide-react";
import { useState } from "react";
import { ChangePasswordDialog } from "./change-password-dialog";
import { UpdateNameDialog } from "./update-name-dialog";

export function ProfileView() {
  const { user } = useAuth();
  const roles = user?.roles ?? [];
  const [isNameDialogOpen, setIsNameDialogOpen] = useState(false);
  const [isPasswordDialogOpen, setIsPasswordDialogOpen] = useState(false);

  return (
    <div className="container mx-auto flex max-w-3xl flex-col gap-6 px-4 py-8 sm:px-6">
      <div>
        <h1 className="text-2xl font-bold tracking-tight text-foreground sm:text-3xl">
          Profil Saya
        </h1>
        <p className="mt-1 text-sm text-muted-foreground">
          Informasi akun yang sedang aktif.
        </p>
      </div>

      <Card>
        <CardHeader>
          <CardTitle>Informasi Akun</CardTitle>
          <CardDescription>
            Data ini diambil langsung dari sesi login Anda.
          </CardDescription>
          <CardAction>
            <Button
              variant="outline"
              size="sm"
              onClick={() => setIsNameDialogOpen(true)}
            >
              <Pencil />
              <span>Ubah Nama</span>
            </Button>
          </CardAction>
        </CardHeader>
        <CardContent className="flex flex-col gap-4 text-sm">
          <div className="flex items-center justify-between gap-4">
            <span className="text-muted-foreground">Nama Lengkap</span>
            <span className="truncate font-medium text-foreground">
              {user?.fullName || "-"}
            </span>
          </div>
          <Separator />
          <div className="flex items-center justify-between gap-4">
            <span className="text-muted-foreground">Alamat Email</span>
            <span className="truncate font-medium text-foreground">
              {user?.email || "-"}
            </span>
          </div>
          <Separator />
          <div className="flex items-center justify-between gap-4">
            <span className="text-muted-foreground">Peran Pengguna</span>
            <div className="flex flex-wrap justify-end gap-1">
              {roles.length > 0 ? (
                roles.map((role) => (
                  <Badge key={role} variant="secondary">
                    {role}
                  </Badge>
                ))
              ) : (
                <span className="text-muted-foreground">-</span>
              )}
            </div>
          </div>
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <CardTitle>Keamanan</CardTitle>
          <CardDescription>
            Kelola password yang digunakan untuk masuk ke akun Anda.
          </CardDescription>
        </CardHeader>
        <CardContent>
          <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
            <div className="flex flex-col gap-0.5">
              <span className="text-sm font-medium text-foreground">
                Password
              </span>
              <span className="text-xs text-muted-foreground">
                Gunakan password yang kuat dan tidak dipakai di akun lain.
              </span>
            </div>
            <Button
              variant="outline"
              size="sm"
              onClick={() => setIsPasswordDialogOpen(true)}
            >
              <KeyRound />
              <span>Ubah Password</span>
            </Button>
          </div>
        </CardContent>
      </Card>

      <UpdateNameDialog
        open={isNameDialogOpen}
        onOpenChange={setIsNameDialogOpen}
      />
      <ChangePasswordDialog
        open={isPasswordDialogOpen}
        onOpenChange={setIsPasswordDialogOpen}
      />
    </div>
  );
}

import {
  Alert,
  AlertDescription,
  AlertTitle,
} from "@/components/ui/alert";
import { Badge } from "@/components/ui/badge";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { Separator } from "@/components/ui/separator";
import { useAuth } from "@/hooks";
import { createFileRoute } from "@tanstack/react-router";
import { Info } from "lucide-react";

export const Route = createFileRoute("/_account/profile/")({
  component: ProfilePage,
});

function ProfilePage() {
  const { user } = useAuth();
  const roles = user?.roles ?? [];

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

      <Alert>
        <Info />
        <AlertTitle>Edit profil belum tersedia</AlertTitle>
        <AlertDescription>
          Fitur untuk mengubah nama dan email sedang disiapkan. Sementara ini
          hubungi tim admin jika ada data akun yang perlu diperbarui.
        </AlertDescription>
      </Alert>
    </div>
  );
}

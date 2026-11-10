import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import {
  AlertTriangle,
  Building2,
  CheckCircle2,
  Clock,
  DoorOpen,
  MapPin,
  ShieldCheck,
  TrendingUp,
  Users,
} from "lucide-react";
import type { AdminKostListing, AdminUser } from "./types";

export interface AdminOverviewProps {
  listings: AdminKostListing[];
  users: AdminUser[];
  onNavigateTab: (tab: "listings" | "users" | "facilities" | "office") => void;
  className?: string;
}

export function AdminOverview({
  listings,
  users,
  onNavigateTab,
  className,
}: AdminOverviewProps) {
  const pendingCount = listings.filter(
    (l) => l.status === "PendingApproval"
  ).length;
  const publishedCount = listings.filter((l) => l.status === "Published").length;
  const totalAvailableRooms = listings.reduce(
    (acc, l) => acc + l.availableRooms,
    0
  );
  const totalRooms = listings.reduce((acc, l) => acc + l.totalRooms, 0);

  return (
    <div className={`flex flex-col gap-6 ${className ?? ""}`}>
      {/* Pending Approval Banner */}
      {pendingCount > 0 && (
        <Alert className="border-amber-500/40 bg-amber-500/10 text-amber-900 dark:text-amber-200">
          <AlertTriangle className="size-5 text-amber-600 dark:text-amber-400" />
          <div className="flex-1">
            <AlertTitle className="font-semibold text-amber-900 dark:text-amber-200">
              Ada {pendingCount} Pendaftaran Kost Menunggu Moderasi
            </AlertTitle>
            <AlertDescription className="text-xs text-amber-800 dark:text-amber-300/90 mt-1">
              Pemilik kost telah mengajukan properti baru di sekitar kantor
              Formulatrix. Harap tinjau keakuratan data dan kelengkapan kontak
              sebelum mempublikasikannya ke katalog publik.
            </AlertDescription>
          </div>
          <Button
            size="sm"
            variant="default"
            onClick={() => onNavigateTab("listings")}
            className="self-center bg-amber-600 hover:bg-amber-700 text-white shrink-0"
          >
            Review Sekarang
          </Button>
        </Alert>
      )}

      {/* Summary KPI Cards */}
      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
        {/* Total Listings */}
        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2 space-y-0">
            <CardTitle className="text-xs font-semibold uppercase tracking-wider text-muted-foreground">
              Total Listing Kost
            </CardTitle>
            <div className="flex size-8 items-center justify-center rounded-lg bg-primary/10 text-primary">
              <Building2 className="size-4" />
            </div>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">{listings.length} Properti</div>
            <p className="text-xs text-muted-foreground mt-1 flex items-center gap-1">
              <span className="text-emerald-600 font-medium">
                {publishedCount} aktif
              </span>{" "}
              di katalog publik
            </p>
          </CardContent>
        </Card>

        {/* Pending Moderation */}
        <Card className={pendingCount > 0 ? "border-amber-500/50" : ""}>
          <CardHeader className="flex flex-row items-center justify-between pb-2 space-y-0">
            <CardTitle className="text-xs font-semibold uppercase tracking-wider text-muted-foreground">
              Menunggu Review
            </CardTitle>
            <div className="flex size-8 items-center justify-center rounded-lg bg-amber-500/10 text-amber-600">
              <Clock className="size-4" />
            </div>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold text-amber-600">
              {pendingCount} Listing
            </div>
            <p className="text-xs text-muted-foreground mt-1">
              Perlu verifikasi alamat & kontak
            </p>
          </CardContent>
        </Card>

        {/* Room Capacity */}
        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2 space-y-0">
            <CardTitle className="text-xs font-semibold uppercase tracking-wider text-muted-foreground">
              Kapasitas Kamar
            </CardTitle>
            <div className="flex size-8 items-center justify-center rounded-lg bg-emerald-500/10 text-emerald-600">
              <DoorOpen className="size-4" />
            </div>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold text-emerald-600">
              {totalAvailableRooms} Kosong
            </div>
            <p className="text-xs text-muted-foreground mt-1">
              Dari total {totalRooms} unit kamar terdata
            </p>
          </CardContent>
        </Card>

        {/* Registered Users */}
        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2 space-y-0">
            <CardTitle className="text-xs font-semibold uppercase tracking-wider text-muted-foreground">
              Pengguna Terdaftar
            </CardTitle>
            <div className="flex size-8 items-center justify-center rounded-lg bg-sky-500/10 text-sky-600">
              <Users className="size-4" />
            </div>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">{users.length} Akun</div>
            <p className="text-xs text-muted-foreground mt-1">
              Admin, HR, & Kost-Owner
            </p>
          </CardContent>
        </Card>
      </div>

      {/* Two-Column Detail Panels */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Quick Operations Guide */}
        <Card className="lg:col-span-2">
          <CardHeader>
            <CardTitle className="text-base font-semibold">
              Tugas & Kontrol Utama Administrator
            </CardTitle>
            <CardDescription className="text-xs">
              Sesuai spesifikasi sistem GA / Administrator platform Formulatrix Kost Finder
            </CardDescription>
          </CardHeader>
          <CardContent className="grid gap-4 sm:grid-cols-3">
            <div
              onClick={() => onNavigateTab("listings")}
              className="flex flex-col gap-2 rounded-xl border p-4 bg-muted/20 hover:bg-muted/40 cursor-pointer transition-colors"
            >
              <div className="flex size-8 items-center justify-center rounded-lg bg-primary/10 text-primary">
                <ShieldCheck className="size-4" />
              </div>
              <h4 className="text-sm font-semibold">Moderasi Listing</h4>
              <p className="text-xs text-muted-foreground leading-relaxed">
                Approve, tolak, atau arsipkan listing yang dimasukkan pemilik.
              </p>
            </div>

            <div
              onClick={() => onNavigateTab("users")}
              className="flex flex-col gap-2 rounded-xl border p-4 bg-muted/20 hover:bg-muted/40 cursor-pointer transition-colors"
            >
              <div className="flex size-8 items-center justify-center rounded-lg bg-sky-500/10 text-sky-600">
                <Users className="size-4" />
              </div>
              <h4 className="text-sm font-semibold">Penetapan Role</h4>
              <p className="text-xs text-muted-foreground leading-relaxed">
                Atur kewenangan pengguna (Admin, HR, atau Kost Owner).
              </p>
            </div>

            <div
              onClick={() => onNavigateTab("office")}
              className="flex flex-col gap-2 rounded-xl border p-4 bg-muted/20 hover:bg-muted/40 cursor-pointer transition-colors"
            >
              <div className="flex size-8 items-center justify-center rounded-lg bg-emerald-500/10 text-emerald-600">
                <MapPin className="size-4" />
              </div>
              <h4 className="text-sm font-semibold">Koordinat Kantor</h4>
              <p className="text-xs text-muted-foreground leading-relaxed">
                Sesuaikan titik acuan PT Formulatrix untuk formula jarak.
              </p>
            </div>
          </CardContent>
        </Card>

        {/* Quick Distribution Summary */}
        <Card>
          <CardHeader>
            <CardTitle className="text-base font-semibold">
              Sebaran Area Kost
            </CardTitle>
            <CardDescription className="text-xs">
              Distribusi properti sekitar kantor FMLX
            </CardDescription>
          </CardHeader>
          <CardContent className="space-y-3 text-sm">
            {[
              { area: "Argomulyo", count: 3, percentage: "50%" },
              { area: "Noborejo", count: 2, percentage: "33%" },
              { area: "Cebongan", count: 1, percentage: "17%" },
            ].map((item) => (
              <div key={item.area} className="space-y-1">
                <div className="flex items-center justify-between text-xs">
                  <span className="font-medium text-foreground">
                    {item.area}
                  </span>
                  <span className="text-muted-foreground">
                    {item.count} kost ({item.percentage})
                  </span>
                </div>
                <div className="h-1.5 w-full rounded-full bg-muted overflow-hidden">
                  <div
                    className="h-full rounded-full bg-primary"
                    style={{ width: item.percentage }}
                  />
                </div>
              </div>
            ))}
          </CardContent>
        </Card>
      </div>
    </div>
  );
}


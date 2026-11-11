import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { Link } from "@tanstack/react-router";
import {
  CheckCircle2,
  Compass,
  MapPin,
  Phone,
  Plus,
  Printer,
  Sparkles,
  Users,
} from "lucide-react";
import type { HrPartnerListing } from "./types";

export interface HrCurationListProps {
  listings: HrPartnerListing[];
  onToggleVerify: (id: string) => void;
  className?: string;
}

export function HrCurationList({
  listings,
  onToggleVerify,
  className,
}: HrCurationListProps) {
  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    }).format(price);
  };

  const verifiedCount = listings.filter((l) => l.isVerified).length;

  return (
    <div className={`flex flex-col gap-6 ${className ?? ""}`}>
      {/* Top Banner & Quick Actions */}
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 rounded-xl border bg-card p-6 shadow-xs">
        <div className="flex flex-col gap-1">
          <div className="flex items-center gap-2">
            <div className="flex size-8 items-center justify-center rounded-lg bg-primary/10 text-primary">
              <Sparkles className="size-4" />
            </div>
            <h2 className="text-xl font-bold tracking-tight text-foreground">
              Kurasi Kost Mitra Formulatrix (HR Portal)
            </h2>
          </div>
          <p className="text-xs text-muted-foreground">
            Kelola daftar hunian terverifikasi untuk panduan karyawan baru, tim
            luar kota, dan mahasiswa magang.
          </p>
        </div>

        <div className="flex items-center gap-2 flex-wrap">
          <Button
            size="sm"
            variant="outline"
            render={<Link to="/hr/export" />}
            className="gap-1.5"
          >
            <Printer className="size-3.5" />
            <span>Cetak / Ekspor Kit Onboarding</span>
          </Button>

          <Button
            size="sm"
            variant="default"
            render={<Link to="/manage/kosts/create" />}
            className="gap-1.5"
          >
            <Plus className="size-3.5" />
            <span>Tambah Mitra Baru</span>
          </Button>
        </div>
      </div>

      {/* Summary KPI Badges */}
      <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
        <Card className="p-4 flex items-center justify-between">
          <div>
            <span className="text-xs text-muted-foreground">
              Mitra Terverifikasi
            </span>
            <div className="text-xl font-bold text-primary">
              {verifiedCount} dari {listings.length} Kost
            </div>
          </div>
          <div className="flex size-9 items-center justify-center rounded-xl bg-primary/10 text-primary">
            <CheckCircle2 className="size-5" />
          </div>
        </Card>

        <Card className="p-4 flex items-center justify-between">
          <div>
            <span className="text-xs text-muted-foreground">
              Kamar Kosong Terdata
            </span>
            <div className="text-xl font-bold text-emerald-600">
              {listings.reduce((acc, l) => acc + l.availableRooms, 0)} Unit Siap
              Huni
            </div>
          </div>
          <div className="flex size-9 items-center justify-center rounded-xl bg-emerald-500/10 text-emerald-600">
            <Users className="size-5" />
          </div>
        </Card>

        <Card className="p-4 flex items-center justify-between">
          <div>
            <span className="text-xs text-muted-foreground">
              Radius Rata-rata
            </span>
            <div className="text-xl font-bold text-foreground">
              ~ 1.1 km ke Kantor
            </div>
          </div>
          <div className="flex size-9 items-center justify-center rounded-xl bg-sky-500/10 text-sky-600">
            <Compass className="size-5" />
          </div>
        </Card>
      </div>

      {/* Partner Listings Table */}
      <Card className="overflow-hidden">
        <CardHeader className="border-b bg-card">
          <CardTitle className="text-base font-bold">
            Daftar Kost Rekanan & Catatan Onboarding
          </CardTitle>
          <CardDescription className="text-xs">
            Rekomendasi ini otomatis muncul dengan lencana khusus pada katalog
            publik dan masuk ke berkas cetak onboarding kit.
          </CardDescription>
        </CardHeader>

        <CardContent className="p-0">
          <div className="overflow-x-auto">
            <table className="w-full text-left text-xs">
              <thead className="border-b bg-muted/50 text-[11px] font-semibold uppercase tracking-wider text-muted-foreground">
                <tr>
                  <th className="px-4 py-3">Nama Kost & Tipe</th>
                  <th className="px-4 py-3">Jarak & Lokasi</th>
                  <th className="px-4 py-3">Tarif & Kamar</th>
                  <th className="px-4 py-3">Catatan Khusus HR</th>
                  <th className="px-4 py-3">Status Verifikasi</th>
                  <th className="px-4 py-3 text-right">Aksi</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-border/60">
                {listings.map((kost) => (
                  <tr
                    key={kost.id}
                    className="hover:bg-muted/30 transition-colors"
                  >
                    <td className="px-4 py-3.5">
                      <div className="flex items-center gap-3">
                        <img
                          src={kost.primaryImage}
                          alt={kost.name}
                          className="size-12 rounded-lg object-cover shrink-0"
                        />
                        <div className="flex flex-col">
                          <span className="font-semibold text-foreground text-sm">
                            {kost.name}
                          </span>
                          <div className="flex items-center gap-1.5 mt-0.5">
                            <Badge
                              variant="outline"
                              className="text-[10px] py-0 px-1"
                            >
                              {kost.type}
                            </Badge>
                            <a
                              href={`https://wa.me/62${kost.contactWhatsApp.replace(
                                /^0/,
                                "",
                              )}`}
                              target="_blank"
                              rel="noopener noreferrer"
                              className="text-emerald-600 hover:underline text-[11px] flex items-center gap-1"
                            >
                              <Phone className="size-2.5" />
                              {kost.contactWhatsApp}
                            </a>
                          </div>
                        </div>
                      </div>
                    </td>

                    <td className="px-4 py-3.5 whitespace-nowrap">
                      <div className="flex flex-col gap-0.5">
                        <span className="font-medium text-primary flex items-center gap-1">
                          <Compass className="size-3" />
                          {kost.distanceMeters} m ke kantor
                        </span>
                        <span className="text-muted-foreground text-[11px] flex items-center gap-1">
                          <MapPin className="size-3" />
                          {kost.area}
                        </span>
                      </div>
                    </td>

                    <td className="px-4 py-3.5 whitespace-nowrap">
                      <div className="flex flex-col">
                        <span className="font-bold text-foreground">
                          {formatPrice(kost.basePriceMonthly)}
                        </span>
                        <span className="text-[11px] text-muted-foreground">
                          {kost.availableRooms} kosong / {kost.totalRooms} unit
                        </span>
                      </div>
                    </td>

                    <td className="px-4 py-3.5 max-w-xs text-muted-foreground text-[11px] leading-relaxed">
                      {kost.notesForNewHires}
                    </td>

                    <td className="px-4 py-3.5 whitespace-nowrap">
                      {kost.isVerified ? (
                        <Badge
                          variant="outline"
                          className="border-emerald-500/40 text-emerald-700 bg-emerald-500/10 gap-1 text-[11px]"
                        >
                          <CheckCircle2 className="size-3" />
                          Terverifikasi HR
                        </Badge>
                      ) : (
                        <Badge
                          variant="outline"
                          className="text-muted-foreground text-[11px]"
                        >
                          Pending Verifikasi
                        </Badge>
                      )}
                    </td>

                    <td className="px-4 py-3.5 text-right whitespace-nowrap">
                      <Button
                        size="sm"
                        variant={kost.isVerified ? "outline" : "default"}
                        onClick={() => onToggleVerify(kost.id)}
                        className="h-7 text-xs"
                      >
                        {kost.isVerified ? "Batalkan Verifikasi" : "Verifikasi"}
                      </Button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}

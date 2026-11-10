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
  Building2,
  CheckCircle2,
  Compass,
  ExternalLink,
  MapPin,
  Save,
} from "lucide-react";
import { useState } from "react";
import type { AdminOfficeConfig } from "./types";

export interface AdminOfficeSettingsProps {
  config: AdminOfficeConfig;
  onUpdateConfig: (updated: AdminOfficeConfig) => void;
  className?: string;
}

export function AdminOfficeSettings({
  config,
  onUpdateConfig,
  className,
}: AdminOfficeSettingsProps) {
  const [formData, setFormData] = useState<AdminOfficeConfig>(config);
  const [isSaving, setIsSaving] = useState(false);

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    setIsSaving(true);
    setTimeout(() => {
      onUpdateConfig({
        ...formData,
        updatedAt: "Baru saja",
        updatedBy: "Admin",
      });
      setIsSaving(false);
      toast.add({
        title: "Konfigurasi Kantor Disimpan",
        description:
          "Titik koordinat acuan kantor PT Formulatrix Indonesia berhasil diperbarui untuk kalkulasi jarak Haversine.",
        type: "success",
      });
    }, 400);
  };

  return (
    <div className={`grid grid-cols-1 lg:grid-cols-3 gap-6 ${className ?? ""}`}>
      {/* Form Settings */}
      <Card className="lg:col-span-2">
        <CardHeader>
          <div className="flex items-center justify-between">
            <div>
              <CardTitle className="text-lg font-bold">
                Konfigurasi Titik Acuan Kantor Formulatrix
              </CardTitle>
              <CardDescription className="text-xs">
                Koordinat ini menjadi titik pusat (0 km) untuk seluruh kalkulasi
                jarak kamar kost ke kantor
              </CardDescription>
            </div>
            <Badge variant="outline" className="border-primary/30 text-primary">
              Salatiga
            </Badge>
          </div>
        </CardHeader>

        <CardContent>
          <form onSubmit={handleSubmit} className="flex flex-col gap-4">
            <div className="flex flex-col gap-1.5">
              <label className="text-xs font-medium text-foreground">
                Nama Kantor / Entitas
              </label>
              <Input
                value={formData.officeName}
                onChange={(e) =>
                  setFormData({ ...formData, officeName: e.target.value })
                }
                className="text-xs h-9 bg-background"
                required
              />
            </div>

            <div className="flex flex-col gap-1.5">
              <label className="text-xs font-medium text-foreground">
                Alamat Lengkap Kantor
              </label>
              <Input
                value={formData.address}
                onChange={(e) =>
                  setFormData({ ...formData, address: e.target.value })
                }
                className="text-xs h-9 bg-background"
                required
              />
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <div className="flex flex-col gap-1.5">
                <label className="text-xs font-medium text-foreground flex items-center gap-1">
                  <Compass className="size-3.5 text-primary" /> Latitude
                </label>
                <Input
                  type="number"
                  step="0.000001"
                  value={formData.latitude}
                  onChange={(e) =>
                    setFormData({
                      ...formData,
                      latitude: parseFloat(e.target.value),
                    })
                  }
                  className="text-xs h-9 font-mono bg-background"
                  required
                />
              </div>

              <div className="flex flex-col gap-1.5">
                <label className="text-xs font-medium text-foreground flex items-center gap-1">
                  <Compass className="size-3.5 text-primary" /> Longitude
                </label>
                <Input
                  type="number"
                  step="0.000001"
                  value={formData.longitude}
                  onChange={(e) =>
                    setFormData({
                      ...formData,
                      longitude: parseFloat(e.target.value),
                    })
                  }
                  className="text-xs h-9 font-mono bg-background"
                  required
                />
              </div>
            </div>

            <div className="flex flex-col gap-1.5">
              <label className="text-xs font-medium text-foreground">
                Radius Maksimal Rekomendasi (km)
              </label>
              <Input
                type="number"
                min="1"
                max="20"
                value={formData.radiusKm}
                onChange={(e) =>
                  setFormData({
                    ...formData,
                    radiusKm: parseInt(e.target.value, 10),
                  })
                }
                className="text-xs h-9 bg-background"
                required
              />
              <span className="text-[11px] text-muted-foreground">
                Batas wajar jarak kost ke kantor untuk filter default karyawan baru.
              </span>
            </div>

            <div className="pt-2 flex items-center justify-between border-t mt-2">
              <span className="text-[11px] text-muted-foreground">
                Terakhir diperbarui: <strong>{formData.updatedAt}</strong> oleh{" "}
                {formData.updatedBy}
              </span>
              <Button type="submit" size="sm" disabled={isSaving} className="gap-1.5">
                <Save className="size-3.5" />
                {isSaving ? "Menyimpan..." : "Simpan Perubahan"}
              </Button>
            </div>
          </form>
        </CardContent>
      </Card>

      {/* Info & Map Quick Link */}
      <Card>
        <CardHeader>
          <CardTitle className="text-base font-semibold">
            Verifikasi Lokasi Acuan
          </CardTitle>
          <CardDescription className="text-xs">
            Pastikan titik koordinat sesuai dengan gerbang utama Formulatrix
          </CardDescription>
        </CardHeader>
        <CardContent className="space-y-4 text-xs">
          <div className="rounded-xl border bg-muted/30 p-4 space-y-2">
            <div className="flex items-center gap-2 font-semibold text-primary">
              <Building2 className="size-4" />
              <span>{formData.officeName}</span>
            </div>
            <p className="text-muted-foreground text-[11px] leading-relaxed">
              {formData.address}
            </p>
            <div className="pt-1 font-mono text-[11px] text-muted-foreground">
              Lat: {formData.latitude}, Lng: {formData.longitude}
            </div>
          </div>

          <a
            href={`https://www.google.com/maps/search/?api=1&query=${formData.latitude},${formData.longitude}`}
            target="_blank"
            rel="noopener noreferrer"
            className="inline-flex w-full items-center justify-center gap-1.5 rounded-lg border bg-background py-2 text-xs font-medium text-foreground hover:bg-muted transition-colors"
          >
            <MapPin className="size-3.5 text-rose-500" />
            <span>Lihat di Google Maps</span>
            <ExternalLink className="size-3 text-muted-foreground" />
          </a>

          <div className="rounded-lg bg-emerald-500/10 p-3 border border-emerald-500/30 text-emerald-800 dark:text-emerald-300 flex items-start gap-2">
            <CheckCircle2 className="size-4 text-emerald-600 shrink-0 mt-0.5" />
            <span>
              Perubahan koordinat langsung berpengaruh pada kalkulasi jarak di
              semua kartu kost dan rute OpenStreetMap.
            </span>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}


import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { Link } from "@tanstack/react-router";
import {
  ArrowLeft,
  Building2,
  Calendar,
  CheckCircle2,
  Compass,
  FileText,
  MapPin,
  Phone,
  Printer,
  Sparkles,
} from "lucide-react";
import type { HrPartnerListing, OnboardingKitSummary } from "./types";

export interface HrExportPreviewProps {
  summary: OnboardingKitSummary;
  listings: HrPartnerListing[];
  className?: string;
}

export function HrExportPreview({
  summary,
  listings,
  className,
}: HrExportPreviewProps) {
  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    }).format(price);
  };

  const handlePrint = () => {
    window.print();
  };

  return (
    <div className={`flex flex-col gap-6 max-w-4xl mx-auto ${className ?? ""}`}>
      {/* Action Toolbar (hidden on print) */}
      <div className="flex items-center justify-between border-b pb-4 print:hidden">
        <div className="flex items-center gap-3">
          <Button
            type="button"
            variant="ghost"
            size="icon"
            render={<Link to="/hr" />}
          >
            <ArrowLeft className="size-4" />
          </Button>
          <div>
            <h1 className="text-xl font-bold tracking-tight text-foreground">
              Preview Dokumen Onboarding Kit
            </h1>
            <p className="text-xs text-muted-foreground">
              Format cetak & PDF ringkasan rekomendasi kost rekanan untuk new hires
            </p>
          </div>
        </div>

        <div className="flex items-center gap-2">
          <Button
            variant="outline"
            size="sm"
            onClick={handlePrint}
            className="gap-1.5"
          >
            <Printer className="size-3.5" />
            <span>Cetak Dokumen (Ctrl+P)</span>
          </Button>
        </div>
      </div>

      {/* Printable Sheet Card */}
      <Card className="p-8 sm:p-12 border shadow-sm print:border-none print:shadow-none print:p-0 bg-background text-foreground">
        <CardContent className="p-0 flex flex-col gap-8">
          {/* Official Document Header */}
          <div className="flex items-start justify-between border-b-2 border-primary pb-6">
            <div className="flex items-center gap-3">
              <div className="flex size-12 items-center justify-center rounded-xl bg-primary text-primary-foreground print:border">
                <Building2 className="size-6" />
              </div>
              <div>
                <h2 className="text-2xl font-black tracking-tight text-primary">
                  PT Formulatrix Indonesia
                </h2>
                <p className="text-xs text-muted-foreground font-medium">
                  Human Resources & People Care Division • Salatiga Site
                </p>
                <p className="text-[11px] text-muted-foreground">
                  Jl. Soekarno Hatta No. 25, Noborejo, Argomulyo, Kota Salatiga
                </p>
              </div>
            </div>

            <div className="text-right flex flex-col items-end">
              <Badge variant="outline" className="border-primary/40 text-primary font-bold">
                ONBOARDING KIT
              </Badge>
              <span className="text-[11px] text-muted-foreground mt-1">
                Edisi: {summary.generatedDate}
              </span>
            </div>
          </div>

          {/* Document Title & Intro */}
          <div className="flex flex-col gap-1.5">
            <h3 className="text-lg font-bold text-foreground">
              Panduan Rekomendasi Hunian Sementara (Kost) Karyawan Baru
            </h3>
            <p className="text-xs text-muted-foreground leading-relaxed">
              Selamat bergabung dengan keluarga besar PT Formulatrix Indonesia!
              Dokumen ini merangkum daftar properti kost rekanan yang telah
              diverifikasi oleh tim HR, berlokasi strategis di sekitar area kantor
              Salatiga untuk memudahkan proses adaptasi dan mobilitas harian Anda.
            </p>
          </div>

          {/* Table of Recommended Kosts */}
          <div className="overflow-x-auto rounded-lg border">
            <table className="w-full text-left text-xs">
              <thead className="border-b bg-muted/60 text-[11px] font-bold text-foreground uppercase tracking-wider">
                <tr>
                  <th className="px-3.5 py-2.5">No</th>
                  <th className="px-3.5 py-2.5">Nama Kost & Tipe</th>
                  <th className="px-3.5 py-2.5">Jarak ke Kantor</th>
                  <th className="px-3.5 py-2.5">Estimasi Biaya</th>
                  <th className="px-3.5 py-2.5">Kontak WhatsApp</th>
                  <th className="px-3.5 py-2.5">Catatan Khusus HR</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-border/60">
                {listings.map((kost, index) => (
                  <tr key={kost.id} className="print:text-black">
                    <td className="px-3.5 py-3 font-medium text-muted-foreground">
                      {index + 1}
                    </td>
                    <td className="px-3.5 py-3">
                      <div className="flex flex-col">
                        <span className="font-bold text-foreground">
                          {kost.name}
                        </span>
                        <span className="text-[11px] text-muted-foreground">
                          {kost.type} • {kost.area}
                        </span>
                      </div>
                    </td>
                    <td className="px-3.5 py-3 whitespace-nowrap font-medium text-primary">
                      {kost.distanceMeters} m
                    </td>
                    <td className="px-3.5 py-3 whitespace-nowrap">
                      <div className="flex flex-col">
                        <span className="font-semibold text-foreground">
                          {formatPrice(kost.basePriceMonthly)}/bln
                        </span>
                        <span className="text-[10px] text-muted-foreground">
                          {kost.electricityIncluded
                            ? "Termasuk listrik"
                            : "Token mandiri"}
                        </span>
                      </div>
                    </td>
                    <td className="px-3.5 py-3 whitespace-nowrap font-mono text-xs text-emerald-700">
                      {kost.contactWhatsApp}
                    </td>
                    <td className="px-3.5 py-3 text-[11px] text-muted-foreground max-w-xs leading-relaxed">
                      {kost.notesForNewHires}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          {/* Important Tips from HR */}
          <div className="rounded-xl border bg-muted/20 p-4 space-y-2 text-xs">
            <h4 className="font-bold text-foreground flex items-center gap-1.5">
              <CheckCircle2 className="size-4 text-emerald-600" />
              Petunjuk Survei Hunian dari Tim HR:
            </h4>
            <ul className="list-disc list-inside space-y-1 text-muted-foreground text-[11px] pl-1">
              <li>
                Hubungi pemilik kost via WhatsApp dengan menyebutkan bahwa Anda adalah calon/karyawan baru Formulatrix.
              </li>
              <li>
                Pastikan menanyakan ketersediaan kamar dan aturan jam malam sesuai dengan jadwal jam kerja / lembur tim Anda.
              </li>
              <li>
                Jika memerlukan bantuan transportasi saat survei hari pertama di Salatiga, silakan hubungi pendamping HR Anda.
              </li>
            </ul>
          </div>

          {/* Document Footer Signatures */}
          <div className="mt-6 flex items-end justify-between border-t pt-6 text-xs text-muted-foreground">
            <div className="flex flex-col gap-1">
              <span>Dikeluarkan oleh:</span>
              <span className="font-bold text-foreground">
                {summary.preparedBy}
              </span>
              <span className="text-[11px]">{summary.department}</span>
            </div>

            <div className="text-right">
              <div className="h-10" />
              <div className="border-t border-muted-foreground/30 pt-1 font-semibold text-foreground">
                Cap & Tanda Tangan HR
              </div>
            </div>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}


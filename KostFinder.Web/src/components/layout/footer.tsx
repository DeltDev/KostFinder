import { Link } from "@tanstack/react-router";
import { Building2, Mail, MapPin } from "lucide-react";

export function Footer() {
  return (
    <footer className="border-t bg-card text-card-foreground">
      <div className="container max-w-6xl mx-auto px-4 sm:px-6 lg:px-8 py-12 md:py-16">
        <div className="grid grid-cols-1 gap-8 md:grid-cols-4">
          {/* Brand Info */}
          <div className="space-y-3 md:col-span-2">
            <Link
              to="/"
              className="flex items-center gap-2 font-bold text-lg text-primary"
            >
              <Building2 className="size-5" />
              <span>KostFinder</span>
            </Link>
            <p className="max-w-md text-sm text-muted-foreground leading-relaxed">
              Platform direktori dan pencarian hunian terpadu untuk karyawan baru,
              tim tetap, dan mahasiswa magang di lingkungan{" "}
              <strong>PT Formulatrix Indonesia</strong> (Salatiga).
            </p>
            <div className="flex flex-col gap-1 text-xs text-muted-foreground pt-1">
              <span className="flex items-center gap-1.5">
                <MapPin className="size-3.5 text-primary shrink-0" />
                Jl. Soekarno Hatta No. 25, Noborejo, Argomulyo, Kota Salatiga
              </span>
              <span className="flex items-center gap-1.5">
                <Mail className="size-3.5 text-primary shrink-0" />
                hrd-salatiga@formulatrix.com
              </span>
            </div>
          </div>

          {/* Quick Links */}
          <div className="space-y-3">
            <h4 className="text-sm font-semibold text-foreground">
              Akses Cepat
            </h4>
            <ul className="space-y-2 text-sm text-muted-foreground">
              <li>
                <Link to="/" className="hover:text-primary transition-colors">
                  Katalog Kost Sekitar Kantor
                </Link>
              </li>
              <li>
                <Link
                  to="/auth/login"
                  className="hover:text-primary transition-colors"
                >
                  Portal Pemilik Kost (Kost-Owner)
                </Link>
              </li>
              <li>
                <Link
                  to="/auth/login"
                  className="hover:text-primary transition-colors"
                >
                  Portal HR & Admin
                </Link>
              </li>
            </ul>
          </div>

          {/* Guidelines & Support */}
          <div className="space-y-3">
            <h4 className="text-sm font-semibold text-foreground">
              Bantuan Onboarding
            </h4>
            <p className="text-xs text-muted-foreground leading-relaxed">
              Baru diterima di Formulatrix dan bingung memilih kost? Hubungi tim
              HR Onboarding untuk rekomendasi kost rekanan atau fasilitas antar-jemput.
            </p>
            <div className="rounded-lg border bg-muted/30 p-2.5 text-xs text-muted-foreground">
              💡 <em>Tips: Selalu pastikan ketersediaan kamar langsung via tombol WhatsApp pemilik.</em>
            </div>
          </div>
        </div>

        <div className="mt-12 flex flex-col items-center justify-between gap-4 border-t pt-6 text-xs text-muted-foreground sm:flex-row">
          <p>© {new Date().getFullYear()} Formulatrix Kost Finder. All rights reserved.</p>
          <p className="flex items-center gap-1">
            Built for Formulatrix Indonesia Team
          </p>
        </div>
      </div>
    </footer>
  );
}


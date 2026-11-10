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
  Check,
  CheckCircle2,
  Clock,
  Compass,
  MapPin,
  Phone,
  Search,
  Trash2,
  User,
  X,
  XCircle,
} from "lucide-react";
import { useMemo, useState } from "react";
import type { AdminKostListing, ListingStatus } from "./types";

export interface AdminKostTableProps {
  listings: AdminKostListing[];
  onUpdateListings: (updated: AdminKostListing[]) => void;
  className?: string;
}

export function AdminKostTable({
  listings,
  onUpdateListings,
  className,
}: AdminKostTableProps) {
  const [searchQuery, setSearchQuery] = useState("");
  const [statusFilter, setStatusFilter] = useState<ListingStatus | "All">("All");

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    }).format(price);
  };

  const handleApprove = (id: string, name: string) => {
    const updated = listings.map((l) =>
      l.id === id ? { ...l, status: "Published" as ListingStatus } : l
    );
    onUpdateListings(updated);
    toast.add({
      title: "Listing Disetujui",
      description: `Kost "${name}" sekarang aktif dan dapat dilihat di katalog pencarian publik.`,
      type: "success",
    });
  };

  const handleReject = (id: string, name: string) => {
    const updated = listings.map((l) =>
      l.id === id ? { ...l, status: "Rejected" as ListingStatus } : l
    );
    onUpdateListings(updated);
    toast.add({
      title: "Listing Ditolak",
      description: `Kost "${name}" ditolak dan tidak akan dipublikasikan.`,
      type: "warning",
    });
  };

  const handleDelete = (id: string, name: string) => {
    if (confirm(`Apakah Anda yakin ingin menghapus listing "${name}"?`)) {
      const updated = listings.filter((l) => l.id !== id);
      onUpdateListings(updated);
      toast.add({
        title: "Listing Dihapus",
        description: `Properti "${name}" berhasil dihapus dari sistem.`,
        type: "success",
      });
    }
  };

  const filteredListings = useMemo(() => {
    return listings.filter((l) => {
      const matchesSearch =
        searchQuery === "" ||
        l.name.toLowerCase().includes(searchQuery.toLowerCase()) ||
        l.ownerName.toLowerCase().includes(searchQuery.toLowerCase()) ||
        l.address.toLowerCase().includes(searchQuery.toLowerCase());

      const matchesStatus =
        statusFilter === "All" || l.status === statusFilter;

      return matchesSearch && matchesStatus;
    });
  }, [listings, searchQuery, statusFilter]);

  const getStatusBadge = (status: ListingStatus) => {
    switch (status) {
      case "Published":
        return (
          <Badge
            variant="outline"
            className="border-emerald-500/30 bg-emerald-500/10 text-emerald-700 dark:text-emerald-300 gap-1 text-xs"
          >
            <CheckCircle2 className="size-3" />
            Published
          </Badge>
        );
      case "PendingApproval":
        return (
          <Badge
            variant="outline"
            className="border-amber-500/30 bg-amber-500/10 text-amber-700 dark:text-amber-300 gap-1 text-xs animate-pulse"
          >
            <Clock className="size-3" />
            Menunggu Review
          </Badge>
        );
      case "Rejected":
        return (
          <Badge
            variant="outline"
            className="border-rose-500/30 bg-rose-500/10 text-rose-700 dark:text-rose-300 gap-1 text-xs"
          >
            <XCircle className="size-3" />
            Ditolak
          </Badge>
        );
      case "Archived":
      default:
        return (
          <Badge variant="outline" className="text-muted-foreground text-xs">
            Diarsipkan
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
              Manajemen & Moderasi Listing Kost
            </CardTitle>
            <CardDescription className="text-xs">
              Verifikasi keabsahan data kost, pemilik, dan persetujuan tayang di
              katalog publik
            </CardDescription>
          </div>

          {/* Status Filter Tabs */}
          <div className="flex items-center gap-1.5 rounded-lg border bg-muted/40 p-1 text-xs self-start sm:self-auto">
            {(
              [
                { label: "Semua", value: "All" },
                { label: "Menunggu Review", value: "PendingApproval" },
                { label: "Published", value: "Published" },
                { label: "Ditolak", value: "Rejected" },
              ] as const
            ).map((t) => {
              const isSelected = statusFilter === t.value;
              return (
                <button
                  key={t.value}
                  type="button"
                  onClick={() => setStatusFilter(t.value)}
                  className={`rounded-md px-2.5 py-1 font-medium transition-all ${
                    isSelected
                      ? "bg-background text-foreground shadow-2xs font-semibold"
                      : "text-muted-foreground hover:text-foreground"
                  }`}
                >
                  {t.label}
                </button>
              );
            })}
          </div>
        </div>

        {/* Search Bar */}
        <div className="relative mt-3">
          <Search className="absolute left-3 top-1/2 -translate-y-1/2 size-4 text-muted-foreground" />
          <Input
            value={searchQuery}
            onChange={(e) => setSearchQuery(e.target.value)}
            placeholder="Cari berdasarkan nama kost, nama pemilik, atau jalan..."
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
                <th className="px-4 py-3">Nama Kost & Lokasi</th>
                <th className="px-4 py-3">Pemilik & Kontak</th>
                <th className="px-4 py-3">Harga / Bln</th>
                <th className="px-4 py-3">Kamar</th>
                <th className="px-4 py-3">Status</th>
                <th className="px-4 py-3 text-right">Aksi</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-border/60">
              {filteredListings.length === 0 ? (
                <tr>
                  <td
                    colSpan={6}
                    className="p-8 text-center text-muted-foreground"
                  >
                    Tidak ada listing yang cocok dengan filter.
                  </td>
                </tr>
              ) : (
                filteredListings.map((kost) => (
                  <tr
                    key={kost.id}
                    className="hover:bg-muted/30 transition-colors"
                  >
                    {/* Kost Name & Location */}
                    <td className="px-4 py-3.5">
                      <div className="flex flex-col gap-0.5">
                        <div className="flex items-center gap-2">
                          <span className="font-semibold text-foreground text-sm">
                            {kost.name}
                          </span>
                          <Badge
                            variant="outline"
                            className="text-[10px] py-0 px-1 font-normal"
                          >
                            {kost.type}
                          </Badge>
                        </div>
                        <span className="flex items-center gap-1 text-muted-foreground text-[11px]">
                          <MapPin className="size-3 text-muted-foreground shrink-0" />
                          {kost.address}, {kost.area}
                        </span>
                        <span className="flex items-center gap-1 text-[11px] text-primary font-medium">
                          <Compass className="size-3 shrink-0" />
                          {kost.distanceMeters} m dari Formulatrix
                        </span>
                      </div>
                    </td>

                    {/* Owner & Phone */}
                    <td className="px-4 py-3.5">
                      <div className="flex flex-col gap-0.5">
                        <span className="font-medium text-foreground flex items-center gap-1">
                          <User className="size-3 text-muted-foreground" />
                          {kost.ownerName}
                        </span>
                        <span className="text-muted-foreground text-[11px]">
                          {kost.ownerEmail}
                        </span>
                        <a
                          href={`https://wa.me/62${kost.ownerPhone.replace(
                            /^0/,
                            ""
                          )}`}
                          target="_blank"
                          rel="noopener noreferrer"
                          className="text-emerald-600 hover:underline text-[11px] flex items-center gap-1"
                        >
                          <Phone className="size-2.5" />
                          {kost.ownerPhone}
                        </a>
                      </div>
                    </td>

                    {/* Price */}
                    <td className="px-4 py-3.5 font-medium text-foreground whitespace-nowrap">
                      {formatPrice(kost.basePriceMonthly)}
                    </td>

                    {/* Rooms */}
                    <td className="px-4 py-3.5 whitespace-nowrap">
                      <span className="font-medium text-foreground">
                        {kost.availableRooms}
                      </span>{" "}
                      / {kost.totalRooms} kamar
                    </td>

                    {/* Status */}
                    <td className="px-4 py-3.5 whitespace-nowrap">
                      {getStatusBadge(kost.status)}
                    </td>

                    {/* Actions */}
                    <td className="px-4 py-3.5 text-right whitespace-nowrap">
                      <div className="flex items-center justify-end gap-1.5">
                        {kost.status === "PendingApproval" && (
                          <>
                            <Button
                              size="sm"
                              variant="default"
                              onClick={() => handleApprove(kost.id, kost.name)}
                              className="h-7 text-xs bg-emerald-600 hover:bg-emerald-700 text-white gap-1"
                            >
                              <Check className="size-3.5" />
                              Setujui
                            </Button>
                            <Button
                              size="sm"
                              variant="outline"
                              onClick={() => handleReject(kost.id, kost.name)}
                              className="h-7 text-xs text-rose-600 border-rose-500/30 hover:bg-rose-50 dark:hover:bg-rose-950/40 gap-1"
                            >
                              <X className="size-3.5" />
                              Tolak
                            </Button>
                          </>
                        )}

                        {kost.status === "Rejected" && (
                          <Button
                            size="sm"
                            variant="outline"
                            onClick={() => handleApprove(kost.id, kost.name)}
                            className="h-7 text-xs text-emerald-600 border-emerald-500/30 hover:bg-emerald-50"
                          >
                            Setujui Ulang
                          </Button>
                        )}

                        {kost.status === "Published" && (
                          <Button
                            size="sm"
                            variant="ghost"
                            onClick={() => handleReject(kost.id, kost.name)}
                            className="h-7 text-xs text-amber-600 hover:bg-amber-50 dark:hover:bg-amber-950/40"
                          >
                            Nonaktifkan
                          </Button>
                        )}

                        <Button
                          size="icon"
                          variant="ghost"
                          onClick={() => handleDelete(kost.id, kost.name)}
                          className="size-7 text-muted-foreground hover:text-destructive"
                          title="Hapus Listing"
                        >
                          <Trash2 className="size-3.5" />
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


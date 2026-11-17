import { Button } from "@/components/ui/button";
import {
  Card,
  CardAction,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Check } from "lucide-react";
import { useEffect, useState } from "react";
import type { KostSortBy, KostSortDirection } from "./types";

export interface KostSortDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  sortBy: KostSortBy;
  sortDirection: KostSortDirection;
  onApply: (sortBy: KostSortBy, sortDirection: KostSortDirection) => void;
}

export interface SortOptionItem {
  id: string;
  sortBy: KostSortBy;
  sortDirection: KostSortDirection;
  label: string;
  description: string;
}

export const KOST_SORT_OPTIONS: SortOptionItem[] = [
  {
    id: "distance-asc",
    sortBy: "distance",
    sortDirection: "asc",
    label: "Jarak Terdekat",
    description: "Urutkan dari jarak paling dekat ke kantor pilihan",
  },
  {
    id: "price-asc",
    sortBy: "price",
    sortDirection: "asc",
    label: "Harga Terendah",
    description: "Urutkan dari biaya sewa bulanan paling murah",
  },
  {
    id: "price-desc",
    sortBy: "price",
    sortDirection: "desc",
    label: "Harga Tertinggi",
    description: "Urutkan dari biaya sewa bulanan paling tinggi",
  },
  {
    id: "available-desc",
    sortBy: "available",
    sortDirection: "desc",
    label: "Kamar Terbanyak",
    description: "Urutkan dari sisa kamar kosong terbanyak",
  },
];

export function KostSortDialog({
  open,
  onOpenChange,
  sortBy,
  sortDirection,
  onApply,
}: KostSortDialogProps) {
  const [draft, setDraft] = useState<{
    sortBy: KostSortBy;
    sortDirection: KostSortDirection;
  }>({ sortBy, sortDirection });

  useEffect(() => {
    setDraft({ sortBy, sortDirection });
  }, [sortBy, sortDirection, open]);

  const handleApply = () => {
    onApply(draft.sortBy, draft.sortDirection);
    onOpenChange(false);
  };

  const handleReset = () => {
    setDraft({ sortBy: "distance", sortDirection: "asc" });
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Urutkan Kost</DialogTitle>
          <DialogDescription>
            Pilih cara pengurutan tampilan daftar hunian kost.
          </DialogDescription>
        </DialogHeader>

        <div className="grid gap-2">
          {KOST_SORT_OPTIONS.map((option) => {
            const isSelected =
              draft.sortBy === option.sortBy &&
              draft.sortDirection === option.sortDirection;

            return (
              <Card
                key={option.id}
                size="sm"
                tabIndex={0}
                role="button"
                aria-pressed={isSelected}
                onClick={() =>
                  setDraft({
                    sortBy: option.sortBy,
                    sortDirection: option.sortDirection,
                  })
                }
                onKeyDown={(e) => {
                  if (e.key === "Enter" || e.key === " ") {
                    e.preventDefault();
                    setDraft({
                      sortBy: option.sortBy,
                      sortDirection: option.sortDirection,
                    });
                  }
                }}
                className={`cursor-pointer transition-colors ${
                  isSelected
                    ? "border-primary bg-primary/5 ring-1 ring-primary"
                    : "hover:bg-muted/50"
                }`}
              >
                <CardHeader>
                  <CardTitle>{option.label}</CardTitle>
                  <CardDescription>{option.description}</CardDescription>
                  {isSelected && (
                    <CardAction>
                      <Check className="size-4 text-primary" />
                    </CardAction>
                  )}
                </CardHeader>
              </Card>
            );
          })}
        </div>

        <DialogFooter>
          <Button type="button" variant="outline" onClick={handleReset}>
            Reset
          </Button>
          <Button type="button" variant="default" onClick={handleApply}>
            Terapkan
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}

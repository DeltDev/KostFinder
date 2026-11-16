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
import type { KostSortOption } from "./types";

export interface KostSortDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  value: KostSortOption;
  onApply: (value: KostSortOption) => void;
}

export const KOST_SORT_OPTIONS = [
  {
    value: "distance-asc" as const,
    label: "Jarak Terdekat",
    description: "Urutkan dari jarak paling dekat ke kantor pilihan",
  },
  {
    value: "price-asc" as const,
    label: "Harga Terendah",
    description: "Urutkan dari biaya sewa bulanan paling murah",
  },
  {
    value: "price-desc" as const,
    label: "Harga Tertinggi",
    description: "Urutkan dari biaya sewa bulanan paling tinggi",
  },
  {
    value: "available-desc" as const,
    label: "Kamar Terbanyak",
    description: "Urutkan dari sisa kamar kosong terbanyak",
  },
];

export function KostSortDialog({
  open,
  onOpenChange,
  value,
  onApply,
}: KostSortDialogProps) {
  const [draftSort, setDraftSort] = useState<KostSortOption>(value);

  useEffect(() => {
    setDraftSort(value);
  }, [value, open]);

  const handleApply = () => {
    onApply(draftSort);
    onOpenChange(false);
  };

  const handleReset = () => {
    setDraftSort("distance-asc");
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
            const isSelected = draftSort === option.value;
            return (
              <Card
                key={option.value}
                size="sm"
                tabIndex={0}
                role="button"
                aria-pressed={isSelected}
                onClick={() => setDraftSort(option.value)}
                onKeyDown={(e) => {
                  if (e.key === "Enter" || e.key === " ") {
                    e.preventDefault();
                    setDraftSort(option.value);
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

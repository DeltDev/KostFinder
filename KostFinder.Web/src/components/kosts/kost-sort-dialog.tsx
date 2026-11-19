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
import { publicKostMessages } from "@/i18n/messages/public-kosts";
import { Check } from "lucide-react";
import { useEffect, useState } from "react";
import { useIntl, type MessageDescriptor } from "react-intl";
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
  label: MessageDescriptor;
  description: MessageDescriptor;
}

export const KOST_SORT_OPTIONS: SortOptionItem[] = [
  {
    id: "distance-asc",
    sortBy: "distance",
    sortDirection: "asc",
    label: publicKostMessages.sortDistanceAsc,
    description: publicKostMessages.sortDistanceAscDescription,
  },
  {
    id: "price-asc",
    sortBy: "price",
    sortDirection: "asc",
    label: publicKostMessages.sortPriceAsc,
    description: publicKostMessages.sortPriceAscDescription,
  },
  {
    id: "price-desc",
    sortBy: "price",
    sortDirection: "desc",
    label: publicKostMessages.sortPriceDesc,
    description: publicKostMessages.sortPriceDescDescription,
  },
  {
    id: "available-desc",
    sortBy: "available",
    sortDirection: "desc",
    label: publicKostMessages.sortAvailableDesc,
    description: publicKostMessages.sortAvailableDescDescription,
  },
];

export function KostSortDialog({
  open,
  onOpenChange,
  sortBy,
  sortDirection,
  onApply,
}: KostSortDialogProps) {
  const intl = useIntl();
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
          <DialogTitle>
            {intl.formatMessage(publicKostMessages.sortDialogTitle)}
          </DialogTitle>
          <DialogDescription>
            {intl.formatMessage(publicKostMessages.sortDialogDescription)}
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
                  <CardTitle>{intl.formatMessage(option.label)}</CardTitle>
                  <CardDescription>
                    {intl.formatMessage(option.description)}
                  </CardDescription>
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
            {intl.formatMessage(publicKostMessages.commonReset)}
          </Button>
          <Button type="button" variant="default" onClick={handleApply}>
            {intl.formatMessage(publicKostMessages.sortDialogApply)}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}

import {
  Card,
  CardContent,
  CardFooter,
  CardHeader,
} from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import { manageKostMessages } from "@/i18n/messages/manage-kosts";
import { Building2 } from "lucide-react";
import { useIntl } from "react-intl";
import { ManageKostCard } from "./manage-kost-card";
import type { ManagedKost, ManageListingStatus } from "./types";

export interface ManageKostGridViewProps {
  kosts: ManagedKost[];
  isLoading?: boolean;
  canAssignOwner?: boolean;
  onAssignOwner?: (kost: ManagedKost) => void;
  onToggleStatus?: (id: string, currentStatus?: ManageListingStatus) => void;
  onDeleteKost?: (kost: ManagedKost) => void;
  canDeleteKost?: (kost: ManagedKost) => boolean;
}

export function ManageKostGridView({
  kosts,
  isLoading = false,
  canAssignOwner = false,
  onAssignOwner,
  onToggleStatus,
  onDeleteKost,
  canDeleteKost,
}: ManageKostGridViewProps) {
  const intl = useIntl();

  return (
    <div>
      {isLoading ? (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {Array.from({ length: 3 }).map((_, idx) => (
            <Card key={idx} className="pt-0 overflow-hidden justify-between">
              <div>
                <Skeleton className="aspect-[16/9] w-full rounded-none" />
                <CardHeader className="pt-4 px-4 pb-2">
                  <Skeleton className="h-6 w-3/4 mt-1" />
                  <Skeleton className="h-4 w-full mt-1" />
                  <Skeleton className="h-3 w-1/2 mt-1" />
                </CardHeader>
                <CardContent className="px-4 py-3 text-xs flex flex-col gap-2">
                  <div className="flex flex-col gap-1.5 border-t pt-3">
                    <Skeleton className="h-4 w-full" />
                    <Skeleton className="h-4 w-full" />
                    <Skeleton className="h-4 w-full" />
                  </div>
                </CardContent>
              </div>
              <CardFooter className="justify-between border-t p-4 pt-3 bg-muted/10">
                <Skeleton className="h-7 w-20" />
                <Skeleton className="size-8 rounded-lg" />
              </CardFooter>
            </Card>
          ))}
        </div>
      ) : kosts.length === 0 ? (
        <Card className="p-12 text-center text-xs text-muted-foreground">
          <div className="flex flex-col items-center justify-center">
            <Building2 className="size-8 text-muted-foreground mb-3" />
            <h3 className="text-base font-semibold text-foreground">
              {intl.formatMessage(manageKostMessages.listGridEmptyTitle)}
            </h3>
            <p className="text-xs text-muted-foreground max-w-sm mt-1">
              {intl.formatMessage(manageKostMessages.listGridEmptyDescription)}
            </p>
          </div>
        </Card>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {kosts.map((kost) => (
            <ManageKostCard
              key={kost.id}
              kost={kost}
              onToggleStatus={(id, currentStatus) =>
                onToggleStatus?.(id, currentStatus)
              }
              canAssignOwner={canAssignOwner}
              onAssignOwner={onAssignOwner}
              onDeleteKost={onDeleteKost}
              canDeleteKost={canDeleteKost}
            />
          ))}
        </div>
      )}
    </div>
  );
}

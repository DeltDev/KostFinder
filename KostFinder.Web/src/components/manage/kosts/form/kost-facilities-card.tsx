import { Checkbox } from "@/components/ui/checkbox";
import { FormField, FormMessage } from "@/components/ui/form";
import { Label } from "@/components/ui/label";
import { Separator } from "@/components/ui/separator";
import { Skeleton } from "@/components/ui/skeleton";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import type { FacilityDto } from "@/api/types.gen";
import {
  manageKostMessages,
  manageKostValueMessages,
} from "@/i18n/messages/manage-kosts";
import { cn } from "cn";
import { useFormContext } from "react-hook-form";
import { useIntl } from "react-intl";
import type { KostFormValues } from "../kost-form";

export interface FacilityCategoryGroup {
  category: string;
  facilities: FacilityDto[];
}

export interface KostFacilitiesCardProps {
  facilityGroups?: FacilityCategoryGroup[];
  isLoadingFacilities?: boolean;
}

export function KostFacilitiesCard({
  facilityGroups,
  isLoadingFacilities = false,
}: KostFacilitiesCardProps) {
  const intl = useIntl();
  const form = useFormContext<KostFormValues>();

  const categoryMeta: Record<string, { title: string; subtitle: string }> = {
    Room: {
      title: intl.formatMessage(manageKostMessages.facilityCategoryRoomTitle),
      subtitle: intl.formatMessage(
        manageKostMessages.facilityCategoryRoomSubtitle,
      ),
    },
    Shared: {
      title: intl.formatMessage(manageKostMessages.facilityCategorySharedTitle),
      subtitle: intl.formatMessage(
        manageKostMessages.facilityCategorySharedSubtitle,
      ),
    },
    Environment: {
      title: intl.formatMessage(
        manageKostMessages.facilityCategoryEnvironmentTitle,
      ),
      subtitle: intl.formatMessage(
        manageKostMessages.facilityCategoryEnvironmentSubtitle,
      ),
    },
    Policy: {
      title: intl.formatMessage(manageKostMessages.facilityCategoryPolicyTitle),
      subtitle: intl.formatMessage(
        manageKostMessages.facilityCategoryPolicySubtitle,
      ),
    },
  };

  return (
    <Card>
      <CardHeader>
        <CardTitle>
          {intl.formatMessage(manageKostMessages.formFacilitiesTitle)}
        </CardTitle>
        <CardDescription>
          {intl.formatMessage(manageKostMessages.formFacilitiesDescription)}
        </CardDescription>
      </CardHeader>
      <CardContent className="flex flex-col gap-6">
        <FormField
          control={form.control}
          name="facilityIds"
          render={({ field }) => (
            <div className="flex flex-col gap-6">
              {isLoadingFacilities ? (
                <div className="flex flex-col gap-4">
                  <Skeleton className="h-5 w-40" />
                  <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                    <Skeleton className="h-12 w-full" />
                    <Skeleton className="h-12 w-full" />
                    <Skeleton className="h-12 w-full" />
                    <Skeleton className="h-12 w-full" />
                  </div>
                </div>
              ) : !facilityGroups || facilityGroups.length === 0 ? (
                <p className="text-sm text-muted-foreground">
                  {intl.formatMessage(manageKostMessages.formFacilitiesEmpty)}
                </p>
              ) : (
                facilityGroups.map((group, groupIdx) => {
                  const categoryKey = group.category ?? "";
                  const meta = categoryMeta[categoryKey] ?? {
                    title: intl.formatMessage(
                      manageKostValueMessages.facilityCategoryFallbackTitle,
                      { category: categoryKey },
                    ),
                    subtitle: intl.formatMessage(
                      manageKostValueMessages.facilityCategoryFallbackSubtitle,
                      { category: categoryKey },
                    ),
                  };
                  const facilities = group.facilities ?? [];
                  if (facilities.length === 0) return null;

                  return (
                    <div
                      key={categoryKey || groupIdx}
                      className="flex flex-col gap-3"
                    >
                      {groupIdx > 0 && <Separator className="mb-3" />}
                      <div className="flex flex-col gap-0.5">
                        <Label className="text-sm font-semibold">
                          {meta.title}
                        </Label>
                        <span className="text-sm text-muted-foreground">
                          {meta.subtitle}
                        </span>
                      </div>

                      <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                        {facilities.map((facility) => {
                          if (typeof facility.id !== "number") return null;
                          const facilityId = facility.id;
                          const isChecked = field.value?.includes(facilityId);

                          return (
                            <div
                              key={facilityId}
                              className={cn(
                                "flex items-center gap-3 rounded-lg border p-3 cursor-pointer transition-colors",
                                isChecked
                                  ? "border-primary bg-primary/5 font-medium"
                                  : "hover:bg-muted/50",
                              )}
                              onClick={() => {
                                const current = field.value ?? [];
                                const next = isChecked
                                  ? current.filter((id) => id !== facilityId)
                                  : [...current, facilityId];
                                field.onChange(next);
                              }}
                            >
                              <Checkbox
                                checked={isChecked}
                                onCheckedChange={(checked) => {
                                  const current = field.value ?? [];
                                  const next = checked
                                    ? [...current, facilityId]
                                    : current.filter((id) => id !== facilityId);
                                  field.onChange(next);
                                }}
                              />
                              <span className="text-sm">{facility.name}</span>
                            </div>
                          );
                        })}
                      </div>
                    </div>
                  );
                })
              )}
              <FormMessage />
            </div>
          )}
        />
      </CardContent>
    </Card>
  );
}

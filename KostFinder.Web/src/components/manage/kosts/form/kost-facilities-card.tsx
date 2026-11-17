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
import { FACILITY_CATEGORY_META } from "@/constants";
import type { FacilityDto } from "@/api/types.gen";
import { cn } from "cn";
import { useFormContext } from "react-hook-form";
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
  const form = useFormContext<KostFormValues>();

  return (
    <Card>
      <CardHeader>
        <CardTitle>3. Fasilitas & Kebijakan Kost</CardTitle>
        <CardDescription>
          Pilih fasilitas dan ketentuan sewa yang disediakan, dikelompokkan
          berdasarkan kategori master data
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
                  Tidak ada data fasilitas yang tersedia dari server.
                </p>
              ) : (
                facilityGroups.map((group, groupIdx) => {
                  const categoryKey = group.category ?? "";
                  const meta = FACILITY_CATEGORY_META[categoryKey] ?? {
                    title: `Fasilitas ${categoryKey}`,
                    subtitle: `Daftar fasilitas untuk kategori ${categoryKey}`,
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

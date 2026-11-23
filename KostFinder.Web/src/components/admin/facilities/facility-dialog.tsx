import type { CreateFacilityDto, UpdateFacilityDto } from "@/api/types.gen";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Field, FieldGroup, FieldLabel } from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { adminMessages } from "@/i18n/messages/admin";
import { commonMessages } from "@/i18n/messages/common";
import { Loader2 } from "lucide-react";
import { useEffect, useState } from "react";
import { useIntl } from "react-intl";
import type { AdminFacility } from "@/components/admin";
import { normalizeIconName } from "./facility-icon";
import { FacilityIconPicker } from "./facility-icon-picker";

export interface FacilityDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  facility: AdminFacility | null;
  onCreate: (input: CreateFacilityDto) => Promise<void>;
  onUpdate: (id: number, input: UpdateFacilityDto) => Promise<void>;
}

const FACILITY_CATEGORY_VALUES: AdminFacility["category"][] = [
  "Room",
  "Shared",
  "Environment",
  "Policy",
];

const FACILITY_CATEGORY_MESSAGE_KEYS = {
  Room: "facilitiesDialogCategoryRoom",
  Shared: "facilitiesDialogCategoryShared",
  Policy: "facilitiesDialogCategoryPolicy",
  Environment: "facilitiesDialogCategoryEnvironment",
} as const;

export function FacilityDialog({
  open,
  onOpenChange,
  facility,
  onCreate,
  onUpdate,
}: FacilityDialogProps) {
  const intl = useIntl();
  const [facilityName, setFacilityName] = useState("");
  const [category, setCategory] = useState<AdminFacility["category"]>("Room");
  const [icon, setIcon] = useState<string>("sparkles");
  const [isSaving, setIsSaving] = useState(false);

  const facilityCategoryLabels = FACILITY_CATEGORY_VALUES.reduce(
    (labels, value) => {
      labels[value] = intl.formatMessage(
        adminMessages[FACILITY_CATEGORY_MESSAGE_KEYS[value]],
      );
      return labels;
    },
    {} as Record<AdminFacility["category"], string>,
  );

  useEffect(() => {
    if (open) {
      if (facility) {
        setFacilityName(facility.name);
        setCategory(facility.category);
        setIcon(normalizeIconName(facility.iconName) || "sparkles");
      } else {
        setFacilityName("");
        setCategory("Room");
        setIcon("sparkles");
      }
    }
  }, [open, facility]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!facilityName.trim() || isSaving) return;

    try {
      setIsSaving(true);
      if (facility) {
        await onUpdate(facility.id, {
          name: facilityName.trim(),
          iconName: icon,
          facilityCategory: category,
        });
      } else {
        await onCreate({
          name: facilityName.trim(),
          iconName: icon,
          facilityCategory: category,
        });
      }
      onOpenChange(false);
    } catch {
      // Failure is reported by the page-level mutation toast; keep the dialog open.
    } finally {
      setIsSaving(false);
    }
  };

  const isEditing = facility !== null;

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-md">
        <form onSubmit={handleSubmit} className="flex flex-col gap-4">
          <DialogHeader>
            <DialogTitle>
              {isEditing
                ? intl.formatMessage(adminMessages.facilitiesDialogEditTitle)
                : intl.formatMessage(adminMessages.facilitiesDialogCreateTitle)}
            </DialogTitle>
            <DialogDescription>
              {isEditing
                ? intl.formatMessage(
                    adminMessages.facilitiesDialogEditDescription,
                  )
                : intl.formatMessage(
                    adminMessages.facilitiesDialogCreateDescription,
                  )}
            </DialogDescription>
          </DialogHeader>

          <FieldGroup>
            <Field>
              <FieldLabel htmlFor="facility-name">
                {intl.formatMessage(adminMessages.facilitiesDialogNameLabel)}
              </FieldLabel>
              <Input
                id="facility-name"
                value={facilityName}
                onChange={(e) => setFacilityName(e.target.value)}
                placeholder={intl.formatMessage(
                  adminMessages.facilitiesDialogNamePlaceholder,
                )}
                required
              />
            </Field>

            <Field>
              <FieldLabel htmlFor="facility-category">
                {intl.formatMessage(adminMessages.facilitiesDialogCategoryLabel)}
              </FieldLabel>
              <Select
                items={facilityCategoryLabels}
                value={category}
                onValueChange={(val) => {
                  if (val) {
                    setCategory(val as AdminFacility["category"]);
                  }
                }}
              >
                <SelectTrigger id="facility-category" className="w-full">
                  <SelectValue
                    placeholder={intl.formatMessage(
                      adminMessages.facilitiesDialogCategoryPlaceholder,
                    )}
                  >
                    {(value: string | null) =>
                      value
                        ? facilityCategoryLabels[
                            value as AdminFacility["category"]
                          ]
                        : intl.formatMessage(
                            adminMessages.facilitiesDialogCategoryPlaceholder,
                          )
                    }
                  </SelectValue>
                </SelectTrigger>
                <SelectContent>
                  <SelectGroup>
                    {FACILITY_CATEGORY_VALUES.map((value) => (
                      <SelectItem key={value} value={value}>
                        {facilityCategoryLabels[value]}
                      </SelectItem>
                    ))}
                  </SelectGroup>
                </SelectContent>
              </Select>
            </Field>

            <Field>
              <FieldLabel>
                {intl.formatMessage(adminMessages.facilitiesDialogIconLabel)}
              </FieldLabel>
              <FacilityIconPicker value={icon} onChange={setIcon} />
            </Field>
          </FieldGroup>

          <DialogFooter>
            <Button
              type="button"
              variant="outline"
              onClick={() => onOpenChange(false)}
            >
              {intl.formatMessage(commonMessages.cancel)}
            </Button>
            <Button type="submit" disabled={isSaving}>
              {isSaving && (
                <Loader2 className="animate-spin" data-icon="inline-start" />
              )}
              {isEditing
                ? intl.formatMessage(adminMessages.saveChanges)
                : intl.formatMessage(adminMessages.facilitiesDialogSaveCreate)}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}

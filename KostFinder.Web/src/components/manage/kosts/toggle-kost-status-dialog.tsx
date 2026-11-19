import {
  getApiKostsManageQueryKey,
  getApiKostsManageSummaryQueryKey,
  patchApiKostsByIdStatusMutation,
} from "@/api/@tanstack/react-query.gen";
import type { PublicationStatus } from "@/api/types.gen";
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
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { toast } from "@/components/ui/toast";
import { commonMessages } from "@/i18n/messages/common";
import {
  manageKostMessages,
  manageKostValueMessages,
} from "@/i18n/messages/manage-kosts";
import { getErrorMessage } from "@/lib/error";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Loader2 } from "lucide-react";
import { useEffect, useState } from "react";
import { useIntl } from "react-intl";
import type { ManagedKost } from "./types";

export interface ToggleKostStatusDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  kost: ManagedKost | null;
}

export function ToggleKostStatusDialog({
  open,
  onOpenChange,
  kost,
}: ToggleKostStatusDialogProps) {
  const intl = useIntl();
  const queryClient = useQueryClient();
  const [selectedStatus, setSelectedStatus] =
    useState<PublicationStatus>("Private");

  const statusLabels: Record<PublicationStatus, string> = {
    Public: intl.formatMessage(manageKostMessages.statusPublic),
    Private: intl.formatMessage(manageKostMessages.statusPrivate),
  };

  useEffect(() => {
    if (kost) {
      setSelectedStatus((kost.status as PublicationStatus) || "Private");
    }
  }, [kost, open]);

  const updateStatusMutation = useMutation({
    ...patchApiKostsByIdStatusMutation(),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: getApiKostsManageQueryKey() });
      queryClient.invalidateQueries({
        queryKey: getApiKostsManageSummaryQueryKey(),
      });
      toast.add({
        title: intl.formatMessage(manageKostMessages.statusDialogSuccessTitle),
        description: intl.formatMessage(
          manageKostValueMessages.statusDialogSuccessDescription,
          {
            kostName:
              kost?.name ||
              intl.formatMessage(manageKostMessages.statusDialogFallbackName),
            status: statusLabels[selectedStatus],
          },
        ),
        type: "success",
      });
      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(manageKostMessages.statusDialogErrorTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(manageKostMessages.statusDialogErrorDescription),
        ),
        type: "error",
      });
    },
  });

  const handleSave = () => {
    if (!kost?.id) return;

    updateStatusMutation.mutate({
      path: { id: kost.id },
      body: { status: selectedStatus },
    });
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>
            {intl.formatMessage(manageKostMessages.statusDialogTitle)}
          </DialogTitle>
          <DialogDescription>
            {intl.formatMessage(
              manageKostMessages.statusDialogDescriptionPrefix,
            )}{" "}
            <strong>
              {kost?.name ||
                intl.formatMessage(manageKostMessages.statusDialogFallbackName)}
            </strong>
            .
          </DialogDescription>
        </DialogHeader>

        <FieldGroup className="py-2">
          <Field>
            <FieldLabel>
              {intl.formatMessage(manageKostMessages.statusDialogLabel)}
            </FieldLabel>
            <Select
              value={selectedStatus}
              onValueChange={(val) => {
                if (val === "Public" || val === "Private") {
                  setSelectedStatus(val);
                }
              }}
            >
              <SelectTrigger className="w-full">
                <SelectValue
                  placeholder={intl.formatMessage(
                    manageKostMessages.statusDialogPlaceholder,
                  )}
                >
                  {(value: string | null) =>
                    value
                      ? (statusLabels[value as PublicationStatus] ?? value)
                      : intl.formatMessage(
                          manageKostMessages.statusDialogPlaceholder,
                        )
                  }
                </SelectValue>
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="Public">
                  {intl.formatMessage(manageKostMessages.statusPublic)}
                </SelectItem>
                <SelectItem value="Private">
                  {intl.formatMessage(manageKostMessages.statusPrivate)}
                </SelectItem>
              </SelectContent>
            </Select>
          </Field>
        </FieldGroup>

        <DialogFooter className="gap-2 sm:gap-0">
          <Button
            variant="outline"
            disabled={updateStatusMutation.isPending}
            onClick={() => onOpenChange(false)}
          >
            {intl.formatMessage(commonMessages.cancel)}
          </Button>
          <Button
            onClick={handleSave}
            disabled={updateStatusMutation.isPending}
          >
            {updateStatusMutation.isPending && (
              <Loader2 className="size-4 animate-spin mr-2" />
            )}
            {intl.formatMessage(manageKostMessages.statusDialogSave)}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}

import {
  getApiKostsManageQueryKey,
  getApiKostsManageSummaryQueryKey,
  getApiUsersKostOwnersOptions,
  patchApiKostsByIdOwnerMutation,
} from "@/api/@tanstack/react-query.gen";
import type { KostOwnerOptionDto } from "@/api/types.gen";
import {
  Alert,
  AlertAction,
  AlertDescription,
  AlertTitle,
} from "@/components/ui/alert";
import { Button } from "@/components/ui/button";
import {
  Combobox,
  ComboboxContent,
  ComboboxEmpty,
  ComboboxInput,
  ComboboxItem,
  ComboboxList,
} from "@/components/ui/combobox";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import {
  Field,
  FieldDescription,
  FieldGroup,
  FieldLabel,
} from "@/components/ui/field";
import { toast } from "@/components/ui/toast";
import { commonMessages } from "@/i18n/messages/common";
import {
  manageKostMessages,
  manageKostValueMessages,
} from "@/i18n/messages/manage-kosts";
import { getErrorMessage } from "@/lib/error";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { AlertCircle, Loader2 } from "lucide-react";
import { useEffect, useState } from "react";
import { useIntl } from "react-intl";
import type { ManagedKost } from "./types";

interface KostOwnerOption {
  id: string;
  fullName: string;
  email: string;
}

export interface AssignOwnerDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  kost: ManagedKost | null;
}

export function AssignOwnerDialog({
  open,
  onOpenChange,
  kost,
}: AssignOwnerDialogProps) {
  const intl = useIntl();
  const queryClient = useQueryClient();
  const [selectedOwnerId, setSelectedOwnerId] = useState<string>("unassigned");

  const unassignedOwner: KostOwnerOption = {
    id: "unassigned",
    fullName: intl.formatMessage(manageKostMessages.assignUnassignedOwner),
    email: "",
  };

  useEffect(() => {
    if (kost) {
      setSelectedOwnerId(kost.ownerId ?? "unassigned");
    } else {
      setSelectedOwnerId("unassigned");
    }
  }, [kost, open]);

  const ownersQuery = useQuery({
    ...getApiUsersKostOwnersOptions(),
    enabled: open,
  });

  const ownerOptions: KostOwnerOption[] = (ownersQuery.data ?? [])
    .filter(
      (owner): owner is KostOwnerOptionDto & { id: string } =>
        Boolean(owner.id),
    )
    .map((owner) => ({
      id: owner.id,
      fullName:
        owner.fullName?.trim() ||
        intl.formatMessage(manageKostMessages.assignNoName),
      email: owner.email?.trim() || "",
    }));

  if (
    kost?.ownerId &&
    !ownerOptions.some((owner) => owner.id === kost.ownerId)
  ) {
    ownerOptions.unshift({
      id: kost.ownerId,
      fullName:
        kost.ownerName?.trim() ||
        intl.formatMessage(manageKostMessages.assignCurrentOwner),
      email: "",
    });
  }

  const comboboxItems = [unassignedOwner, ...ownerOptions];

  const selectedOwner =
    comboboxItems.find((owner) => owner.id === selectedOwnerId) ?? null;

  const assignOwnerMutation = useMutation({
    ...patchApiKostsByIdOwnerMutation(),
    onSuccess: (data, variables) => {
      queryClient.invalidateQueries({ queryKey: getApiKostsManageQueryKey() });
      queryClient.invalidateQueries({
        queryKey: getApiKostsManageSummaryQueryKey(),
      });

      const isAssigned = Boolean(variables.body?.ownerId);
      const kostName =
        kost?.name || intl.formatMessage(manageKostMessages.cardFallbackName);

      toast.add({
        title: intl.formatMessage(
          isAssigned
            ? manageKostMessages.assignLinkedTitle
            : manageKostMessages.assignUnlinkedTitle,
        ),
        description: isAssigned
          ? intl.formatMessage(
              manageKostValueMessages.assignLinkedDescription,
              {
                kostName,
                ownerName:
                  data?.ownerName ||
                  intl.formatMessage(manageKostMessages.assignNewOwner),
              },
            )
          : intl.formatMessage(
              manageKostValueMessages.assignUnlinkedDescription,
              { kostName },
            ),
        type: "success",
      });
      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(manageKostMessages.assignErrorTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(manageKostMessages.assignErrorDescription),
        ),
        type: "error",
      });
    },
  });

  const handleSave = () => {
    if (!kost?.id || assignOwnerMutation.isPending) return;

    const targetOwner = ownerOptions.find(
      (owner) => owner.id === selectedOwnerId,
    );

    assignOwnerMutation.mutate({
      path: { id: kost.id },
      body: { ownerId: targetOwner?.id ?? null },
    });
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>
            {intl.formatMessage(manageKostMessages.assignTitle)}
          </DialogTitle>
          <DialogDescription>
            {intl.formatMessage(manageKostMessages.assignDescriptionPrefix)}{" "}
            <strong>{kost?.name}</strong>{" "}
            {intl.formatMessage(manageKostMessages.assignDescriptionSuffix)}
          </DialogDescription>
        </DialogHeader>

        <FieldGroup>
          <Field>
            <FieldLabel htmlFor="assign-owner-combobox">
              {intl.formatMessage(manageKostMessages.assignOwnerLabel)}
            </FieldLabel>
            <Combobox
              items={comboboxItems}
              value={selectedOwner}
              onValueChange={(owner) =>
                setSelectedOwnerId(owner?.id ?? "unassigned")
              }
              itemToStringLabel={(owner) => owner?.fullName ?? ""}
              isItemEqualToValue={(a, b) => a?.id === b?.id}
              autoHighlight
            >
              <ComboboxInput
                id="assign-owner-combobox"
                placeholder={intl.formatMessage(
                  ownersQuery.isLoading
                    ? manageKostMessages.assignLoading
                    : manageKostMessages.assignPlaceholder,
                )}
                disabled={ownersQuery.isLoading}
              />
              <ComboboxContent>
                <ComboboxEmpty>
                  {intl.formatMessage(manageKostMessages.assignEmpty)}
                </ComboboxEmpty>
                <ComboboxList>
                  {(owner: KostOwnerOption) => (
                    <ComboboxItem key={owner.id} value={owner}>
                      {owner.email
                        ? `${owner.fullName} (${owner.email})`
                        : owner.fullName}
                    </ComboboxItem>
                  )}
                </ComboboxList>
              </ComboboxContent>
            </Combobox>

            {ownersQuery.isError && (
              <Alert variant="destructive">
                <AlertCircle />
                <AlertTitle>
                  {intl.formatMessage(manageKostMessages.assignLoadErrorTitle)}
                </AlertTitle>
                <AlertDescription>
                  {getErrorMessage(
                    ownersQuery.error,
                    intl.formatMessage(
                      manageKostMessages.assignLoadErrorDescription,
                    ),
                  )}
                </AlertDescription>
                <AlertAction>
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => ownersQuery.refetch()}
                    disabled={ownersQuery.isFetching}
                  >
                    {intl.formatMessage(manageKostMessages.assignRetry)}
                  </Button>
                </AlertAction>
              </Alert>
            )}

            {ownersQuery.isSuccess && ownerOptions.length === 0 && (
              <FieldDescription>
                {intl.formatMessage(manageKostMessages.assignNoOwners)}
              </FieldDescription>
            )}
          </Field>
        </FieldGroup>

        <DialogFooter>
          <Button
            variant="outline"
            onClick={() => onOpenChange(false)}
            disabled={assignOwnerMutation.isPending}
          >
            {intl.formatMessage(commonMessages.cancel)}
          </Button>
          <Button
            onClick={handleSave}
            disabled={ownersQuery.isLoading || assignOwnerMutation.isPending}
          >
            {assignOwnerMutation.isPending && (
              <Loader2 className="animate-spin" data-icon="inline-start" />
            )}
            {intl.formatMessage(manageKostMessages.assignSave)}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}

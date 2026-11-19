import {
  getApiKostsQueryKey,
  getApiOfficesManageQueryKey,
  getApiOfficesManageSummaryQueryKey,
  getApiOfficesQueryKey,
  postApiOfficesMutation,
} from "@/api/@tanstack/react-query.gen";
import { Button } from "@/components/ui/button";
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
  FieldError,
  FieldGroup,
  FieldLabel,
} from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import { toast } from "@/components/ui/toast";
import {
  adminMessages,
  adminValueMessages,
} from "@/i18n/messages/admin";
import { commonMessages } from "@/i18n/messages/common";
import { getErrorMessage } from "@/lib/error";
import { extractCoordsFromGmapsUrl } from "@/lib/gmaps";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Loader2 } from "lucide-react";
import { useState } from "react";
import { useForm } from "react-hook-form";
import { useIntl } from "react-intl";
import {
  createOfficeSchema,
  type CreateOfficeFormValues,
} from "./create-office-dialog.schema";

export interface CreateOfficeDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
}

export function CreateOfficeDialog({
  open,
  onOpenChange,
}: CreateOfficeDialogProps) {
  const intl = useIntl();
  const queryClient = useQueryClient();
  const [gmapsUrl, setGmapsUrl] = useState("");

  const {
    register,
    handleSubmit,
    setValue,
    reset,
    formState: { errors },
  } = useForm<CreateOfficeFormValues>({
    resolver: zodResolver(createOfficeSchema),
    defaultValues: {
      name: "",
      city: "",
      address: "",
      latitude: "",
      longitude: "",
    },
  });

  const resetDialogForm = () => {
    reset();
    setGmapsUrl("");
  };

  const createOfficeMutation = useMutation({
    ...postApiOfficesMutation(),
    onSuccess: (data, variables) => {
      queryClient.invalidateQueries({ queryKey: getApiOfficesManageQueryKey() });
      queryClient.invalidateQueries({
        queryKey: getApiOfficesManageSummaryQueryKey(),
      });
      queryClient.invalidateQueries({ queryKey: getApiOfficesQueryKey() });
      queryClient.invalidateQueries({ queryKey: getApiKostsQueryKey() });

      toast.add({
        title: intl.formatMessage(adminMessages.officesToastCreateTitle),
        description: intl.formatMessage(
          adminValueMessages.officesToastSaveDescription,
          { name: data.name ?? variables.body?.name ?? "" },
        ),
        type: "success",
      });

      resetDialogForm();
      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(adminMessages.officesToastCreateErrorTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(adminMessages.officesToastCreateErrorFallback),
        ),
        type: "error",
      });
    },
  });

  const handleGmapsUrlChange = (url: string) => {
    setGmapsUrl(url);
    const coords = extractCoordsFromGmapsUrl(url);
    if (!coords) return;

    setValue("latitude", String(coords.lat), {
      shouldValidate: true,
      shouldDirty: true,
    });
    setValue("longitude", String(coords.lng), {
      shouldValidate: true,
      shouldDirty: true,
    });

    toast.add({
      title: intl.formatMessage(adminMessages.officesToastCoordsTitle),
      description: intl.formatMessage(
        adminValueMessages.officesToastCoordsDescription,
        { latitude: coords.lat, longitude: coords.lng },
      ),
      type: "success",
    });
  };

  const onSubmit = (values: CreateOfficeFormValues) => {
    createOfficeMutation.mutate({
      body: {
        name: values.name.trim(),
        city: values.city.trim(),
        address: values.address.trim(),
        latitude: Number(values.latitude),
        longitude: Number(values.longitude),
      },
    });
  };

  return (
    <Dialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (!createOfficeMutation.isPending) {
          onOpenChange(nextOpen);
          if (!nextOpen) {
            resetDialogForm();
          }
        }
      }}
    >
      <DialogContent className="sm:max-w-lg">
        <form
          onSubmit={handleSubmit(onSubmit)}
          noValidate
          className="flex flex-col gap-4"
        >
          <DialogHeader>
            <DialogTitle>
              {intl.formatMessage(adminMessages.officesCreateDialogTitle)}
            </DialogTitle>
            <DialogDescription>
              {intl.formatMessage(
                adminMessages.officesCreateDialogDescription,
              )}
            </DialogDescription>
          </DialogHeader>

          <FieldGroup className="gap-4">
            <Field data-invalid={!!errors.name}>
              <FieldLabel htmlFor="office-name">
                {intl.formatMessage(adminMessages.officesFormNameLabel)}
              </FieldLabel>
              <Input
                id="office-name"
                placeholder={intl.formatMessage(
                  adminMessages.officesFormNamePlaceholder,
                )}
                disabled={createOfficeMutation.isPending}
                aria-invalid={!!errors.name}
                autoFocus
                {...register("name")}
              />
              {errors.name?.message && (
                <FieldError errors={[{ message: errors.name.message }]} />
              )}
            </Field>

            <Field data-invalid={!!errors.city}>
              <FieldLabel htmlFor="office-city">
                {intl.formatMessage(adminMessages.officesFormCityLabel)}
              </FieldLabel>
              <Input
                id="office-city"
                placeholder={intl.formatMessage(
                  adminMessages.officesFormCityPlaceholder,
                )}
                disabled={createOfficeMutation.isPending}
                aria-invalid={!!errors.city}
                {...register("city")}
              />
              {errors.city?.message && (
                <FieldError errors={[{ message: errors.city.message }]} />
              )}
            </Field>

            <Field data-invalid={!!errors.address}>
              <FieldLabel htmlFor="office-address">
                {intl.formatMessage(adminMessages.officesFormAddressLabel)}
              </FieldLabel>
              <Textarea
                id="office-address"
                rows={3}
                placeholder={intl.formatMessage(
                  adminMessages.officesFormAddressPlaceholder,
                )}
                disabled={createOfficeMutation.isPending}
                aria-invalid={!!errors.address}
                {...register("address")}
              />
              {errors.address?.message && (
                <FieldError errors={[{ message: errors.address.message }]} />
              )}
            </Field>

            <Field>
              <FieldLabel htmlFor="office-gmaps-url">
                {intl.formatMessage(adminMessages.officesFormGmapsLabel)}
              </FieldLabel>
              <Input
                id="office-gmaps-url"
                type="url"
                value={gmapsUrl}
                onChange={(e) => handleGmapsUrlChange(e.target.value)}
                placeholder={intl.formatMessage(
                  adminMessages.officesFormGmapsPlaceholder,
                )}
                disabled={createOfficeMutation.isPending}
              />
              <FieldDescription>
                {intl.formatMessage(
                  adminMessages.officesFormGmapsDescriptionCreate,
                )}
              </FieldDescription>
            </Field>

            <Field data-invalid={!!errors.latitude}>
              <FieldLabel htmlFor="office-latitude">Latitude</FieldLabel>
              <Input
                id="office-latitude"
                inputMode="decimal"
                placeholder="-7.752411"
                disabled={createOfficeMutation.isPending}
                aria-invalid={!!errors.latitude}
                {...register("latitude")}
              />
              {errors.latitude?.message && (
                <FieldError errors={[{ message: errors.latitude.message }]} />
              )}
            </Field>

            <Field data-invalid={!!errors.longitude}>
              <FieldLabel htmlFor="office-longitude">Longitude</FieldLabel>
              <Input
                id="office-longitude"
                inputMode="decimal"
                placeholder="110.391285"
                disabled={createOfficeMutation.isPending}
                aria-invalid={!!errors.longitude}
                {...register("longitude")}
              />
              {errors.longitude?.message && (
                <FieldError
                  errors={[{ message: errors.longitude.message }]}
                />
              )}
            </Field>
          </FieldGroup>

          <DialogFooter>
            <Button
              variant="outline"
              type="button"
              onClick={() => onOpenChange(false)}
              disabled={createOfficeMutation.isPending}
            >
              {intl.formatMessage(commonMessages.cancel)}
            </Button>
            <Button type="submit" disabled={createOfficeMutation.isPending}>
              {createOfficeMutation.isPending && (
                <Loader2 className="animate-spin" data-icon="inline-start" />
              )}
              {intl.formatMessage(adminMessages.save)}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}

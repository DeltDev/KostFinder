import {
  getApiKostsQueryKey,
  getApiOfficesManageQueryKey,
  getApiOfficesManageSummaryQueryKey,
  getApiOfficesQueryKey,
  putApiOfficesByIdMutation,
} from "@/api/@tanstack/react-query.gen";
import type { OfficeResponseDto } from "@/api/types.gen";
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
import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { Textarea } from "@/components/ui/textarea";
import { toast } from "@/components/ui/toast";
import { adminMessages, adminValueMessages } from "@/i18n/messages/admin";
import { commonMessages } from "@/i18n/messages/common";
import { getErrorMessage } from "@/lib/error";
import { extractCoordsFromGmapsUrl } from "@/lib/gmaps";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Loader2 } from "lucide-react";
import { useEffect, useState } from "react";
import { Controller, useForm } from "react-hook-form";
import { useIntl } from "react-intl";
import {
  editOfficeSchema,
  type EditOfficeFormValues,
} from "./edit-office-dialog.schema";

export interface EditOfficeDialogProps {
  open: boolean;
  office: OfficeResponseDto | null;
  onOpenChange: (open: boolean) => void;
}

export function EditOfficeDialog({
  open,
  office,
  onOpenChange,
}: EditOfficeDialogProps) {
  const intl = useIntl();
  const queryClient = useQueryClient();
  const [gmapsUrl, setGmapsUrl] = useState("");

  const statusOptions: Record<EditOfficeFormValues["status"], string> = {
    active: intl.formatMessage(adminMessages.officesStatusActive),
    inactive: intl.formatMessage(adminMessages.officesStatusInactive),
  };

  const {
    control,
    register,
    handleSubmit,
    setValue,
    reset,
    formState: { errors },
  } = useForm<EditOfficeFormValues>({
    resolver: zodResolver(editOfficeSchema),
    defaultValues: {
      name: "",
      city: "",
      address: "",
      latitude: "",
      longitude: "",
      status: "active",
    },
  });

  useEffect(() => {
    if (open && office) {
      reset({
        name: office.name ?? "",
        city: office.city ?? "",
        address: office.address ?? "",
        latitude: office.latitude != null ? String(office.latitude) : "",
        longitude: office.longitude != null ? String(office.longitude) : "",
        status: office.isActive ? "active" : "inactive",
      });
      setGmapsUrl("");
    }
  }, [open, office, reset]);

  const updateOfficeMutation = useMutation({
    ...putApiOfficesByIdMutation(),
    onSuccess: (data, variables) => {
      queryClient.invalidateQueries({ queryKey: getApiOfficesManageQueryKey() });
      queryClient.invalidateQueries({
        queryKey: getApiOfficesManageSummaryQueryKey(),
      });
      queryClient.invalidateQueries({ queryKey: getApiOfficesQueryKey() });
      queryClient.invalidateQueries({ queryKey: getApiKostsQueryKey() });

      toast.add({
        title: intl.formatMessage(adminMessages.officesToastUpdateTitle),
        description: intl.formatMessage(
          adminValueMessages.officesToastSaveDescription,
          { name: data.name ?? variables.body?.name ?? "" },
        ),
        type: "success",
      });

      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(adminMessages.officesToastUpdateErrorTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(adminMessages.officesToastUpdateErrorFallback),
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

  const onSubmit = (values: EditOfficeFormValues) => {
    if (!office?.id) return;

    updateOfficeMutation.mutate({
      path: { id: office.id },
      body: {
        name: values.name.trim(),
        city: values.city.trim(),
        address: values.address.trim(),
        latitude: Number(values.latitude),
        longitude: Number(values.longitude),
        isActive: values.status === "active",
      },
    });
  };

  return (
    <Dialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (!updateOfficeMutation.isPending) {
          onOpenChange(nextOpen);
          if (!nextOpen) {
            reset();
            setGmapsUrl("");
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
              {intl.formatMessage(adminMessages.officesEditDialogTitle)}
            </DialogTitle>
            <DialogDescription>
              {intl.formatMessage(adminMessages.officesEditDialogDescription)}
            </DialogDescription>
          </DialogHeader>

          <FieldGroup className="gap-4">
            <Field data-invalid={!!errors.name}>
              <FieldLabel htmlFor="edit-office-name">
                {intl.formatMessage(adminMessages.officesFormNameLabel)}
              </FieldLabel>
              <Input
                id="edit-office-name"
                placeholder={intl.formatMessage(
                  adminMessages.officesFormNamePlaceholder,
                )}
                disabled={updateOfficeMutation.isPending}
                aria-invalid={!!errors.name}
                autoFocus
                {...register("name")}
              />
              {errors.name?.message && (
                <FieldError errors={[{ message: errors.name.message }]} />
              )}
            </Field>

            <Field data-invalid={!!errors.city}>
              <FieldLabel htmlFor="edit-office-city">
                {intl.formatMessage(adminMessages.officesFormCityLabel)}
              </FieldLabel>
              <Input
                id="edit-office-city"
                placeholder={intl.formatMessage(
                  adminMessages.officesFormCityPlaceholder,
                )}
                disabled={updateOfficeMutation.isPending}
                aria-invalid={!!errors.city}
                {...register("city")}
              />
              {errors.city?.message && (
                <FieldError errors={[{ message: errors.city.message }]} />
              )}
            </Field>

            <Field data-invalid={!!errors.status}>
              <FieldLabel htmlFor="edit-office-status">
                {intl.formatMessage(adminMessages.officesFormStatusLabel)}
              </FieldLabel>
              <Controller
                control={control}
                name="status"
                render={({ field }) => (
                  <Select
                    items={statusOptions}
                    value={field.value}
                    disabled={updateOfficeMutation.isPending}
                    onValueChange={(val) => {
                      if (val) {
                        field.onChange(val);
                      }
                    }}
                  >
                    <SelectTrigger
                      id="edit-office-status"
                      className="w-full"
                      aria-invalid={!!errors.status}
                    >
                      <SelectValue
                        placeholder={intl.formatMessage(
                          adminMessages.officesFormStatusPlaceholder,
                        )}
                      >
                        {(value: string | null) =>
                          value
                            ? (statusOptions[
                                value as EditOfficeFormValues["status"]
                              ] ?? value)
                            : intl.formatMessage(
                                adminMessages.officesFormStatusPlaceholder,
                              )
                        }
                      </SelectValue>
                    </SelectTrigger>
                    <SelectContent>
                      <SelectGroup>
                        <SelectItem value="active">
                          {statusOptions.active}
                        </SelectItem>
                        <SelectItem value="inactive">
                          {statusOptions.inactive}
                        </SelectItem>
                      </SelectGroup>
                    </SelectContent>
                  </Select>
                )}
              />
              {errors.status?.message && (
                <FieldError errors={[{ message: errors.status.message }]} />
              )}
            </Field>

            <Field data-invalid={!!errors.address}>
              <FieldLabel htmlFor="edit-office-address">
                {intl.formatMessage(adminMessages.officesFormAddressLabel)}
              </FieldLabel>
              <Textarea
                id="edit-office-address"
                rows={3}
                placeholder={intl.formatMessage(
                  adminMessages.officesFormAddressPlaceholder,
                )}
                disabled={updateOfficeMutation.isPending}
                aria-invalid={!!errors.address}
                {...register("address")}
              />
              {errors.address?.message && (
                <FieldError errors={[{ message: errors.address.message }]} />
              )}
            </Field>

            <Field>
              <FieldLabel htmlFor="edit-office-gmaps-url">
                {intl.formatMessage(adminMessages.officesFormGmapsLabel)}
              </FieldLabel>
              <Input
                id="edit-office-gmaps-url"
                type="url"
                value={gmapsUrl}
                onChange={(e) => handleGmapsUrlChange(e.target.value)}
                placeholder={intl.formatMessage(
                  adminMessages.officesFormGmapsPlaceholder,
                )}
                disabled={updateOfficeMutation.isPending}
              />
              <FieldDescription>
                {intl.formatMessage(
                  adminMessages.officesFormGmapsDescriptionEdit,
                )}
              </FieldDescription>
            </Field>

            <Field data-invalid={!!errors.latitude}>
              <FieldLabel htmlFor="edit-office-latitude">Latitude</FieldLabel>
              <Input
                id="edit-office-latitude"
                inputMode="decimal"
                placeholder="-7.752411"
                disabled={updateOfficeMutation.isPending}
                aria-invalid={!!errors.latitude}
                {...register("latitude")}
              />
              {errors.latitude?.message && (
                <FieldError errors={[{ message: errors.latitude.message }]} />
              )}
            </Field>

            <Field data-invalid={!!errors.longitude}>
              <FieldLabel htmlFor="edit-office-longitude">
                Longitude
              </FieldLabel>
              <Input
                id="edit-office-longitude"
                inputMode="decimal"
                placeholder="110.391285"
                disabled={updateOfficeMutation.isPending}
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
              disabled={updateOfficeMutation.isPending}
            >
              {intl.formatMessage(commonMessages.cancel)}
            </Button>
            <Button type="submit" disabled={updateOfficeMutation.isPending}>
              {updateOfficeMutation.isPending && (
                <Loader2 className="animate-spin" data-icon="inline-start" />
              )}
              {intl.formatMessage(adminMessages.saveChanges)}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}

import {
  getApiFacilitiesAllOptions,
  getApiKostsByIdQueryKey,
  getApiKostsQueryKey,
  getApiRoomsByIdQueryKey,
  postApiImagesRoomsMutation,
  postApiRoomsMutation,
  putApiRoomsByIdMutation,
} from "@/api/@tanstack/react-query.gen";
import type {
  CreateRoomImageDto,
  FacilityDto,
  RoomDetailResponseDto,
} from "@/api/types.gen";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { Checkbox } from "@/components/ui/checkbox";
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
  FieldError,
  FieldGroup,
  FieldLabel,
} from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import { toast } from "@/components/ui/toast";
import { commonMessages } from "@/i18n/messages/common";
import {
  manageRoomMessages,
  manageRoomValueMessages,
} from "@/i18n/messages/manage-rooms";
import { getErrorMessage } from "@/lib/error";
import { getImageUrl } from "@/lib/image";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useNavigate } from "@tanstack/react-router";
import {
  History,
  ImagePlus,
  Loader2,
  Save,
  Trash2,
  UploadCloud,
} from "lucide-react";
import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { useForm } from "react-hook-form";
import { useIntl } from "react-intl";
import {
  clearRoomDraft,
  formatDraftTime,
  getRoomDraftKey,
  readRoomDraft,
  toRoomFacilityIds,
  toRoomFormValues,
  toRoomImages,
  writeRoomDraft,
  type RoomDraft,
} from "@/lib/room-draft";
import { roomFormSchema, type RoomFormValues } from "./room-form.schema";

export interface RoomFormProps {
  kostId: string;
  roomId?: string;
  initialData?: RoomDetailResponseDto | null;
  kostName?: string;
  availableFacilities?: FacilityDto[];
  onCancel?: () => void;
}

export function RoomForm({
  roomId,
  kostId,
  initialData,
  kostName,
  availableFacilities,
  onCancel,
}: RoomFormProps) {
  const intl = useIntl();
  const isEditing = Boolean(roomId);
  // Draft recovery is only meaningful for a brand-new room. Editing an
  // existing room must never surface the "unsaved changes" prompt when the
  // user navigates back or reconnects without saving.
  const isDraftEnabled = !isEditing;
  const queryClient = useQueryClient();
  const navigate = useNavigate();
  const fileInputRef = useRef<HTMLInputElement>(null);
  const [isDragging, setIsDragging] = useState(false);
  const [isUploadingImages, setIsUploadingImages] = useState(false);

  const draftKey = useMemo(
    () => getRoomDraftKey(kostId, roomId),
    [kostId, roomId],
  );
  const [pendingDraft, setPendingDraft] = useState<RoomDraft | null>(null);
  const [isDraftPromptOpen, setIsDraftPromptOpen] = useState(false);
  // Drafts are only written once the restore prompt is resolved, so the form
  // never overwrites a stored draft with untouched default values.
  const canPersistDraftRef = useRef(false);

  // Fetch facilities if not provided by parent
  const facilitiesQuery = useQuery({
    ...getApiFacilitiesAllOptions({
      query: { categories: ["Room"] },
    }),
    enabled: !availableFacilities || availableFacilities.length === 0,
  });

  const facilities = useMemo(() => {
    if (availableFacilities && availableFacilities.length > 0) {
      return availableFacilities;
    }
    return facilitiesQuery.data ?? [];
  }, [availableFacilities, facilitiesQuery.data]);

  const [facilityIds, setFacilityIds] = useState<number[]>(
    initialData?.facilities && initialData.facilities.length > 0
      ? initialData.facilities
          .map((f) => f.id)
          .filter((id): id is number => id != null)
      : [1, 2],
  );
  const [images, setImages] = useState<CreateRoomImageDto[]>(
    (initialData?.images ?? []).map((img, idx) => ({
      imagePath: img.imagePath,
      thumbnailPath:
        img.thumbnailPath ||
        (img.imagePath ? img.imagePath.replace(/\.webp$/i, "_thumb.webp") : ""),
      caption: img.caption ?? "",
      displayOrder: img.displayOrder ?? idx,
    })),
  );

  const {
    register,
    handleSubmit,
    reset,
    getValues,
    watch,
    formState: { errors },
  } = useForm<RoomFormValues>({
    resolver: zodResolver(roomFormSchema),
    defaultValues: {
      name: initialData?.name ?? "",
      priceMonthly: initialData?.priceMonthly
        ? String(initialData.priceMonthly)
        : "1200000",
      availableRooms:
        initialData?.availableRooms !== undefined
          ? String(initialData.availableRooms)
          : "1",
      length: initialData?.length ? String(initialData.length) : "3.5",
      width: initialData?.width ? String(initialData.width) : "3.0",
      description: initialData?.description ?? "",
    },
  });

  // Apply server data once per room, so a background refetch cannot wipe the
  // user's in-progress edits (or a restored draft).
  const initialDataAppliedRef = useRef<string | null>(null);
  useEffect(() => {
    if (!initialData) return;

    const appliedKey = initialData.id ?? roomId ?? "new";
    if (initialDataAppliedRef.current === appliedKey) return;

    initialDataAppliedRef.current = appliedKey;
    reset(toRoomFormValues(initialData));
    setFacilityIds(toRoomFacilityIds(initialData));
    setImages(toRoomImages(initialData));
  }, [initialData, reset, roomId]);

  // Detect an unsaved draft left behind by a refresh/navigation and offer to resume it.
  useEffect(() => {
    if (!isDraftEnabled) return;

    const draft = readRoomDraft(draftKey);
    if (draft) {
      setPendingDraft(draft);
      setIsDraftPromptOpen(true);
      return;
    }

    canPersistDraftRef.current = true;
  }, [draftKey, isDraftEnabled]);

  // Keep the draft across refresh/reconnect, but drop it when the user leaves
  // this form for another route in the same tab. Edits have no draft at all.
  const isPageUnloadingRef = useRef(false);
  useEffect(() => {
    if (!isDraftEnabled) return;

    const markPageUnloading = () => {
      isPageUnloadingRef.current = true;
    };

    window.addEventListener("beforeunload", markPageUnloading);
    window.addEventListener("pagehide", markPageUnloading);

    return () => {
      window.removeEventListener("beforeunload", markPageUnloading);
      window.removeEventListener("pagehide", markPageUnloading);

      if (!isPageUnloadingRef.current) {
        clearRoomDraft(draftKey);
      }
    };
  }, [draftKey, isDraftEnabled]);

  const handleContinueDraft = () => {
    if (pendingDraft) {
      reset(pendingDraft.values);
      setFacilityIds(pendingDraft.facilityIds);
      setImages(pendingDraft.images);
    }

    canPersistDraftRef.current = true;
    setPendingDraft(null);
    setIsDraftPromptOpen(false);
  };

  const handleDiscardDraft = () => {
    clearRoomDraft(draftKey);
    canPersistDraftRef.current = true;
    setPendingDraft(null);
    setIsDraftPromptOpen(false);
  };

  const persistDraft = useCallback(() => {
    if (!isDraftEnabled || !canPersistDraftRef.current) return;

    writeRoomDraft(draftKey, {
      values: getValues(),
      facilityIds,
      images,
      savedAt: Date.now(),
    });
  }, [draftKey, getValues, facilityIds, images, isDraftEnabled]);

  // Persist on every field change.
  useEffect(() => {
    const subscription = watch(() => persistDraft());
    return () => subscription.unsubscribe();
  }, [watch, persistDraft]);

  // Persist on image/facility changes (they live outside react-hook-form).
  const isDraftEffectMountedRef = useRef(false);
  useEffect(() => {
    if (!isDraftEffectMountedRef.current) {
      isDraftEffectMountedRef.current = true;
      return;
    }

    persistDraft();
  }, [facilityIds, images, persistDraft]);

  // Mutation: Upload room image to /api/images/rooms
  const uploadImageMutation = useMutation({
    ...postApiImagesRoomsMutation(),
  });

  // Mutation: Create new room tier
  const createRoomMutation = useMutation({
    ...postApiRoomsMutation(),
    onSuccess: (data, variables) => {
      clearRoomDraft(draftKey);
      canPersistDraftRef.current = false;

      queryClient.invalidateQueries({
        queryKey: getApiKostsByIdQueryKey({ path: { id: kostId } }),
      });
      queryClient.invalidateQueries({
        queryKey: getApiKostsQueryKey(),
      });

      toast.add({
        title: intl.formatMessage(manageRoomMessages.createSuccessTitle),
        description: intl.formatMessage(
          manageRoomValueMessages.formCreateSuccessDescription,
          { roomName: data.name ?? variables.body?.name ?? "" },
        ),
        type: "success",
      });

      navigate({
        to: "/manage/kosts/$kostId/rooms",
        params: { kostId },
      });
    },
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(manageRoomMessages.createErrorTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(manageRoomMessages.createErrorDescription),
        ),
        type: "error",
      });
    },
  });

  // Mutation: Update room tier details
  const updateRoomMutation = useMutation({
    ...putApiRoomsByIdMutation(),
    onSuccess: (data, variables) => {
      clearRoomDraft(draftKey);
      canPersistDraftRef.current = false;

      if (roomId) {
        queryClient.invalidateQueries({
          queryKey: getApiRoomsByIdQueryKey({ path: { id: roomId } }),
        });
      }
      queryClient.invalidateQueries({
        queryKey: getApiKostsByIdQueryKey({ path: { id: kostId } }),
      });
      queryClient.invalidateQueries({
        queryKey: getApiKostsQueryKey(),
      });

      toast.add({
        title: intl.formatMessage(manageRoomMessages.updateSuccessTitle),
        description: intl.formatMessage(
          manageRoomValueMessages.formUpdateSuccessDescription,
          { roomName: data.name ?? variables.body?.name ?? "" },
        ),
        type: "success",
      });

      navigate({
        to: "/manage/kosts/$kostId/rooms",
        params: { kostId },
      });
    },
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(manageRoomMessages.updateErrorTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(manageRoomMessages.updateErrorDescription),
        ),
        type: "error",
      });
    },
  });

  const isPending = isEditing
    ? updateRoomMutation.isPending
    : createRoomMutation.isPending;

  const handleCancelClick = () => {
    // Explicit cancel discards the draft instead of prompting for it later.
    clearRoomDraft(draftKey);
    canPersistDraftRef.current = false;
    onCancel?.();
  };

  const handleToggleFacility = (id: number) => {
    setFacilityIds((prev) =>
      prev.includes(id) ? prev.filter((item) => item !== id) : [...prev, id],
    );
  };

  const handleFiles = async (fileList: FileList) => {
    const validFiles = Array.from(fileList).filter((file) =>
      ["image/jpeg", "image/png", "image/webp", "image/jpg"].includes(file.type),
    );

    if (validFiles.length === 0) {
      toast.add({
        title: intl.formatMessage(manageRoomMessages.unsupportedFormatTitle),
        description: intl.formatMessage(
          manageRoomMessages.unsupportedFormatDescription,
        ),
        type: "error",
      });
      return;
    }

    const oversizedFiles = validFiles.filter(
      (file) => file.size > 5 * 1024 * 1024,
    );
    if (oversizedFiles.length > 0) {
      toast.add({
        title: intl.formatMessage(manageRoomMessages.fileTooLargeTitle),
        description: intl.formatMessage(
          manageRoomMessages.fileTooLargeDescription,
        ),
        type: "error",
      });
      return;
    }

    setIsUploadingImages(true);
    try {
      const uploadPromises = validFiles.map(async (file, idx) => {
        const res = await uploadImageMutation.mutateAsync({
          body: { file },
        });
        return {
          imagePath: res.url ?? "",
          thumbnailPath: res.thumbnailUrl ?? res.url ?? "",
          caption: "",
          displayOrder: images.length + idx,
        };
      });

      const newItems = await Promise.all(uploadPromises);
      setImages((prev) => {
        const updated = [...prev, ...newItems].map((item, idx) => ({
          ...item,
          displayOrder: idx,
        }));
        return updated;
      });

      toast.add({
        title: intl.formatMessage(manageRoomMessages.uploadSuccessTitle),
        description: intl.formatMessage(
          manageRoomValueMessages.formUploadSuccessDescription,
          { count: newItems.length },
        ),
        type: "success",
      });
    } catch (err) {
      toast.add({
        title: intl.formatMessage(manageRoomMessages.uploadErrorTitle),
        description: getErrorMessage(
          err,
          intl.formatMessage(manageRoomMessages.uploadErrorDescription),
        ),
        type: "error",
      });
    } finally {
      setIsUploadingImages(false);
    }
  };

  const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    if (e.target.files && e.target.files.length > 0) {
      handleFiles(e.target.files);
      e.target.value = "";
    }
  };

  const handleDrop = (e: React.DragEvent) => {
    e.preventDefault();
    setIsDragging(false);
    if (e.dataTransfer.files && e.dataTransfer.files.length > 0) {
      handleFiles(e.dataTransfer.files);
    }
  };

  const handleCaptionChange = (index: number, newCaption: string) => {
    setImages((prev) =>
      prev.map((item, idx) =>
        idx === index ? { ...item, caption: newCaption } : item,
      ),
    );
  };

  const handleSetPrimaryImage = (index: number) => {
    if (index <= 0 || index >= images.length) return;
    setImages((prev) => {
      const list = [...prev];
      const [selected] = list.splice(index, 1);
      return [selected, ...list].map((item, idx) => ({
        ...item,
        displayOrder: idx,
      }));
    });
    toast.add({
      title: intl.formatMessage(manageRoomMessages.primaryUpdatedTitle),
      description: intl.formatMessage(
        manageRoomMessages.primaryUpdatedDescription,
      ),
      type: "success",
    });
  };

  const handleRemoveImage = (index: number) => {
    setImages((prev) =>
      prev
        .filter((_, idx) => idx !== index)
        .map((item, idx) => ({ ...item, displayOrder: idx })),
    );
  };

  const onFormSubmit = (values: RoomFormValues) => {
    const sanitizedImages: CreateRoomImageDto[] = images
      .filter((img) => Boolean(img.imagePath && img.imagePath.trim()))
      .map((img, idx) => {
        const cleanImagePath = (img.imagePath ?? "").trim();
        const cleanThumbnailPath = (
          img.thumbnailPath || cleanImagePath.replace(/\.webp$/i, "_thumb.webp")
        ).trim();
        return {
          imagePath: cleanImagePath,
          thumbnailPath: cleanThumbnailPath,
          caption: (img.caption ?? "").trim(),
          displayOrder: idx,
        };
      });

    if (isEditing && roomId) {
      updateRoomMutation.mutate({
        path: { id: roomId },
        body: {
          name: values.name.trim(),
          availableRooms: Number(values.availableRooms),
          priceMonthly: Number(values.priceMonthly),
          length: values.length ? parseFloat(values.length) : null,
          width: values.width ? parseFloat(values.width) : null,
          description: values.description.trim(),
          facilityIds,
          images: sanitizedImages,
        },
      });
    } else {
      createRoomMutation.mutate({
        body: {
          kostId,
          name: values.name.trim(),
          availableRooms: Number(values.availableRooms),
          priceMonthly: Number(values.priceMonthly),
          length: values.length ? parseFloat(values.length) : null,
          width: values.width ? parseFloat(values.width) : null,
          description: values.description.trim(),
          facilityIds,
          images: sanitizedImages,
        },
      });
    }
  };

  return (
    <form
      onSubmit={handleSubmit(onFormSubmit)}
      noValidate
      className="flex flex-col gap-6 max-w-2xl mx-auto w-full"
    >
      {/* Header Info */}
      <div className="flex flex-col gap-1">
        <div className="flex items-center gap-2">
          <h1 className="text-2xl font-bold tracking-tight text-foreground">
            {intl.formatMessage(
              isEditing
                ? manageRoomMessages.editRoomType
                : manageRoomMessages.formCreateTitle,
            )}
          </h1>
          {kostName && (
            <Badge variant="outline" className="text-xs">
              {kostName}
            </Badge>
          )}
        </div>
        <p className="text-xs text-muted-foreground">
          {intl.formatMessage(
            isEditing
              ? manageRoomMessages.formEditDescription
              : manageRoomMessages.formCreateDescription,
          )}
        </p>
      </div>

      {/* Section 1: Informasi Dasar */}
      <Card>
        <CardHeader className="pb-4">
          <CardTitle className="text-base font-semibold">
            {intl.formatMessage(manageRoomMessages.sectionBasicTitle)}
          </CardTitle>
          <CardDescription className="text-xs">
            {intl.formatMessage(manageRoomMessages.sectionBasicDescription)}
          </CardDescription>
        </CardHeader>
        <CardContent>
          <FieldGroup className="gap-5">
            {/* Field 1: Nama Tipe Kamar */}
            <Field data-invalid={!!errors.name}>
              <FieldLabel htmlFor="room-name">
                {intl.formatMessage(manageRoomMessages.nameLabel)}
              </FieldLabel>
              <Input
                id="room-name"
                placeholder={intl.formatMessage(
                  manageRoomMessages.namePlaceholder,
                )}
                disabled={isPending}
                aria-invalid={!!errors.name}
                autoFocus
                {...register("name")}
              />
              {errors.name?.message && (
                <FieldError errors={[{ message: errors.name.message }]} />
              )}
            </Field>

            {/* Field 2: Tarif Sewa Per Bulan */}
            <Field data-invalid={!!errors.priceMonthly}>
              <FieldLabel htmlFor="room-price-monthly">
                {intl.formatMessage(manageRoomMessages.priceLabel)}
              </FieldLabel>
              <Input
                id="room-price-monthly"
                type="number"
                placeholder={intl.formatMessage(
                  manageRoomMessages.pricePlaceholder,
                )}
                disabled={isPending}
                aria-invalid={!!errors.priceMonthly}
                {...register("priceMonthly")}
              />
              {errors.priceMonthly?.message && (
                <FieldError
                  errors={[{ message: errors.priceMonthly.message }]}
                />
              )}
            </Field>

            {/* Field 3: Jumlah Kamar Tersedia */}
            <Field data-invalid={!!errors.availableRooms}>
              <FieldLabel htmlFor="room-available-rooms">
                {intl.formatMessage(manageRoomMessages.availableLabel)}
              </FieldLabel>
              <Input
                id="room-available-rooms"
                type="number"
                placeholder={intl.formatMessage(
                  manageRoomMessages.availablePlaceholder,
                )}
                disabled={isPending}
                aria-invalid={!!errors.availableRooms}
                {...register("availableRooms")}
              />
              {errors.availableRooms?.message && (
                <FieldError
                  errors={[{ message: errors.availableRooms.message }]}
                />
              )}
            </Field>

            {/* Field 4: Panjang Kamar */}
            <Field data-invalid={!!errors.length}>
              <FieldLabel htmlFor="room-length">
                {intl.formatMessage(manageRoomMessages.lengthLabel)}
              </FieldLabel>
              <Input
                id="room-length"
                step="0.1"
                placeholder={intl.formatMessage(
                  manageRoomMessages.lengthPlaceholder,
                )}
                disabled={isPending}
                aria-invalid={!!errors.length}
                {...register("length")}
              />
              {errors.length?.message && (
                <FieldError errors={[{ message: errors.length.message }]} />
              )}
            </Field>

            {/* Field 5: Lebar Kamar */}
            <Field data-invalid={!!errors.width}>
              <FieldLabel htmlFor="room-width">
                {intl.formatMessage(manageRoomMessages.widthLabel)}
              </FieldLabel>
              <Input
                id="room-width"
                step="0.1"
                placeholder={intl.formatMessage(
                  manageRoomMessages.widthPlaceholder,
                )}
                disabled={isPending}
                aria-invalid={!!errors.width}
                {...register("width")}
              />
              {errors.width?.message && (
                <FieldError errors={[{ message: errors.width.message }]} />
              )}
            </Field>

            {/* Field 6: Deskripsi Tipe Kamar */}
            <Field data-invalid={!!errors.description}>
              <FieldLabel htmlFor="room-description">
                {intl.formatMessage(manageRoomMessages.descriptionLabel)}
              </FieldLabel>
              <Textarea
                id="room-description"
                rows={3}
                placeholder={intl.formatMessage(
                  manageRoomMessages.descriptionPlaceholder,
                )}
                disabled={isPending}
                aria-invalid={!!errors.description}
                {...register("description")}
              />
              {errors.description?.message && (
                <FieldError
                  errors={[{ message: errors.description.message }]}
                />
              )}
            </Field>
          </FieldGroup>
        </CardContent>
      </Card>

      {/* Section 2: Fasilitas Kamar */}
      <Card>
        <CardHeader className="pb-4">
          <div className="flex items-center justify-between">
            <CardTitle className="text-base font-semibold">
              {intl.formatMessage(manageRoomMessages.sectionFacilitiesTitle)}
            </CardTitle>
            <Badge variant="secondary" className="text-xs font-normal">
              {intl.formatMessage(
                manageRoomValueMessages.formFacilitiesSelected,
                { count: facilityIds.length },
              )}
            </Badge>
          </div>
          <CardDescription className="text-xs">
            {intl.formatMessage(
              manageRoomMessages.sectionFacilitiesDescription,
            )}
          </CardDescription>
        </CardHeader>
        <CardContent>
          <div className="grid grid-cols-2 sm:grid-cols-3 gap-3">
            {facilities.map((facility) => {
              if (facility.id == null) return null;
              const isChecked = facilityIds.includes(facility.id);
              return (
                <label
                  key={facility.id}
                  className="flex items-center gap-2.5 cursor-pointer select-none rounded-lg border p-2.5 hover:bg-muted/50 transition-colors"
                >
                  <Checkbox
                    checked={isChecked}
                    onCheckedChange={() => handleToggleFacility(facility.id!)}
                  />
                  <span className="text-xs font-medium text-foreground">
                    {facility.name}
                  </span>
                </label>
              );
            })}
          </div>
        </CardContent>
      </Card>

      {/* Section 3: Galeri Foto Kamar */}
      <Card>
        <CardHeader className="pb-4">
          <div className="flex items-center justify-between">
            <CardTitle className="text-base font-semibold">
              {intl.formatMessage(manageRoomMessages.sectionPhotosTitle)}
            </CardTitle>
            <Badge variant="secondary" className="text-xs font-normal">
              {intl.formatMessage(manageRoomValueMessages.formPhotoCount, {
                count: images.length,
              })}
            </Badge>
          </div>
          <CardDescription className="text-xs">
            {intl.formatMessage(manageRoomMessages.sectionPhotosDescription)}
          </CardDescription>
        </CardHeader>
        <CardContent className="flex flex-col gap-4">
          <input
            ref={fileInputRef}
            type="file"
            accept="image/jpeg,image/png,image/webp,image/jpg"
            multiple
            onChange={handleFileChange}
            className="hidden"
          />

          {images && images.length > 0 && (
            <div className="flex flex-col gap-3">
              {images.map((img, idx) => {
                const isPrimary = idx === 0;
                return (
                  <div
                    key={idx}
                    className={`flex flex-col gap-3 rounded-xl border p-3 transition-all ${
                      isPrimary
                        ? "border-primary/50 bg-primary/5"
                        : "border-border bg-card"
                    }`}
                  >
                    <div className="flex flex-col sm:flex-row gap-3">
                      <div className="relative aspect-video sm:w-44 sm:h-28 rounded-lg overflow-hidden border shrink-0 bg-muted">
                        <img
                          src={getImageUrl(img.imagePath)}
                          alt={
                            img.caption ||
                            intl.formatMessage(
                              manageRoomValueMessages.formPhotoAlt,
                              { index: idx + 1 },
                            )
                          }
                          className="w-full h-full object-cover"
                        />
                        {isPrimary && (
                          <div className="absolute top-1.5 left-1.5 bg-primary text-primary-foreground text-[10px] font-semibold px-2 py-0.5 rounded shadow-xs">
                            {intl.formatMessage(
                              manageRoomMessages.primaryPhoto,
                            )}
                          </div>
                        )}
                      </div>

                      <div className="flex flex-col justify-between gap-2.5 flex-1">
                        <div className="flex flex-col gap-1.5">
                          <Label className="text-xs font-semibold text-foreground">
                            {intl.formatMessage(
                              manageRoomValueMessages.formCaptionLabel,
                              { index: idx + 1 },
                            )}
                          </Label>
                          <Input
                            value={img.caption ?? ""}
                            onChange={(e) =>
                              handleCaptionChange(idx, e.target.value)
                            }
                            placeholder={intl.formatMessage(
                              manageRoomMessages.captionPlaceholder,
                            )}
                            className="text-xs h-8 bg-background"
                          />
                        </div>

                        <div className="flex items-center gap-2 self-start">
                          {!isPrimary && (
                            <Button
                              type="button"
                              size="sm"
                              variant="outline"
                              onClick={() => handleSetPrimaryImage(idx)}
                              className="text-xs h-7"
                            >
                              {intl.formatMessage(
                                manageRoomMessages.setPrimaryPhoto,
                              )}
                            </Button>
                          )}
                          <Button
                            type="button"
                            size="sm"
                            variant="ghost"
                            onClick={() => handleRemoveImage(idx)}
                            className="text-xs h-7 text-destructive hover:bg-destructive/10 hover:text-destructive gap-1"
                          >
                            <Trash2 className="size-3.5" />
                            <span>
                              {intl.formatMessage(
                                manageRoomMessages.removePhoto,
                              )}
                            </span>
                          </Button>
                        </div>
                      </div>
                    </div>
                  </div>
                );
              })}
            </div>
          )}

          <div
            onClick={() => {
              if (!isUploadingImages) {
                fileInputRef.current?.click();
              }
            }}
            onDragOver={(e) => {
              e.preventDefault();
              if (!isUploadingImages) setIsDragging(true);
            }}
            onDragLeave={() => setIsDragging(false)}
            onDrop={(e) => {
              if (!isUploadingImages) handleDrop(e);
            }}
            className={`flex flex-col items-center justify-center gap-2.5 p-6 rounded-xl border-2 border-dashed transition-all ${
              isUploadingImages
                ? "border-muted bg-muted/20 cursor-wait opacity-80"
                : isDragging
                  ? "border-primary bg-primary/10 scale-[0.99] cursor-pointer"
                  : "border-border hover:border-primary/50 hover:bg-muted/40 cursor-pointer"
            }`}
          >
            {isUploadingImages ? (
              <div className="flex flex-col items-center justify-center gap-2 py-2">
                <Loader2 className="size-8 animate-spin text-primary" />
                <span className="text-xs font-semibold text-foreground">
                  {intl.formatMessage(manageRoomMessages.uploading)}
                </span>
                <span className="text-[11px] text-muted-foreground">
                  {intl.formatMessage(manageRoomMessages.uploadingHint)}
                </span>
              </div>
            ) : (
              <>
                <div className="flex size-10 items-center justify-center rounded-full bg-primary/10 text-primary">
                  <ImagePlus className="size-5" />
                </div>
                <div className="flex flex-col items-center text-center gap-0.5">
                  <span className="text-xs font-semibold text-foreground">
                    {intl.formatMessage(
                      images && images.length > 0
                        ? manageRoomMessages.addMorePhotos
                        : manageRoomMessages.choosePhotos,
                    )}
                  </span>
                  <span className="text-[11px] text-muted-foreground">
                    {intl.formatMessage(manageRoomMessages.photoHint)}
                  </span>
                </div>
                <Button
                  type="button"
                  variant="outline"
                  size="sm"
                  className="gap-1.5 pointer-events-none mt-1 text-xs h-8"
                >
                  <UploadCloud className="size-3.5" />
                  <span>
                    {intl.formatMessage(manageRoomMessages.chooseFile)}
                  </span>
                </Button>
              </>
            )}
          </div>
        </CardContent>
      </Card>

      {/* Sticky Bottom Actions Bar */}
      <div className="flex items-center justify-end gap-3 pt-2">
        {onCancel && (
          <Button
            type="button"
            variant="outline"
            onClick={handleCancelClick}
            disabled={isPending || isUploadingImages}
          >
            {intl.formatMessage(commonMessages.cancel)}
          </Button>
        )}
        <Button
          type="submit"
          size="default"
          disabled={isPending || isUploadingImages}
          className="gap-2"
        >
          {isPending ? (
            <>
              <Loader2 className="size-4 animate-spin" />
              <span>{intl.formatMessage(manageRoomMessages.saving)}</span>
            </>
          ) : (
            <>
              <Save className="size-4" />
              <span>
                {intl.formatMessage(
                  isEditing
                    ? manageRoomMessages.saveEdit
                    : manageRoomMessages.saveCreate,
                )}
              </span>
            </>
          )}
        </Button>
      </div>

      {/* Unsaved draft recovery prompt (new rooms only, after a refresh/navigation) */}
      <Dialog
        open={isDraftEnabled && isDraftPromptOpen}
        onOpenChange={() => {}}
      >
        <DialogContent className="max-w-md" showCloseButton={false}>
          <DialogHeader>
            <div className="flex items-center gap-3">
              <div className="flex size-10 items-center justify-center rounded-full bg-primary/10 text-primary shrink-0">
                <History className="size-5" />
              </div>
              <div>
                <DialogTitle className="text-base font-semibold">
                  {intl.formatMessage(manageRoomMessages.draftTitle)}
                </DialogTitle>
                <DialogDescription className="text-xs text-muted-foreground mt-0.5">
                  {intl.formatMessage(manageRoomMessages.draftDescription)}
                </DialogDescription>
              </div>
            </div>
          </DialogHeader>

          <div className="flex flex-col gap-2 py-2 text-xs">
            <p className="text-foreground leading-relaxed">
              {intl.formatMessage(manageRoomValueMessages.formDraftMessage, {
                savedAt: formatDraftTime(pendingDraft?.savedAt),
                strong: (chunks) => (
                  <span className="font-semibold text-foreground">
                    {chunks}
                  </span>
                ),
              })}
            </p>
            <p className="text-muted-foreground leading-relaxed">
              {intl.formatMessage(manageRoomValueMessages.formDraftHint, {
                strong: (chunks) => (
                  <strong className="text-foreground">{chunks}</strong>
                ),
              })}
            </p>
          </div>

          <DialogFooter className="gap-2 sm:gap-0">
            <Button
              type="button"
              variant="outline"
              size="sm"
              onClick={handleDiscardDraft}
            >
              {intl.formatMessage(manageRoomMessages.draftStartNew)}
            </Button>
            <Button
              type="button"
              size="sm"
              className="gap-2"
              onClick={handleContinueDraft}
            >
              <History className="size-3.5" />
              <span>{intl.formatMessage(manageRoomMessages.draftContinue)}</span>
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </form>
  );
}

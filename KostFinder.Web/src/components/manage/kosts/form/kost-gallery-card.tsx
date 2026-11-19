import { postApiImagesKostsMutation } from "@/api/@tanstack/react-query.gen";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuGroup,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import { FormDescription, FormLabel } from "@/components/ui/form";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { toast } from "@/components/ui/toast";
import {
  manageKostMessages,
  manageKostValueMessages,
} from "@/i18n/messages/manage-kosts";
import { getImageUrl } from "@/lib/image";
import { useMutation } from "@tanstack/react-query";
import { cn } from "cn";
import {
  ImagePlus,
  Loader2,
  MoreVertical,
  Star,
  Trash2,
  UploadCloud,
} from "lucide-react";
import { useRef, useState } from "react";
import { useFormContext } from "react-hook-form";
import { useIntl } from "react-intl";
import type { KostFormValues } from "../kost-form";
import type { KostImageItem } from "../types";
import { DeleteKostImageDialog } from "./delete-kost-image-dialog";

export function KostGalleryCard() {
  const intl = useIntl();
  const form = useFormContext<KostFormValues>();
  const fileInputRef = useRef<HTMLInputElement>(null);
  const [isDragging, setIsDragging] = useState(false);
  const [isUploading, setIsUploading] = useState(false);
  const [imageToDelete, setImageToDelete] = useState<{
    index: number;
    caption?: string;
  } | null>(null);

  const kostImages = form.watch("kostImages") || [];

  const uploadImageMutation = useMutation({
    ...postApiImagesKostsMutation(),
  });

  const handleFiles = async (files: FileList | File[]) => {
    const fileArray = Array.from(files);
    const validImageFiles = fileArray.filter((file) => {
      if (!file.type.startsWith("image/")) {
        toast.add({
          title: intl.formatMessage(
            manageKostMessages.formGalleryUnsupportedFormatTitle,
          ),
          description: intl.formatMessage(
            manageKostValueMessages.formGalleryUnsupportedFormatDescription,
            { fileName: file.name },
          ),
          type: "error",
        });
        return false;
      }

      if (file.size > 5 * 1024 * 1024) {
        toast.add({
          title: intl.formatMessage(
            manageKostMessages.formGalleryTooLargeTitle,
          ),
          description: intl.formatMessage(
            manageKostValueMessages.formGalleryTooLargeDescription,
            { fileName: file.name },
          ),
          type: "error",
        });
        return false;
      }
      return true;
    });

    if (validImageFiles.length === 0) return;

    setIsUploading(true);
    let successCount = 0;
    const currentList = [...(form.getValues("kostImages") || [])];
    const newItems: KostImageItem[] = [];

    for (let i = 0; i < validImageFiles.length; i++) {
      const file = validImageFiles[i];
      try {
        const res = await uploadImageMutation.mutateAsync({
          body: { file },
        });

        if (res && res.url) {
          successCount++;
          const newIndex = currentList.length + newItems.length;
          newItems.push({
            id: `server-${Date.now()}-${i}`,
            url: res.url,
            thumbnailUrl:
              res.thumbnailUrl ?? res.url.replace(/\.webp$/i, "_thumb.webp"),
            caption:
              newIndex === 0
                ? intl.formatMessage(
                    manageKostMessages.formGalleryDefaultPrimaryCaption,
                  )
                : intl.formatMessage(
                    manageKostValueMessages.formGalleryDefaultFacilityCaption,
                    { number: newIndex + 1 },
                  ),
            displayOrder: newIndex,
          });
        }
      } catch {
        toast.add({
          title: intl.formatMessage(
            manageKostMessages.formGalleryUploadFailedTitle,
          ),
          description: intl.formatMessage(
            manageKostValueMessages.formGalleryUploadFailedDescription,
            { fileName: file.name },
          ),
          type: "error",
        });
      }
    }

    setIsUploading(false);

    if (newItems.length > 0) {
      const updated = [...currentList, ...newItems].map((item, idx) => ({
        ...item,
        displayOrder: idx,
      }));
      form.setValue("kostImages", updated, {
        shouldValidate: true,
        shouldDirty: true,
      });
      toast.add({
        title: intl.formatMessage(
          manageKostMessages.formGalleryUploadSuccessTitle,
        ),
        description: intl.formatMessage(
          manageKostValueMessages.formGalleryUploadSuccessDescription,
          { count: successCount },
        ),
        type: "success",
      });
    }
  };

  const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const files = e.target.files;
    if (files && files.length > 0) {
      handleFiles(files);
      e.target.value = "";
    }
  };

  const handleDrop = (e: React.DragEvent) => {
    e.preventDefault();
    setIsDragging(false);
    const files = e.dataTransfer.files;
    if (files && files.length > 0) {
      handleFiles(files);
    }
  };

  const handleSetPrimaryImage = (index: number) => {
    const currentList = [...(form.getValues("kostImages") || [])];
    if (index <= 0 || index >= currentList.length) return;
    const [selected] = currentList.splice(index, 1);
    const reordered = [selected, ...currentList].map((item, idx) => ({
      ...item,
      displayOrder: idx,
    }));
    form.setValue("kostImages", reordered, {
      shouldValidate: true,
      shouldDirty: true,
    });
    toast.add({
      title: intl.formatMessage(
        manageKostMessages.formGalleryCoverUpdatedTitle,
      ),
      description: intl.formatMessage(
        manageKostMessages.formGalleryCoverUpdatedDescription,
      ),
      type: "success",
    });
  };

  const handleConfirmRemoveImage = () => {
    if (!imageToDelete) return;
    const { index } = imageToDelete;
    const currentList = (form.getValues("kostImages") || []).filter(
      (_, idx) => idx !== index,
    );
    const reordered = currentList.map((item, idx) => ({
      ...item,
      displayOrder: idx,
    }));
    form.setValue("kostImages", reordered, {
      shouldValidate: true,
      shouldDirty: true,
    });
    setImageToDelete(null);
    toast.add({
      title: intl.formatMessage(manageKostMessages.formGalleryDeletedTitle),
      description: intl.formatMessage(
        manageKostMessages.formGalleryDeletedDescription,
      ),
      type: "success",
    });
  };

  const handlePromptDelete = (index: number, caption?: string) => {
    setImageToDelete({ index, caption });
  };

  const handleCaptionChange = (index: number, caption: string) => {
    const currentList = [...(form.getValues("kostImages") || [])];
    if (currentList[index]) {
      currentList[index] = { ...currentList[index], caption };
      form.setValue("kostImages", currentList, { shouldDirty: true });
    }
  };

  return (
    <>
      <DeleteKostImageDialog
        open={!!imageToDelete}
        onOpenChange={(open) => !open && setImageToDelete(null)}
        onConfirm={handleConfirmRemoveImage}
        caption={imageToDelete?.caption}
      />

      <Card>
        <CardHeader>
          <CardTitle>
            {intl.formatMessage(manageKostMessages.formGalleryTitle)}
          </CardTitle>
          <CardDescription>
            {intl.formatMessage(manageKostMessages.formGalleryDescription)}
          </CardDescription>
        </CardHeader>
        <CardContent className="flex flex-col gap-4">
          <div className="flex flex-col gap-3">
            <div className="flex flex-col gap-0.5">
              <FormLabel>
                {intl.formatMessage(manageKostMessages.formGalleryPhotoLabel)}{" "}
                <span className="text-destructive">*</span>
              </FormLabel>
              <FormDescription>
                {intl.formatMessage(manageKostMessages.formGalleryPhotoHint)}
              </FormDescription>
            </div>

            <input
              ref={fileInputRef}
              type="file"
              accept="image/jpeg,image/png,image/webp,image/jpg"
              multiple
              disabled={isUploading}
              onChange={handleFileChange}
              className="hidden"
            />

            {kostImages.length > 0 && (
              <div className="flex flex-col gap-3">
                {kostImages.map((img, idx) => {
                  const isPrimary = idx === 0;
                  return (
                    <div
                      key={img.id ?? idx}
                      className={cn(
                        "flex flex-col gap-3 rounded-xl border p-3 transition-colors",
                        isPrimary
                          ? "border-primary/50 bg-primary/5"
                          : "border-border bg-card",
                      )}
                    >
                      <div className="flex flex-col sm:flex-row gap-3">
                        <div className="relative aspect-video sm:w-44 sm:h-28 rounded-lg overflow-hidden border shrink-0 bg-muted">
                          <img
                            src={getImageUrl(img.url)}
                            alt={
                              img.caption ||
                              intl.formatMessage(
                                manageKostValueMessages.formGalleryImageAlt,
                                { number: idx + 1 },
                              )
                            }
                            className="w-full h-full object-cover"
                          />
                          {isPrimary && (
                            <Badge className="absolute top-1.5 left-1.5 text-[10px]">
                              {intl.formatMessage(
                                manageKostMessages.formGalleryPrimaryBadge,
                              )}
                            </Badge>
                          )}
                        </div>

                        <div className="flex flex-col justify-between gap-2.5 flex-1">
                          <div className="flex items-start justify-between gap-2">
                            <div className="flex flex-col gap-1.5 flex-1">
                              <Label>
                                {intl.formatMessage(
                                  manageKostValueMessages.formGalleryCaptionLabel,
                                  { number: idx + 1 },
                                )}
                              </Label>
                              <Input
                                value={img.caption ?? ""}
                                onChange={(e) =>
                                  handleCaptionChange(idx, e.target.value)
                                }
                                placeholder={intl.formatMessage(
                                  manageKostMessages.formGalleryCaptionPlaceholder,
                                )}
                              />
                            </div>

                            <DropdownMenu>
                              <DropdownMenuTrigger
                                render={
                                  <Button
                                    type="button"
                                    variant="ghost"
                                    size="icon"
                                    className="size-8 shrink-0 text-muted-foreground hover:text-foreground"
                                    aria-label={intl.formatMessage(
                                      manageKostMessages.formGalleryPhotoActions,
                                    )}
                                  />
                                }
                              >
                                <MoreVertical className="size-4" />
                              </DropdownMenuTrigger>
                              <DropdownMenuContent align="end" className="w-44">
                                <DropdownMenuGroup>
                                  {!isPrimary && (
                                    <DropdownMenuItem
                                      onClick={() => handleSetPrimaryImage(idx)}
                                    >
                                      <Star className="size-4 mr-2" />
                                      {intl.formatMessage(
                                        manageKostMessages.formGallerySetCover,
                                      )}
                                    </DropdownMenuItem>
                                  )}
                                  {!isPrimary && <DropdownMenuSeparator />}
                                  <DropdownMenuItem
                                    onClick={() =>
                                      handlePromptDelete(idx, img.caption)
                                    }
                                    className="text-destructive focus:bg-destructive/10"
                                  >
                                    <Trash2 className="size-4 mr-2" />
                                    {intl.formatMessage(
                                      manageKostMessages.formGalleryDeletePhoto,
                                    )}
                                  </DropdownMenuItem>
                                </DropdownMenuGroup>
                              </DropdownMenuContent>
                            </DropdownMenu>
                          </div>
                        </div>
                      </div>
                    </div>
                  );
                })}
              </div>
            )}

            <div
              onClick={() => !isUploading && fileInputRef.current?.click()}
              onDragOver={(e) => {
                e.preventDefault();
                if (!isUploading) setIsDragging(true);
              }}
              onDragLeave={() => setIsDragging(false)}
              onDrop={(e) => {
                if (isUploading) return;
                handleDrop(e);
              }}
              className={cn(
                "flex flex-col items-center justify-center gap-2.5 p-6 rounded-xl border-2 border-dashed transition-colors",
                isUploading
                  ? "cursor-wait opacity-60 border-muted-foreground/30 bg-muted/20"
                  : "cursor-pointer",
                isDragging
                  ? "border-primary bg-primary/10"
                  : "border-border hover:border-primary/50 hover:bg-muted/40",
              )}
            >
              <div className="flex size-10 items-center justify-center rounded-full bg-primary/10 text-primary">
                {isUploading ? (
                  <Loader2 className="size-5 animate-spin" />
                ) : (
                  <ImagePlus className="size-5" />
                )}
              </div>
              <div className="flex flex-col items-center text-center gap-0.5">
                <span className="text-sm font-semibold text-foreground">
                  {isUploading
                    ? intl.formatMessage(
                        manageKostMessages.formGalleryUploadingTitle,
                      )
                    : kostImages.length > 0
                      ? intl.formatMessage(
                          manageKostMessages.formGalleryAddMore,
                        )
                      : intl.formatMessage(
                          manageKostMessages.formGalleryDropTitle,
                        )}
                </span>
                <span className="text-xs text-muted-foreground">
                  {isUploading
                    ? intl.formatMessage(
                        manageKostMessages.formGalleryUploadingHint,
                      )
                    : intl.formatMessage(
                        manageKostMessages.formGalleryDropHint,
                      )}
                </span>
              </div>
              <Button
                type="button"
                variant="outline"
                size="sm"
                disabled={isUploading}
                className="pointer-events-none mt-1"
              >
                {isUploading ? (
                  <>
                    <Loader2
                      className="animate-spin"
                      data-icon="inline-start"
                    />
                    {intl.formatMessage(
                      manageKostMessages.formGalleryUploadingButton,
                    )}
                  </>
                ) : (
                  <>
                    <UploadCloud data-icon="inline-start" />
                    {intl.formatMessage(
                      manageKostMessages.formGalleryChooseFiles,
                    )}
                  </>
                )}
              </Button>
            </div>
          </div>
        </CardContent>
      </Card>
    </>
  );
}

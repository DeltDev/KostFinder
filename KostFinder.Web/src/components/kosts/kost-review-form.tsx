import { postApiImagesReviewsMutation } from "@/api/@tanstack/react-query.gen";
import type { PublicReviewDto } from "@/api/types.gen";
import { Button } from "@/components/ui/button";
import {
  Field,
  FieldError,
  FieldGroup,
  FieldLabel,
} from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import { toast } from "@/components/ui/toast";
import { commonMessages } from "@/i18n/messages";
import {
  kostDetailMessages,
  kostDetailValueMessages,
} from "@/i18n/messages/kost-detail";
import { getErrorMessage } from "@/lib/error";
import { getImageUrl } from "@/lib/image";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation } from "@tanstack/react-query";
import { cn } from "cn";
import {
  ImagePlus,
  Loader2,
  ShieldCheck,
  Sparkles,
  Star,
  Trash2,
} from "lucide-react";
import { useEffect, useMemo, useRef, useState } from "react";
import { Controller, useForm } from "react-hook-form";
import {
  useIntl,
  type MessageDescriptor,
} from "react-intl";
import { z } from "zod";

/** The API requires a caption on every photo, up to 255 characters. */
function buildReviewImageSchema(
  translate: (descriptor: MessageDescriptor) => string,
) {
  return z.object({
    imagePath: z
      .string()
      .min(1, translate(kostDetailMessages.reviewImagePathRequired)),
    thumbnailPath: z
      .string()
      .min(1, translate(kostDetailMessages.reviewThumbnailPathRequired)),
    caption: z
      .string()
      .trim()
      .min(1, translate(kostDetailMessages.reviewCaptionRequired))
      .max(255, translate(kostDetailMessages.reviewCaptionMax)),
  });
}

function buildKostReviewSchema(
  translate: (descriptor: MessageDescriptor) => string,
) {
  return z.object({
    rating: z
      .number(translate(kostDetailMessages.reviewRatingRequired))
      .int()
      .min(1, translate(kostDetailMessages.reviewRatingMin))
      .max(5, translate(kostDetailMessages.reviewRatingMax)),
    cleanlinessRating: z.number().int().min(1).max(5).nullable(),
    safetyRating: z.number().int().min(1).max(5).nullable(),
    comment: z
      .string()
      .trim()
      .min(1, translate(kostDetailMessages.reviewCommentRequired))
      .max(1000, translate(kostDetailMessages.reviewCommentMax)),
    images: z
      .array(buildReviewImageSchema(translate))
      .max(5, translate(kostDetailMessages.reviewImagesMax)),
  });
}

export type CreateKostReviewFormValues = z.infer<
  ReturnType<typeof buildKostReviewSchema>
>;

const RATING_LABELS: Record<number, MessageDescriptor> = {
  1: kostDetailMessages.ratingVeryBad,
  2: kostDetailMessages.ratingBad,
  3: kostDetailMessages.ratingFair,
  4: kostDetailMessages.ratingGood,
  5: kostDetailMessages.ratingVeryGood,
};

const MAX_IMAGES = 5;
const MAX_IMAGE_BYTES = 5 * 1024 * 1024;

export interface KostReviewFormProps {
  /** The review being edited; null or omitted writes a new one. */
  review?: PublicReviewDto | null;
  submitLabel?: string;
  /** Runs the create or update request. A rejection keeps the dialog open with the user's input. */
  onSubmit: (values: CreateKostReviewFormValues) => Promise<void> | void;
  onCancel?: () => void;
  className?: string;
}

export function KostReviewForm({
  review,
  submitLabel,
  onSubmit,
  onCancel,
  className,
}: KostReviewFormProps) {
  const intl = useIntl();
  const reviewSchema = useMemo(
    () =>
      buildKostReviewSchema((descriptor) => intl.formatMessage(descriptor)),
    [intl],
  );
  const fileInputRef = useRef<HTMLInputElement>(null);
  const [hoverRating, setHoverRating] = useState<number | null>(null);
  const [hoverCleanliness, setHoverCleanliness] = useState<number | null>(null);
  const [hoverSafety, setHoverSafety] = useState<number | null>(null);
  const [isUploading, setIsUploading] = useState(false);

  const isEdit = !!review;

  const {
    control,
    register,
    handleSubmit,
    setValue,
    watch,
    reset,
    formState: { errors, isDirty, isSubmitting },
  } = useForm<CreateKostReviewFormValues>({
    resolver: zodResolver(reviewSchema),
    defaultValues: {
      rating: review?.rating ?? 5,
      cleanlinessRating: review?.cleanlinessRating ?? 5,
      safetyRating: review?.safetyRating ?? 5,
      comment: review?.comment ?? "",
      images: (review?.images ?? []).map((img) => ({
        imagePath: img.imagePath ?? "",
        thumbnailPath: img.thumbnailPath ?? "",
        caption: img.caption ?? "",
      })),
    },
  });

  // Re-sync when the dialog switches to a different review. Keyed by id so a background refetch of the
  // same review cannot wipe what the user is typing.
  useEffect(() => {
    reset({
      rating: review?.rating ?? 5,
      cleanlinessRating: review?.cleanlinessRating ?? 5,
      safetyRating: review?.safetyRating ?? 5,
      comment: review?.comment ?? "",
      images: (review?.images ?? []).map((img) => ({
        imagePath: img.imagePath ?? "",
        thumbnailPath: img.thumbnailPath ?? "",
        caption: img.caption ?? "",
      })),
    });
    setHoverRating(null);
    setHoverCleanliness(null);
    setHoverSafety(null);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [review?.id, reset]);

  const currentRating = watch("rating") || 0;
  const currentCleanliness = watch("cleanlinessRating") ?? null;
  const currentSafety = watch("safetyRating") ?? null;
  const currentImages = watch("images") || [];
  const commentValue = watch("comment") || "";

  const imageCaptionError = (index: number) =>
    (
      errors.images?.[index] as
        | { caption?: { message?: string } }
        | undefined
    )?.caption?.message;

  const uploadMutation = useMutation({
    ...postApiImagesReviewsMutation(),
  });

  const handleImageUpload = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const files = e.target.files;
    if (!files || files.length === 0) return;

    const remainingSlots = MAX_IMAGES - currentImages.length;
    if (remainingSlots <= 0) {
      toast.add({
        title: intl.formatMessage(kostDetailMessages.attachmentLimitTitle),
        description: intl.formatMessage(
          kostDetailValueMessages.attachmentLimitDescription,
          { max: MAX_IMAGES },
        ),
        type: "error",
      });
      return;
    }

    const filesToUpload = Array.from(files).slice(0, remainingSlots);
    setIsUploading(true);

    try {
      const uploadedImages: Array<CreateKostReviewFormValues["images"][number]> =
        [];

      for (const file of filesToUpload) {
        if (!file.type.startsWith("image/")) {
          toast.add({
            title: intl.formatMessage(
              kostDetailMessages.unsupportedFormatTitle,
            ),
            description: intl.formatMessage(
              kostDetailValueMessages.unsupportedFormatDescription,
              { name: file.name },
            ),
            type: "error",
          });
          continue;
        }

        if (file.size > MAX_IMAGE_BYTES) {
          toast.add({
            title: intl.formatMessage(kostDetailMessages.fileTooLargeTitle),
            description: intl.formatMessage(
              kostDetailValueMessages.fileTooLargeDescription,
              { name: file.name },
            ),
            type: "error",
          });
          continue;
        }

        const res = await uploadMutation.mutateAsync({
          body: { file },
        });

        if (res?.url && res?.thumbnailUrl) {
          uploadedImages.push({
            imagePath: res.url,
            thumbnailPath: res.thumbnailUrl,
            caption: "",
          });
        }
      }

      if (uploadedImages.length > 0) {
        setValue("images", [...currentImages, ...uploadedImages], {
          shouldValidate: false,
          shouldDirty: true,
        });
        toast.add({
          title: intl.formatMessage(kostDetailMessages.uploadSuccessTitle),
          description: intl.formatMessage(
            kostDetailValueMessages.uploadSuccessDescription,
            { count: uploadedImages.length },
          ),
          type: "success",
        });
      }
    } catch (err) {
      toast.add({
        title: intl.formatMessage(kostDetailMessages.uploadFailedTitle),
        description: getErrorMessage(
          err,
          intl.formatMessage(kostDetailMessages.uploadFailedDescription),
        ),
        type: "error",
      });
    } finally {
      setIsUploading(false);
      if (fileInputRef.current) {
        fileInputRef.current.value = "";
      }
    }
  };

  const handleRemoveImage = (indexToRemove: number) => {
    const updated = currentImages.filter((_, idx) => idx !== indexToRemove);
    setValue("images", updated, { shouldValidate: true, shouldDirty: true });
  };

  const submit = async (values: CreateKostReviewFormValues) => {
    try {
      await onSubmit(values);
    } catch {
      // The dialog reports the failure and keeps the form open with the user's input.
    }
  };

  const activeOverallRating = hoverRating ?? currentRating;
  const activeCleanliness = hoverCleanliness ?? currentCleanliness;
  const activeSafety = hoverSafety ?? currentSafety;

  const defaultSubmitText = isEdit
    ? intl.formatMessage(kostDetailMessages.saveChanges)
    : intl.formatMessage(kostDetailMessages.submitReview);

  return (
    <form
      onSubmit={handleSubmit(submit)}
      noValidate
      className={cn("flex flex-col gap-4", className)}
    >
      <FieldGroup className="gap-4">
        {/* 1. Overall Rating */}
        <Field data-invalid={!!errors.rating}>
          <div className="flex items-center justify-between">
            <FieldLabel className="text-xs font-semibold text-foreground">
              {intl.formatMessage(kostDetailMessages.overallRating)}{" "}
              <span className="text-destructive">*</span>
            </FieldLabel>
            {activeOverallRating > 0 && (
              <span className="text-xs font-medium text-amber-500">
                {RATING_LABELS[activeOverallRating]
                  ? intl.formatMessage(RATING_LABELS[activeOverallRating])
                  : ""}
              </span>
            )}
          </div>

          <Controller
            control={control}
            name="rating"
            render={({ field }) => (
              <div className="flex items-center gap-1.5 py-1">
                {[1, 2, 3, 4, 5].map((star) => (
                  <button
                    key={star}
                    type="button"
                    className="p-1 rounded-md transition-transform hover:scale-110 focus:outline-none focus-visible:ring-2 focus-visible:ring-ring cursor-pointer"
                    onMouseEnter={() => setHoverRating(star)}
                    onMouseLeave={() => setHoverRating(null)}
                    onClick={() => field.onChange(star)}
                    aria-label={intl.formatMessage(
                      kostDetailValueMessages.starRatingLabel,
                      { count: star },
                    )}
                  >
                    <Star
                      className={cn(
                        "size-7 transition-colors",
                        star <= activeOverallRating
                          ? "fill-amber-400 text-amber-500"
                          : "text-muted-foreground/30 hover:text-muted-foreground/50",
                      )}
                    />
                  </button>
                ))}
                <span className="text-sm font-bold text-foreground ml-2">
                  {activeOverallRating} / 5
                </span>
              </div>
            )}
          />
          {errors.rating?.message && (
            <FieldError errors={[{ message: errors.rating.message }]} />
          )}
        </Field>

        {/* 2. Sub-ratings: Cleanliness & Safety */}
        <div className="rounded-lg border bg-muted/30 p-3 flex flex-col gap-3">
          {/* Cleanliness */}
          <div className="flex items-center justify-between">
            <span className="flex items-center gap-1.5 text-xs text-muted-foreground">
              <Sparkles className="size-3.5 text-primary" />{" "}
              {intl.formatMessage(kostDetailMessages.reviewsCleanliness)}
            </span>
            <Controller
              control={control}
              name="cleanlinessRating"
              render={({ field }) => (
                <div className="flex items-center gap-1">
                  {[1, 2, 3, 4, 5].map((star) => (
                    <button
                      key={star}
                      type="button"
                      className="p-0.5 rounded transition-transform hover:scale-110 focus:outline-none cursor-pointer"
                      onMouseEnter={() => setHoverCleanliness(star)}
                      onMouseLeave={() => setHoverCleanliness(null)}
                      onClick={() => field.onChange(star)}
                      aria-label={intl.formatMessage(
                        kostDetailValueMessages.cleanlinessStarLabel,
                        { count: star },
                      )}
                    >
                      <Star
                        className={cn(
                          "size-4 transition-colors",
                          activeCleanliness && star <= activeCleanliness
                            ? "fill-amber-400 text-amber-500"
                            : "text-muted-foreground/30",
                        )}
                      />
                    </button>
                  ))}
                </div>
              )}
            />
          </div>

          {/* Safety */}
          <div className="flex items-center justify-between">
            <span className="flex items-center gap-1.5 text-xs text-muted-foreground">
              <ShieldCheck className="size-3.5 text-primary" />{" "}
              {intl.formatMessage(kostDetailMessages.reviewsSafety)}
            </span>
            <Controller
              control={control}
              name="safetyRating"
              render={({ field }) => (
                <div className="flex items-center gap-1">
                  {[1, 2, 3, 4, 5].map((star) => (
                    <button
                      key={star}
                      type="button"
                      className="p-0.5 rounded transition-transform hover:scale-110 focus:outline-none cursor-pointer"
                      onMouseEnter={() => setHoverSafety(star)}
                      onMouseLeave={() => setHoverSafety(null)}
                      onClick={() => field.onChange(star)}
                      aria-label={intl.formatMessage(
                        kostDetailValueMessages.safetyStarLabel,
                        { count: star },
                      )}
                    >
                      <Star
                        className={cn(
                          "size-4 transition-colors",
                          activeSafety && star <= activeSafety
                            ? "fill-amber-400 text-amber-500"
                            : "text-muted-foreground/30",
                        )}
                      />
                    </button>
                  ))}
                </div>
              )}
            />
          </div>
        </div>

        {/* 3. Review Comment */}
        <Field data-invalid={!!errors.comment}>
          <div className="flex items-center justify-between">
            <FieldLabel
              htmlFor="review-comment-input"
              className="text-xs font-semibold text-foreground"
            >
              {intl.formatMessage(kostDetailMessages.reviewComment)}{" "}
              <span className="text-destructive">*</span>
            </FieldLabel>
            <span className="text-[11px] text-muted-foreground">
              {commentValue.length} / 1000
            </span>
          </div>
          <Textarea
            id="review-comment-input"
            rows={4}
            placeholder={intl.formatMessage(
              kostDetailMessages.reviewCommentPlaceholder,
            )}
            aria-invalid={!!errors.comment}
            {...register("comment")}
          />
          {errors.comment?.message && (
            <FieldError errors={[{ message: errors.comment.message }]} />
          )}
        </Field>

        {/* 4. Photo Attachments with per-photo captions */}
        <Field>
          <div className="flex items-center justify-between">
            <FieldLabel className="text-xs font-semibold text-foreground">
              {intl.formatMessage(kostDetailMessages.reviewPhotos)}
            </FieldLabel>
            <span className="text-[11px] text-muted-foreground">
              {intl.formatMessage(kostDetailValueMessages.photoCounter, {
                current: currentImages.length,
                max: MAX_IMAGES,
              })}
            </span>
          </div>

          {/* Hidden file input */}
          <input
            ref={fileInputRef}
            type="file"
            accept="image/png,image/jpeg,image/webp"
            multiple
            className="hidden"
            onChange={handleImageUpload}
            disabled={isUploading || currentImages.length >= MAX_IMAGES}
          />

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-2 pt-1">
            {currentImages.map((img, idx) => (
              <div
                key={img.imagePath || idx}
                className="flex flex-col gap-1.5 rounded-lg border bg-muted/20 p-2"
              >
                <div className="relative aspect-[4/3] overflow-hidden rounded-md border bg-muted group">
                  <img
                    src={getImageUrl(img.thumbnailPath || img.imagePath)}
                    alt={intl.formatMessage(
                      kostDetailValueMessages.reviewPhotoAlt,
                      { index: idx + 1 },
                    )}
                    className="size-full object-cover"
                  />
                  <button
                    type="button"
                    onClick={() => handleRemoveImage(idx)}
                    className="absolute inset-0 bg-black/60 flex items-center justify-center opacity-0 group-hover:opacity-100 focus-visible:opacity-100 transition-opacity text-white cursor-pointer"
                    title={intl.formatMessage(
                      kostDetailMessages.removePhoto,
                    )}
                    aria-label={intl.formatMessage(
                      kostDetailValueMessages.removePhotoLabel,
                      { index: idx + 1 },
                    )}
                  >
                    <Trash2 className="size-4 text-destructive-foreground hover:text-red-400" />
                  </button>
                </div>

                <Input
                  placeholder={intl.formatMessage(
                    kostDetailMessages.photoCaptionPlaceholder,
                  )}
                  maxLength={255}
                  aria-invalid={!!imageCaptionError(idx)}
                  {...register(`images.${idx}.caption`)}
                />

                <div className="flex items-start justify-between gap-2 text-[10px] text-muted-foreground">
                  <span className="text-destructive">
                    {imageCaptionError(idx)}
                  </span>
                  <span className="shrink-0">
                    {(img.caption ?? "").length}/255
                  </span>
                </div>
              </div>
            ))}

            {currentImages.length < MAX_IMAGES && (
              <button
                type="button"
                onClick={() => fileInputRef.current?.click()}
                disabled={isUploading}
                className="flex min-h-28 flex-col items-center justify-center gap-1 rounded-lg border border-dashed border-muted-foreground/40 bg-muted/10 text-muted-foreground transition-colors hover:border-primary/60 hover:bg-muted/30 hover:text-primary disabled:cursor-not-allowed disabled:opacity-50 cursor-pointer"
              >
                {isUploading ? (
                  <Loader2 className="size-4 animate-spin text-primary" />
                ) : (
                  <>
                    <ImagePlus className="size-4" />
                    <span className="text-[10px] font-medium">
                      {intl.formatMessage(kostDetailMessages.addPhoto)}
                    </span>
                  </>
                )}
              </button>
            )}
          </div>

          <p className="text-[11px] text-muted-foreground mt-1">
            {intl.formatMessage(kostDetailValueMessages.photosHint, {
              max: MAX_IMAGES,
            })}
          </p>
        </Field>
      </FieldGroup>

      {/* Actions */}
      <div className="flex items-center justify-end gap-2 pt-3 border-t">
        {onCancel && (
          <Button
            type="button"
            variant="outline"
            size="sm"
            onClick={onCancel}
            disabled={isUploading || isSubmitting}
            className="cursor-pointer"
          >
            {intl.formatMessage(commonMessages.cancel)}
          </Button>
        )}
        <Button
          type="submit"
          size="sm"
          disabled={isUploading || isSubmitting || (isEdit && !isDirty)}
          className="cursor-pointer"
        >
          {isSubmitting && (
            <Loader2 className="size-4 animate-spin" data-icon="inline-start" />
          )}
          {submitLabel || defaultSubmitText}
        </Button>
      </div>
    </form>
  );
}

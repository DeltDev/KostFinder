import { postApiImagesReviewsMutation } from "@/api/@tanstack/react-query.gen";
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
  FieldError,
  FieldGroup,
  FieldLabel,
} from "@/components/ui/field";
import { Textarea } from "@/components/ui/textarea";
import { toast } from "@/components/ui/toast";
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
import { useRef, useState } from "react";
import { Controller, useForm } from "react-hook-form";
import { z } from "zod";

export const reviewImageSchema = z.object({
  imagePath: z.string().min(1, "Path gambar wajib ada."),
  thumbnailPath: z.string().min(1, "Path thumbnail wajib ada."),
  caption: z.string().max(255, "Keterangan maksimal 255 karakter.").default(""),
});

export const createKostReviewSchema = z.object({
  rating: z
    .number({ invalid_type_error: "Pilih rating bintang." })
    .int()
    .min(1, "Berikan rating bintang minimal 1.")
    .max(5, "Rating maksimal 5 bintang."),
  cleanlinessRating: z.number().int().min(1).max(5).optional().nullable(),
  safetyRating: z.number().int().min(1).max(5).optional().nullable(),
  comment: z
    .string()
    .trim()
    .max(1000, "Ulasan maksimal 1000 karakter.")
    .default(""),
  images: z
    .array(reviewImageSchema)
    .max(5, "Maksimal 5 foto ulasan.")
    .default([]),
});

export type CreateKostReviewFormValues = z.infer<typeof createKostReviewSchema>;

const RATING_LABELS: Record<number, string> = {
  1: "Sangat Buruk",
  2: "Buruk",
  3: "Cukup",
  4: "Bagus",
  5: "Sangat Bagus",
};

export interface CreateKostReviewDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  kostId: string;
  kostName?: string;
  onSuccess?: (reviewData: CreateKostReviewFormValues) => void;
}

export function CreateKostReviewDialog({
  open,
  onOpenChange,
  kostId: _kostId,
  kostName,
  onSuccess,
}: CreateKostReviewDialogProps) {
  const fileInputRef = useRef<HTMLInputElement>(null);
  const [hoverRating, setHoverRating] = useState<number | null>(null);
  const [hoverCleanliness, setHoverCleanliness] = useState<number | null>(null);
  const [hoverSafety, setHoverSafety] = useState<number | null>(null);
  const [isUploading, setIsUploading] = useState(false);

  const {
    control,
    register,
    handleSubmit,
    setValue,
    watch,
    reset,
    formState: { errors },
  } = useForm<CreateKostReviewFormValues>({
    resolver: zodResolver(createKostReviewSchema),
    defaultValues: {
      rating: 5,
      cleanlinessRating: 5,
      safetyRating: 5,
      comment: "",
      images: [],
    },
  });

  const currentRating = watch("rating") || 0;
  const currentCleanliness = watch("cleanlinessRating") ?? null;
  const currentSafety = watch("safetyRating") ?? null;
  const currentImages = watch("images") || [];
  const commentValue = watch("comment") || "";

  const uploadMutation = useMutation({
    ...postApiImagesReviewsMutation(),
  });

  const resetFormState = () => {
    reset({
      rating: 5,
      cleanlinessRating: 5,
      safetyRating: 5,
      comment: "",
      images: [],
    });
    setHoverRating(null);
    setHoverCleanliness(null);
    setHoverSafety(null);
    if (fileInputRef.current) {
      fileInputRef.current.value = "";
    }
  };

  const handleImageUpload = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const files = e.target.files;
    if (!files || files.length === 0) return;

    const remainingSlots = 5 - currentImages.length;
    if (remainingSlots <= 0) {
      toast.add({
        title: "Batas Lampiran Tercapai",
        description: "Maksimal 5 foto per ulasan.",
        type: "error",
      });
      return;
    }

    const filesToUpload = Array.from(files).slice(0, remainingSlots);
    setIsUploading(true);

    try {
      const uploadedImages: Array<z.infer<typeof reviewImageSchema>> = [];

      for (const file of filesToUpload) {
        if (!file.type.startsWith("image/")) {
          toast.add({
            title: "Format Tidak Didukung",
            description: `File "${file.name}" dilewati karena bukan gambar.`,
            type: "error",
          });
          continue;
        }

        if (file.size > 5 * 1024 * 1024) {
          toast.add({
            title: "Ukuran Terlalu Besar",
            description: `File "${file.name}" melebihi batas 5MB.`,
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
          shouldValidate: true,
          shouldDirty: true,
        });
        toast.add({
          title: "Foto Berhasil Diunggah",
          description: `${uploadedImages.length} foto berhasil ditambahkan ke ulasan.`,
          type: "success",
        });
      }
    } catch (err) {
      toast.add({
        title: "Gagal Mengunggah Foto",
        description: getErrorMessage(
          err,
          "Terjadi kesalahan saat mengunggah foto ulasan.",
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

  const onSubmit = (values: CreateKostReviewFormValues) => {
    toast.add({
      title: "Ulasan Berhasil Dikirim",
      description: "Terima kasih atas ulasan dan penilaian yang Anda berikan!",
      type: "success",
    });

    onSuccess?.(values);
    resetFormState();
    onOpenChange(false);
  };

  const activeOverallRating = hoverRating ?? currentRating;
  const activeCleanliness = hoverCleanliness ?? currentCleanliness;
  const activeSafety = hoverSafety ?? currentSafety;

  return (
    <Dialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (!isUploading) {
          onOpenChange(nextOpen);
          if (!nextOpen) {
            resetFormState();
          }
        }
      }}
    >
      <DialogContent className="sm:max-w-md max-h-[90vh] overflow-y-auto">
        <form onSubmit={handleSubmit(onSubmit)} noValidate className="flex flex-col gap-4">
          <DialogHeader>
            <DialogTitle>Tulis Ulasan</DialogTitle>
            <DialogDescription>
              Bagikan pengalaman Anda tinggal atau berkunjung di{" "}
              <span className="font-medium text-foreground">
                {kostName || "kost ini"}
              </span>
              .
            </DialogDescription>
          </DialogHeader>

          <FieldGroup className="gap-4">
            {/* 1. Overall Rating */}
            <Field data-invalid={!!errors.rating}>
              <div className="flex items-center justify-between">
                <FieldLabel className="text-xs font-semibold text-foreground">
                  Penilaian Keseluruhan <span className="text-destructive">*</span>
                </FieldLabel>
                {activeOverallRating > 0 && (
                  <span className="text-xs font-medium text-amber-500">
                    {RATING_LABELS[activeOverallRating] ?? ""}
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
                        aria-label={`Beri rating ${star} bintang`}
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
                  <Sparkles className="size-3.5 text-primary" /> Kebersihan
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
                          aria-label={`Kebersihan ${star} bintang`}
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
                  <ShieldCheck className="size-3.5 text-primary" /> Keamanan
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
                          aria-label={`Keamanan ${star} bintang`}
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
                <FieldLabel htmlFor="review-comment" className="text-xs font-semibold text-foreground">
                  Ulasan Anda (Opsional)
                </FieldLabel>
                <span className="text-[11px] text-muted-foreground">
                  {commentValue.length} / 1000
                </span>
              </div>
              <Textarea
                id="review-comment"
                rows={4}
                placeholder="Ceritakan pengalaman Anda mengenai fasilitas, lingkungan, suasana kost, dan kemudahan akses (opsional)..."
                aria-invalid={!!errors.comment}
                {...register("comment")}
              />
              {errors.comment?.message && (
                <FieldError errors={[{ message: errors.comment.message }]} />
              )}
            </Field>

            {/* 4. Photo Attachments */}
            <Field>
              <div className="flex items-center justify-between">
                <FieldLabel className="text-xs font-semibold text-foreground">
                  Foto Ulasan (Opsional)
                </FieldLabel>
                <span className="text-[11px] text-muted-foreground">
                  {currentImages.length} / 5 foto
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
                disabled={isUploading || currentImages.length >= 5}
              />

              {/* Upload trigger & Previews */}
              <div className="flex flex-wrap gap-2 pt-1">
                {currentImages.map((img, idx) => (
                  <div
                    key={idx}
                    className="relative size-16 rounded-md overflow-hidden border group bg-muted"
                  >
                    <img
                      src={getImageUrl(img.thumbnailPath || img.imagePath)}
                      alt={`Foto ulasan ${idx + 1}`}
                      className="size-full object-cover"
                    />
                    <button
                      type="button"
                      onClick={() => handleRemoveImage(idx)}
                      className="absolute inset-0 bg-black/60 flex items-center justify-center opacity-0 group-hover:opacity-100 transition-opacity text-white cursor-pointer"
                      title="Hapus foto"
                    >
                      <Trash2 className="size-4 text-destructive-foreground hover:text-red-400" />
                    </button>
                  </div>
                ))}

                {currentImages.length < 5 && (
                  <button
                    type="button"
                    onClick={() => fileInputRef.current?.click()}
                    disabled={isUploading}
                    className="size-16 rounded-md border border-dashed border-muted-foreground/40 hover:border-primary/60 flex flex-col items-center justify-center gap-1 text-muted-foreground hover:text-primary transition-colors cursor-pointer bg-muted/20 hover:bg-muted/40 disabled:opacity-50 disabled:cursor-not-allowed"
                  >
                    {isUploading ? (
                      <Loader2 className="size-4 animate-spin text-primary" />
                    ) : (
                      <>
                        <ImagePlus className="size-4" />
                        <span className="text-[10px] font-medium">+ Foto</span>
                      </>
                    )}
                  </button>
                )}
              </div>

              <p className="text-[11px] text-muted-foreground mt-1">
                Maksimal 5 foto (JPG, PNG, atau WEBP, maks. 5MB per berkas).
              </p>
            </Field>
          </FieldGroup>

          <DialogFooter className="gap-2 sm:gap-0 pt-2 border-t">
            <Button
              type="button"
              variant="outline"
              size="sm"
              onClick={() => onOpenChange(false)}
              disabled={isUploading}
              className="cursor-pointer"
            >
              Batal
            </Button>
            <Button
              type="submit"
              size="sm"
              disabled={isUploading}
              className="cursor-pointer"
            >
              Kirim Ulasan
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}

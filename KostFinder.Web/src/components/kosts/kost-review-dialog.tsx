import {
  getApiReviewsKostByKostIdQueryKey,
  getApiReviewsMeQueryKey,
  getApiReviewsQueryKey,
  postApiReviewsMutation,
  putApiReviewsByIdMutation,
} from "@/api/@tanstack/react-query.gen";
import type { PublicReviewDto, ReviewDto } from "@/api/types.gen";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { toast } from "@/components/ui/toast";
import {
  kostDetailMessages,
  kostDetailValueMessages,
} from "@/i18n/messages/kost-detail";
import { getErrorMessage } from "@/lib/error";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { useRef } from "react";
import { useIntl } from "react-intl";
import {
  KostReviewForm,
  type CreateKostReviewFormValues,
} from "./kost-review-form";
import { rememberAuthoredReview } from "./review-identity";

export interface KostReviewDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  kostId: string;
  kostName?: string | null;
  /** The review being edited; null or omitted writes a new one. */
  review?: PublicReviewDto | null;
  /** Called with the stored review after a successful create or update. */
  onSuccess?: (review: ReviewDto) => void;
}

function createIdempotencyKey(): string {
  const cryptoApi = globalThis.crypto;

  if (cryptoApi?.randomUUID) return cryptoApi.randomUUID();

  return `review-${Date.now()}-${Math.random().toString(16).slice(2)}`;
}

export function KostReviewDialog({
  open,
  onOpenChange,
  kostId,
  kostName,
  review,
  onSuccess,
}: KostReviewDialogProps) {
  const intl = useIntl();
  const queryClient = useQueryClient();
  const isEdit = !!review;

  // Kept for the lifetime of one submission so a retry or a double submit cannot create two reviews.
  // Cleared after success, so the next review gets its own key.
  const idempotencyKeyRef = useRef<string | null>(null);

  const handleSaved = (saved: ReviewDto) => {
    if (saved.id) rememberAuthoredReview(kostId, saved.id);
    idempotencyKeyRef.current = null;

    queryClient.invalidateQueries({
      queryKey: getApiReviewsKostByKostIdQueryKey({ path: { kostId } }),
    });
    // The moderation table lists the same reviews and should reflect the change too.
    queryClient.invalidateQueries({ queryKey: getApiReviewsQueryKey() });
    queryClient.invalidateQueries({ queryKey: getApiReviewsMeQueryKey() });

    toast.add({
      title: isEdit
        ? intl.formatMessage(kostDetailMessages.updatedTitle)
        : intl.formatMessage(kostDetailMessages.createdTitle),
      description: isEdit
        ? intl.formatMessage(kostDetailMessages.updatedDescription)
        : intl.formatMessage(kostDetailMessages.createdDescription),
      type: "success",
    });

    onSuccess?.(saved);
    onOpenChange(false);
  };

  const createMutation = useMutation({
    ...postApiReviewsMutation(),
    onSuccess: handleSaved,
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(kostDetailMessages.createFailedTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(kostDetailMessages.createFailedDescription),
        ),
        type: "error",
      });
    },
  });

  const updateMutation = useMutation({
    ...putApiReviewsByIdMutation(),
    onSuccess: handleSaved,
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(kostDetailMessages.updateFailedTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(kostDetailMessages.updateFailedDescription),
        ),
        type: "error",
      });
    },
  });

  const handleSubmit = async (values: CreateKostReviewFormValues) => {
    const images = values.images.map(({ imagePath, thumbnailPath, caption }) => ({
      imagePath,
      thumbnailPath,
      caption,
    }));

    if (isEdit) {
      if (!review?.id) {
        throw new Error("The review to edit has no id.");
      }

      await updateMutation.mutateAsync({
        path: { id: review.id },
        body: {
          rating: values.rating,
          cleanlinessRating: values.cleanlinessRating,
          safetyRating: values.safetyRating,
          comment: values.comment,
          images,
        },
      });

      return;
    }

    idempotencyKeyRef.current ??= createIdempotencyKey();

    await createMutation.mutateAsync({
      body: {
        kostId,
        rating: values.rating,
        cleanlinessRating: values.cleanlinessRating,
        safetyRating: values.safetyRating,
        comment: values.comment,
        images,
      },
      headers: { "Idempotency-Key": idempotencyKeyRef.current },
    });
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-md max-h-[90vh] overflow-y-auto">
        <DialogHeader>
          <DialogTitle>
            {isEdit
              ? intl.formatMessage(kostDetailMessages.editTitle)
              : intl.formatMessage(kostDetailMessages.createTitle)}
          </DialogTitle>
          <DialogDescription>
            {isEdit
              ? intl.formatMessage(kostDetailValueMessages.editDescription, {
                  kostName:
                    kostName ||
                    intl.formatMessage(kostDetailMessages.thisKost),
                })
              : intl.formatMessage(kostDetailValueMessages.createDescription, {
                  kostName:
                    kostName ||
                    intl.formatMessage(kostDetailMessages.thisKost),
                })}
          </DialogDescription>
        </DialogHeader>

        <KostReviewForm
          key={review?.id ?? "new-review"}
          review={review}
          onSubmit={handleSubmit}
          onCancel={() => onOpenChange(false)}
        />
      </DialogContent>
    </Dialog>
  );
}

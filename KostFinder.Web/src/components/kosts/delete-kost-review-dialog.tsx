import {
  getApiReviewsKostByKostIdQueryKey,
  getApiReviewsMeQueryKey,
  getApiReviewsQueryKey,
} from "@/api/@tanstack/react-query.gen";
import { deleteApiReviewsById } from "@/api/sdk.gen";
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from "@/components/ui/alert-dialog";
import { toast } from "@/components/ui/toast";
import { commonMessages } from "@/i18n/messages";
import {
  kostDetailMessages,
  kostDetailValueMessages,
} from "@/i18n/messages/kost-detail";
import { getErrorMessage } from "@/lib/error";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Loader2 } from "lucide-react";
import { FormattedMessage, useIntl } from "react-intl";
import { forgetAuthoredReview } from "./review-identity";

export interface DeleteKostReviewDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  reviewId?: string;
  kostId: string;
  kostName?: string | null;
  /** HR/Admin callers delete any review; an author currently gets 403 and is told why. */
  isStaff?: boolean;
}

/** Carries the HTTP status the generated client hides when `throwOnError` is on. */
class ReviewDeleteError extends Error {
  constructor(
    readonly status: number,
    message: string,
  ) {
    super(message);
    this.name = "ReviewDeleteError";
  }
}

export function DeleteKostReviewDialog({
  open,
  onOpenChange,
  reviewId,
  kostId,
  kostName,
  isStaff = false,
}: DeleteKostReviewDialogProps) {
  const intl = useIntl();
  const queryClient = useQueryClient();

  const refreshReviews = () => {
    queryClient.invalidateQueries({
      queryKey: getApiReviewsKostByKostIdQueryKey({ path: { kostId } }),
    });
    queryClient.invalidateQueries({ queryKey: getApiReviewsQueryKey() });
    queryClient.invalidateQueries({ queryKey: getApiReviewsMeQueryKey() });
  };

  const deleteMutation = useMutation({
    // Called through the raw SDK so the status code stays available: the API answers a non-staff author
    // with an empty 403 body, which `throwOnError` would turn into an object carrying no status.
    mutationFn: async (id: string) => {
      const { data, error, response } = await deleteApiReviewsById({
        path: { id },
        throwOnError: false,
      });

      if (!response || !response.ok || error) {
        throw new ReviewDeleteError(
          response?.status ?? 0,
          getErrorMessage(
            error,
            intl.formatMessage(kostDetailMessages.deleteDefaultError),
          ),
        );
      }

      return data;
    },
    onSuccess: () => {
      forgetAuthoredReview(kostId);
      refreshReviews();
      toast.add({
        title: intl.formatMessage(kostDetailMessages.deletedTitle),
        description: intl.formatMessage(kostDetailMessages.deletedDescription),
        type: "success",
      });
      onOpenChange(false);
    },
    onError: (error) => {
      const status = error instanceof ReviewDeleteError ? error.status : 0;

      if (status === 403 && !isStaff) {
        toast.add({
          title: intl.formatMessage(kostDetailMessages.deleteFailedTitle),
          description: intl.formatMessage(kostDetailMessages.deleteNotSupported),
          type: "error",
        });
        return;
      }

      toast.add({
        title: intl.formatMessage(kostDetailMessages.deleteFailedTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(kostDetailMessages.deleteFailedDescription),
        ),
        type: "error",
      });

      // The row is already gone: refresh so the stale card disappears.
      if (status === 404) refreshReviews();
    },
  });

  const handleConfirm = async () => {
    if (!reviewId) return;

    try {
      await deleteMutation.mutateAsync(reviewId);
    } catch {
      // The mutation already reported the failure and the dialog stays open.
    }
  };

  return (
    <AlertDialog open={open} onOpenChange={onOpenChange}>
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>
            {intl.formatMessage(kostDetailMessages.deleteTitle)}
          </AlertDialogTitle>
          <AlertDialogDescription>
            <FormattedMessage
              {...kostDetailValueMessages.deleteDescription}
              values={{
                kostName:
                  kostName || intl.formatMessage(kostDetailMessages.thisKost),
                name: (chunks) => (
                  <span className="font-medium text-foreground">{chunks}</span>
                ),
              }}
            />
          </AlertDialogDescription>
        </AlertDialogHeader>
        <AlertDialogFooter>
          <AlertDialogCancel disabled={deleteMutation.isPending}>
            {intl.formatMessage(commonMessages.cancel)}
          </AlertDialogCancel>
          <AlertDialogAction
            variant="destructive"
            onClick={handleConfirm}
            disabled={!reviewId || deleteMutation.isPending}
            className="cursor-pointer"
          >
            {deleteMutation.isPending && (
              <Loader2 className="animate-spin" data-icon="inline-start" />
            )}
            <span>{intl.formatMessage(kostDetailMessages.deleteConfirm)}</span>
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}

import { Star } from "lucide-react";
import { useIntl } from "react-intl";
import { dashboardValueMessages } from "@/i18n/messages/dashboard";
import { cn } from "@/lib/utils";

export interface StarRatingProps {
  rating: number;
  className?: string;
}

export function StarRating({ rating, className }: StarRatingProps) {
  const intl = useIntl();
  const rounded = Math.round(rating);
  const displayRating = intl.formatNumber(rating, {
    minimumFractionDigits: 1,
    maximumFractionDigits: 1,
  });

  return (
    <span
      className={cn("inline-flex items-center gap-1", className)}
      role="img"
      aria-label={intl.formatMessage(dashboardValueMessages.ratingLabel, {
        rating: displayRating,
      })}
    >
      <span className="flex items-center gap-0.5" aria-hidden="true">
        {Array.from({ length: 5 }, (_, index) => (
          <Star
            key={index}
            className={cn(
              "size-3.5",
              index < rounded
                ? "fill-current text-foreground"
                : "text-muted-foreground/30",
            )}
          />
        ))}
      </span>
      <span
        className="text-xs font-medium text-muted-foreground tabular-nums"
        aria-hidden="true"
      >
        {displayRating}
      </span>
    </span>
  );
}

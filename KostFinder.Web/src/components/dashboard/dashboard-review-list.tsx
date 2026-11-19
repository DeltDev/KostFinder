import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import {
  Card,
  CardAction,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import {
  Empty,
  EmptyDescription,
  EmptyHeader,
  EmptyMedia,
  EmptyTitle,
} from "@/components/ui/empty";
import { Separator } from "@/components/ui/separator";
import { dashboardMessages } from "@/i18n/messages/dashboard";
import { useIntl } from "react-intl";
import { MessageSquareQuote } from "lucide-react";
import { Fragment } from "react";
import type { ReactNode } from "react";
import type { DashboardReview } from "./dashboard-data";
import { StarRating } from "./dashboard-star-rating";
import { getInitials } from "./dashboard-utils";

export interface DashboardReviewListProps {
  reviews: DashboardReview[];
  title: string;
  description: string;
  action?: ReactNode;
}

export function DashboardReviewList({
  reviews,
  title,
  description,
  action,
}: DashboardReviewListProps) {
  const intl = useIntl();

  return (
    <Card>
      <CardHeader>
        <CardTitle>{title}</CardTitle>
        <CardDescription>{description}</CardDescription>
        {action ? <CardAction>{action}</CardAction> : null}
      </CardHeader>

      <CardContent>
        {reviews.length === 0 ? (
          <Empty className="border">
            <EmptyHeader>
              <EmptyMedia variant="icon">
                <MessageSquareQuote />
              </EmptyMedia>
              <EmptyTitle>
                {intl.formatMessage(dashboardMessages.emptyTitle)}
              </EmptyTitle>
              <EmptyDescription>
                {intl.formatMessage(dashboardMessages.emptyDescription)}
              </EmptyDescription>
            </EmptyHeader>
          </Empty>
        ) : (
          <div className="flex flex-col">
            {reviews.map((review, index) => (
              <Fragment key={review.id}>
                {index > 0 ? <Separator /> : null}
                <article className="flex flex-col gap-2 py-4">
                  <div className="flex items-start justify-between gap-4">
                    <div className="flex min-w-0 items-center gap-3">
                      <Avatar size="sm">
                        <AvatarFallback>
                          {getInitials(review.reviewerName)}
                        </AvatarFallback>
                      </Avatar>
                      <div className="min-w-0">
                        <p className="truncate text-sm font-medium text-foreground">
                          {review.reviewerName}
                        </p>
                        <p className="truncate text-xs text-muted-foreground">
                          {review.kostName}
                        </p>
                      </div>
                    </div>

                    <div className="flex shrink-0 flex-col items-end gap-1">
                      <StarRating rating={review.rating} />
                      <span className="text-[11px] text-muted-foreground">
                        {intl.formatDate(review.createdAt, {
                          day: "numeric",
                          month: "short",
                        })}
                      </span>
                    </div>
                  </div>

                  <p className="text-sm leading-relaxed text-muted-foreground">
                    {review.comment}
                  </p>
                </article>
              </Fragment>
            ))}
          </div>
        )}
      </CardContent>
    </Card>
  );
}

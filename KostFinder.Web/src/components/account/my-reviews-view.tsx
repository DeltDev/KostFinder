import { Button } from "@/components/ui/button";
import {
  Empty,
  EmptyContent,
  EmptyDescription,
  EmptyHeader,
  EmptyMedia,
  EmptyTitle,
} from "@/components/ui/empty";
import { accountMessages } from "@/i18n/messages/portal";
import { Link } from "@tanstack/react-router";
import { MessageSquareQuote, Search } from "lucide-react";
import { useIntl } from "react-intl";

export function MyReviewsView() {
  const intl = useIntl();

  return (
    <div className="container mx-auto flex max-w-3xl flex-col gap-6 px-4 py-8 sm:px-6">
      <div>
        <h1 className="text-2xl font-bold tracking-tight text-foreground sm:text-3xl">
          {intl.formatMessage(accountMessages.reviewsTitle)}
        </h1>
        <p className="mt-1 text-sm text-muted-foreground">
          {intl.formatMessage(accountMessages.reviewsSubtitle)}
        </p>
      </div>

      <Empty className="border bg-card">
        <EmptyHeader>
          <EmptyMedia variant="icon">
            <MessageSquareQuote />
          </EmptyMedia>
          <EmptyTitle>
            {intl.formatMessage(accountMessages.reviewsEmptyTitle)}
          </EmptyTitle>
          <EmptyDescription>
            {intl.formatMessage(accountMessages.reviewsEmptyDescription)}
          </EmptyDescription>
        </EmptyHeader>
        <EmptyContent>
          <Button render={<Link to="/kosts" />}>
            <Search />
            <span>{intl.formatMessage(accountMessages.reviewsExplore)}</span>
          </Button>
        </EmptyContent>
      </Empty>
    </div>
  );
}

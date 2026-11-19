import {
  HrVerificationTable,
  MOCK_HR_LISTINGS,
} from "@/components/hr";
import type { HrKostListing } from "@/components/hr";
import { Card, CardContent } from "@/components/ui/card";
import { toast } from "@/components/ui/toast";
import { hrMessages, hrValueMessages } from "@/i18n/messages/hr";
import { createFileRoute } from "@tanstack/react-router";
import { useState } from "react";
import { FormattedMessage, useIntl } from "react-intl";

export const Route = createFileRoute(
  "/_authenticated/_hr/hr/recommendations/"
)({
  component: HrRecommendationsPage,
});

function HrRecommendationsPage() {
  const intl = useIntl();
  const [listings, setListings] = useState<HrKostListing[]>(MOCK_HR_LISTINGS);

  const recommendedCount = listings.filter((l) => l.isRecommended).length;
  const regularCount = listings.length - recommendedCount;

  const handleToggleRecommend = (id: string) => {
    setListings((prev) =>
      prev.map((l) => {
        if (l.id === id) {
          const nextVal = !l.isRecommended;
          toast.add({
            title: intl.formatMessage(
              nextVal
                ? hrMessages.recommendationsToastMarkedTitle
                : hrMessages.recommendationsToastUnmarkedTitle
            ),
            description: intl.formatMessage(
              nextVal
                ? hrValueMessages.recommendationsToastMarkedDescription
                : hrValueMessages.recommendationsToastUnmarkedDescription,
              { name: l.name }
            ),
            type: nextVal ? "success" : "info",
          });
          return { ...l, isRecommended: nextVal };
        }
        return l;
      })
    );
  };

  return (
    <div className="flex flex-col gap-6">
      {/* Page Header */}
      <div className="flex flex-col gap-1">
        <h1 className="text-2xl font-bold tracking-tight text-foreground">
          {intl.formatMessage(hrMessages.recommendationsTitle)}
        </h1>
        <p className="text-xs text-muted-foreground">
          <FormattedMessage
            {...hrValueMessages.recommendationsDescription}
            values={{ strong: (chunks) => <strong>{chunks}</strong> }}
          />
        </p>
      </div>

      {/* Metrics Cards */}
      <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              {intl.formatMessage(hrMessages.recommendationsMetricsTotal)}
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {listings.length}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              {intl.formatMessage(hrMessages.statusRecommended)}
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {recommendedCount}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              {intl.formatMessage(hrMessages.recommendationsMetricsRegular)}
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {regularCount}
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Verification / Recommendation Table */}
      <HrVerificationTable
        listings={listings}
        onToggleRecommend={handleToggleRecommend}
      />
    </div>
  );
}


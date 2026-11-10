import {
  HrExportPreview,
  MOCK_HR_PARTNERS,
  MOCK_ONBOARDING_SUMMARY,
} from "@/components/hr";
import { createFileRoute } from "@tanstack/react-router";

export const Route = createFileRoute("/_authenticated/_hr/hr/export/")({
  component: HrExportPage,
});

function HrExportPage() {
  return (
    <div className="container mx-auto p-4 py-8 md:p-8">
      <HrExportPreview
        summary={MOCK_ONBOARDING_SUMMARY}
        listings={MOCK_HR_PARTNERS}
      />
    </div>
  );
}


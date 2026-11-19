import { getApiKostsByIdOptions } from "@/api/@tanstack/react-query.gen";
import { KostForm } from "@/components/manage/kosts";
import { Button } from "@/components/ui/button";
import { Skeleton } from "@/components/ui/skeleton";
import { manageKostMessages } from "@/i18n/messages/manage-kosts";
import { useQuery } from "@tanstack/react-query";
import { createFileRoute, Link } from "@tanstack/react-router";
import { useIntl } from "react-intl";

export const Route = createFileRoute(
  "/_authenticated/_manage/manage/kosts/$kostId/edit/",
)({
  component: EditKostPage,
});

function EditKostPage() {
  const intl = useIntl();
  const { kostId } = Route.useParams();

  const {
    data: existing,
    isLoading,
    isError,
  } = useQuery(getApiKostsByIdOptions({ path: { id: kostId } }));

  if (isLoading) {
    return (
      <div className="container mx-auto p-4 py-8 md:p-8 space-y-6">
        <Skeleton className="h-10 w-48" />
        <Skeleton className="h-96 w-full rounded-xl" />
      </div>
    );
  }

  if (isError || !existing) {
    return (
      <div className="container mx-auto p-4 py-8 md:p-8 text-center space-y-4">
        <h2 className="text-xl font-bold text-foreground">
          {intl.formatMessage(manageKostMessages.notFoundTitle)}
        </h2>
        <p className="text-sm text-muted-foreground">
          {intl.formatMessage(manageKostMessages.notFoundDescription)}
        </p>
        <Button render={<Link to="/manage/kosts" />}>
          {intl.formatMessage(manageKostMessages.backToList)}
        </Button>
      </div>
    );
  }

  return (
    <div className="container mx-auto p-4 py-8 md:p-8">
      <KostForm
        isEditing
        kostId={kostId}
        initialData={{
          id: existing.id,
          name: existing.name ?? "",
          type: existing.type,
          address: existing.address ?? "",
          latitude: existing.latitude,
          longitude: existing.longitude,
          gmapsUrl: existing.gmapsUrl ?? "",
          description: existing.description ?? "",
          contactName: existing.contactName ?? "",
          contactNumber: existing.contactNumber ?? "",
          facilityIds:
            existing.facilities
              ?.map((f) => f.id)
              .filter((id): id is number => typeof id === "number") ?? [],
          kostImages:
            existing.images?.map((img, idx) => ({
              url: img.imagePath ?? "",
              thumbnailUrl: img.thumbnailPath ?? undefined,
              caption: img.caption ?? "",
              displayOrder: img.displayOrder ?? idx,
            })) ?? [],
        }}
      />
    </div>
  );
}

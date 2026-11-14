import { KostForm } from "@/components/manage/kosts";
import { createFileRoute } from "@tanstack/react-router";

export const Route = createFileRoute(
  "/_authenticated/_manage/manage/kosts/create/",
)({
  component: CreateKostPage,
});

function CreateKostPage() {
  return (
    <div className="container mx-auto p-4 py-8 md:p-8">
      <KostForm />
    </div>
  );
}

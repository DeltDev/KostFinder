import { KostForm } from "@/components/manage";
import type { KostFormData } from "@/components/manage";
import { toast } from "@/components/ui/toast";
import { createFileRoute, useNavigate } from "@tanstack/react-router";

export const Route = createFileRoute(
  "/_authenticated/_manage/manage/kosts/create/"
)({
  component: CreateKostPage,
});

function CreateKostPage() {
  const navigate = useNavigate();

  const handleCreate = (data: KostFormData) => {
    toast.add({
      title: "Kost Berhasil Didaftarkan",
      description: `Kost "${data.name}" telah disimpan dan siap dipublikasikan ke katalog.`,
      type: "success",
    });
    navigate({ to: "/manage/kosts" });
  };

  return (
    <div className="container mx-auto p-4 py-8 md:p-8">
      <KostForm onSubmit={handleCreate} />
    </div>
  );
}


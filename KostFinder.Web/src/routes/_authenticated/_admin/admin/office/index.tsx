import {
  AdminOfficeManager,
  MOCK_OFFICE_BRANCHES,
} from "@/components/admin";
import type { OfficeBranch } from "@/components/admin";
import { createFileRoute } from "@tanstack/react-router";
import { useState } from "react";

export const Route = createFileRoute("/_authenticated/_admin/admin/office/")({
  component: AdminOfficePage,
});

function AdminOfficePage() {
  const [branches, setBranches] = useState<OfficeBranch[]>(MOCK_OFFICE_BRANCHES);

  return (
    <div className="flex flex-col gap-6">
      <AdminOfficeManager
        branches={branches}
        onUpdateBranches={setBranches}
      />
    </div>
  );
}

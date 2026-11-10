import {
  AdminKostTable,
  AdminOfficeSettings,
  AdminOverview,
  MOCK_ADMIN_LISTINGS,
  MOCK_ADMIN_USERS,
  MOCK_OFFICE_CONFIG,
} from "@/components/admin";
import type {
  AdminKostListing,
  AdminOfficeConfig,
} from "@/components/admin";
import { createFileRoute, useNavigate } from "@tanstack/react-router";
import { useState } from "react";

export const Route = createFileRoute("/_authenticated/_admin/admin/")({
  component: AdminOverviewPage,
});

function AdminOverviewPage() {
  const navigate = useNavigate();

  const [listings, setListings] =
    useState<AdminKostListing[]>(MOCK_ADMIN_LISTINGS);
  const [officeConfig, setOfficeConfig] =
    useState<AdminOfficeConfig>(MOCK_OFFICE_CONFIG);

  const handleNavigate = (tab: "listings" | "users" | "facilities" | "office") => {
    if (tab === "users") {
      navigate({ to: "/admin/users" });
      return;
    }
    if (tab === "facilities") {
      navigate({ to: "/admin/facilities" });
      return;
    }
    // For listings or office, scroll to section
    const element = document.getElementById(tab);
    if (element) {
      element.scrollIntoView({ behavior: "smooth" });
    }
  };

  return (
    <div className="flex flex-col gap-10">
      {/* Overview Statistics & Alert Banner */}
      <AdminOverview
        listings={listings}
        users={MOCK_ADMIN_USERS}
        onNavigateTab={handleNavigate}
      />

      {/* Kost Moderation Table Section */}
      <section id="listings" className="flex flex-col gap-3">
        <AdminKostTable
          listings={listings}
          onUpdateListings={setListings}
        />
      </section>

      {/* Office Coordinates Reference Configuration */}
      <section id="office" className="flex flex-col gap-3">
        <AdminOfficeSettings
          config={officeConfig}
          onUpdateConfig={setOfficeConfig}
        />
      </section>
    </div>
  );
}

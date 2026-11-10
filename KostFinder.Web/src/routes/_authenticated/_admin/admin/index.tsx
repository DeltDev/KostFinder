import {
  AdminKostTable,
  AdminOverview,
  MOCK_ADMIN_LISTINGS,
  MOCK_ADMIN_USERS,
} from "@/components/admin";
import type { AdminKostListing } from "@/components/admin";
import { createFileRoute, useNavigate } from "@tanstack/react-router";
import { useState } from "react";

export const Route = createFileRoute("/_authenticated/_admin/admin/")({
  component: AdminOverviewPage,
});

function AdminOverviewPage() {
  const navigate = useNavigate();

  const [listings, setListings] =
    useState<AdminKostListing[]>(MOCK_ADMIN_LISTINGS);

  const handleNavigate = (tab: "listings" | "users" | "facilities" | "office") => {
    if (tab === "users") {
      navigate({ to: "/admin/users" });
      return;
    }
    if (tab === "facilities") {
      navigate({ to: "/admin/facilities" });
      return;
    }
    if (tab === "office") {
      navigate({ to: "/admin/office" });
      return;
    }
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
    </div>
  );
}

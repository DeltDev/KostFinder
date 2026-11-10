import {
  HrCurationList,
  MOCK_HR_PARTNERS,
} from "@/components/hr";
import type { HrPartnerListing } from "@/components/hr";
import { toast } from "@/components/ui/toast";
import { createFileRoute } from "@tanstack/react-router";
import { useState } from "react";

export const Route = createFileRoute("/_authenticated/_hr/hr/")({
  component: HrPage,
});

function HrPage() {
  const [listings, setListings] = useState<HrPartnerListing[]>(MOCK_HR_PARTNERS);

  const handleToggleVerify = (id: string) => {
    setListings((prev) =>
      prev.map((l) => {
        if (l.id === id) {
          const nextVal = !l.isVerified;
          toast.add({
            title: nextVal ? "Mitra Terverifikasi" : "Verifikasi Dibatalkan",
            description: `${l.name} sekarang ${
              nextVal
                ? "resmi menjadi mitra Formulatrix"
                : "berstatus non-mitra"
            }.`,
            type: nextVal ? "success" : "info",
          });
          return { ...l, isVerified: nextVal };
        }
        return l;
      })
    );
  };

  return (
    <div className="container mx-auto p-4 py-8 md:p-8">
      <HrCurationList listings={listings} onToggleVerify={handleToggleVerify} />
    </div>
  );
}


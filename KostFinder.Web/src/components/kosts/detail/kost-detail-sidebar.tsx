import { Check, MessageCircle, Phone } from "lucide-react";
import type { KostDetailResponseDto } from "@/api/types.gen";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Separator } from "@/components/ui/separator";
import {
  kostDetailMessages,
  kostDetailValueMessages,
} from "@/i18n/messages/kost-detail";
import { useIntl } from "react-intl";
import type { KostItem } from "../types";
import { cn } from "cn";

export interface KostDetailSidebarProps {
  kost: KostDetailResponseDto | KostItem;
  className?: string;
}

export function KostDetailSidebar({ kost, className }: KostDetailSidebarProps) {
  const intl = useIntl();
  const rooms = "rooms" in kost ? kost.rooms : undefined;

  const availableRooms =
    "availableRooms" in kost && typeof kost.availableRooms === "number"
      ? kost.availableRooms
      : (rooms?.reduce((acc, r) => acc + (r.availableRooms ?? 0), 0) ?? 0);

  const rawPhone =
    ("contactWhatsApp" in kost ? kost.contactWhatsApp : undefined) ||
    ("contactNumber" in kost ? kost.contactNumber : undefined) ||
    "";
  const cleanPhone = rawPhone.replace(/\D/g, "").replace(/^0/, "62");
  const contactName =
    ("contactName" in kost ? kost.contactName : undefined) ||
    intl.formatMessage(kostDetailMessages.ownerFallback);

  return (
    <div className={cn("sticky top-20 z-10", className)}>
      <Card className="p-6 border-border/80 shadow-md space-y-5 bg-card">
        <div>
          <div className="text-xs text-muted-foreground">
            {intl.formatMessage(kostDetailMessages.sidebarPriceFrom)}
          </div>
          <div className="text-2xl font-extrabold text-foreground tracking-tight">
            {intl.formatNumber(kost.basePriceMonthly ?? 0, {
              style: "currency",
              currency: "IDR",
              maximumFractionDigits: 0,
            })}
            <span className="text-xs font-normal text-muted-foreground">
              {" "}
              {intl.formatMessage(kostDetailMessages.perMonth)}
            </span>
          </div>
          <div className="text-xs text-emerald-600 font-semibold mt-1">
            ✓{" "}
            {intl.formatMessage(kostDetailValueMessages.roomsLeft, {
              count: availableRooms,
            })}
          </div>
        </div>

        <Separator />

        {/* Fast Booking / WhatsApp Actions */}
        <div className="space-y-2.5">
          {cleanPhone && (
            <>
              <a
                href={`https://wa.me/${cleanPhone}?text=${encodeURIComponent(
                  intl.formatMessage(kostDetailValueMessages.kostInquiry, {
                    contactName,
                    kostName: kost.name || "",
                  }),
                )}`}
                target="_blank"
                rel="noopener noreferrer"
                className="w-full block"
              >
                <Button className="w-full gap-2 font-bold cursor-pointer h-10 shadow-sm">
                  <MessageCircle className="size-4" />
                  <span>
                    {intl.formatMessage(
                      kostDetailMessages.sidebarContactWhatsApp,
                    )}
                  </span>
                </Button>
              </a>

              <a href={`tel:${cleanPhone}`} className="w-full block">
                <Button
                  variant="outline"
                  className="w-full gap-2 font-semibold cursor-pointer h-10"
                >
                  <Phone className="size-4" />
                  <span>
                    {intl.formatMessage(
                      kostDetailValueMessages.callContact,
                      { contactName },
                    )}
                  </span>
                </Button>
              </a>
            </>
          )}
        </div>

        <Separator />

        {/* Quick Policy Notes */}
        <div className="space-y-2 text-xs text-muted-foreground">
          <div className="flex items-center gap-2">
            <Check className="size-4 text-emerald-500 shrink-0" />
            <span>{intl.formatMessage(kostDetailMessages.sidebarGateAccess)}</span>
          </div>
          <div className="flex items-center gap-2">
            <Check className="size-4 text-emerald-500 shrink-0" />
            <span>{intl.formatMessage(kostDetailMessages.sidebarNoAdminFee)}</span>
          </div>
          <div className="flex items-center gap-2">
            <Check className="size-4 text-emerald-500 shrink-0" />
            <span>{intl.formatMessage(kostDetailMessages.sidebarNearShuttle)}</span>
          </div>
        </div>
      </Card>
    </div>
  );
}

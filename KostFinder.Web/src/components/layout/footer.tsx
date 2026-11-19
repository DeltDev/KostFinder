import { commonMessages, commonValueMessages } from "@/i18n/messages";
import { Link } from "@tanstack/react-router";
import { Building2, Mail, MapPin } from "lucide-react";
import { FormattedMessage, useIntl } from "react-intl";

export function Footer() {
  const intl = useIntl();
  const year = String(new Date().getFullYear());

  return (
    <footer className="border-t bg-card text-card-foreground">
      <div className="container max-w-6xl mx-auto px-4 sm:px-6 lg:px-8 py-8 md:py-10">
        <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-6">
          {/* Brand Info */}
          <div className="space-y-2">
            <Link
              to="/"
              className="flex items-center gap-2 font-bold text-base text-primary"
            >
              <Building2 className="size-4.5" />
              <span>KostFinder</span>
            </Link>
            <p className="max-w-lg text-xs sm:text-sm text-muted-foreground leading-relaxed">
              <FormattedMessage
                {...commonValueMessages.footerTagline}
                values={{
                  strong: (chunks) => <strong>{chunks}</strong>,
                }}
              />
            </p>
          </div>

          {/* Contact & Location Info */}
          <div className="flex flex-col sm:flex-row sm:items-center gap-3 sm:gap-6 text-xs text-muted-foreground shrink-0">
            <span className="flex items-center gap-1.5">
              <MapPin className="size-3.5 text-primary shrink-0" />
              {intl.formatMessage(commonMessages.cities)}
            </span>
            <span className="flex items-center gap-1.5">
              <Mail className="size-3.5 text-primary shrink-0" />
              hrd-salatiga@formulatrix.com
            </span>
          </div>
        </div>

        <div className="mt-8 flex flex-col items-center justify-between gap-3 border-t pt-6 text-xs text-muted-foreground sm:flex-row">
          <p>
            <FormattedMessage
              {...commonValueMessages.footerRights}
              values={{ year }}
            />
          </p>
          <p>PT Formulatrix Indonesia</p>
        </div>
      </div>
    </footer>
  );
}

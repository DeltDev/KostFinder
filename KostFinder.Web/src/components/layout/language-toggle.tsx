import { Button } from "@/components/ui/button";
import { useLocale } from "@/hooks";
import { commonMessages } from "@/i18n/messages";
import { cn } from "@/lib/utils";
import { useIntl } from "react-intl";

export function LanguageToggle({ className }: { className?: string }) {
  const intl = useIntl();
  const locale = useLocale((state) => state.locale);
  const toggleLocale = useLocale((state) => state.toggleLocale);

  const label = intl.formatMessage(
    locale === "id"
      ? commonMessages.switchToEnglish
      : commonMessages.switchToIndonesian
  );

  return (
    <Button
      variant="outline"
      size="icon"
      onClick={toggleLocale}
      aria-label={label}
      title={label}
      className={cn(
        "relative rounded-lg border-border/80 hover:bg-muted transition-colors",
        className
      )}
    >
      <span className="text-[11px] font-bold tracking-wide">
        {locale === "id" ? "ID" : "EN"}
      </span>
    </Button>
  );
}

import { Button } from "@/components/ui/button";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuGroup,
  DropdownMenuLabel,
  DropdownMenuRadioGroup,
  DropdownMenuRadioItem,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import { useLocale, type Locale } from "@/hooks";
import { commonMessages } from "@/i18n/messages";
import { cn } from "@/lib/utils";
import { Languages } from "lucide-react";
import { useIntl } from "react-intl";

export function LanguageToggle({ className }: { className?: string }) {
  const intl = useIntl();
  const locale = useLocale((state) => state.locale);
  const setLocale = useLocale((state) => state.setLocale);

  const label = intl.formatMessage(
    locale === "id"
      ? commonMessages.switchToEnglish
      : commonMessages.switchToIndonesian
  );

  return (
    <DropdownMenu>
      <DropdownMenuTrigger
        render={
          <Button
            variant="outline"
            size="icon"
            title={label}
            className={cn(
              "relative rounded-lg border-border/80 transition-colors hover:bg-muted",
              className
            )}
          />
        }
        aria-label={label}
      >
        <Languages className="h-4 w-4" />
      </DropdownMenuTrigger>

      <DropdownMenuContent align="end">
        <DropdownMenuGroup>
          <DropdownMenuLabel>{intl.formatMessage(commonMessages.language)}</DropdownMenuLabel>
          <DropdownMenuRadioGroup value={locale} onValueChange={(value) => setLocale(value as Locale)}>
            <DropdownMenuRadioItem value="id">{intl.formatMessage(commonMessages.languageIndonesian)}</DropdownMenuRadioItem>
            <DropdownMenuRadioItem value="en">{intl.formatMessage(commonMessages.languageEnglish)}</DropdownMenuRadioItem>
          </DropdownMenuRadioGroup>
        </DropdownMenuGroup>
      </DropdownMenuContent>
    </DropdownMenu>
  );
}

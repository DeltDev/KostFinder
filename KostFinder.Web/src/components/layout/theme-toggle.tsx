import { Button } from "@/components/ui/button";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import { useTheme } from "@/hooks";
import { commonMessages } from "@/i18n/messages";
import { Laptop, Moon, Sun } from "lucide-react";
import { useIntl } from "react-intl";

export function ThemeToggle({ className }: { className?: string }) {
  const intl = useIntl();
  const { setTheme } = useTheme();

  return (
    <DropdownMenu>
      <DropdownMenuTrigger
        render={
          <Button
            variant="outline"
            size="icon"
            className={`relative rounded-lg border-border/80 hover:bg-muted transition-colors ${
              className ?? ""
            }`}
          />
        }
      >
        <Sun className="size-4 scale-100 rotate-0 transition-all dark:scale-0 dark:-rotate-90" />
        <Moon className="absolute size-4 scale-0 rotate-90 transition-all dark:scale-100 dark:rotate-0" />
        <span className="sr-only">
          {intl.formatMessage(commonMessages.themeToggle)}
        </span>
      </DropdownMenuTrigger>

      <DropdownMenuContent align="end">
        <DropdownMenuItem onClick={() => setTheme("light")} className="cursor-pointer">
          <Sun className="size-4" />
          <span>{intl.formatMessage(commonMessages.themeLight)}</span>
        </DropdownMenuItem>
        <DropdownMenuItem onClick={() => setTheme("dark")} className="cursor-pointer">
          <Moon className="size-4" />
          <span>{intl.formatMessage(commonMessages.themeDark)}</span>
        </DropdownMenuItem>
        <DropdownMenuItem onClick={() => setTheme("system")} className="cursor-pointer">
          <Laptop className="size-4" />
          <span>{intl.formatMessage(commonMessages.themeSystem)}</span>
        </DropdownMenuItem>
      </DropdownMenuContent>
    </DropdownMenu>
  );
}

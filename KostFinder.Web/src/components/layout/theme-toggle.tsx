import { Button } from "@/components/ui/button";
import { useTheme } from "@/hooks";
import { Moon, Sun } from "lucide-react";

export function ThemeToggle({ className }: { className?: string }) {
  const { theme, toggleTheme } = useTheme();

  const getTooltip = () => {
    if (theme === "system") return "Mode: Sistem (Klik untuk ubah)";
    if (theme === "dark") return "Mode: Gelap (Klik untuk ubah)";
    return "Mode: Terang (Klik untuk ubah)";
  };

  return (
    <Button
      variant="outline"
      size="icon"
      onClick={toggleTheme}
      className={`relative size-9 rounded-lg overflow-hidden border-border/80 hover:bg-muted transition-colors ${
        className ?? ""
      }`}
      title={getTooltip()}
      aria-label={getTooltip()}
    >
      <Sun className="size-4 scale-100 rotate-0 transition-all duration-300 dark:scale-0 dark:-rotate-90 text-amber-500" />
      <Moon className="absolute size-4 scale-0 rotate-90 transition-all duration-300 dark:scale-100 dark:rotate-0 text-sky-400" />
      <span className="sr-only">Toggle theme</span>
    </Button>
  );
}

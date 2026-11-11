import { create } from "zustand";
import { persist } from "zustand/middleware";

export type Theme = "dark" | "light" | "system";

export interface ThemeState {
  theme: Theme;
  setTheme: (theme: Theme) => void;
  toggleTheme: () => void;
}

/**
 * Applies the dark/light class to <html> matching the official shadcn Vite guide:
 * https://ui.shadcn.com/docs/dark-mode/vite
 */
function applyTheme(theme: Theme) {
  if (typeof window === "undefined") return;

  const root = window.document.documentElement;
  root.classList.remove("light", "dark");

  if (theme === "system") {
    const systemTheme = window.matchMedia("(prefers-color-scheme: dark)")
      .matches
      ? "dark"
      : "light";

    root.classList.add(systemTheme);
    return;
  }

  root.classList.add(theme);
}

export const useTheme = create<ThemeState>()(
  persist(
    (set, get) => ({
      theme: "system",

      setTheme: (theme: Theme) => {
        applyTheme(theme);
        set({ theme });
      },

      toggleTheme: () => {
        const current = get().theme;
        let next: Theme;

        if (current === "light") {
          next = "dark";
        } else if (current === "dark") {
          next = "system";
        } else {
          // If system, toggle based on current active class
          const isCurrentlyDark =
            typeof document !== "undefined" &&
            document.documentElement.classList.contains("dark");
          next = isCurrentlyDark ? "light" : "dark";
        }

        applyTheme(next);
        set({ theme: next });
      },
    }),
    {
      name: "vite-ui-theme",
      onRehydrateStorage: () => (state) => {
        if (state) {
          applyTheme(state.theme);
        }
      },
    }
  )
);

// Listen to system OS theme changes when theme === "system"
if (typeof window !== "undefined") {
  const mediaQuery = window.matchMedia("(prefers-color-scheme: dark)");

  const handleSystemChange = () => {
    const { theme } = useTheme.getState();
    if (theme === "system") {
      applyTheme("system");
    }
  };

  mediaQuery.addEventListener("change", handleSystemChange);

  // Initial application on mount
  setTimeout(() => {
    const { theme } = useTheme.getState();
    applyTheme(theme);
  }, 0);
}

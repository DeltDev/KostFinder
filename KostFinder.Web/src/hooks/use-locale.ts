import { create } from "zustand";
import { persist } from "zustand/middleware";

export type Locale = "id" | "en";

export interface LocaleState {
  locale: Locale;
  setLocale: (locale: Locale) => void;
  toggleLocale: () => void;
}

function applyLocale(locale: Locale) {
  if (typeof window === "undefined") return;

  window.document.documentElement.lang = locale;
}

export const useLocale = create<LocaleState>()(
  persist(
    (set, get) => ({
      locale: "id",

      setLocale: (locale: Locale) => {
        applyLocale(locale);
        set({ locale });
      },

      toggleLocale: () => {
        const next = get().locale === "id" ? "en" : "id";
        get().setLocale(next);
      },
    }),
    {
      name: "kostfinder-locale",
      onRehydrateStorage: () => (state) => {
        if (state) {
          applyLocale(state.locale);
        }
      },
    }
  )
);

if (typeof window !== "undefined") {
  applyLocale(useLocale.getState().locale);
}

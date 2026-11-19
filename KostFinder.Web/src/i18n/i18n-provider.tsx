import { useLocale } from "@/hooks";
import type { ReactNode } from "react";
import { IntlProvider } from "react-intl";
import { IntlRuntimeBridge } from "./intl-runtime";
import en from "./messages/en.json";

const EMPTY_MESSAGES: Record<string, string> = {};

export function I18nProvider({ children }: { children: ReactNode }) {
  const locale = useLocale((state) => state.locale);

  return (
    <IntlProvider
      locale={locale}
      defaultLocale="id"
      messages={locale === "en" ? en : EMPTY_MESSAGES}
      onError={(error) => {
        if (error.code === "MISSING_TRANSLATION" && locale === "id") {
          return;
        }

        if (import.meta.env.DEV) {
          console.warn(error);
        }
      }}
    >
      <IntlRuntimeBridge />
      {children}
    </IntlProvider>
  );
}

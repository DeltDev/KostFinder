import { useEffect } from "react";
import { useIntl, type IntlShape, type MessageDescriptor } from "react-intl";

let activeIntl: IntlShape | null = null;

function setActiveIntl(intl: IntlShape | null) {
  activeIntl = intl;
}

/**
 * Resolves a message outside of React components, such as inside zod schemas.
 * Falls back to the descriptor's default message when no provider is mounted.
 */
export function translateMessage(descriptor: MessageDescriptor): string {
  if (activeIntl) {
    return activeIntl.formatMessage(descriptor);
  }

  if (typeof descriptor.defaultMessage === "string") {
    return descriptor.defaultMessage;
  }

  return descriptor.id ?? "";
}

export function IntlRuntimeBridge() {
  const intl = useIntl();

  useEffect(() => {
    setActiveIntl(intl);

    return () => setActiveIntl(null);
  }, [intl]);

  return null;
}

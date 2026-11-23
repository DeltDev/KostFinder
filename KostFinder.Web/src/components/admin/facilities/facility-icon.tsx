import { Sparkles } from "lucide-react";
import { DynamicIcon, iconNames, type IconName } from "lucide-react/dynamic";

const ICON_NAME_SET = new Set<string>(iconNames);
const LABEL_OVERRIDES: Record<string, string> = {
  ac: "AC",
  cctv: "CCTV",
  wifi: "WiFi",
};

/**
 * Normalizes both the documented kebab-case slugs ("air-vent") and the legacy
 * PascalCase values ("AirVent") written by the old icon picker into one form.
 */
export function normalizeIconName(name?: string | null): string {
  if (!name) return "";
  return name
    .trim()
    .replace(/([a-z0-9])([A-Z])/g, "$1-$2")
    .replace(/[\s_]+/g, "-")
    .toLowerCase()
    .replace(/-+/g, "-")
    .replace(/^-|-$/g, "");
}

export function isKnownIconName(name: string): name is IconName {
  return ICON_NAME_SET.has(name);
}

/** "washing-machine" -> "Washing machine" */
export function formatIconLabel(name: string): string {
  const [first, ...rest] = name.split("-").filter(Boolean);
  if (!first) return "";

  const render = (part: string) => LABEL_OVERRIDES[part] ?? part;
  const head = render(first);
  return [
    head.charAt(0).toUpperCase() + head.slice(1),
    ...rest.map(render),
  ].join(" ");
}

export interface FacilityIconProps {
  name?: string | null;
  className?: string;
}

/** Renders a facility's lucide slug. Unknown or empty names fall back to Sparkles. */
export function FacilityIcon({ name, className }: FacilityIconProps) {
  const normalized = normalizeIconName(name);

  if (!isKnownIconName(normalized)) {
    return <Sparkles className={className} />;
  }

  return (
    <DynamicIcon
      name={normalized}
      className={className}
      fallback={() => <Sparkles className={className} />}
    />
  );
}

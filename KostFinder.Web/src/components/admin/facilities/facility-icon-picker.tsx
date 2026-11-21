import {
  InputGroup,
  InputGroupAddon,
  InputGroupButton,
  InputGroupInput,
} from "@/components/ui/input-group";
import {
  adminMessages,
  adminValueMessages,
} from "@/i18n/messages/admin";
import { Search, X } from "lucide-react";
import { iconNames } from "lucide-react/dynamic";
import { useMemo, useState } from "react";
import { useIntl } from "react-intl";
import {
  FacilityIcon,
  formatIconLabel,
  normalizeIconName,
} from "./facility-icon";

const MAX_VISIBLE_ICONS = 120;

export interface FacilityIconPickerProps {
  /** Selected lucide slug. */
  value: string;
  onChange: (value: string) => void;
}

export function FacilityIconPicker({
  value,
  onChange,
}: FacilityIconPickerProps) {
  const intl = useIntl();
  const [query, setQuery] = useState("");

  const normalizedQuery = normalizeIconName(query);
  const matches = useMemo(
    () =>
      normalizedQuery
        ? iconNames.filter((name) => name.includes(normalizedQuery))
        : iconNames,
    [normalizedQuery],
  );
  const visibleIcons = matches.slice(0, MAX_VISIBLE_ICONS);
  const selected = normalizeIconName(value);

  return (
    <div className="flex flex-col gap-2">
      <InputGroup>
        <InputGroupAddon align="inline-start">
          <Search />
        </InputGroupAddon>
        <InputGroupInput
          value={query}
          onChange={(event) => setQuery(event.target.value)}
          placeholder={intl.formatMessage(
            adminMessages.facilitiesIconPickerSearchPlaceholder,
          )}
          aria-label={intl.formatMessage(
            adminMessages.facilitiesIconPickerSearchPlaceholder,
          )}
        />
        {query && (
          <InputGroupAddon align="inline-end">
            <InputGroupButton size="icon-xs" onClick={() => setQuery("")}>
              <X />
              <span className="sr-only">
                {intl.formatMessage(adminMessages.clearSearch)}
              </span>
            </InputGroupButton>
          </InputGroupAddon>
        )}
      </InputGroup>

      {matches.length === 0 ? (
        <p className="py-4 text-center text-xs text-muted-foreground">
          {intl.formatMessage(adminMessages.facilitiesIconPickerEmpty)}
        </p>
      ) : (
        <div className="max-h-56 overflow-y-auto overscroll-contain rounded-md border border-border p-1">
          <div className="grid grid-cols-8 gap-0.5">
            {visibleIcons.map((name) => {
              const label = formatIconLabel(name);
              const isSelected = selected === name;
              return (
                <button
                  key={name}
                  type="button"
                  onClick={() => onChange(name)}
                  title={label}
                  aria-label={label}
                  aria-pressed={isSelected}
                  className={`flex size-10 items-center justify-center rounded-md border transition-colors ${
                    isSelected
                      ? "border-primary bg-primary text-primary-foreground"
                      : "border-transparent text-muted-foreground hover:bg-muted hover:text-foreground"
                  }`}
                >
                  <FacilityIcon name={name} className="size-4" />
                </button>
              );
            })}
          </div>
        </div>
      )}

      <p className="text-xs text-muted-foreground">
        {intl.formatMessage(adminValueMessages.facilitiesIconPickerCount, {
          shown: visibleIcons.length,
          total: matches.length,
        })}
      </p>
      <p className="text-xs font-medium text-foreground">
        {intl.formatMessage(adminValueMessages.facilitiesIconPickerSelected, {
          name: formatIconLabel(selected) || "—",
        })}
      </p>
    </div>
  );
}

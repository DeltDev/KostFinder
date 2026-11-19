import { Button } from "@/components/ui/button";
import { manageRoomMessages } from "@/i18n/messages/manage-rooms";
import { Minus, Plus } from "lucide-react";
import type { ChangeEvent } from "react";
import { useIntl } from "react-intl";

export interface RoomAvailabilityStepperProps {
  value: number;
  onChange: (newValue: number) => void;
  disabled?: boolean;
  min?: number;
  max?: number;
  className?: string;
}

export function RoomAvailabilityStepper({
  value,
  onChange,
  disabled = false,
  min = 0,
  max = 999,
  className = "",
}: RoomAvailabilityStepperProps) {
  const intl = useIntl();

  const handleDecrement = () => {
    if (value > min) {
      onChange(value - 1);
    }
  };

  const handleIncrement = () => {
    if (value < max) {
      onChange(value + 1);
    }
  };

  const handleInputChange = (e: ChangeEvent<HTMLInputElement>) => {
    const parsed = parseInt(e.target.value, 10);
    if (isNaN(parsed)) {
      onChange(min);
    } else {
      const clamped = Math.max(min, Math.min(max, parsed));
      onChange(clamped);
    }
  };

  return (
    <div className={`inline-flex items-center gap-1.5 ${className}`}>
      <Button
        type="button"
        variant="outline"
        size="icon"
        className="size-7 rounded-md border-border/80 text-muted-foreground hover:text-foreground shrink-0"
        onClick={handleDecrement}
        disabled={disabled || value <= min}
        title={intl.formatMessage(manageRoomMessages.stepperDecrement)}
      >
        <Minus className="size-3.5" />
      </Button>

      <input
        type="number"
        min={min}
        max={max}
        value={value}
        onChange={handleInputChange}
        disabled={disabled}
        className="w-12 h-7 text-center text-xs font-semibold rounded-md border border-input bg-background/50 [appearance:textfield] [&::-webkit-outer-spin-button]:appearance-none [&::-webkit-inner-spin-button]:appearance-none focus:outline-none focus:ring-1 focus:ring-ring"
      />

      <Button
        type="button"
        variant="outline"
        size="icon"
        className="size-7 rounded-md border-border/80 text-muted-foreground hover:text-foreground shrink-0"
        onClick={handleIncrement}
        disabled={disabled || value >= max}
        title={intl.formatMessage(manageRoomMessages.stepperIncrement)}
      >
        <Plus className="size-3.5" />
      </Button>
    </div>
  );
}


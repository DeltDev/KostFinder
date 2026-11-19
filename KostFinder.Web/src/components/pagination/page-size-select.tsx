import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";

export const PAGE_SIZE_OPTIONS = [10, 25, 50, 100] as const;

const items = PAGE_SIZE_OPTIONS.map((size) => ({
  label: String(size),
  value: String(size),
}));

export interface PageSizeSelectProps {
  label: string;
  value: number;
  onValueChange: (size: number) => void;
}

export function PageSizeSelect({
  label,
  value,
  onValueChange,
}: PageSizeSelectProps) {
  return (
    <div className="flex items-center gap-2">
      <label htmlFor="page-size-select" className="whitespace-nowrap">
        {label}
      </label>
      <Select
        items={items}
        value={String(value)}
        onValueChange={(next) => {
          if (next) onValueChange(Number(next));
        }}
      >
        <SelectTrigger id="page-size-select" className="w-20">
          <SelectValue />
        </SelectTrigger>
        <SelectContent>
          <SelectGroup>
            {items.map((item) => (
              <SelectItem key={item.value} value={item.value}>
                {item.label}
              </SelectItem>
            ))}
          </SelectGroup>
        </SelectContent>
      </Select>
    </div>
  );
}

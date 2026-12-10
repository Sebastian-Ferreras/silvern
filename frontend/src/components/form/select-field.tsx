import { FieldErrorSlot } from "@/components/form/field-error";
import { FIELD_INPUT_CLASS } from "@/components/form/field-input";
import { Label } from "@/components/ui/label";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";

export type SelectFieldItem = { value: string; label: string };

type SelectFieldProps = {
  id: string;
  label: string;
  placeholder: string;
  items: SelectFieldItem[];
  value: string;
  onChange: (value: string) => void;
  error?: string;
};

export function SelectField({ id, label, placeholder, items, value, onChange, error }: SelectFieldProps) {
  const labelId = `${id}-label`;
  const errorId = `${id}-error`;

  return (
    <div className="grid gap-1.5">
      <Label id={labelId} className="text-[13px] font-medium">
        {label}
      </Label>
      <Select items={items} value={value || null} onValueChange={(next) => onChange(next ?? "")}>
        <SelectTrigger
          aria-labelledby={labelId}
          aria-invalid={error ? true : undefined}
          aria-describedby={error ? errorId : undefined}
          className={`${FIELD_INPUT_CLASS} w-full`}
        >
          <SelectValue placeholder={placeholder} />
        </SelectTrigger>
        <SelectContent alignItemWithTrigger={false}>
          {items.map((item) => (
            <SelectItem key={item.value} value={item.value}>
              {item.label}
            </SelectItem>
          ))}
        </SelectContent>
      </Select>
      <FieldErrorSlot id={errorId} message={error} />
    </div>
  );
}

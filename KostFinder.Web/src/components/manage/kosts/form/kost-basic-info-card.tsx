import {
  FormControl,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form";
import { Input } from "@/components/ui/input";
import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { Textarea } from "@/components/ui/textarea";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import type { KostType } from "@/api";
import { manageKostMessages } from "@/i18n/messages/manage-kosts";
import { useFormContext } from "react-hook-form";
import { useIntl } from "react-intl";
import type { KostFormValues } from "../kost-form";

export function KostBasicInfoCard() {
  const intl = useIntl();
  const form = useFormContext<KostFormValues>();

  const kostTypeOptions: Record<KostType, string> = {
    Unknown: intl.formatMessage(manageKostMessages.kostTypeUnknownOption),
    Male: intl.formatMessage(manageKostMessages.kostTypeMaleOption),
    Female: intl.formatMessage(manageKostMessages.kostTypeFemaleOption),
    Mixed: intl.formatMessage(manageKostMessages.kostTypeMixedOption),
  };

  return (
    <Card>
      <CardHeader>
        <CardTitle>
          {intl.formatMessage(manageKostMessages.formBasicTitle)}
        </CardTitle>
        <CardDescription>
          {intl.formatMessage(manageKostMessages.formBasicDescription)}
        </CardDescription>
      </CardHeader>
      <CardContent className="flex flex-col gap-4">
        <FormField
          control={form.control}
          name="name"
          render={({ field }) => (
            <FormItem>
              <FormLabel>
                {intl.formatMessage(manageKostMessages.formBasicNameLabel)}
              </FormLabel>
              <FormControl>
                <Input
                  placeholder={intl.formatMessage(
                    manageKostMessages.formBasicNamePlaceholder,
                  )}
                  {...field}
                />
              </FormControl>
              <FormMessage />
            </FormItem>
          )}
        />

        <FormField
          control={form.control}
          name="type"
          render={({ field }) => (
            <FormItem>
              <FormLabel>
                {intl.formatMessage(manageKostMessages.formBasicTypeLabel)}
              </FormLabel>
              <Select
                items={kostTypeOptions}
                value={field.value ?? ""}
                onValueChange={(val) => {
                  if (val) {
                    field.onChange(val);
                  }
                }}
              >
                <FormControl>
                  <SelectTrigger className="w-full">
                    <SelectValue
                      placeholder={intl.formatMessage(
                        manageKostMessages.formBasicTypePlaceholder,
                      )}
                    >
                      {(value: string | null) =>
                        value && value in kostTypeOptions
                          ? (kostTypeOptions[value as KostType] ?? value)
                          : intl.formatMessage(
                              manageKostMessages.formBasicTypePlaceholder,
                            )
                      }
                    </SelectValue>
                  </SelectTrigger>
                </FormControl>
                <SelectContent>
                  <SelectGroup>
                    {Object.entries(kostTypeOptions).map(([val, label]) => (
                      <SelectItem key={val} value={val}>
                        {label}
                      </SelectItem>
                    ))}
                  </SelectGroup>
                </SelectContent>
              </Select>
              <FormMessage />
            </FormItem>
          )}
        />

        <FormField
          control={form.control}
          name="description"
          render={({ field }) => (
            <FormItem>
              <FormLabel>
                {intl.formatMessage(
                  manageKostMessages.formBasicDescriptionLabel,
                )}
              </FormLabel>
              <FormControl>
                <Textarea
                  rows={3}
                  placeholder={intl.formatMessage(
                    manageKostMessages.formBasicDescriptionPlaceholder,
                  )}
                  {...field}
                />
              </FormControl>
              <FormMessage />
            </FormItem>
          )}
        />
      </CardContent>
    </Card>
  );
}

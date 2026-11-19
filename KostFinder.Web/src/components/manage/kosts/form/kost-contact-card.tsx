import {
  FormControl,
  FormDescription,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form";
import { Input } from "@/components/ui/input";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { manageKostMessages } from "@/i18n/messages/manage-kosts";
import { useFormContext } from "react-hook-form";
import { useIntl } from "react-intl";
import type { KostFormValues } from "../kost-form";

export function KostContactCard() {
  const intl = useIntl();
  const form = useFormContext<KostFormValues>();

  return (
    <Card>
      <CardHeader>
        <CardTitle>
          {intl.formatMessage(manageKostMessages.formContactTitle)}
        </CardTitle>
        <CardDescription>
          {intl.formatMessage(manageKostMessages.formContactDescription)}
        </CardDescription>
      </CardHeader>
      <CardContent className="flex flex-col gap-4">
        <FormField
          control={form.control}
          name="contactName"
          render={({ field }) => (
            <FormItem>
              <FormLabel>
                {intl.formatMessage(manageKostMessages.formContactNameLabel)}
              </FormLabel>
              <FormControl>
                <Input
                  placeholder={intl.formatMessage(
                    manageKostMessages.formContactNamePlaceholder,
                  )}
                  {...field}
                />
              </FormControl>
              <FormDescription>
                {intl.formatMessage(manageKostMessages.formContactNameHint)}
              </FormDescription>
              <FormMessage />
            </FormItem>
          )}
        />

        <FormField
          control={form.control}
          name="contactNumber"
          render={({ field }) => (
            <FormItem>
              <FormLabel>
                {intl.formatMessage(manageKostMessages.formContactPhoneLabel)}
              </FormLabel>
              <FormControl>
                <Input
                  type="tel"
                  placeholder={intl.formatMessage(
                    manageKostMessages.formContactPhonePlaceholder,
                  )}
                  {...field}
                />
              </FormControl>
              <FormDescription>
                {intl.formatMessage(manageKostMessages.formContactPhoneHint)}
              </FormDescription>
              <FormMessage />
            </FormItem>
          )}
        />
      </CardContent>
    </Card>
  );
}

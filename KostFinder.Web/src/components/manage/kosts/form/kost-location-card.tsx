import {
  FormControl,
  FormDescription,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form";
import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { toast } from "@/components/ui/toast";
import {
  manageKostMessages,
  manageKostValueMessages,
} from "@/i18n/messages/manage-kosts";
import { extractCoordsFromGmapsUrl } from "@/lib/gmaps";
import { useFormContext } from "react-hook-form";
import { useIntl } from "react-intl";
import type { KostFormValues } from "../kost-form";

export function KostLocationCard() {
  const intl = useIntl();
  const form = useFormContext<KostFormValues>();

  return (
    <Card>
      <CardHeader>
        <CardTitle>
          {intl.formatMessage(manageKostMessages.formLocationTitle)}
        </CardTitle>
        <CardDescription>
          {intl.formatMessage(manageKostMessages.formLocationDescription)}
        </CardDescription>
      </CardHeader>
      <CardContent className="flex flex-col gap-4">
        <FormField
          control={form.control}
          name="address"
          render={({ field }) => (
            <FormItem>
              <FormLabel>
                {intl.formatMessage(
                  manageKostMessages.formLocationAddressLabel,
                )}
              </FormLabel>
              <FormControl>
                <Textarea
                  rows={2}
                  placeholder={intl.formatMessage(
                    manageKostMessages.formLocationAddressPlaceholder,
                  )}
                  {...field}
                />
              </FormControl>
              <FormDescription>
                {intl.formatMessage(
                  manageKostMessages.formLocationAddressHint,
                )}
              </FormDescription>
              <FormMessage />
            </FormItem>
          )}
        />

        <FormField
          control={form.control}
          name="gmapsUrl"
          render={({ field }) => (
            <FormItem>
              <FormLabel>
                {intl.formatMessage(manageKostMessages.formLocationGmapsLabel)}
              </FormLabel>
              <FormControl>
                <Input
                  type="url"
                  placeholder="https://maps.app.goo.gl/... atau https://www.google.com/maps/@..."
                  value={field.value ?? ""}
                  onChange={(e) => {
                    const url = e.target.value;
                    field.onChange(url);
                    const coords = extractCoordsFromGmapsUrl(url);
                    if (coords) {
                      form.setValue("latitude", coords.lat, {
                        shouldValidate: true,
                        shouldDirty: true,
                      });
                      form.setValue("longitude", coords.lng, {
                        shouldValidate: true,
                        shouldDirty: true,
                      });
                      toast.add({
                        title: intl.formatMessage(
                          manageKostMessages.formLocationCoordsTitle,
                        ),
                        description: intl.formatMessage(
                          manageKostValueMessages.formLocationCoordsDescription,
                          { lat: coords.lat, lng: coords.lng },
                        ),
                        type: "success",
                      });
                    }
                  }}
                />
              </FormControl>
              <FormDescription>
                {intl.formatMessage(manageKostMessages.formLocationGmapsHint)}
              </FormDescription>
              <FormMessage />
            </FormItem>
          )}
        />

        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <FormField
            control={form.control}
            name="latitude"
            render={({ field }) => (
              <FormItem>
                <FormLabel>Latitude</FormLabel>
                <FormControl>
                  <Input
                    type="number"
                    step="any"
                    placeholder="-7.3475"
                    value={field.value ?? ""}
                    onChange={(e) =>
                      field.onChange(
                        e.target.value === ""
                          ? undefined
                          : parseFloat(e.target.value),
                      )
                    }
                  />
                </FormControl>
                <FormMessage />
              </FormItem>
            )}
          />

          <FormField
            control={form.control}
            name="longitude"
            render={({ field }) => (
              <FormItem>
                <FormLabel>Longitude</FormLabel>
                <FormControl>
                  <Input
                    type="number"
                    step="any"
                    placeholder="110.5192"
                    value={field.value ?? ""}
                    onChange={(e) =>
                      field.onChange(
                        e.target.value === ""
                          ? undefined
                          : parseFloat(e.target.value),
                      )
                    }
                  />
                </FormControl>
                <FormMessage />
              </FormItem>
            )}
          />
        </div>
      </CardContent>
    </Card>
  );
}

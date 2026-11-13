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
import { extractCoordsFromGmapsUrl } from "@/lib/gmaps";
import { useFormContext } from "react-hook-form";
import type { KostFormValues } from "../kost-form";

export function KostLocationCard() {
  const form = useFormContext<KostFormValues>();

  return (
    <Card>
      <CardHeader>
        <CardTitle>2. Lokasi & Alamat Properti</CardTitle>
        <CardDescription>
          Alamat fisik lengkap, tautan Google Maps, serta koordinat GPS untuk
          menghitung jarak ke kantor Formulatrix
        </CardDescription>
      </CardHeader>
      <CardContent className="flex flex-col gap-4">
        <FormField
          control={form.control}
          name="address"
          render={({ field }) => (
            <FormItem>
              <FormLabel>Alamat Lengkap</FormLabel>
              <FormControl>
                <Textarea
                  rows={2}
                  placeholder="Contoh: Jl. Soekarno Hatta Gang Melati No. 12, Kelurahan Noborejo, Kec. Argomulyo, Kota Salatiga"
                  {...field}
                />
              </FormControl>
              <FormDescription>
                Tuliskan nama jalan, nomor rumah, RT/RW, dan patokan sekitar agar
                mudah dijangkau.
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
              <FormLabel>Tautan Google Maps (gmaps_url)</FormLabel>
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
                        title: "Koordinat Berhasil Diekstrak",
                        description: `Latitude (${coords.lat}) & Longitude (${coords.lng}) terisi otomatis dari URL Google Maps.`,
                        type: "success",
                      });
                    }
                  }}
                />
              </FormControl>
              <FormDescription>
                Tempel tautan Google Maps kost Anda. Koordinat latitude &
                longitude akan diekstrak otomatis jika tersedia.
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

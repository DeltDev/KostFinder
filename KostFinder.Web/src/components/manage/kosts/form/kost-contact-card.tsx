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
import { useFormContext } from "react-hook-form";
import type { KostFormValues } from "../kost-form";

export function KostContactCard() {
  const form = useFormContext<KostFormValues>();

  return (
    <Card>
      <CardHeader>
        <CardTitle>4. Kontak Pengelola</CardTitle>
        <CardDescription>
          Narahubung pengelola yang dapat dihubungi oleh calon penyewa
        </CardDescription>
      </CardHeader>
      <CardContent className="flex flex-col gap-4">
        <FormField
          control={form.control}
          name="contactName"
          render={({ field }) => (
            <FormItem>
              <FormLabel>Nama Kontak Pengelola</FormLabel>
              <FormControl>
                <Input
                  placeholder="Contoh: Budi Santoso / Ibu Siti"
                  {...field}
                />
              </FormControl>
              <FormDescription>
                Nama pemilik atau penjaga kost yang bertindak sebagai narahubung
                calon penyewa.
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
              <FormLabel>Nomor WhatsApp / Kontak Aktif</FormLabel>
              <FormControl>
                <Input
                  type="tel"
                  placeholder="Contoh: 081234567890"
                  value={field.value}
                  onChange={(e) => {
                    const val = e.target.value;
                    field.onChange(val);
                    form.setValue("contactWhatsApp", val);
                  }}
                />
              </FormControl>
              <FormDescription>
                Nomor WhatsApp aktif untuk menerima pesan obrolan langsung dari
                tombol WhatsApp di kartu kost.
              </FormDescription>
              <FormMessage />
            </FormItem>
          )}
        />
      </CardContent>
    </Card>
  );
}

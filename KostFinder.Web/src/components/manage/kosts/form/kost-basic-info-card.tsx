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
import { KOST_TYPE_OPTIONS } from "@/constants";
import type { KostType } from "@/api";
import { useFormContext } from "react-hook-form";
import type { KostFormValues } from "../kost-form";

export function KostBasicInfoCard() {
  const form = useFormContext<KostFormValues>();

  return (
    <Card>
      <CardHeader>
        <CardTitle>1. Informasi Dasar Kost</CardTitle>
        <CardDescription>
          Nama properti, tipe penghuni, dan deskripsi singkat
        </CardDescription>
      </CardHeader>
      <CardContent className="flex flex-col gap-4">
        <FormField
          control={form.control}
          name="name"
          render={({ field }) => (
            <FormItem>
              <FormLabel>Nama Kost</FormLabel>
              <FormControl>
                <Input
                  placeholder="Contoh: Kost Griya Asri Noborejo"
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
              <FormLabel>Tipe Penghuni Kost</FormLabel>
              <Select
                items={KOST_TYPE_OPTIONS}
                value={field.value ?? ""}
                onValueChange={(val) => {
                  if (val) {
                    field.onChange(val);
                  }
                }}
              >
                <FormControl>
                  <SelectTrigger className="w-full">
                    <SelectValue placeholder="Pilih tipe penghuni...">
                      {(value: string | null) =>
                        value && value in KOST_TYPE_OPTIONS
                          ? (KOST_TYPE_OPTIONS[value as KostType] ?? value)
                          : "Pilih tipe penghuni..."
                      }
                    </SelectValue>
                  </SelectTrigger>
                </FormControl>
                <SelectContent>
                  <SelectGroup>
                    {Object.entries(KOST_TYPE_OPTIONS).map(([val, label]) => (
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
              <FormLabel>Deskripsi Kost & Lingkungan</FormLabel>
              <FormControl>
                <Textarea
                  rows={3}
                  placeholder="Ceritakan kelebihan kost, suasana lingkungan, jarak ke warung makan, dsb..."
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

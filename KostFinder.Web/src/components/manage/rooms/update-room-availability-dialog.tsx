import {
  getApiKostsByIdQueryKey,
  getApiKostsQueryKey,
  patchApiRoomsByIdAvailabilityMutation,
} from "@/api/@tanstack/react-query.gen";
import type { RoomDetailResponseDto } from "@/api/types.gen";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import {
  Form,
  FormControl,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form";
import {
  InputGroup,
  InputGroupAddon,
  InputGroupButton,
  InputGroupInput,
} from "@/components/ui/input-group";
import { toast } from "@/components/ui/toast";
import { getErrorMessage } from "@/lib/error";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Loader2, Minus, Plus } from "lucide-react";
import { useEffect } from "react";
import { useForm } from "react-hook-form";
import { z } from "zod";

const updateRoomAvailabilitySchema = z.object({
  availableRooms: z
    .string()
    .trim()
    .min(1, "Jumlah unit kamar wajib diisi.")
    .refine(
      (val) => Number.isInteger(Number(val)) && Number(val) >= 0,
      "Jumlah unit kamar harus berupa bilangan bulat tidak negatif (>= 0).",
    )
    .refine(
      (val) => Number(val) <= 999,
      "Jumlah unit kamar maksimal 999 unit.",
    ),
});

type UpdateRoomAvailabilityFormValues = z.infer<
  typeof updateRoomAvailabilitySchema
>;

export interface UpdateRoomAvailabilityDialogProps {
  open: boolean;
  user?: never;
  room: RoomDetailResponseDto | null;
  kostId: string;
  onOpenChange: (open: boolean) => void;
}

export function UpdateRoomAvailabilityDialog({
  open,
  room,
  kostId,
  onOpenChange,
}: UpdateRoomAvailabilityDialogProps) {
  const queryClient = useQueryClient();

  const form = useForm<UpdateRoomAvailabilityFormValues>({
    resolver: zodResolver(updateRoomAvailabilitySchema),
    defaultValues: {
      availableRooms: "0",
    },
  });

  useEffect(() => {
    if (open && room) {
      form.reset({
        availableRooms: String(room.availableRooms ?? 0),
      });
    }
  }, [open, room, form]);

  const updateAvailabilityMutation = useMutation({
    ...patchApiRoomsByIdAvailabilityMutation(),
    onSuccess: (data, variables) => {
      queryClient.invalidateQueries({
        queryKey: getApiKostsByIdQueryKey({ path: { id: kostId } }),
      });
      queryClient.invalidateQueries({
        queryKey: getApiKostsQueryKey(),
      });

      toast.add({
        title: "Ketersediaan Diperbarui",
        description: `Ketersediaan tipe kamar ${data.name ?? room?.name ?? ""} berhasil diubah menjadi ${variables.body?.availableRooms} unit.`,
        type: "success",
      });

      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Mengubah Ketersediaan",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat mengubah ketersediaan kamar.",
        ),
        type: "error",
      });
    },
  });

  const handleDecrement = () => {
    const current = parseInt(form.getValues("availableRooms"), 10) || 0;
    form.setValue("availableRooms", String(Math.max(0, current - 1)), {
      shouldValidate: true,
      shouldDirty: true,
    });
  };

  const handleIncrement = () => {
    const current = parseInt(form.getValues("availableRooms"), 10) || 0;
    form.setValue("availableRooms", String(Math.min(999, current + 1)), {
      shouldValidate: true,
      shouldDirty: true,
    });
  };

  const onSubmit = (values: UpdateRoomAvailabilityFormValues) => {
    if (!room?.id) return;

    updateAvailabilityMutation.mutate({
      path: { id: room.id },
      body: {
        availableRooms: Number(values.availableRooms),
      },
    });
  };

  return (
    <Dialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (!updateAvailabilityMutation.isPending) {
          onOpenChange(nextOpen);
          if (!nextOpen) {
            form.reset();
          }
        }
      }}
    >
      <DialogContent>
        <Form {...form}>
          <form
            onSubmit={form.handleSubmit(onSubmit)}
            className="flex flex-col gap-4"
          >
            <DialogHeader>
              <DialogTitle>Ubah Ketersediaan Kamar</DialogTitle>
              <DialogDescription>
                Tentukan jumlah unit kamar kosong untuk tipe kamar{" "}
                <span className="font-medium text-foreground">
                  {room?.name || "-"}
                </span>
                .
              </DialogDescription>
            </DialogHeader>

            <div className="flex flex-col gap-3">
              <FormField
                control={form.control}
                name="availableRooms"
                render={({ field }) => {
                  const numericVal = parseInt(field.value, 10) || 0;
                  return (
                    <FormItem>
                      <FormLabel>Jumlah Kamar Siap Huni (Unit)</FormLabel>
                      <FormControl>
                        <InputGroup className="h-9">
                          <InputGroupAddon align="inline-start">
                            <InputGroupButton
                              type="button"
                              size="icon-xs"
                              variant="ghost"
                              onClick={handleDecrement}
                              disabled={updateAvailabilityMutation.isPending}
                              title="Kurangi 1 unit"
                            >
                              <Minus className="size-3.5" />
                            </InputGroupButton>
                          </InputGroupAddon>

                          <InputGroupInput
                            type="number"
                            min={0}
                            max={999}
                            disabled={updateAvailabilityMutation.isPending}
                            placeholder="0"
                            className="text-center font-semibold [appearance:textfield] [&::-webkit-outer-spin-button]:appearance-none [&::-webkit-inner-spin-button]:appearance-none"
                            {...field}
                          />

                          <InputGroupAddon align="inline-end">
                            <InputGroupButton
                              type="button"
                              size="icon-xs"
                              variant="ghost"
                              onClick={handleIncrement}
                              disabled={
                                updateAvailabilityMutation.isPending ||
                                numericVal >= 999
                              }
                              title="Tambah 1 unit"
                            >
                              <Plus className="size-3.5" />
                            </InputGroupButton>
                          </InputGroupAddon>
                        </InputGroup>
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  );
                }}
              />
            </div>

            <DialogFooter>
              <Button
                variant="outline"
                type="button"
                onClick={() => onOpenChange(false)}
                disabled={updateAvailabilityMutation.isPending}
              >
                Batal
              </Button>
              <Button
                type="submit"
                disabled={updateAvailabilityMutation.isPending}
              >
                {updateAvailabilityMutation.isPending && (
                  <Loader2 className="animate-spin" data-icon="inline-start" />
                )}
                Simpan Perubahan
              </Button>
            </DialogFooter>
          </form>
        </Form>
      </DialogContent>
    </Dialog>
  );
}

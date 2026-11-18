import { putApiAuthMe } from "@/api/sdk.gen";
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
  Field,
  FieldError,
  FieldGroup,
  FieldLabel,
} from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { toast } from "@/components/ui/toast";
import { useAuth } from "@/hooks";
import { getErrorMessage } from "@/lib/error";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation } from "@tanstack/react-query";
import { Loader2 } from "lucide-react";
import { useEffect } from "react";
import { useForm } from "react-hook-form";
import {
  updateNameSchema,
  type UpdateNameFormValues,
} from "./update-name-dialog.schema";

export interface UpdateNameDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
}

export function UpdateNameDialog({
  open,
  onOpenChange,
}: UpdateNameDialogProps) {
  const { user } = useAuth();

  const form = useForm<UpdateNameFormValues>({
    resolver: zodResolver(updateNameSchema),
    defaultValues: { fullName: "" },
  });

  const { errors } = form.formState;

  useEffect(() => {
    if (open) {
      form.reset({ fullName: user?.fullName ?? "" });
    }
  }, [open, user?.fullName, form]);

  const updateNameMutation = useMutation({
    mutationFn: async (values: UpdateNameFormValues) => {
      const { data } = await putApiAuthMe({
        body: { fullName: values.fullName.trim() },
        throwOnError: true,
      });

      return data;
    },
    onSuccess: (updatedUser, values) => {
      useAuth.setState({ user: updatedUser, isAuthenticated: true });

      toast.add({
        title: "Nama Diperbarui",
        description: `Nama lengkap berhasil diubah menjadi ${values.fullName.trim()}.`,
        type: "success",
      });

      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Memperbarui Nama",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat memperbarui nama lengkap.",
        ),
        type: "error",
      });
    },
  });

  const onSubmit = (values: UpdateNameFormValues) => {
    updateNameMutation.mutate(values);
  };

  return (
    <Dialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (updateNameMutation.isPending) return;

        onOpenChange(nextOpen);
        if (!nextOpen) {
          form.reset();
        }
      }}
    >
      <DialogContent>
        <form
          onSubmit={form.handleSubmit(onSubmit)}
          noValidate
          className="flex flex-col gap-4"
        >
          <DialogHeader>
            <DialogTitle>Ubah Nama</DialogTitle>
            <DialogDescription>
              Perbarui nama lengkap yang tampil pada akun Anda.
            </DialogDescription>
          </DialogHeader>

          <FieldGroup>
            <Field data-invalid={!!errors.fullName}>
              <FieldLabel htmlFor="full-name">Nama Lengkap</FieldLabel>
              <Input
                id="full-name"
                placeholder="Contoh: Budi Santoso"
                disabled={updateNameMutation.isPending}
                aria-invalid={!!errors.fullName}
                autoComplete="name"
                autoFocus
                {...form.register("fullName")}
              />
              {errors.fullName?.message && (
                <FieldError errors={[{ message: errors.fullName.message }]} />
              )}
            </Field>
          </FieldGroup>

          <DialogFooter>
            <Button
              variant="outline"
              type="button"
              onClick={() => onOpenChange(false)}
              disabled={updateNameMutation.isPending}
            >
              Batal
            </Button>
            <Button type="submit" disabled={updateNameMutation.isPending}>
              {updateNameMutation.isPending && (
                <Loader2 className="animate-spin" data-icon="inline-start" />
              )}
              Simpan Nama
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}

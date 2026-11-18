import { putApiAuthMePassword } from "@/api/sdk.gen";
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
import { useNavigate } from "@tanstack/react-router";
import { Loader2 } from "lucide-react";
import { useEffect } from "react";
import { useForm } from "react-hook-form";
import {
  changePasswordSchema,
  type ChangePasswordFormValues,
} from "./change-password-dialog.schema";

export interface ChangePasswordDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
}

export function ChangePasswordDialog({
  open,
  onOpenChange,
}: ChangePasswordDialogProps) {
  const navigate = useNavigate();
  const { logout } = useAuth();

  const form = useForm<ChangePasswordFormValues>({
    resolver: zodResolver(changePasswordSchema),
    defaultValues: {
      currentPassword: "",
      newPassword: "",
      confirmPassword: "",
    },
  });

  const { errors } = form.formState;

  useEffect(() => {
    if (!open) {
      form.reset();
    }
  }, [open, form]);

  const changePasswordMutation = useMutation({
    mutationFn: (values: ChangePasswordFormValues) =>
      putApiAuthMePassword({
        body: {
          currentPassword: values.currentPassword,
          newPassword: values.newPassword,
        },
        throwOnError: true,
      }),
    onSuccess: async () => {
      onOpenChange(false);
      form.reset();

      toast.add({
        title: "Password Diubah",
        description: "Silakan masuk kembali dengan password baru Anda.",
        type: "success",
      });

      await logout();
      await navigate({ to: "/auth/login" });
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Mengubah Password",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat mengubah password.",
        ),
        type: "error",
      });
    },
  });

  const onSubmit = (values: ChangePasswordFormValues) => {
    changePasswordMutation.mutate(values);
  };

  return (
    <Dialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (changePasswordMutation.isPending) return;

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
            <DialogTitle>Ubah Password</DialogTitle>
            <DialogDescription>
              Masukkan password saat ini, lalu tentukan password baru. Anda akan
              diminta masuk kembali setelah berhasil.
            </DialogDescription>
          </DialogHeader>

          <FieldGroup>
            <Field data-invalid={!!errors.currentPassword}>
              <FieldLabel htmlFor="current-password">
                Password Saat Ini
              </FieldLabel>
              <Input
                id="current-password"
                type="password"
                placeholder="Masukkan password saat ini"
                disabled={changePasswordMutation.isPending}
                aria-invalid={!!errors.currentPassword}
                autoComplete="current-password"
                autoFocus
                {...form.register("currentPassword")}
              />
              {errors.currentPassword?.message && (
                <FieldError
                  errors={[{ message: errors.currentPassword.message }]}
                />
              )}
            </Field>

            <Field data-invalid={!!errors.newPassword}>
              <FieldLabel htmlFor="new-password">Password Baru</FieldLabel>
              <Input
                id="new-password"
                type="password"
                placeholder="Minimal 6 karakter"
                disabled={changePasswordMutation.isPending}
                aria-invalid={!!errors.newPassword}
                autoComplete="new-password"
                {...form.register("newPassword")}
              />
              {errors.newPassword?.message && (
                <FieldError errors={[{ message: errors.newPassword.message }]} />
              )}
            </Field>

            <Field data-invalid={!!errors.confirmPassword}>
              <FieldLabel htmlFor="confirm-password">
                Konfirmasi Password Baru
              </FieldLabel>
              <Input
                id="confirm-password"
                type="password"
                placeholder="Ulangi password baru"
                disabled={changePasswordMutation.isPending}
                aria-invalid={!!errors.confirmPassword}
                autoComplete="new-password"
                {...form.register("confirmPassword")}
              />
              {errors.confirmPassword?.message && (
                <FieldError
                  errors={[{ message: errors.confirmPassword.message }]}
                />
              )}
            </Field>
          </FieldGroup>

          <DialogFooter>
            <Button
              variant="outline"
              type="button"
              onClick={() => onOpenChange(false)}
              disabled={changePasswordMutation.isPending}
            >
              Batal
            </Button>
            <Button type="submit" disabled={changePasswordMutation.isPending}>
              {changePasswordMutation.isPending && (
                <Loader2 className="animate-spin" data-icon="inline-start" />
              )}
              Ubah Password
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}

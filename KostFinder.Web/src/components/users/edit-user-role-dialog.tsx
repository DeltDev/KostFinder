import {
  getApiUsersQueryKey,
  getApiUsersSummaryQueryKey,
  patchApiUsersByIdRoleMutation,
} from "@/api/@tanstack/react-query.gen";
import type { UserResponseDto } from "@/api/types.gen";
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
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { toast } from "@/components/ui/toast";
import { useAuth } from "@/hooks/use-auth";
import { getErrorMessage } from "@/lib/error";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { AlertTriangle, Loader2 } from "lucide-react";
import { useEffect } from "react";
import { useForm } from "react-hook-form";
import { z } from "zod";

const editUserRoleSchema = z.object({
  role: z.enum(["Admin", "HumanResources", "KostOwner", "User"] as const, {
    message: "Pilih hak akses yang valid.",
  }),
});

type EditUserRoleFormValues = z.infer<typeof editUserRoleSchema>;

const ROLE_OPTIONS: Record<string, string> = {
  User: "User",
  KostOwner: "Kost Owner",
  HumanResources: "HR Onboarding",
  Admin: "Administrator",
};

export interface EditUserRoleDialogProps {
  open: boolean;
  user: UserResponseDto | null;
  onOpenChange: (open: boolean) => void;
}

export function EditUserRoleDialog({
  open,
  user,
  onOpenChange,
}: EditUserRoleDialogProps) {
  const queryClient = useQueryClient();
  const currentUser = useAuth((state) => state.user);

  const form = useForm<EditUserRoleFormValues>({
    resolver: zodResolver(editUserRoleSchema),
    defaultValues: {
      role: "User",
    },
  });

  useEffect(() => {
    if (open && user) {
      form.reset({
        role: user.role ?? "User",
      });
    }
  }, [open, user, form]);

  const watchedRole = form.watch("role");
  const isSelf = !!user?.id && !!currentUser?.id && user.id === currentUser.id;
  const isSelfDemotion =
    isSelf && user?.role === "Admin" && watchedRole !== "Admin";

  const updateRoleMutation = useMutation({
    ...patchApiUsersByIdRoleMutation(),
    onSuccess: (data, variables) => {
      queryClient.invalidateQueries({ queryKey: getApiUsersQueryKey() });
      queryClient.invalidateQueries({ queryKey: getApiUsersSummaryQueryKey() });

      const nextRole = data.role ?? variables.body?.role ?? "User";
      const roleLabel = ROLE_OPTIONS[nextRole] ?? nextRole;

      toast.add({
        title: "Role Diperbarui",
        description: `Hak akses pengguna ${data.fullName ?? user?.fullName ?? ""} berhasil diubah menjadi ${roleLabel}.`,
        type: "success",
      });

      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Mengubah Role",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat mengubah hak akses pengguna.",
        ),
        type: "error",
      });
    },
  });

  const onSubmit = (values: EditUserRoleFormValues) => {
    if (!user?.id || isSelfDemotion) return;

    updateRoleMutation.mutate({
      path: { id: user.id },
      body: {
        role: values.role,
      },
    });
  };

  return (
    <Dialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (!updateRoleMutation.isPending) {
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
              <DialogTitle>Ubah Hak Akses (Role)</DialogTitle>
              <DialogDescription>
                Tentukan hak akses untuk pengguna{" "}
                <span className="font-medium text-foreground">
                  {user?.fullName || user?.email || "-"}
                </span>
                .
              </DialogDescription>
            </DialogHeader>

            <div className="flex flex-col gap-3">
              <FormField
                control={form.control}
                name="role"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Pilih Role Baru</FormLabel>
                    <Select
                      items={ROLE_OPTIONS}
                      value={field.value}
                      disabled={updateRoleMutation.isPending}
                      onValueChange={(val) => {
                        if (val) {
                          field.onChange(val);
                        }
                      }}
                    >
                      <FormControl>
                        <SelectTrigger className="w-full">
                          <SelectValue placeholder="Pilih role...">
                            {(value: string | null) =>
                              value
                                ? (ROLE_OPTIONS[value] ?? value)
                                : "Pilih role..."
                            }
                          </SelectValue>
                        </SelectTrigger>
                      </FormControl>
                      <SelectContent>
                        <SelectGroup>
                          <SelectItem value="User">User</SelectItem>
                          <SelectItem value="KostOwner">Kost Owner</SelectItem>
                          <SelectItem value="HumanResources">
                            HR Onboarding
                          </SelectItem>
                          <SelectItem value="Admin">Administrator</SelectItem>
                        </SelectGroup>
                      </SelectContent>
                    </Select>
                    <FormMessage />
                  </FormItem>
                )}
              />

              {isSelfDemotion && (
                <div className="flex items-start gap-2 rounded-md border border-amber-500/30 bg-amber-500/10 p-3 text-xs text-amber-700 dark:text-amber-400">
                  <AlertTriangle className="size-4 shrink-0 mt-0.5" />
                  <span>
                    Anda tidak dapat menurunkan role akun Anda sendiri dari
                    Administrator.
                  </span>
                </div>
              )}
            </div>

            <DialogFooter>
              <Button
                variant="outline"
                type="button"
                onClick={() => onOpenChange(false)}
                disabled={updateRoleMutation.isPending}
              >
                Batal
              </Button>
              <Button
                type="submit"
                disabled={updateRoleMutation.isPending || isSelfDemotion}
              >
                {updateRoleMutation.isPending && (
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


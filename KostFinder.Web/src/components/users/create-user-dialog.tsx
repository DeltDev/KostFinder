import {
  getApiUsersQueryKey,
  getApiUsersSummaryQueryKey,
  postApiUsersMutation,
} from "@/api/@tanstack/react-query.gen";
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
import { Input } from "@/components/ui/input";
import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { toast } from "@/components/ui/toast";
import { getErrorMessage } from "@/lib/error";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Loader2 } from "lucide-react";
import { useForm } from "react-hook-form";
import { z } from "zod";
import type { ManagedUser, UserRole } from "./types";

const createUserSchema = z.object({
  fullName: z
    .string()
    .min(1, "Nama lengkap wajib diisi.")
    .max(100, "Nama lengkap maksimal 100 karakter."),
  email: z.email("Format email tidak valid."),
  password: z
    .string()
    .min(1, "Password wajib diisi.")
    .min(6, "Password minimal 6 karakter."),
  role: z.enum(["Admin", "HumanResources", "KostOwner", "User"] as const, {
    message: "Pilih hak akses yang valid.",
  }),
});

export type CreateUserFormValues = z.infer<typeof createUserSchema>;

const ROLE_OPTIONS: Record<string, string> = {
  User: "User",
  KostOwner: "Kost Owner",
  HumanResources: "HR Onboarding",
  Admin: "Administrator",
};

export interface CreateUserDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  onUserCreated: (newUser: ManagedUser) => void;
}

export function CreateUserDialog({
  open,
  onOpenChange,
  onUserCreated,
}: CreateUserDialogProps) {
  const queryClient = useQueryClient();
  const form = useForm<CreateUserFormValues>({
    resolver: zodResolver(createUserSchema),
    defaultValues: {
      fullName: "",
      email: "",
      password: "",
      role: "User",
    },
  });

  const createUserMutation = useMutation({
    ...postApiUsersMutation(),
    onSuccess: (data, variables) => {
      queryClient.invalidateQueries({ queryKey: getApiUsersQueryKey() });
      queryClient.invalidateQueries({ queryKey: getApiUsersSummaryQueryKey() });
      const newUser: ManagedUser = {
        id: data.id ?? `usr_${Date.now()}`,
        fullName: data.fullName ?? variables.body?.fullName ?? "",
        email: data.email ?? variables.body?.email ?? "",
        phoneNumber: "-",
        role:
          (data.role as UserRole) ??
          (variables.body?.role as UserRole) ??
          "User",
        status: "Active",
        joinedAt: data.createdAt ?? new Date().toISOString(),
        propertiesCount: 0,
      };

      onUserCreated(newUser);
      toast.add({
        title: "Pengguna Ditambahkan",
        description: `Akun ${newUser.fullName} berhasil dibuat.`,
        type: "success",
      });

      form.reset();
      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Menambahkan Pengguna",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat membuat akun pengguna.",
        ),
        type: "error",
      });
    },
  });

  const onSubmit = (values: CreateUserFormValues) => {
    createUserMutation.mutate({
      body: {
        fullName: values.fullName.trim(),
        email: values.email.trim(),
        password: values.password,
        role: values.role,
      },
    });
  };

  return (
    <Dialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (!createUserMutation.isPending) {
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
              <DialogTitle>Tambah Pengguna Baru</DialogTitle>
              <DialogDescription>
                Masukkan data pengguna untuk membuat akun baru.
              </DialogDescription>
            </DialogHeader>

            <div className="flex flex-col gap-4">
              <FormField
                control={form.control}
                name="fullName"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Nama Lengkap</FormLabel>
                    <FormControl>
                      <Input
                        placeholder="Contoh: Budi Santoso"
                        disabled={createUserMutation.isPending}
                        autoFocus
                        {...field}
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <FormField
                control={form.control}
                name="email"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Email</FormLabel>
                    <FormControl>
                      <Input
                        type="email"
                        placeholder="Contoh: budi.santoso@formulatrix.com"
                        disabled={createUserMutation.isPending}
                        autoComplete="email"
                        {...field}
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <FormField
                control={form.control}
                name="password"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Password</FormLabel>
                    <FormControl>
                      <Input
                        type="password"
                        placeholder="Masukkan password awal (minimal 6 karakter)..."
                        disabled={createUserMutation.isPending}
                        autoComplete="new-password"
                        {...field}
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <FormField
                control={form.control}
                name="role"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Hak Akses (Role)</FormLabel>
                    <Select
                      items={ROLE_OPTIONS}
                      value={field.value}
                      disabled={createUserMutation.isPending}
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
            </div>

            <DialogFooter>
              <Button
                variant="outline"
                type="button"
                onClick={() => onOpenChange(false)}
                disabled={createUserMutation.isPending}
              >
                Batal
              </Button>
              <Button type="submit" disabled={createUserMutation.isPending}>
                {createUserMutation.isPending && (
                  <Loader2 className="animate-spin" data-icon="inline-start" />
                )}
                Simpan
              </Button>
            </DialogFooter>
          </form>
        </Form>
      </DialogContent>
    </Dialog>
  );
}

export const AdminCreateUserDialog = CreateUserDialog;
export type AdminCreateUserDialogProps = CreateUserDialogProps;

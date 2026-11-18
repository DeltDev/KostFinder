import {
  deleteApiUsersByIdMutation,
  getApiUsersQueryKey,
  getApiUsersSummaryQueryKey,
} from "@/api/@tanstack/react-query.gen";
import type { UserResponseDto } from "@/api/types.gen";
import { Alert, AlertDescription } from "@/components/ui/alert";
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from "@/components/ui/alert-dialog";
import { toast } from "@/components/ui/toast";
import { useAuth } from "@/hooks/use-auth";
import { getErrorMessage } from "@/lib/error";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { AlertTriangle, Loader2 } from "lucide-react";

export interface DeleteUserDialogProps {
  open: boolean;
  user: UserResponseDto | null;
  onOpenChange: (open: boolean) => void;
}

export function DeleteUserDialog({
  open,
  user,
  onOpenChange,
}: DeleteUserDialogProps) {
  const queryClient = useQueryClient();
  const currentUser = useAuth((state) => state.user);

  const isSelf =
    !!user?.id && !!currentUser?.id && user.id === currentUser.id;

  const deleteUserMutation = useMutation({
    ...deleteApiUsersByIdMutation(),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: getApiUsersQueryKey() });
      queryClient.invalidateQueries({ queryKey: getApiUsersSummaryQueryKey() });

      toast.add({
        title: "Pengguna Dihapus",
        description: `Akun ${user?.fullName || user?.email || "pengguna"} berhasil dihapus.`,
        type: "success",
      });

      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Menghapus Pengguna",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat menghapus pengguna.",
        ),
        type: "error",
      });
    },
  });

  const handleConfirmDelete = () => {
    if (!user?.id || isSelf || deleteUserMutation.isPending) return;

    deleteUserMutation.mutate({
      path: { id: user.id },
    });
  };

  return (
    <AlertDialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (!deleteUserMutation.isPending) {
          onOpenChange(nextOpen);
        }
      }}
    >
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>Hapus Pengguna?</AlertDialogTitle>
          <AlertDialogDescription>
            Apakah Anda yakin ingin menghapus akun{" "}
            <span className="font-medium text-foreground">
              {user?.fullName || user?.email || "-"}
            </span>
            {user?.email && user?.fullName ? ` (${user.email})` : ""}? Pengguna
            tidak akan dapat login kembali setelah dihapus.
          </AlertDialogDescription>
        </AlertDialogHeader>

        {isSelf && (
          <Alert variant="destructive">
            <AlertTriangle />
            <AlertDescription>
              Anda tidak dapat menghapus akun Anda sendiri yang sedang aktif.
            </AlertDescription>
          </Alert>
        )}

        <AlertDialogFooter>
          <AlertDialogCancel disabled={deleteUserMutation.isPending}>
            Batal
          </AlertDialogCancel>
          <AlertDialogAction
            variant="destructive"
            onClick={handleConfirmDelete}
            disabled={deleteUserMutation.isPending || isSelf}
          >
            {deleteUserMutation.isPending && (
              <Loader2 className="animate-spin" data-icon="inline-start" />
            )}
            Hapus Pengguna
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}


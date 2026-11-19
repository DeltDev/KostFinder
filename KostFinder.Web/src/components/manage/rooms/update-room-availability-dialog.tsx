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
import { commonMessages } from "@/i18n/messages/common";
import {
  manageRoomMessages,
  manageRoomValueMessages,
} from "@/i18n/messages/manage-rooms";
import { getErrorMessage } from "@/lib/error";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Loader2, Minus, Plus } from "lucide-react";
import { useEffect } from "react";
import { useForm } from "react-hook-form";
import { useIntl } from "react-intl";
import {
  updateRoomAvailabilitySchema,
  type UpdateRoomAvailabilityFormValues,
} from "./update-room-availability-dialog.schema";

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
  const intl = useIntl();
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
        title: intl.formatMessage(
          manageRoomMessages.availabilitySuccessTitle,
        ),
        description: intl.formatMessage(
          manageRoomValueMessages.availabilitySuccessDescription,
          {
            roomName: data.name ?? room?.name ?? "",
            count: variables.body?.availableRooms ?? 0,
          },
        ),
        type: "success",
      });

      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(manageRoomMessages.availabilityErrorTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(manageRoomMessages.availabilityErrorDescription),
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
              <DialogTitle>
                {intl.formatMessage(manageRoomMessages.availabilityTitle)}
              </DialogTitle>
              <DialogDescription>
                {intl.formatMessage(
                  manageRoomValueMessages.availabilityDescription,
                  {
                    roomName: room?.name || "-",
                    strong: (chunks) => (
                      <span className="font-medium text-foreground">
                        {chunks}
                      </span>
                    ),
                  },
                )}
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
                      <FormLabel>
                        {intl.formatMessage(
                          manageRoomMessages.availabilityDialogLabel,
                        )}
                      </FormLabel>
                      <FormControl>
                        <InputGroup className="h-9">
                          <InputGroupAddon align="inline-start">
                            <InputGroupButton
                              type="button"
                              size="icon-xs"
                              variant="ghost"
                              onClick={handleDecrement}
                              disabled={updateAvailabilityMutation.isPending}
                              title={intl.formatMessage(
                                manageRoomMessages.availabilityDecrement,
                              )}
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
                              title={intl.formatMessage(
                                manageRoomMessages.availabilityIncrement,
                              )}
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
                {intl.formatMessage(commonMessages.cancel)}
              </Button>
              <Button
                type="submit"
                disabled={updateAvailabilityMutation.isPending}
              >
                {updateAvailabilityMutation.isPending && (
                  <Loader2 className="animate-spin" data-icon="inline-start" />
                )}
                {intl.formatMessage(manageRoomMessages.availabilitySave)}
              </Button>
            </DialogFooter>
          </form>
        </Form>
      </DialogContent>
    </Dialog>
  );
}

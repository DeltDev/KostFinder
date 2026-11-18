import { ProfileView } from "@/components/account";
import { createFileRoute } from "@tanstack/react-router";

export const Route = createFileRoute("/_account/profile/")({
  component: ProfileView,
});

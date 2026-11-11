import { createFileRoute, redirect } from "@tanstack/react-router";

export const Route = createFileRoute("/_authenticated/_hr/hr/")({
  beforeLoad: () => {
    throw redirect({ to: "/hr/recommendations" });
  },
  component: () => null,
});

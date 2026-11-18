import { MyReviewsView } from "@/components/account";
import { createFileRoute } from "@tanstack/react-router";

export const Route = createFileRoute("/_account/my-reviews/")({
  component: MyReviewsView,
});

import { MyReviewsView } from "@/components/account";
import { createFileRoute } from "@tanstack/react-router";

export const Route = createFileRoute("/_authenticated/account/reviews/")({
  component: MyReviewsView,
});

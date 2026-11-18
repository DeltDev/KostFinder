import { Button } from "@/components/ui/button";
import {
  Empty,
  EmptyContent,
  EmptyDescription,
  EmptyHeader,
  EmptyMedia,
  EmptyTitle,
} from "@/components/ui/empty";
import { createFileRoute, Link } from "@tanstack/react-router";
import { MessageSquareQuote, Search } from "lucide-react";

export const Route = createFileRoute("/_account/my-reviews/")({
  component: MyReviewsPage,
});

function MyReviewsPage() {
  return (
    <div className="container mx-auto flex max-w-3xl flex-col gap-6 px-4 py-8 sm:px-6">
      <div>
        <h1 className="text-2xl font-bold tracking-tight text-foreground sm:text-3xl">
          Review Saya
        </h1>
        <p className="mt-1 text-sm text-muted-foreground">
          Ulasan yang pernah Anda tulis untuk kost.
        </p>
      </div>

      <Empty className="border bg-card">
        <EmptyHeader>
          <EmptyMedia variant="icon">
            <MessageSquareQuote />
          </EmptyMedia>
          <EmptyTitle>Belum ada ulasan</EmptyTitle>
          <EmptyDescription>
            Ulasan yang Anda tulis akan muncul di sini setelah Anda menginap dan
            memberikan penilaian.
          </EmptyDescription>
        </EmptyHeader>
        <EmptyContent>
          <Button render={<Link to="/kosts" />}>
            <Search />
            <span>Jelajahi Kost</span>
          </Button>
        </EmptyContent>
      </Empty>
    </div>
  );
}

import {
  Pagination,
  PaginationContent,
  PaginationEllipsis,
  PaginationItem,
  PaginationLink,
  PaginationNext,
  PaginationPrevious,
} from "@/components/ui/pagination";
import type { ReactNode } from "react";
import { PageSizeSelect } from "./page-size-select";

const getVisiblePages = (
  current: number,
  total: number,
): (number | "ellipsis")[] => {
  if (total <= 7) {
    return Array.from({ length: total }, (_, i) => i + 1);
  }
  if (current <= 4) {
    return [1, 2, 3, 4, 5, "ellipsis", total];
  }
  if (current >= total - 3) {
    return [1, "ellipsis", total - 4, total - 3, total - 2, total - 1, total];
  }
  return [1, "ellipsis", current - 1, current, current + 1, "ellipsis", total];
};

export interface TablePaginationProps {
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages?: number;
  onPageChange: (page: number) => void;
  onPageSizeChange?: (size: number) => void;
  rowsPerPageLabel?: string;
  range: ReactNode;
  previousText?: string;
  nextText?: string;
}

export function TablePagination({
  pageNumber,
  pageSize,
  totalCount,
  totalPages,
  onPageChange,
  onPageSizeChange,
  rowsPerPageLabel,
  range,
  previousText,
  nextText,
}: TablePaginationProps) {
  const resolvedTotalPages = Math.max(
    1,
    totalPages ?? (pageSize > 0 ? Math.ceil(totalCount / pageSize) : 1),
  );

  return (
    <div className="flex flex-col sm:flex-row items-center justify-between gap-3 text-xs text-muted-foreground px-1">
      <div className="flex flex-wrap items-center gap-x-3 gap-y-2">
        {onPageSizeChange && rowsPerPageLabel && (
          <PageSizeSelect
            label={rowsPerPageLabel}
            value={pageSize}
            onValueChange={onPageSizeChange}
          />
        )}
        <div>{range}</div>
      </div>

      {resolvedTotalPages > 1 && (
        <Pagination className="mx-0 w-auto justify-end">
          <PaginationContent>
            <PaginationItem>
              <PaginationPrevious
                text={previousText}
                onClick={(e) => {
                  e.preventDefault();
                  if (pageNumber > 1) onPageChange(pageNumber - 1);
                }}
                className={
                  pageNumber === 1
                    ? "pointer-events-none opacity-50"
                    : "cursor-pointer"
                }
              />
            </PaginationItem>

            {getVisiblePages(pageNumber, resolvedTotalPages).map((p, idx) =>
              p === "ellipsis" ? (
                <PaginationItem key={`ellipsis-${idx}`}>
                  <PaginationEllipsis />
                </PaginationItem>
              ) : (
                <PaginationItem key={p}>
                  <PaginationLink
                    isActive={pageNumber === p}
                    onClick={(e) => {
                      e.preventDefault();
                      onPageChange(p);
                    }}
                    className="cursor-pointer"
                  >
                    {p}
                  </PaginationLink>
                </PaginationItem>
              ),
            )}

            <PaginationItem>
              <PaginationNext
                text={nextText}
                onClick={(e) => {
                  e.preventDefault();
                  if (pageNumber < resolvedTotalPages)
                    onPageChange(pageNumber + 1);
                }}
                className={
                  pageNumber === resolvedTotalPages
                    ? "pointer-events-none opacity-50"
                    : "cursor-pointer"
                }
              />
            </PaginationItem>
          </PaginationContent>
        </Pagination>
      )}
    </div>
  );
}

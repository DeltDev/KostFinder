---
name: kostfinder-web-components
description: >-
  Enforces frontend component architecture, folder organization, and barrel export conventions in KostFinder.Web.
  Use whenever creating, refactoring, or organizing UI components in KostFinder.Web.
---

# KostFinder.Web Component Architecture & Guidelines

This skill defines the organization, folder structure, and barrel export standards for all React components in [`KostFinder.Web`](file:///d:/code/projects/fmlx-kost-finder/KostFinder.Web).

---

## 1. Directory Structure Standards

All components reside in `src/components/` and are organized into two distinct categories:

```text
src/components/
├── ui/                           # ONLY for shadcn/ui base primitives (button.tsx, dialog.tsx, etc.)
└── <feature>/                    # Custom application components grouped by feature/domain
    ├── ComponentA.tsx
    ├── ComponentB.tsx
    └── index.ts                  # MANDATORY barrel file exporting all components in this folder
```

### Classification:

| Folder                      | Purpose                                                                             | Examples                                                         |
| :-------------------------- | :---------------------------------------------------------------------------------- | :--------------------------------------------------------------- |
| **`components/ui/`**        | Low-level, reusable headless / shadcn primitives. Unaware of domain/business logic. | `button.tsx`, `dialog.tsx`, `input.tsx`, `card.tsx`              |
| **`components/<feature>/`** | Custom composite components, feature dialogs, and domain-aware widgets.             | `components/feedback/`, `components/kosts/`, `components/rooms/` |

---

## 2. Mandatory Barrel File (`index.ts`)

Every custom feature folder under `src/components/<feature>/` **must contain an `index.ts` barrel file**.

### Purpose:

- Keeps imports clean, predictable, and encapsulated.
- Prevents deep, brittle import paths like `import { ConfirmDialog } from '#/components/feedback/ConfirmDialog'`.
- Allows consumers to cleanly import multiple components from the folder root:
  ```tsx
  import { ConfirmDialog, DeleteDialog } from "#/components/feedback";
  ```

---

## 3. Structural Examples

### Example A: Feedback & Confirmation Dialogs (`components/feedback/`)

```text
src/components/feedback/
├── ConfirmDialog.tsx
├── DeleteDialog.tsx
└── index.ts
```

#### `ConfirmDialog.tsx`:

```tsx
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "#/components/ui/dialog";
import { Button } from "#/components/ui/button";

export interface ConfirmDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  title: string;
  description: string;
  onConfirm: () => void;
  confirmText?: string;
  cancelText?: string;
}

export function ConfirmDialog({
  open,
  onOpenChange,
  title,
  description,
  onConfirm,
  confirmText = "Confirm",
  cancelText = "Cancel",
}: ConfirmDialogProps) {
  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{title}</DialogTitle>
          <DialogDescription>{description}</DialogDescription>
        </DialogHeader>
        <DialogFooter>
          <Button variant="outline" onClick={() => onOpenChange(false)}>
            {cancelText}
          </Button>
          <Button onClick={onConfirm}>{confirmText}</Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
```

#### `DeleteDialog.tsx`:

```tsx
import { ConfirmDialog } from "./ConfirmDialog";

export interface DeleteDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  itemName: string;
  onDelete: () => void;
  isDeleting?: boolean;
}

export function DeleteDialog({
  open,
  onOpenChange,
  itemName,
  onDelete,
  isDeleting,
}: DeleteDialogProps) {
  return (
    <ConfirmDialog
      open={open}
      onOpenChange={onOpenChange}
      title="Delete Confirmation"
      description={`Are you sure you want to delete "${itemName}"? This action cannot be undone.`}
      confirmText={isDeleting ? "Deleting..." : "Delete"}
      cancelText="Cancel"
      onConfirm={onDelete}
    />
  );
}
```

#### `index.ts` (Mandatory Barrel):

```typescript
export * from "./ConfirmDialog";
export * from "./DeleteDialog";
```

---

### Example B: Feature Components (`components/kosts/`)

```text
src/components/kosts/
├── KostCard.tsx
├── KostFilter.tsx
├── KostList.tsx
└── index.ts
```

#### `index.ts`:

```typescript
export * from "./KostCard";
export * from "./KostFilter";
export * from "./KostList";
```

---

## 4. Import Conventions

Always import custom components through their feature folder alias:

```tsx
// ✅ PREFERRED (Clean barrel import)
import { ConfirmDialog, DeleteDialog } from "#/components/feedback";
import { KostCard } from "#/components/kosts";

// ❌ DISCOURAGED (Deep file path imports)
import { ConfirmDialog } from "#/components/feedback/ConfirmDialog";
import { KostCard } from "#/components/kosts/KostCard";
```

---

## 5. Prohibited Practices

- ❌ **No Loose Root Components**: Never place component files directly in `src/components/` (e.g., `src/components/Header.tsx` is forbidden; place it in `src/components/layout/Header.tsx` with an `index.ts`).
- ❌ **No Custom Logic in `ui/`**: Never place feature-specific or domain-aware dialogs/components in `src/components/ui/`. The `ui/` folder is reserved exclusively for shadcn primitives.
- ❌ **No Missing `index.ts`**: Every folder under `src/components/<feature>/` must provide an `index.ts` file that re-exports its public members.

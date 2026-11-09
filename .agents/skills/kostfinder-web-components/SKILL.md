---
name: kostfinder-web-components
description: >-
  Enforces frontend component architecture, folder organization, kebab-case file naming, and barrel export conventions in KostFinder.Web.
  Use whenever creating, refactoring, or organizing UI components in KostFinder.Web.
---

# KostFinder.Web Component Architecture & Guidelines

This skill defines the organization, folder structure, kebab-case file naming standards, `@/` alias conventions, and barrel export standards for all React components in [`KostFinder.Web`](file:///d:/code/projects/fmlx-kost-finder/KostFinder.Web).

---

## 1. Core Rule: Component File Names Must Use `kebab-case`

All component file names must be written in **`kebab-case.tsx` (all lowercase separated by hyphens)**.
PascalCase or camelCase file names are strictly prohibited.

### Breakdown:

| Type / Component Name | ✅ CORRECT (`kebab-case.tsx`) | ❌ FORBIDDEN (PascalCase / camelCase) |
| :-------------------- | :---------------------------- | :----------------------------------- |
| `LoginForm`           | `login-form.tsx`              | `LoginForm.tsx`                      |
| `Header`              | `header.tsx`                  | `Header.tsx`                         |
| `ConfirmDialog`       | `confirm-dialog.tsx`          | `ConfirmDialog.tsx`                  |
| `DeleteDialog`        | `delete-dialog.tsx`           | `DeleteDialog.tsx`                   |
| `KostCard`            | `kost-card.tsx`               | `KostCard.tsx`                       |
| `KostFilter`          | `kost-filter.tsx`             | `KostFilter.tsx`                     |

> [!NOTE]
> Inside the file, React component functions and types still use standard **PascalCase** (e.g., `export function LoginForm()`, `export interface LoginFormProps`). Only the physical file name on disk uses `kebab-case`.

---

## 2. Directory Structure Standards

All components reside in `src/components/` and are organized into two distinct categories:

```text
src/components/
├── ui/                           # ONLY for shadcn/ui base primitives (button.tsx, dialog.tsx, etc.)
└── <feature>/                    # Custom application components grouped by feature/domain
    ├── component-a.tsx
    ├── component-b.tsx
    └── index.ts                  # MANDATORY barrel file exporting all components in this folder
```

### Classification:

| Folder                      | Purpose                                                                             | Examples                                                         |
| :-------------------------- | :---------------------------------------------------------------------------------- | :--------------------------------------------------------------- |
| **`components/ui/`**        | Low-level, reusable headless / shadcn primitives. Unaware of domain/business logic. | `button.tsx`, `dialog.tsx`, `input.tsx`, `card.tsx`              |
| **`components/<feature>/`** | Custom composite components, feature dialogs, and domain-aware widgets.             | `components/feedback/`, `components/kosts/`, `components/rooms/` |

---

## 3. Mandatory Barrel File (`index.ts`)

Every custom feature folder under `src/components/<feature>/` **must contain an `index.ts` barrel file**.

### Purpose:

- Keeps imports clean, predictable, and encapsulated.
- Prevents deep, brittle import paths like `import { ConfirmDialog } from '@/components/feedback/confirm-dialog'`.
- Allows consumers to cleanly import multiple components from the folder root:
  ```tsx
  import { ConfirmDialog, DeleteDialog } from "@/components/feedback";
  ```

---

## 4. Structural Examples

### Example A: Feedback & Confirmation Dialogs (`components/feedback/`)

```text
src/components/feedback/
├── confirm-dialog.tsx
├── delete-dialog.tsx
└── index.ts
```

#### `confirm-dialog.tsx`:

```tsx
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Button } from "@/components/ui/button";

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

#### `delete-dialog.tsx`:

```tsx
import { ConfirmDialog } from "./confirm-dialog";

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
export * from "./confirm-dialog";
export * from "./delete-dialog";
```

---

### Example B: Feature Components (`components/kosts/`)

```text
src/components/kosts/
├── kost-card.tsx
├── kost-filter.tsx
├── kost-list.tsx
└── index.ts
```

#### `index.ts`:

```typescript
export * from "./kost-card";
export * from "./kost-filter";
export * from "./kost-list";
```

---

## 5. Import Conventions (`@/` Alias)

Always use the **`@/` alias prefix** (never `#/` or deep relative parent paths `../../`) to import components and modules.
Always import custom components through their feature folder root barrel:

```tsx
// ✅ PREFERRED (Clean barrel import with @ alias)
import { ConfirmDialog, DeleteDialog } from "@/components/feedback";
import { KostCard } from "@/components/kosts";

// ❌ FORBIDDEN (# alias or deep file path imports)
import { ConfirmDialog } from "#/components/feedback";
import { ConfirmDialog } from "@/components/feedback/confirm-dialog";
import { KostCard } from "@/components/kosts/kost-card";
```

---

## 6. Prohibited Practices

- ❌ **No `#` Alias**: Always use `@/` alias (e.g., `@/components/...`), never `#/components/...`.
- ❌ **No PascalCase or camelCase File Names**: Component files must never be named `LoginForm.tsx` or `userProfile.tsx`. Always use `login-form.tsx`, `user-profile.tsx`.
- ❌ **No Loose Root Components**: Never place component files directly in `src/components/` (e.g., `src/components/header.tsx` is forbidden; place it in `src/components/layout/header.tsx` with an `index.ts`).
- ❌ **No Custom Logic in `ui/`**: Never place feature-specific or domain-aware dialogs/components in `src/components/ui/`. The `ui/` folder is reserved exclusively for shadcn primitives.
- ❌ **No Missing `index.ts`**: Every folder under `src/components/<feature>/` must provide an `index.ts` file that re-exports its public members.

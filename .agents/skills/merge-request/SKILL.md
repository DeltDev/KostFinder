---
name: merge-request
description: >-
  Generates standardized Merge Request (MR) titles and descriptions following Formulatrix / OP ticket conventions.
  Use whenever the user asks to generate, format, review, or prepare a Merge Request or Pull Request, or uses /mr or /merge-request.
---

# Merge Request Generator & Guidelines

Generates Merge Request (MR) titles and structured descriptions strictly adhering to team and release-notes conventions.

---

## 1. MR Title Format

The merge request title must strictly follow this format:

```text
[<Category>] [OP-<op-number>] <description>
```

### Formatting Rules:

1. **`[<Category>]`**:
   - Must start with an uppercase letter, followed by lowercase letters (e.g. `[Feat]`, `[Fix]`, `[Refactor]`, `[Test]`, `[Doc]`, `[Chore]`, `[Perf]`).
   - Must match the category prefix of the source git branch:
     | Branch Prefix | MR Title Category | Purpose |
     | :--- | :--- | :--- |
     | `feat/...` | `[Feat]` | New feature or behavior change |
     | `fix/...` | `[Fix]` | Correction of bug or undesired behavior |
     | `refactor/...` | `[Refactor]` | Code restructuring without changing behavior |
     | `test/...` | `[Test]` | Test cases, unit tests, integration tests |
     | `doc/...` or `docs/...` | `[Doc]` | Documentation changes |
     | `chore/...` | `[Chore]` | Housekeeping, dependencies, tooling |
     | `perf/...` | `[Perf]` | Performance optimization |

2. **`[OP-<op-number>]`**:
   - Must be uppercase `OP-` followed by the ticket number (e.g. `[OP-164960]`, `[OP-56983]`).
   - **STRICT SINGLE OP RULE**: Never combine or push multiple OP numbers into a single branch or merge request. If changes span multiple tickets, warn the user.

3. **`<description>`**:
   - Must loosely follow **regular sentence case** (only the first letter capitalized, unless proper nouns/acronyms like API, UI, FMLX).
   - No trailing period (`.`).
   - Clear, concise, and professional: this title is automatically pulled into **release notes**.

### Examples:

- `[Test] [OP-56983] Test case for when instrument is not responding`
- `[Feat] [OP-164960] Implement frontend pages UI using dummy data`
- `[Refactor] [OP-164800] Refactor file storage abstraction to apply service result`
- `[Fix] [OP-164760] Resolve unhandled null reference in auth token handler`

---


## 2. Merge Request Description Format

Keep the description simple, concise, and direct. Avoid overly rigid or boilerplate sections.
Summarize the core essence of the commits into clear, readable bullet points.

### Format:

```markdown
- <Inti perubahan 1>
- <Inti perubahan 2>
- <Inti perubahan 3>
```

### Guidelines:

- Synthesize the branch's commit history into 3 to 6 concise bullet points capturing the actual changes and intent.
- Avoid repeating raw git commit logs or adding unnecessary fluff/headers.
- Keep it easy to read at a glance for the reviewer.

---

## 3. Reviewer & Merge Rules

- **Self-merge prohibited**: Developers are not allowed to merge their own changes. Assign a peer reviewer to review and do the merge. If unavailable, the project lead acts as reviewer and merges.
- **Delete branch option**: Always tick the option to delete the merged feature branch before clicking the merge button.

---

## 4. Workflow & Auto-Detection Steps

When asked to generate an MR:

1. **Check Git Branch & Context**:
   - Run `git branch --show-current` to identify the current branch name.
   - Extract `<category>` and `<op-number>` from the branch name (e.g., `feat/OP-164960_implement-frontend-pages-ui-using-dummy-data` → Category: `Feat`, OP Number: `164960`).
   - Run `git status -s` and `git log -n 5 --oneline` (or `git log origin/develop..HEAD`) to inspect what was changed.

2. **Validate OP Number**:
   - Verify that all commits belong to a **single** OP number.
   - If commits reference multiple OP tickets, output a prominent warning to the user.

3. **Output Format**:
   Present the result clearly:
   - **Merge Request Title** (in a standalone code block for easy 1-click copy)
   - **Merge Request Description** (in a markdown code block ready to paste into GitLab / GitHub / Bitbucket)
   - Reminders for peer review assignment and branch deletion upon merge.
```

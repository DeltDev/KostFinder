# Product Requirements Document — End-to-End Testing (PRD_E2E)

**Project:** FMLX Kost Finder  
**Version:** 1.1.0  
**Status:** Complete — all phases implemented  
**Date:** 22 November 2026  
**Companion document:** [E2E_TEST_PLAN.md](E2E_TEST_PLAN.md)  
**Target project:** `KostFinder.E2ETests` (NUnit + `Microsoft.Playwright.NUnit`, .NET 8)  
**Branch context:** `test/OP-166283_setup-playwright-nunit-e2e-tests`

---

## 1. Purpose

This document defines **what** the browser end-to-end (E2E) test suite must cover for KostFinder, derived from the **actual source code** rather than from the older product documents. It is the requirements contract for the test suite: feature scope, user roles, required scenarios, environment, data rules, and acceptance criteria.

The **plan** for how to build and run that suite (setup, phasing, commands, timeline) lives in `E2E_TEST_PLAN.md`. Execution is manual; CI is intentionally out of scope.

### 1.1 Source of truth

Inspected directly in the current source (`D:\Formulatrix\KostFinder`, branch
`fix/OP-xxxxx_kost-list-card`) and mirrored into this E2E development copy:

- Backend: `KostFinder.API/Controllers/*.cs` (9 controllers), `KostFinder.Application/**`, `KostFinder.Domain/Enums/*.cs`, `KostFinder.Infrastructure/Persistence/Seeders/*.cs`, `KostFinder.API/Program.cs`, `KostFinder.API/appsettings*.json`, `KostFinder.API/Properties/launchSettings.json`.
- Frontend: `KostFinder.Web/src/routes/**`, `KostFinder.Web/src/components/**`, `KostFinder.Web/src/hooks/use-auth.tsx`, `KostFinder.Web/src/lib/portal-role.ts`, `KostFinder.Web/src/lib/route-search.ts`, `KostFinder.Web/vite.config.ts`, `KostFinder.Web/.env*`.
- Existing repo docs: `PRD.md`, `EpicAndUserStory.md`, `API_SPEC.md`, seeder rule files — used for intent **only** where code confirms it.
- Skill: `kostfinder-e2e-tests-playwright` (architecture, naming, locator, data, and configuration rules).

### 1.2 Known documentation drift (must not be copied into tests)

| Older doc says | Actual code |
|---|---|
| `Draft` / `Published` / `Archived` status | `PublicationStatus` is **`Private` / `Public`** only |
| `POST /api/auth/register-owner` exists | **No register endpoint**; admins create users via `POST /api/Users` |
| Roles include `Employee` | Roles are `Admin`, `HumanResources`, `KostOwner`, `User` |
| `pageSize` limited to 1–50 | Validators allow **1–1000** (defaults 1/100 for most lists) |
| ~~Refresh token in HttpOnly cookie~~ | **Current source:** refresh token IS in the HttpOnly cookie `kostfinder_refresh_token`; login JSON contains only `accessToken`, `expiresIn`, `user`. localStorage auth is version 2 with `token`, `user`, `isAuthenticated` |
| Map via Leaflet | Frontend uses **MapLibre** on `/kosts`; no static `/api/kosts/map-pins` endpoint |
| Reviews are Phase 2 / not implemented | Reviews, review images, moderation, and rating UI **are implemented** |
| Guards redirect to `/auth/login` only | Current source appends **`?redirect=<original path>`** to guarded routes and to the review write CTA; login returns there on success |
| HR/Admin cannot manage facilities | `POST/PUT/DELETE /api/facilities` allow **HumanResources and Admin** |
| Detail route `/kost/{id}` | Actual route is **`/kosts/{kostId}`** |
| `GET /api/Dashboard/*` planned | Admin/HR/Owner dashboards **are implemented** |
| `map-pins`, `owner/kosts`, `hr/onboarding-kosts` planned | Not present; management uses `/api/Kosts/manage`, `/api/Kosts/featured`, `/api/Dashboard/*` |

Tests must assert against the **actual** behavior above.

### 1.3 Coverage status (22 November 2026)

- Implemented and passing: **123 tests** across Phases 0–5 and My reviews (including extensions):
  - Phase 0/1: 26 tests (auth, RBAC, profile, user management).
  - Phase 2 + extensions: 22 tests (catalog, map, detail, gallery, contact buttons).
  - Phase 3 + extensions: 21 tests (kost/room management, all form inputs, galleries).
  - Phase 4A: 8 tests (reviews, all form inputs, photos, moderation).
  - Phase 4B: 6 tests (HR recommendation toggle + full role matrix).
  - Phase 5: 14 tests (facility master, office master, dashboards, navigation/locale).
  - My reviews (F12): 17 tests (role matrix, all card fields, search/filter, empty
    states, all-input create/edit, delete, lightbox, kost link, scoping).
  - Remaining tests are auth/profile extension cases merged into their feature files.
- `KOST-08` is exercised through the delete-toast **"Urungkan"** action.
- `DET-05` (private-kost visibility) is implemented.
- Deferred deliberately: `DET-03` (room-level WhatsApp CTA) is now covered by
  `KostDetail_ContactButtons_UseNormalizedWhatsAppAndPhone`.
- Review photos and all review-form inputs are implemented and verified in Phase 4A.
  HR recommendation access is HR-only in the browser; Admin must not reach or toggle it.
- Latest source change: the guest review CTA now navigates to
  `/auth/login?redirect=/kosts/{kostId}`; `Review_AsGuest_WriteCtaRedirectsToLogin`
  asserts the relative `redirect` value (raw or percent-encoded slashes).
- F12 `MyReviewsTests` (§5 F12) is implemented: 17 browser scenarios for
  `/my-reviews`, including the role-access matrix and all-input create/edit journeys.
  See `E2E_TEST_PLAN.md` Phase 7.

---

## 2. Goals and non-goals

### 2.1 Goals

1. Verify the **main user journeys** through a real Chromium browser: discovery, authentication, role-based portals, property/room management, reviews, HR curation, and admin master data.
2. Verify **role-based access control** at the browser boundary: protected routes, hidden actions, redirects, and forbidden operations.
3. Verify **critical business rules** that are observable in the UI: publish guard, price sync, duplicate room names, availability → catalog visibility, soft-delete/restore, review ownership, and self-protection rules.
4. Build a **maintainable** suite that follows the skill's folder structure, naming, locator priority, and waiting rules.
5. Produce **usable failure artifacts** (screenshot plus opt-in trace) and run reliably in local dev (CI deliberately out of scope).

### 2.2 Non-goals

- Unit, integration, and API contract tests (owned by `KostFinder.Tests`).
- Visual regression, accessibility audit automation, load/performance testing.
- Firefox/WebKit coverage in v1 (Chromium first; add only with a supported-browser policy).
- Phase 2 features not implemented in code: booking/reservation, notifications, forum, carpooling, cloud wishlist, side-by-side comparison.
- Testing the Hangfire dashboard (`/hangfire`); it is infrastructure, not a user journey.

---

## 3. Implemented feature scope

### 3.1 Feature inventory

| # | Domain | Implemented UI routes (frontend) | Implemented API surface (backend) | Priority |
|---|---|---|---|---|
| F1 | Authentication & profile | `/auth/login`, `/profile`, `/account/profile` | `/api/Auth/login`, `/refresh`, `/revoke`, `PUT /api/Auth/me`, `PUT /api/Auth/me/password` | P0 |
| F2 | User & role management (Admin) | `/admin/users` | `/api/Users` CRUD, `PATCH /api/Users/{id}/role`, `GET /api/Users/kost-owners`, `GET /api/Users/summary` | P0 |
| F3 | Public discovery (home, catalog, map, detail) | `/`, `/kosts`, `/kosts/{kostId}` | `GET /api/Kosts`, `/featured`, `/{id}`, `GET /api/Offices`, `GET /api/facilities/all`, `GET /api/reviews/kost/{id}` | P0 |
| F4 | Kost management | `/manage/kosts`, `/manage/kosts/create`, `/manage/kosts/{id}/edit` | `/api/Kosts/manage`, `/manage/summary`, `POST/PUT/DELETE /api/Kosts/{id}`, `PATCH /api/Kosts/{id}/status`, `/owner`, `/recommendation`, `POST /api/Kosts/{id}/restore`, image upload | P0 |
| F5 | Room management | `/manage/kosts/{id}/rooms`, `.../rooms/create`, `.../rooms/{roomId}/edit` | `GET/POST/PUT/DELETE /api/Rooms/{id}`, `PATCH /api/Rooms/{id}/availability`, image upload | P0 |
| F6 | Reviews & moderation | `/manage/reviews`, review section on `/kosts/{id}`, `/my-reviews`, `/account/reviews` | `GET /api/reviews`, `GET /api/reviews/kost/{id}`, `POST/PUT/DELETE /api/reviews/{id}`, review image upload | P1 |
| F7 | HR recommendation curation | `/hr/recommendations` | `PATCH /api/Kosts/{id}/recommendation` | P1 |
| F8 | Facility master data | `/admin/facilities`, facility filter on `/kosts` | `GET /api/facilities`, `/all`, `POST/PUT/DELETE /api/facilities/{id}` | P1 |
| F9 | Office master data | `/admin/office`, office picker on `/kosts` | `GET /api/Offices`, `/manage`, `/manage/summary`, `POST/PUT/DELETE /api/Offices/{id}`, `POST /{id}/restore` | P1 |
| F10 | Role dashboards | `/dashboard` (renders Admin/HR/Owner variant) | `GET /api/Dashboard/admin`, `/hr`, `/owner` | P1 |
| F11 | Navigation, locale, theme | Public header, portal sidebar, toggles | n/a (client state) | P2 |
| F12 | My reviews | `/my-reviews`, `/account/reviews` (same `MyReviewsView`) | `GET /api/Reviews/me`, `PUT/DELETE /api/reviews/{id}` | P1 |

### 3.2 Roles and access model

**Backend role strings (`UserRole`, exact):** `Admin`, `HumanResources`, `KostOwner`, `User`.  
**Frontend role strings:** lower-case (`admin`, `humanresources` / `hr`, `kostowner`, `user`) in `user.roles` from the login response; guards use `getPortalRole()` with priority Admin → HR → KostOwner.

| Capability | Guest | User | KostOwner | HumanResources | Admin |
|---|---|:---:|:---:|:---:|:---:|
| Browse catalog, map, detail, public reviews | ✅ | ✅ | ✅ | ✅ | ✅ |
| Write / edit own review | ❌ | ✅ | ❌ | ✅ | ✅ |
| Moderate / delete reviews | ❌ | ❌ | list only, no delete | ✅ | ✅ |
| Create / edit / delete own kost + rooms | ❌ | ❌ | ✅ (own only) | ✅ | ✅ |
| Change kost status (`Private`/`Public`) | ❌ | ❌ | ✅ (own only) | ✅ | ✅ |
| Assign kost owner | ❌ | ❌ | ❌ | ✅ | ✅ |
| Toggle HR recommendation | ❌ | ❌ | ❌ | ✅ (only HR) | ❌ (UI; backend fix pending) |
| Manage facilities (browser UI) | ❌ | ❌ | ❌ | ❌ (redirected; API allows HR) | ✅ |
| Manage offices | ❌ | ❌ | ❌ | ❌ | ✅ |
| Manage users / roles | ❌ | ❌ | ❌ | ❌ | ✅ |
| Access Admin / HR / Owner portal | ❌ | ❌ | Owner portal only | HR portal only | Admin portal only |

HR-recommendation note: the current API allows `HumanResources,Admin` on
`PATCH /api/Kosts/{id}/recommendation`, but the intended rule is HR-only and the
backend fix is pending. E2E asserts browser behavior only: Admin is redirected from
`/hr/recommendations` and has no toggle affordance.

Browser-observable rules:
- Unauthenticated access to `/dashboard`, `/admin/*`, `/hr/*`, `/manage/*`, `/profile`, `/my-reviews` → redirect to `/auth/login?redirect=<original path>`.
- Authenticated non-role access to `/admin/*` or `/hr/*` → redirect to `/dashboard`.
- Authenticated non-portal role (`User`) on `/dashboard` → redirect to `/`.
- Authenticated user on `/auth/login` (no `redirect` param) → redirect to `/`.
- Successful login returns to the safe `redirect` target, otherwise `/`; portal is reached via header **"Buka Dashboard"** or the sidebar.

---

## 4. Test design rules (binding)

These rules come from the `kostfinder-e2e-tests-playwright` skill and are mandatory for all scenarios in this PRD.

1. Keep tests in `KostFinder.E2ETests`, never in `KostFinder.Tests`.
2. Drive the workflow under test **through the browser**. API calls are allowed only to arrange and clean up data, or to assert a side effect that has no visible UI (e.g., a 403 on a forbidden mutation); they must never replace the journey being tested.
3. Locator priority: `GetByRole` → `GetByLabel` → `GetByPlaceholder` → `GetByText` → `GetByTestId` → CSS/XPath with a documented reason. There are **no `data-testid` attributes in the app**, and catalog cards are plain `<div>`s (select by visible text).
4. Assertions: Playwright web-first `Expect(...)` (`using static Microsoft.Playwright.Assertions;`). NUnit assertions only for plain C# values.
5. Synchronization: wait for observable state, `WaitForURLAsync`, or `WaitForResponseAsync`. **No `Task.Delay`, fixed sleeps, or `networkidle`.**
6. Use `PageTest` as the base class; do not share mutable pages/contexts. Tests must be order-independent.
7. Unique data per test (e.g., suffix with GUID/UTC timestamp); track created IDs; clean up only what the test created; cleanup must be resilient to failure.
8. Never commit credentials, tokens, cookies, or browser storage state. Supply secrets via environment variables / `appsettings`.
9. Default UI locale is **Indonesian** (`localStorage["kostfinder-locale"]`, default `id`); write locators against Indonesian strings unless a test deliberately switches locale. English messages exist in `en.json` for an `en` locale test.
10. Test naming: `Feature_Scenario_ExpectedResult` — exactly two underscores, PascalCase, no spaces, `Feature` matches the test class. Use `As<Role>` in the `Scenario` segment when the role changes the outcome; otherwise use `[Category("Role:...")]`.
11. Discovery tests create **dedicated kosts** (1–3 per test, unique search prefix, auto-cleanup) and assert only on those records. Seed data is used for one smoke test only. No new office is created for discovery — use existing offices with known coordinates.
12. Dialog role must match the current component: status and delete dialogs in management use `AlertDialog`. Search-bearing pages must wait for the debounced URL update before opening row action menus.

---

## 5. Required test scenarios

IDs are stable references for traceability. Method names below follow the mandatory naming convention; they are the intended test method names in `Tests/*.cs`.

### F1 — Authentication & profile (`LoginTests`, `ProfileTests`, `LogoutTests`)

| ID | Test method | Role | Scenario → observable result |
|---|---|---|---|
| AUTH-01 | `Login_ValidCredentials_RedirectsToHome` | Admin (from `.env`) | Submit `/auth/login` with valid credentials → URL `/`, account menu available. |
| AUTH-02 | `Login_InvalidCredentials_ShowsErrorToast` | Guest | Wrong password → error toast **"Gagal Masuk"**, stays on `/auth/login`. |
| AUTH-03 | `Login_EmptyFields_ShowsValidationErrors` | Guest | Submit empty form → **"Format email tidak valid."** / **"Password wajib diisi."** |
| AUTH-04 | `Login_AuthenticatedUser_RedirectsToHome` | User | Navigate to `/auth/login` while logged in → redirected to `/`. |
| AUTH-08 | `RouteGuard_RedirectParam_ReturnsToOriginalRoute` | Admin | Guest opens `/profile` → `/auth/login?redirect=%2Fprofile`; after login returns to `/profile`. |
| AUTH-05 | `Logout_AuthenticatedUser_ClearsSessionAndRedirects` | User | Account menu → **"Keluar"** → confirm **"Konfirmasi Keluar"** → URL `/`, protected route now redirects to `/auth/login?redirect=...`. |
| AUTH-06 | `Profile_ValidName_UpdatesFullName` | User | On `/profile`, **"Ubah Nama"** → new name → **"Simpan Nama"** → displayed name updates. |
| AUTH-07 | `Profile_PasswordChange_RequiresNewLogin` | dedicated throwaway user | On `/profile`, **"Ubah Password"** → change password → existing refresh tokens revoked; verify with a fresh login in the same test. |
| GUARD-01 | `RouteGuard_UnauthenticatedUser_RedirectsToLogin` | Guest | Parameterize `/dashboard`, `/manage/kosts`, `/hr/recommendations`, `/admin/users`, `/profile` → `/auth/login?redirect=<path>`. |
| GUARD-02 | `RouteGuard_UserRole_RedirectedFromAdminPortal` | User | Navigate to `/admin/users` → admin guard sends `/dashboard`, dashboard guard sends non-portal roles to `/`; final URL is `/`. |
| GUARD-03 | `RouteGuard_OwnerRole_RedirectedFromHrPortal` | KostOwner | Navigate to `/hr/recommendations` → redirected to `/dashboard`. |

### F2 — User & role management (`UserManagementTests`)

| ID | Test method | Role | Scenario → observable result |
|---|---|---|---|
| USER-01 | `UserManagement_AsAdmin_CreatesUserWithRole` | Admin | Parameterized over `User`, `Kost Owner`, `HR Onboarding`, `Administrator`. `/admin/users` → **"Tambah Pengguna"** → fill fields/role → new row appears; verify the new user can log in. |
| USER-02 | `UserManagement_AsAdmin_ChangesRoleAndPortalAccess` | Admin | Create a throwaway `User` account, change role to `Kost Owner` → role label updates. |
| USER-03 | `UserManagement_AsAdmin_PreventsSelfDemotion` | Admin | Search own email in `/admin/users` → own row offers only **"Ubah Profil"**; **"Ubah Role"** absent. |
| USER-04 | `UserManagement_AsAdmin_PreventsSelfDeletion` | Admin | Search own email → **"Hapus Pengguna"** absent. |
| USER-05 | `UserManagement_AsAdmin_SearchesAndFiltersUsers` | Admin | Search by name/email and filter by role → result set narrowed. |
| USER-06 | `UserManagement_AsHr_RedirectedFromAdminPortal` | HumanResources | `/admin/users` → `/dashboard`. |
| USER-07 | `UserManagement_AsAdmin_EditsUserProfile` | Admin | Create throwaway user → **"Ubah Profil"** → edit name/email → **"Simpan Perubahan"** → toast and updated row. |

### F3 — Public discovery (`CatalogTests`, `KostDetailTests`, `MapTests`)

| ID | Test method | Role | Scenario → observable result |
|---|---|---|---|
| CAT-01 | `Catalog_DefaultLoad_ShowsPublicKosts` | Guest | `/kosts` → search/filter controls visible and at least one public kost card renders. No hardcoded seed name (seed data varies by branch). |
| CAT-02 | `Catalog_SearchTerm_FiltersByNameOrAddress` | Guest | Create one dedicated kost with unique prefix → search **"Cari nama atau alamat kost..."** by prefix → only that fixture's cards remain. |
| CAT-03 | `Catalog_TypeFilter_FiltersByOccupantType` | Guest | **"Filter Lanjutan"** → **"Tipe Penghuni"** = Putri → only female kosts. |
| CAT-04 | `Catalog_PriceFilter_HidesExpensiveKosts` | Guest | Two fixtures at 900k / 1.5M → select `1.000.000` preset + **"Terapkan Filter"** → cheap fixture visible, expensive hidden. |
| CAT-05 | `Catalog_DistanceFilter_HidesFarKosts` | Guest | Pin existing Salatiga office, two fixtures near/far → select `1 km` → near visible, far hidden. |
| CAT-06 | `Catalog_FacilityFilter_RequiresAllFacilities` | Guest | Select two facilities → visible cards contain both (AND logic). |
| CAT-07 | `Catalog_AvailableOnly_HidesFullKosts` | Guest | Check **"Hanya tampilkan kost dengan kamar kosong"** → no **"Penuh"** cards. |
| CAT-08 | `Catalog_SortByPrice_OrdersResults` | Guest | Three fixtures at 600k/1M/1.5M → **"Urutkan"** → **"Harga Terendah"** → badge `Urutan: Harga Terendah`, order ascending. |
| CAT-09 | `Catalog_ResetAllFilters_RestoresFullList` | Guest | Apply type filter → **"Reset Semua"** (exact) → re-search by prefix → fixture visible again. |
| CAT-10 | `Catalog_NoMatch_ShowsEmptyState` | Guest | Impossible search term → **"Tidak Ada Kost yang Cocok"** + **"Reset Semua Filter"**. |
| MAP-01 | `Map_ExplorerLoad_RendersOfficeAndKostPins` | Guest | `/kosts` → map canvas loads, office centre and kost price pins visible; clicking a card opens sidebar detail with `?kostId=`. |
| MAP-02 | `Map_OfficePicker_ChangesDistanceReference` | Guest | Change office combobox **"Pilih kantor..."** → distances and `?officeId=` update. |
| DET-01 | `KostDetail_PublicKost_ShowsRoomsFacilitiesAndPrice` | Guest | `/kosts/{id}` → hero, gallery, **"Tentang Kost Ini"**, **"Pilihan Kamar"**, facilities, office distance. |
| DET-02 | `KostDetail_WhatsAppButton_OpensPrefilledMessage` | Guest | Click **"Hubungi via WhatsApp"** → new tab URL starts `https://wa.me/` and `text=` contains kost name and contact name. |
| DET-03 | `KostDetail_ContactButtons_UseNormalizedWhatsAppAndPhone` | Guest | Room-level **"Tanya Kamar"** link includes room name in `text=`; phone/WhatsApp numbers are normalized to `62…`. |
| DET-04 | `KostDetail_UnknownId_ShowsNotFound` | Guest | Random GUID → **"Kost Tidak Ditemukan"** (TanStack retries; 15s web-first assertion). |
| DET-05 | `KostDetail_PrivateKostAsGuest_ShowsNotFound` | Guest | Dedicated private kost (created via Admin API) → guest sees not-found. ✅ implemented. |

### F4 — Kost management (`KostManagementTests`)

| ID | Test method | Role | Scenario → observable result |
|---|---|---|---|
| KOST-01 | `KostManagement_AsOwner_CreatesPrivateKost` | KostOwner | `/manage/kosts/create` → fill all 5 sections, upload ≥1 photo → **"Simpan Sebagai Draf"** → success toast, row on `/manage/kosts` with status `Privat`. |
| KOST-02 | `KostManagement_AsHr_CreatesKostForOwner` | HumanResources | Same journey; **"Tautkan Pemilik"** selectable via **"Cari atau pilih Kost Owner..."**. |
| KOST-03 | `KostManagement_AsAdmin_ShowsAllKosts` | Admin | `/manage/kosts` lists kosts from all owners; HR/Owner see scoped subsets. |
| KOST-04 | `KostManagement_WithoutRooms_CannotPublish` | KostOwner | New kost → **"Ubah Status"** → `Publik` → **"Simpan Status"** in `AlertDialog` → validation error; close dialog and status stays `Privat`. |
| KOST-05 | `KostManagement_WithRoom_PublishesToCatalog` | KostOwner | Add a room, then set status `Publik` → status badge updates; kost appears in `/kosts` and `/kosts/{id}` is publicly reachable. |
| KOST-06 | `KostManagement_UpdateDetails_ReflectsOnDetailPage` | KostOwner | Edit name/address/contact/facilities → **"Simpan Perubahan Kost"** → detail page and catalog card show new values. |
| KOST-07 | `KostManagement_DeleteKost_RemovesFromCatalog` | KostOwner | Delete with confirmation → row disappears, catalog no longer lists it, detail → not found. |
| KOST-08 | `KostManagement_RestoreDeletedKost_Reappears` | KostOwner | Delete via UI, then click **"Urungkan"** in the success toast → **"Kost Dipulihkan"**, row returns. |
| KOST-09 | `KostManagement_AsOtherOwner_HidesOwnedKost` | KostOwner (non-owner) | Open `/manage/kosts` → another owner's kost has no edit/delete actions; direct edit URL redirects or is denied. |
| KOST-10 | — (not implemented) | User | Guest redirect for `/manage/kosts` is covered by GUARD-01; the authenticated-User redirect is not a separate browser scenario. |
| IMG-01 | `KostManagement_InvalidImageType_ShowsError` | KostOwner | Upload `.txt` in gallery → 400 surfaced as toast, no image attached. |

### F5 — Room management (`RoomManagementTests`)

| ID | Test method | Role | Scenario → observable result |
|---|---|---|---|
| ROOM-01 | `RoomManagement_CreateRoom_SyncsBasePrice` | KostOwner | Create room via create form with price 1,250,000 → room table and catalog card show that price as base price. |
| ROOM-02 | `RoomManagement_DuplicateName_ShowsConflict` | KostOwner | Create second room with same name → error toast / conflict; no duplicate row. |
| ROOM-03 | `RoomManagement_UpdateAvailability_ReflectsInCatalog` | KostOwner | **"Ubah Ketersediaan"** stepper → set 0 → catalog card shows **"Penuh"**; `availableOnly` filter hides it. |
| ROOM-04 | `RoomManagement_EditRoom_UpdatesPriceAndFacilities` | KostOwner | Edit name/price/facilities → **"Simpan Perubahan Kamar"** → values update, base price recalculated. |
| ROOM-05 | `RoomManagement_DeleteLastRoom_ResetsPriceAndStatus` | KostOwner | Delete only room via `AlertDialog` → confirm **"Hapus Kamar"** → base price `0`, status falls back to `Privat`. |
| ROOM-06 | `RoomManagement_DeleteRoom_KeepsCheaperRoomAsBasePrice` | HR | Two rooms with different prices → delete the cheaper one → base price becomes the remaining room's price. |

### F6 — Reviews & moderation (`ReviewTests`, `ReviewModerationTests`)

| ID | Test method | Role | Scenario → observable result |
|---|---|---|---|
| REV-01 | `Review_AsUser_CreatesReviewOnPublicKost` | User | On `/kosts/{id}` → **"Tulis Ulasan"** → fill **all form inputs** (overall rating, cleanliness rating, safety rating, comment text, optional photos) → **"Submit Review"** → review appears in **"Ulasan Penghuni"** with the saved values. |
| REV-02 | `Review_AsAuthor_EditsAllFieldsAndPhotos` | User | Edit own review → change all editable fields → **"Save Changes"** → updated values visible. |
| REV-03 | `Review_AsGuest_WriteCtaRedirectsToLogin` | Guest | Click **"Tulis Ulasan"** → `/auth/login?redirect=...` with sign-in prompt. |
| REV-04 | `Review_AsOwner_WriteActionUnavailable` | KostOwner | On detail page the write-review CTA is not offered (API role restriction). |
| REV-05 | `ReviewModeration_AsHr_DeletesReview` | HumanResources | `/manage/reviews` → filter/search → delete problematic review → confirm → row removed; detail page reflects removal. |
| REV-06 | `ReviewModeration_AsOwner_CannotDeleteReview` | KostOwner | Sees **"Ulasan Penghuni"** list but no delete action; delete is not reachable from the UI. |
| REV-07 | `ReviewModeration_AsAdmin_FiltersByRating` | Admin | Rating filter → result set narrowed. Kost combobox is a recorded partial gap in §5A. |
| REV-08 | `Review_AsAuthor_ViewsAttachedPhotosInLightbox` | User | Attach 1–2 photos when creating a review → photos visible in review card / explorer carousel; remove/replace on edit. |

### F7 — HR recommendations (`HrRecommendationTests`)

| ID | Test method | Role | Scenario → observable result |
|---|---|---|---|
| REC-01 | `HrRecommendation_AsHr_TogglesBadgeVisibleInCatalog` | HumanResources | `/hr/recommendations` → confirm dialog → toggle on → **"Rekomendasi HR"** badge appears on catalog card and detail page. |
| REC-02 | `HrRecommendation_AsHr_RemovesRecommendation` | HumanResources | Toggle off → badge disappears from catalog/detail. |
| REC-03 | `HrRecommendation_AsOwner_ActionUnavailable` | KostOwner | `/hr/recommendations` → `/dashboard`; no toggle affordance (API PATCH is not the journey under test). |
| REC-04 | `HrRecommendation_AsGuest_RedirectsToLogin` | Guest | `/hr/recommendations` → `/auth/login?redirect=...`; no page content. |
| REC-05 | `HrRecommendation_AsUser_RedirectedFromHrPortal` | User | `/hr/recommendations` → `/dashboard`. |
| REC-06 | `HrRecommendation_AsAdmin_ActionUnavailable` | Admin | `/hr/recommendations` → `/dashboard`; no toggle affordance. Backend currently allows Admin — fix pending; E2E asserts browser behavior only. |

### F8 — Facility master (`FacilityManagementTests`)

| ID | Test method | Role | Scenario → observable result |
|---|---|---|---|
| FAC-01 | `FacilityManagement_AsAdmin_CreatesFacilityAvailableInFilter` | Admin | `/admin/facilities` → **"Tambah Fasilitas"** → name/category/icon → new row; facility selectable in `/kosts` filter dialog. |
| FAC-02 | `FacilityManagement_AsAdmin_UpdatesFacility` | Admin | Edit facility name → table updates; filter label updates. HR has no browser access to `/admin/facilities`; its redirect is asserted by `FacilityManagement_AsHr_RedirectedFromAdminPortal`. |
| FAC-03 | `FacilityManagement_AsAdmin_DeletesFacility` | Admin | Delete facility → row removed; no longer offered in filter. |
| FAC-04 | `FacilityManagement_DuplicateName_ShowsConflict` | Admin | Duplicate name → conflict error, no new row. |

### F9 — Office master (`OfficeManagementTests`)

| ID | Test method | Role | Scenario → observable result |
|---|---|---|---|
| OFF-01 | `OfficeManagement_AsAdmin_CreatesOfficeAvailableInExplorer` | Admin | `/admin/office` → **"Tambah Cabang"** → name/city/address/GMaps URL/coords → new card; office appears in `/kosts` picker. |
| OFF-02 | `OfficeManagement_AsAdmin_UpdatesOfficeStatus` | Admin | Set office inactive → it no longer appears in the public office picker. |
| OFF-03 | `OfficeManagement_AsAdmin_DeletesAndRestoresOffice` | Admin | Delete → card removed; restore → card returns. |
| OFF-04 | `OfficeManagement_AsHr_RedirectedFromAdminPortal` | HumanResources | `/admin/office` → `/dashboard`. |

### F10 — Dashboards (`DashboardTests`)

| ID | Test method | Role | Scenario → observable result |
|---|---|---|---|
| DASH-01 | `Dashboard_AsAdmin_ShowsAdminMetrics` | Admin | `/dashboard` → admin KPI cards and quick actions (**"Pengguna & Role"**, **"Master Fasilitas"**, **"Kantor FMLX"**). |
| DASH-02 | `Dashboard_AsHr_ShowsHrMetrics` | HumanResources | `/dashboard` → HR metrics + **"Rekomendasi HR"** quick action. |
| DASH-03 | `Dashboard_AsOwner_ShowsOwnerMetrics` | KostOwner | `/dashboard` → owner metrics + **"Tambah Kost"** quick action. |

### F11 — Navigation & localization (`NavigationTests`)

| ID | Test method | Role | Scenario → observable result |
|---|---|---|---|
| NAV-01 | `Navigation_PortalSidebar_OpensAllRolePages` | Admin | Sidebar groups and links resolve to the configured routes; user name/email displayed. |
| NAV-02 | `Navigation_SwitchToEnglish_TranslatesLogin` | Guest | Toggle to EN from the public header → **"Welcome back"** and **"Sign in"** visible on login; locale is isolated per Playwright context. |

---

### F12 — My reviews / `MyReviewsTests` ✅ complete (17 tests)

Both `/my-reviews` (public account layout, linked from the User avatar menu) and
`/account/reviews` (portal layout, linked from the sidebar) render the same
`MyReviewsView`. Guards are **auth-only** — every authenticated role can open both;
`GET /api/Reviews/me` is hard-scoped to the token's user id, so no cross-user
reviews are returned. Test names use the `MyReviews_` prefix (class `MyReviewsTests`).

Role access matrix (browser + API constraints; API is secondary verification only):

| Role | `/my-reviews` / `/account/reviews` | Create review (from `/kosts/{id}` CTA) | Edit / delete own review from card | API constraint |
|---|---|---|---|---|
| Guest | Redirect to `/auth/login?redirect=...` | CTA leads to login, no write | Not reachable | 401 without token |
| User | Yes — own reviews only | Yes | Yes (author) | Full create/edit/delete for own review |
| KostOwner | Yes — own reviews only (normally empty) | **No** write CTA on detail | Buttons render on a card, but API returns 403 | `POST/PUT/DELETE /api/reviews` forbid KostOwner |
| HumanResources | Yes — own reviews only | Yes | Yes (author only) | Staff cannot edit another author's review |
| Admin | Yes — own reviews only | Yes | Yes (author only) | Staff cannot edit another author's review |

| ID | Test method | Role | Scenario → observable result |
|---|---|---|---|
| MYR-01 | `MyReviews_AsGuest_RedirectsToLogin` | Guest | `/my-reviews` → `/auth/login?redirect=%2Fmy-reviews`; same for `/account/reviews`. |
| MYR-02 | `MyReviews_AsUser_ShowsOwnReviewFields` | dedicated User | With one API-arranged review: heading **"Review Saya"**, subtitle, total badge **"N ulasan"**; card shows kost-name link, date, star rating, quoted comment, **"Penilaian Keseluruhan: x/5"**, **"Kebersihan: x/5"**, **"Keamanan: x/5"**, photo thumbnails, **"Edit Ulasan"** and **"Hapus Ulasan"**. |
| MYR-03 | `MyReviews_AsUser_SearchNarrowsResults` | dedicated User | Search a unique comment token in **"Cari ulasan atau nama kost..."** → only that card; clear via `aria-label="Clear search"` restores the list. Wait for the `GET /api/Reviews/me` response (300 ms debounce). |
| MYR-04 | `MyReviews_AsUser_RatingFilterNarrowsResults` | dedicated User | Rating select **"Semua Rating" → "5 Bintang"** → only 5-star cards; API read confirms. |
| MYR-05 | `MyReviews_NoMatch_ShowsResetFilterState` | dedicated User | Impossible search → **"Ulasan tidak ditemukan"** + description + **"Reset Filter"** → list restored. |
| MYR-06 | `MyReviews_AsNewUser_ShowsEmptyState` | fresh throwaway User | **"Belum ada ulasan"** + description + **"Jelajahi Kost"** link → `/kosts`. |
| MYR-07 | `MyReviews_AsAuthor_EditsAllFormInputs` | dedicated User | **"Edit Ulasan"** → dialog **"Edit Ulasan"**: set all inputs — overall rating, **"Kebersihan"**, **"Keamanan"**, **"Ulasan Anda"** comment, add/remove photos and set each **"Keterangan foto (wajib)"** caption → **"Simpan Perubahan"** → toast **"Ulasan Diperbarui"**; card and `GET /api/Reviews/me` show every saved value. |
| MYR-08 | `MyReviews_AsAuthor_DeletesReviewFromCard` | dedicated User | **"Hapus Ulasan"** → alert dialog **"Hapus Ulasan?"** → confirm **"Hapus Ulasan"** → toast **"Ulasan Dihapus"**; card gone and API returns 404. |
| MYR-09 | `MyReviews_AsAuthor_ViewsPhotoInLightbox` | dedicated User | Arrange a review with a photo → **"Perbesar foto ulasan 1"** → gallery dialog with **"Tutup galeri"**; caption visible. |
| MYR-10 | `MyReviews_AsUser_KostLinkOpensDetail` | dedicated User | Click the kost-name link on a card → `/kosts/{kostId}`. |
| MYR-11 | `MyReviews_AsAdmin_ShowsOnlyOwnReviews` | Admin | Seed reviews authored by `user@kostfinder.com` are not listed; an Admin-authored arranged review is. |
| MYR-12 | `MyReviews_AsOwner_ViewOnlyWithEmptyState` | KostOwner | Page loads (no reviews possible — API forbids KostOwner writes), shows **"Belum ada ulasan"**; no write journey is attempted. |
| MYR-15 | `MyReviews_AsUser_CreatesReviewWithAllInputs` | dedicated User | From `/kosts/{kostId}` click **"Tulis Ulasan"** and fill every form input: overall rating, cleanliness, safety, comment, photos + captions → **"Kirim Ulasan"** → toast **"Ulasan Berhasil Dikirim"**; open `/my-reviews` and assert card shows all saved values. |
| MYR-16 | `MyReviews_AsHr_CreatesReviewWithAllInputs` | HumanResources | Same all-input create journey as MYR-15; the review appears in HR's own `/my-reviews`, not in another user's. |
| MYR-17 | `MyReviews_AsAdmin_CreatesReviewWithAllInputs` | Admin | Same all-input create journey as MYR-15; list remains scoped to the Admin author. |
| MYR-18 | `MyReviews_AsOwner_WriteCtaUnavailableAndApiForbidden` | KostOwner | Detail page shows no **"Tulis Ulasan"** CTA; `/my-reviews` shows empty state; `POST /api/reviews` returns 403 (secondary check only). |
| MYR-19 | `MyReviews_AsHr_ShowsOnlyOwnReviews` | HumanResources | An arranged review authored by another User is not listed; HR's own arranged review is. |
| MYR-13 (optional P2) | `MyReviews_AsUser_LoadMoreAppendsOlderReviews` | dedicated User | >10 arranged reviews → **"Muat Lebih Banyak"** → count increases → **"Semua ulasan telah dimuat (N)"**. |
| MYR-14 (optional P2) | `MyReviews_AsAdmin_OpensAliasFromSidebar` | Admin | Sidebar **"Review Saya"** → `/account/reviews`, top-bar title **"Review Saya"**, same list component. |

Scope and limitations to respect:
- No moderation/status field, no tabs, no sort control, no page-size selector — only
  search + rating filter and infinite scroll / "Muat Lebih Banyak" (page size 10).
- Edit/delete buttons are **not role-gated in the UI**; a KostOwner would see them
  but the API returns 403. MYR-12 therefore asserts the view-only empty state, not a
  write attempt. The delete dialog's 403 toast is stale ("author deletion not
  supported by the server") while the backend now allows author deletion — record
  this as a known mismatch, do not encode it as desired behavior.
- `MaxRating` and `KostId` query parameters exist in the API/hook but have no UI.
- The "Semua ulasan telah dimuat (N)" marker appears even for a single-page result.
- Search is debounced 300 ms; use web-first assertions on the filtered card, never
  `Task.Delay`. The clear button's `aria-label="Clear search"` is English even in the
  Indonesian default locale.

Data arrangement: create a throwaway `User` via Admin `POST /api/Users`, a dedicated
published kost via the existing fixture helper, then `POST /api/reviews` as that user
(with `Idempotency-Key` for retry safety). Capture the `id` from the 201 response and
track it in `TestLease` for `DELETE /api/reviews/{id}` cleanup. `ApiClient` will need a
`GetMyReviewsAsync` helper for `GET /api/Reviews/me` secondary verification.

---

## 5A. Form-input coverage audit (22 November 2026)

Read-only inventory of `KostFinder.Web/src` forms cross-referenced with `KostFinder.E2ETests`. **Covered** = every control is driven through the browser and its saved value or toast is asserted. **Partial** = main happy path covered, remaining controls/validation listed as gaps. No register form exists in the current source.

| Form / control group | Status | Covered by | Remaining gap |
|---|---|---|---|
| Login — email, password, submit | Covered | `LoginTests` (valid, invalid, empty) | Show/hide-password button not asserted |
| Profile — update name | Partial | `Profile_ValidName_UpdatesFullName` | Client validation messages (empty, >150) |
| Profile — change password (current, new, confirm) | Partial | `Profile_PasswordChange_RequiresNewLogin` | Validation messages, mismatch case |
| Admin — create user (name, email, password, role) | Covered | `UserManagement_AsAdmin_CreatesUserWithRole` (parameterized roles) | — |
| Admin — edit user profile | Covered | `UserManagement_AsAdmin_EditsUserProfile` | — |
| Admin — edit role / self-demotion guard | Covered | `UserManagement_AsAdmin_ChangesRoleAndPortalAccess`, `..._PreventsSelfDemotion` | — |
| Admin — delete user / self-delete guard | Covered | `..._DeletesUser_RemovesFromList`, `..._PreventsSelfDeletion` | — |
| Admin — user search + role filter | Covered | `UserManagement_AsAdmin_SearchesAndFiltersUsers` | — |
| Facility create/edit — name, category, icon | Partial | `FacilityManagement` FAC-01…04 | Icon-picker search and explicit icon selection; default `Sparkles` is asserted |
| Facility list — search, category filter | Partial | Facility scenarios use search | Category filter radios |
| Office create — name, city, address, gmaps URL, lat, lng | Covered | `OfficeManagement_AsAdmin_CreatesOfficeAvailableInExplorer` | GMaps URL extraction toast not asserted (URL is filled and values verified via API) |
| Office edit — all fields + status | Covered | `OfficeManagement_AsAdmin_UpdatesOfficeStatus` | — |
| Office list — search, status filter | Partial | Office scenarios use search | Status filter radios |
| Kost create/edit — 5 cards, all fields | Covered | `KostManagement_EditAllFields_PersistsChanges`, gallery and validation scenarios | — |
| Room create/edit — all fields, facilities, gallery | Covered | `RoomManagement_EditAllFields_PersistsChanges`, `..._GalleryCoverAndRemove_Persists` | — |
| Room availability stepper dialog | Covered | `RoomManagement_AvailabilityStepper_UpdatesCount` | — |
| Review create/edit — ratings, comment, photos, captions | Covered | `ReviewTests` create/edit/lightbox | — |
| Catalog filter dialog — type, distance, price, availability, facilities | Covered | `CatalogTests` CAT-03…09 and custom-input cases | — |
| Sort dialog — 4 modes | Covered | `Catalog_SortModes_UpdateBadge`, `Catalog_SortByPrice_OrdersResults` | — |
| Manage-reviews filter — rating + kost combobox | Partial | `ReviewModeration_AsAdmin_FiltersByRating` | Kost combobox filter |
| HR recommendation filter — search + status radios | Partial | `HrRecommendationTests` uses search | Recommendation status radios |
| Delete/restore confirmation dialogs | Covered | Delete scenarios for kost, room, user, review, facility, office (incl. undo) | — |
| My-reviews — search + rating filter | Covered | `MyReviewsTests` MYR-03, MYR-04 | — |

Partial items are intentional scope decisions, not failures: they are display-only controls, duplicate validation already covered at unit/API level, or filters whose browser behavior adds no new user journey. They are recorded here so future work can pick them up explicitly.

---

## 6. Environment and configuration requirements

### 6.1 URLs (confirmed from code)

| Setting | Value | Source |
|---|---|---|
| Browser `BaseURL` (`TestSettings.BaseUrl`) | `http://localhost:3000` | `vite.config.ts` (`server.port: 3000`) |
| API (`TestSettings.ApiBaseUrl`) | `http://localhost:5144` | `launchSettings.json` (`http` profile), `KostFinder.Web/.env` |
| Vite proxy | **none** | Browser calls API cross-origin; CORS allows only `http://localhost:3000` — do not use alternate ports |
| Swagger | `http://localhost:5144/swagger` (Development only) | `Program.cs` |

### 6.2 Localization / client state (inspected, not assumed)

| Key | Purpose |
|---|---|
| `localStorage["kostfinder-locale"]` | Zustand-persisted locale, default `"id"` (Indonesian). Set to `en` only for NAV-02. |
| `localStorage["kostfinder_auth"]` | Zustand-persisted **version 2** `{ token, user: { id, email, fullName, roles[] }, isAuthenticated }`. No `refreshToken` — it is an HttpOnly cookie (`kostfinder_refresh_token`). May be seeded per test to skip repetitive login for non-auth journeys. **Never commit this state.** |

When seeding auth state for non-auth tests, roles must match the frontend lower-case values (`admin`, `humanresources`, `kostowner`, `user`). Authorization and login tests must still exercise the real UI login flow.

### 6.3 Configuration contract

```
TestSettings__BaseUrl       = http://localhost:3000
TestSettings__ApiBaseUrl    = http://localhost:5144
```

- Store non-secret defaults in `appsettings.json` / `appsettings.Development.json` / `appsettings.Testing.json`; override per machine/CI with environment variables (double underscore).
- Secrets and test credentials come from environment variables or a secret store. The dev seed accounts are defined in `KostFinder.Infrastructure/Persistence/Seeders/IdentityDataSeeder.cs:44-55`; **do not copy their passwords into source-controlled test files**.
- Use a dedicated E2E database and storage root, e.g. `ConnectionStrings__DefaultConnection=Data Source=kostfinder.e2e.db` and `FileStorage__RootPath=Storage/Images/E2E`. Never point E2E tests at production or at the developer's normal database.
- `TestSettings.Load()` loads a local `.env` via `DotNetEnv` when `DOTNET_ENVIRONMENT` is not `Testing`; CI/Docker must inject real env vars instead. `.env` is git-ignored.

### 6.4 Application lifecycle

Developer-managed local services are the default: start the API (`dotnet run --project KostFinder.API --launch-profile http`) and the Vite frontend (`npm run dev` in `KostFinder.Web`) before the suite; verify readiness (API responds, frontend serves `/`) before tests. CI may use isolated containers or a deployed testing environment, with readiness checks — `WebApplicationFactory` alone cannot run the React frontend.

---

## 7. Test data strategy

1. The API seeds data on every startup (idempotent): 4 users, 20 facilities, 4 offices, many kosts/rooms/reviews. Seed data is used for **one smoke test only**; all filter/sort/detail edge tests use dedicated kost fixtures created by `CreateDiscoveryKostAsync` (1–3 per test, unique search prefix, auto-cleanup). Do not assert hardcoded seed names — they differ by branch.
2. The seeder JSON templates (`seeder_template.json`, `user_seeder_template.json`, `review_seeder_template.json`) are **documentation only** — no code reads them. Do not depend on editing them.
3. All write journeys need a bearer token. There is no public registration, so:
   - Use seeded dev accounts via UI login, or
   - Create dedicated test users with Admin `POST /api/Users` (`{ email, password, fullName, role }`) as arrangement, then log in through the UI.
4. Generate unique values per test (e.g., `E2E Kost <UTC ticks>`). Track created kost/room/review/user/facility/office IDs in the test and delete them in a `finally`/`TearDown` path using the supported endpoints (soft delete for kost/room/user/office; hard delete for facility/review).
5. Ensure cleanup is resilient (ignore 404 on double-delete) and never deletes shared seed records.
6. Assertions must not depend on seed counts or ordering; assert on the specific record created/arranged by the test.

---

## 8. Coverage goals

| Dimension | Target |
|---|---|
| Feature domains F1–F11 | 100% have at least one passing browser journey |
| Feature domain F12 (`/my-reviews`) | ✅ 17 core scenarios passing (role matrix + all-input create/edit) |
| Required scenarios in §5 | All P0 in v1; P1 in v1 where UI is implemented; P2 best-effort |
| RBAC negative tests | Every protected route family (login redirect, wrong-role redirect, hidden action) |
| Critical business rules | Publish guard, base-price sync, duplicate room name, availability→catalog, private visibility, review ownership, self-protection |
| Browser coverage | Chromium only in v1 |
| Synchronization | Zero fixed sleeps / `networkidle` |
| Flakiness | ✅ Three consecutive clean runs of the full suite achieved (106/106 each) |

---

## 9. Assumptions, constraints, and risks

| Item | Impact / mitigation |
|---|---|
| No `data-testid` in app | Use semantic locators; if a string changes, update page objects, not tests. Keep locators centralized in `Pages/` / `Components/`. |
| Indonesian default strings | Pin locale per test via `AddInitScriptAsync` for determinism; avoid asserting on translated text except NAV-02. |
| MapLibre canvas | Assert on surrounding UI (pins' price labels, sidebar detail, `?kostId=` URL) rather than canvas pixels. |
| Seed data downloaded from Unsplash at startup | Startup can be slow/offline-sensitive; wait on API readiness, not fixed timeouts. |
| Seeded dev credentials in source | Test secrets must come from env vars; CI uses a secret store; no commits of tokens/cookies. |
| Docs drift | Treat code as truth; re-inspect UI strings if a test fails due to a copy change. |
| Direct URL mutation endpoints | Some 403 cases are not exposed in UI; assert via API as a **secondary** check only, never as the journey under test. |
| Cross-origin frontend→API | CORS allows only `http://localhost:3000`; keep default ports and set `VITE_API_BASE_URL` correctly. |
| Cookie-based auth / localStorage v2 | `AuthSeed` writes `{ state: { token, user, isAuthenticated }, version: 2 }`; never expect `refreshToken` in login JSON. |
| `?redirect=` on guarded routes | URL assertions use a regex allowing a query string after `/auth/login`. |
| Search debounce closes dropdowns | `AdminUsersPage.SearchAsync` and `AdminOfficesPage.SearchAsync` wait for the `?search=` URL param and a single action button before opening row menus. |
| `Dialog` vs `AlertDialog` drift | Check the current component before writing a dialog locator; status/delete dialogs use `AlertDialog`. |
| Seed data differs by branch | Use dedicated kost fixtures with unique prefixes for discovery assertions. |
| HR-recommendation API still allows Admin | E2E asserts HR-only browser behavior; backend fix is pending and tracked outside the suite. |

---

## 10. Out of scope

- The unimplemented/planned endpoints listed in `API_SPEC.md §4` (`map-pins`, `owner/kosts`, `hr/onboarding-kosts`, `register-owner`) unless the code later implements them.
- Unit/component tests, API schema validation tests, DB migration tests.
- Booking, notifications, forum, carpooling, wishlist, comparison (not implemented).
- Accessibility, visual, and performance testing.
- Multi-browser and mobile-device emulation in v1 (document as future work).

---

## 11. Acceptance criteria (definition of done)

- [x] `KostFinder.E2ETests` builds on .NET 8 with `Microsoft.Playwright.NUnit` and is in the solution.
- [x] All implemented scenarios (Phases 0–5 plus My reviews, 123 tests) pass in the browser.
- [x] Phase 6 scenarios pass or are explicitly recorded as skipped.
- [x] No test uses a fixed sleep, brittle DOM-nesting selector, or shared mutable page/context.
- [x] Each test creates unique data and cleans up only its own records (facilities, offices, kosts, reviews included).
- [x] Failure screenshots and opt-in Playwright traces are captured with the installed runner's supported mechanism and contain no secrets.
- [x] Targeted test and full-suite commands are documented in `README.md` / `E2E_TEST_PLAN.md`; CI was skipped by decision.
- [x] Full suite passes three consecutive runs after all phases are implemented (106/106 each), plus a green 123/123 run after adding My reviews.
- [x] Local configuration is documented; no credentials in source control. CI is intentionally out of scope for this run.

---

## 12. Traceability summary

| Domain | Routes exercised | API endpoints touched (arrange/assert only where noted) |
|---|---|---|
| F1 | `/auth/login`, `/profile`, `/account/profile` | `/api/Auth/*` |
| F2 | `/admin/users` | `/api/Users/*` |
| F3 | `/`, `/kosts`, `/kosts/{kostId}` | `/api/Kosts`, `/featured`, `/{id}`, `/api/Offices`, `/api/facilities/all`, `/api/reviews/kost/{id}` |
| F4 | `/manage/kosts*`, `/manage/kosts/{id}/edit` | `/api/Kosts/manage*`, `POST/PUT/PATCH/DELETE /api/Kosts/{id}`, restore, owner, status |
| F5 | `/manage/kosts/{id}/rooms*` | `/api/Rooms/*`, `/api/images/rooms` |
| F6 | `/kosts/{id}`, `/manage/reviews`, `/my-reviews`, `/account/reviews` | `/api/reviews/*`, `/api/images/reviews` |
| F7 | `/hr/recommendations` | `PATCH /api/Kosts/{id}/recommendation` |
| F8 | `/admin/facilities`, `/kosts` filter | `/api/facilities/*` |
| F9 | `/admin/office`, `/kosts` picker | `/api/Offices/*` |
| F10 | `/dashboard` | `/api/Dashboard/{admin,hr,owner}` |
| F11 | `/`, `/auth/login`, authenticated sidebar | localStorage `kostfinder-locale` only |
| F12 | `/my-reviews`, `/account/reviews` | `GET /api/Reviews/me`, `PUT/DELETE /api/reviews/{id}` |

*End of PRD_E2E.md*

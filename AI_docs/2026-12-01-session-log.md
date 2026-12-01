# Session log — 2026-12-01

Continuation of the UPMS build after the staff boarding console (2026-11-17).
Owner asked to start the next module from the recommended order: **admin staff
management**.

## What was asked

"theek ha bas apni recomendation ka mutabik working start kardo staff management pa"
— start admin staff management (create, edit, activate/deactivate staff accounts).

## What was built

### API

- `Bookings/StaffMembersController.cs` — route `api/staff-members`, Admin only:
  - `GET /api/staff-members` — directory with name, email, phone, employee no,
    position, active flag and assignment count.
  - `POST /api/staff-members` — creates the Identity user, adds the `Staff` role
    and the `StaffProfile` in one transaction. Employee numbers auto-number from
    `EMP-002` and must be unique.
  - `PUT /api/staff-members/{id}` — name, email (kept in sync with the username),
    phone, employee no, position.
  - `POST /api/staff-members/{id}/status` — activate/deactivate.
- `Bookings/StaffMemberDtos.cs` — request/response records.
- `Bookings/ActiveStaffFilter.cs` — rejects a deactivated staff account on the
  boarding console even when the JWT was issued before deactivation (`403`).
  Registered in `Program.cs` and applied to `StaffController`.
- `AuthController.Login` now refuses a locked-out account with
  "This account is deactivated. Contact the administrator."

### Web

- `pages/StaffMembers.tsx` — admin directory page: create form (name, email,
  phone, employee no, position with suggestions, initial password), edit form,
  active/inactive badge, activate/deactivate with confirmation, success notices.
- Route `/staff-members` guarded by `AdminOnly`; new **Staff** item in the admin
  sidebar (`UserCog` icon).
- `lib/types.ts` — `StaffMemberDto`.

## Verification (live)

- `dotnet build` and `npm run build` pass.
- API: list returns `EMP-001`; create returns `201` with `EMP-002`; new staff can
  sign in and load `/api/staff/trips`.
- Deactivate: sign-in returns `401` with the deactivation message; a token issued
  before deactivation gets `403` on the staff console.
- Reactivate: sign-in works again.
- Update: name/email/phone/employee no/position saved.
- Email change: switching the email also switches the login name; sign-in works
  with the new address, the old address returns `401`, and switching to an email
  already in use returns `409`. Restored afterwards.
- Update with a duplicate employee number returns `409`.
- Negative cases: duplicate email `409`, duplicate employee number `409`, weak
  password `400`, staff role on the admin list `403`, anonymous `401`.
- UI: create form validation error shown for a duplicate email; edit notice;
  deactivate/activate with confirmation and badge change.
- Mobile (390 px): `/staff-members` has no page-level horizontal overflow; the
  table scrolls inside its own container. The 390 px screenshot was deleted
  because the live table also contained the owner's personal account, which must
  not be published in this public repo.

## Screenshots (`docs/screenshots/`)

- `29-staff-management.png` — staff directory with both accounts.
- `30-staff-form.png` — create form.
- `31-staff-inactive.png` — deactivated account state.

## Test data in LocalDB

- `sana.memon@upms.local` / `Sana@12345` — `EMP-002`, Ticket Clerk, active.
  Created while testing; kept as demo data (same policy as other test rows).
- The owner also created `tayab shaikh` (`tayab.shaikh@gmail.com`, employee no
  `3`, position `conductor`) from the new page during the session. That is the
  owner's own record and was left untouched; it is why the mobile screenshot was
  not published.

## Module 2 — Notifications + audit log UI

Started straight after the staff module was pushed, per the recommended order.

### API

- `NotificationsController`: added `POST /api/notifications/read-all`
  (marks every unread notification of the current user, returns
  `{ "updated": n }`).
- `AuditController.List`: resolves `ActorName` from `AspNetUsers` when a row only
  stored `ActorId`, so the page shows "UPMS Administrator" / "Demo Boarding
  Staff" instead of a blank actor for older rows.

### Web

- `components/NotificationBell.tsx` — bell with unread badge and a shared
  `useNotifications()` query (60 s refetch). Placed in the sidebar brand row and
  the mobile header.
- `pages/Notifications.tsx` — list with unread dots, per-item "Mark read" and
  "Mark all as read", empty state.
- `pages/AuditLog.tsx` — admin table (When, Actor, Action, Entity, Details),
  client-side search, 100/200/500 row selector, truncated details with tooltip.
- Routes `/notifications` (any signed-in role) and `/audit` (`AdminOnly`); new
  **Audit log** item in the admin sidebar. Brand row tightened so
  "University Transport" stays on one line next to the bell.

### Verification (live)

- Passenger with 3 unread: badge `3`; marking one read -> badge `2`; marking all
  -> badge gone and the "Mark all as read" button hides.
- New trip cancellation -> 1 unread -> badge `1` -> marked read through the UI.
- `read-all` on a clean list returns `updated 0`; unknown notification id `404`;
  anonymous `401`.
- Passenger opening `/audit` is redirected to `/book`.
- Audit search for `Staff` narrows the list to the staff actions.
- `dotnet build` and `npm run build` pass.

### Screenshots

- `docs/screenshots/33-notifications.png`
- `docs/screenshots/34-audit-log.png`

### Test data

- Two extra QA trips on JS-01 (bus `QA-CAP-1`) were created, booked and cancelled
  to produce notifications: reasons `QA notification test` and
  `QA notification UI`. They remain as cancelled rows, the same policy as other
  QA data.

## State

- Staff module: committed as `ff90a55`, record commit `711ee9e`, pushed.
- Notifications + audit module: committed as `e85d1a6` and pushed after owner
  approval.
- Screenshots stay local (gitignored) as usual.
- The 12 MB raw session export in `AI_docs/sessions/` is still untracked and
  still waiting for an owner decision.

## Next

- Incidents + replacement bus (the main Slice 3 feature still missing).
- Then operational reports.

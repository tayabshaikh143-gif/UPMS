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

## Module 3 — Incidents + replacement bus

The owner asked to continue with the recommended next step after the notification
module was pushed.

### Data model

- New `Incident` entity (migration `AddIncidents`): trip, type (`Delay`,
  `Breakdown`), description, proposed delay minutes, status (`Open`, `Resolved`,
  `Cancelled`), reporter, reported time, previous bus, replacement bus, resolved
  time and notes. Trip gained an `Incidents` collection.
- Previous bus is stored on the incident instead of a separate
  `TripVehicleAssignment` table; the SRS names that entity but the code has no
  such table yet. Noted as a follow-up.

### API (`/api/incidents`)

- `POST /api/incidents` (Staff, Admin) — report a delay (1–600 proposed minutes)
  or a breakdown. One open incident per trip; the report notifies every admin.
- `GET /api/incidents?includeResolved=` — open queue by default.
- `POST /{id}/delay` (Admin) — moves `Trip.DepartureAt` by the given minutes,
  resolves the incident, notifies passengers, audits `TripDelayed`.
- `POST /{id}/replacement` (Admin) — active bus, capacity must cover active
  bookings plus offline tickets, bookings stay on the trip, notifies passengers,
  audits `ReplacementBusAssigned`.
- `POST /{id}/cancel-trip` (Admin) — cancels the trip, reuses
  `CancelTripBookingsAsync` (refunds + notifications), audits.
- `POST /{id}/resolve` (Admin) — close with a note.

### Web

- `/incidents` (Admin): cards with type/status badges, trip details, active
  passenger count, and actions — delay minutes + Apply delay, replacement bus
  select + Assign bus, Resolve (prompt), Cancel trip (prompt). "Show resolved
  too" includes history with the previous → replacement bus.
- Boarding console: "Report an incident" form for the selected trip (type,
  description, minutes when delay).
- Admin sidebar: **Incidents** item.

### Verification (live)

- Staff report delay `201`; admin bell notification "Delay reported on JS-01…".
- Duplicate open incident `409`.
- Apply 45-minute delay: departure 09:00 → 09:45, scheduled trip becomes
  `Delayed`, passenger notification, audit.
- Breakdown on a trip with 2 seats booked: 1-seat bus rejected `409` with a
  readable message; 32-seat bus assigned, trip bus changed, both bookings intact,
  passenger notified.
- Cancel from incident: both bookings `Cancelled`/`Refunded`, trip `Cancelled`,
  passengers notified.
- Resolve with a note; passenger report `403`; `dotnet build` and
  `npm run build` pass.
- UI: both admin actions verified in the browser, staff report form verified,
  resolve prompt verified.

### Screenshots

- `docs/screenshots/35-incidents.png` — open incident queue.
- `docs/screenshots/36-incidents-resolved.png` — history with resolution notes.
- `docs/screenshots/37-staff-incident-form.png` — staff report form.

### Test data

- Trips C and D on JS-01 (Dec 7–8) were created and booked; C got a delay
  incident, D a breakdown. Earlier test trips `TRIP_A` / `TRIP_B` (Dec 7) were
  used for the delay and replacement tests, and `TRIP_B` was cancelled during the
  incident-cancel test. All remain as demo/QA rows.

## Module 4 — Operational reports

The final Slice 3 feature, started after incidents were pushed.

### API (`/api/reports`, Admin only)

- `GET /summary?from=&to=` — trips, cancelled/completed, capacity, seats sold,
  occupancy, bookings, boarded, cancelled, no-shows, offline tickets, incidents,
  gross fares, refunds, net fares, offline revenue.
- `GET /routes?from=&to=` — trips, capacity, seats, occupancy, gross, refunds,
  net per route.
- `GET /vendors?from=&to=` — vendor-operated trips with fares, refunds, net,
  monthly subscription and subscription status (fare attribution).
- `GET /trips?from=&to=` — per-trip detail for the trip table and CSV.
- Period is the trip departure day; defaults to the current month; capped at 366
  days; reversed or oversized ranges return `400`.

### Web

- `/reports` (Admin): from/to date inputs, eight summary cards, by-route table,
  vendor fare attribution table, per-trip table and **Export CSV** (client-side
  download of the trip table).
- Admin sidebar: **Reports** item.

### Verification (live)

- December: 10 trips, 4 cancelled, capacity 156, 3 seats sold, 1.9% occupancy,
  Rs 960 gross, Rs 600 refunds, Rs 360 net, 8 incidents.
- Vendor row: Indus Transport Services, 3 trips, Rs 360 gross, Rs 120 net,
  subscription Rs 0.00 Pending.
- 10 trip rows; empty range shows zeroed cards and empty tables; CSV export
  clicks without an error; reversed range `400`; > 366-day range `400`; passenger
  `403`; anonymous `401`.
- `dotnet build` and `npm run build` pass.

### Screenshot

- `docs/screenshots/38-reports.png`

## Module 5 — Documents batch (Step 3, Step 4, Step 6)

The owner asked to continue with the documents batch.

### Step 3 — use case descriptions

- `docs/UPMS_Step_3_Use_Case_Descriptions_v1.0.docx` — 10 pages, generated with
  python-docx 1.2.0 and checked by exporting to PDF with Word 16 and rendering the
  pages.
- Contents:
  - cover + document control table;
  - purpose and scope;
  - actor table (Passenger, Driver/Boarding Staff, Vendor, Administrator);
  - index of all 18 use cases from `diagrams/UPMS_UseCase_Diagram.json`, with the
    «include» / «extend» relationships;
  - one structured description per use case (actor, goal, trigger, preconditions,
    numbered main flow, alternate/exception flows, postcondition, related
    requirements);
  - the 16 business rules applied;
  - a traceability table (use case → FR IDs → BR IDs);
  - implementation notes that record the deliberate gaps (vendor bus editing,
    vendor-side incident reporting).
- Verification: 18 use case tables, 24 tables total, headings for sections 1–7;
  Word export 10 pages with working footer page numbers, rows that do not split
  across pages and headings kept with their table.

### Step 4 — relational schema

- `docs/UPMS_Step_4_Relational_Schema_v1.0.docx` — 8 pages. The table definitions
  are **parsed from `Migrations/AppDbContextModelSnapshot.cs`**, so columns,
  types, nullability, keys, indexes and foreign keys match the running database.
- Contents: conventions; overview of the 16 application tables; one section per
  table with column/type/null/key/notes plus its indexes and foreign keys;
  relationship list (child FK → parent, nullability, delete behaviour); enum
  values; the seven Identity tables; migration history; ERD traceability; notes
  and follow-ups.
- Parser notes: EF writes relationship and navigation configuration in separate
  `modelBuilder.Entity(...)` blocks, so blocks are grouped by entity before
  parsing; `AspNetUsers` is excluded from the application tables and listed with
  Identity.
- Verification: 16 application tables and 7 Identity tables; foreign-key counts
  match the model (Bookings 2, Incidents 3, Payments 1, Refunds 2, Trips 2,
  RouteStops 2, VendorSettlements 1, …); Word export 8 pages.

### Step 6 — architecture and UI/UX wireframes

- `diagrams/architecture/UPMS_Architecture.html` + `.png` — architecture board
  (client, API, data, external touchpoints) rendered at 2x with headless Chrome.
- `diagrams/wireframes/UPMS_Wireframes.html` + `.png` — eight screens in the
  shipped palette rendered at 1.5x: sign in, book a trip, my bookings + receipt,
  admin dashboard, boarding console, incidents queue, reports, vendor portal.
- `docs/UPMS_Step_6_Architecture_and_Wireframes_v1.0.docx` — 6 pages: purpose,
  architecture figure, components, deployment view, security model, main flows,
  UI/UX figure, design tokens, screen inventory, wireframe notes, SRS
  traceability and known gaps. Both figures are embedded.
- Verification: Word export 6 pages; figures render at readable resolution;
  footer page numbers work.

### Step 1 — project proposal

- `docs/UPMS_Step_1_Project_Proposal_v1.0.docx` — 4 pages: introduction, problem
  statement, aim and six objectives, in/out scope, proposed system by role,
  technology stack, development approach, stakeholders, 16-week timeline,
  deliverables, risks and mitigation, expected outcome.

### Step 8 — test plan and results

- `docs/UPMS_Step_8_Test_Plan_v1.0.docx` — 4 pages: approach and levels,
  environment and data, 14 detailed test cases (registration, roles, last-seat
  race, cash expiry, boarding window, offline ticket, cancellation/refund, trip
  cancellation cascade, staff lifecycle, delay, breakdown/replacement, cancel
  from incident, reports/CSV, audit), FR-01…FR-32 coverage with colour-coded
  status, NFR-01…NFR-10 checks, known gaps, exit criteria and result.
- Statuses are recorded honestly: 26 requirements passed, FR-18/21/27 partial
  with the missing part named, NFR privacy/performance partial, availability not
  tested, backup not implemented, payment safety simulated.

## Module 7 — SRS v1.2 implementation alignment

The owner asked to update the SRS so it matches the final built project.

- Created `docs/UPMS_Step_2_SRS_v1.2.docx` from v1.1 (content preserved) with:
  - cover and document-control version 1.2, date 01 December 2026;
  - approval paragraph updated to v1.2;
  - FR-33 to FR-37 added to the requirements table (staff accounts, notification
    centre, audit view, incident queue, reports and CSV export);
  - nine decision rows added to the decision log, including the deferred items
    (vendor reporting, route suitability, TripVehicleAssignment, real gateway,
    outbound notifications) and the accepted deviation on replacement history;
  - a new section 14 "Implementation Alignment (v1.2)": delivered modules,
    the added requirements, a 37-row requirement status table, deviations,
    verification evidence and a revision history (1.0, 1.1, 1.2).
- Verification: Word export 11 pages; cover, decision log and section 14 render
  correctly; 1.0 and 1.1 remain in docs/ as history.

## State

- Staff module: committed as `ff90a55`, record commit `711ee9e`, pushed.
- Notifications + audit module: committed as `e85d1a6`, record `48b50f2`, pushed.
- Incidents module: committed as `6ecb994`, record `e8d3e68`, pushed.
- Reports module: committed as `cc120db`, record `8304249`, pushed.
- Documents batch (Step 3, 4, 6, 1, test plan): committed as `4dd4c0e` and
  pushed after owner approval (merged with the remote `Sahal/branch` PR first).
- SRS v1.2: committed as `8852712` and pushed after owner approval.
- Pulled `origin/main` to `e53da68`: the accidental `UPMS` gitlink was removed
  upstream and `upms-architecture.html` (archify board) was added at the repo
  root.
- Screenshots stay local (gitignored) as usual.
- The 12 MB raw session export in `AI_docs/sessions/` is still untracked and
  still waiting for an owner decision.
- The diagram PNGs moved into `image/` subfolders (not by the agent) are still
  uncommitted; the owner has not said whether to keep the move.

## Next

- Commit SRS v1.2 after approval.
- Then SRS v1.2 gaps: trip/staff assignment UI, vendor bus maintenance, admin
  settlement screen, payments/refunds list, audit coverage for catalog CRUD.

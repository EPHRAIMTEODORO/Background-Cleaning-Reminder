# Cleaning Assignment App

A small full-stack Next.js application for monthly cleaning assignments. The app uses the App Router, TypeScript, Tailwind CSS, a route handler for backend email sending, and Resend for emails.

## Install Dependencies

```bash
npm install
```

## Configure Email

Create `.env.local` in the project root:

```bash
RESEND_API_KEY=your_resend_api_key
EMAIL_FROM=cleaning@yourdomain.com
CRON_SECRET=use_a_random_secret_for_vercel_cron
```

Room names, people, and assignments are intentionally not stored in environment variables.

## Run Locally

```bash
npm run dev
```

Open the local Next.js URL shown in the terminal.

## Edit Room Members

Room members are configured in:

```text
src/config/rooms.ts
```

Each room has two people by default, and both people share the room's monthly cleaning assignment.

## Edit Cleaning Assignments

Cleaning assignments are configured in:

```text
src/config/assignments.ts
```

## Monthly Rotation

The rotation starts from `src/config/rotation.ts`.

By default, January 2026 is rotation index `0`:

```text
Room A -> Kitchen
Room B -> Bathroom
Room C -> Common Area
```

For each later month, the app calculates a month offset from the configured start month and year. Each room receives:

```text
assignmentIndex = (roomIndex + monthOffset) % assignmentCount
```

Because the month offset includes the year, December to January continues correctly.

## Strategy Pattern

The strategy pattern is implemented in:

```text
src/strategies/AssignmentStrategy.ts
src/strategies/RoundRobinAssignmentStrategy.ts
```

`AssignmentService` coordinates assignment generation and depends on the `AssignmentStrategy` interface. The UI asks `AssignmentService` for assignments and does not contain rotation calculations.

## Email Sending

Email sending is handled server-side only:

```text
src/app/api/send-emails/route.ts
src/app/api/cron/send-emails/route.ts
src/services/EmailService.ts
src/services/AssignmentEmailService.ts
```

The browser calls the route handler with the selected month and year. The server recalculates assignments, sends each person an individual email through Resend, logs failures server-side, and returns only a simple success/failure count to the UI.

## Manual Email Sending

Manual sending is available from the app with the **Send Assignment Emails** button. It sends emails for the month currently selected in the UI.

## Vercel Cron Email Sending

The app also includes a Vercel Cron configuration:

```text
vercel.json
```

By default, Vercel calls this endpoint once per day at `09:00 UTC`:

```text
/api/cron/send-emails
```

That scheduled route sends emails for the current month. Because there is no database, it does not remember previous sends and will send again every time the cron runs.

Set `CRON_SECRET` in Vercel Project Settings along with `RESEND_API_KEY` and `EMAIL_FROM`. The cron endpoint requires:

```text
Authorization: Bearer your_cron_secret
```

Vercel Cron includes that header automatically when `CRON_SECRET` is configured. To change the daily send time, edit the cron expression in `vercel.json`. Vercel cron schedules use UTC.

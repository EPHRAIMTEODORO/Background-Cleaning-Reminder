import { MonthSelector } from "@/components/MonthSelector";
import { RoomCard } from "@/components/RoomCard";
import { SendEmailButton } from "@/components/SendEmailButton";
import { AssignmentService } from "@/services/AssignmentService";
import {
  formatMonthLabel,
  getCurrentMonthDate,
  getMonthDate
} from "@/services/month";

type SearchParams = Promise<Record<string, string | string[] | undefined>>;

interface HomePageProps {
  searchParams?: SearchParams;
}

function getFirstValue(value: string | string[] | undefined): string | undefined {
  return Array.isArray(value) ? value[0] : value;
}

function getSelectedDate(searchParams: Record<string, string | string[] | undefined>): Date {
  const currentMonth = getCurrentMonthDate();
  const year = Number(getFirstValue(searchParams.year));
  const month = Number(getFirstValue(searchParams.month));

  if (
    Number.isInteger(year) &&
    Number.isInteger(month) &&
    month >= 1 &&
    month <= 12
  ) {
    return getMonthDate(year, month);
  }

  return currentMonth;
}

export default async function HomePage({ searchParams }: HomePageProps) {
  const resolvedSearchParams = searchParams ? await searchParams : {};
  const selectedDate = getSelectedDate(resolvedSearchParams);
  const monthLabel = formatMonthLabel(selectedDate);
  const roomAssignments = new AssignmentService().getAssignments(selectedDate);
  const recipientCount = roomAssignments.reduce(
    (total, roomAssignment) => total + roomAssignment.room.people.length,
    0
  );

  return (
    <main className="min-h-screen px-4 py-8 sm:px-6 lg:px-8">
      <div className="mx-auto max-w-4xl space-y-6">
        <header className="space-y-2">
          <h1 className="text-2xl font-semibold text-gray-950">
            Cleaning Assignments
          </h1>
          <p className="text-sm text-gray-600">{monthLabel}</p>
        </header>

        <MonthSelector date={selectedDate} />

        <section className="space-y-3" aria-label="Room assignments">
          <div className="flex items-end justify-between gap-4">
            <div>
              <h2 className="text-sm font-semibold uppercase text-gray-500">
                This month
              </h2>
              <p className="mt-1 text-lg font-semibold text-gray-950">
                Assignments by room
              </p>
            </div>
          </div>

          <div className="grid gap-4 md:grid-cols-3">
            {roomAssignments.map((roomAssignment) => (
              <RoomCard
                key={roomAssignment.room.id}
                roomAssignment={roomAssignment}
              />
            ))}
          </div>
        </section>

        <section className="rounded border border-gray-200 bg-white p-4">
          <SendEmailButton
            month={selectedDate.getMonth() + 1}
            monthLabel={monthLabel}
            recipientCount={recipientCount}
            year={selectedDate.getFullYear()}
          />
        </section>
      </div>
    </main>
  );
}

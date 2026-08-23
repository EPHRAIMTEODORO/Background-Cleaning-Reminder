import Link from "next/link";
import { formatMonthLabel, getAdjacentMonth, getCurrentMonthDate } from "@/services/month";

interface MonthSelectorProps {
  date: Date;
}

function monthHref(date: Date): string {
  return `/?year=${date.getFullYear()}&month=${date.getMonth() + 1}`;
}

export function MonthSelector({ date }: MonthSelectorProps) {
  const previousMonth = getAdjacentMonth(date, -1);
  const nextMonth = getAdjacentMonth(date, 1);
  const currentMonth = getCurrentMonthDate();

  return (
    <div className="flex flex-col gap-3 rounded border border-gray-200 bg-white p-4 sm:flex-row sm:items-center sm:justify-between">
      <Link
        className="inline-flex h-10 items-center justify-center rounded border border-gray-300 px-3 text-sm font-medium text-gray-700 hover:bg-gray-50"
        href={monthHref(previousMonth)}
      >
        &lt; Previous
      </Link>

      <div className="text-center">
        <p className="text-lg font-semibold text-gray-950">
          {formatMonthLabel(date)}
        </p>
      </div>

      <div className="flex flex-col gap-2 sm:flex-row">
        <Link
          className="inline-flex h-10 items-center justify-center rounded border border-gray-300 px-3 text-sm font-medium text-gray-700 hover:bg-gray-50"
          href={monthHref(currentMonth)}
        >
          Current Month
        </Link>
        <Link
          className="inline-flex h-10 items-center justify-center rounded border border-gray-300 px-3 text-sm font-medium text-gray-700 hover:bg-gray-50"
          href={monthHref(nextMonth)}
        >
          Next &gt;
        </Link>
      </div>
    </div>
  );
}

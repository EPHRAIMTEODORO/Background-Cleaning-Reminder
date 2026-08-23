export function getMonthDate(year: number, month: number): Date {
  return new Date(year, month - 1, 1);
}

export function getCurrentMonthDate(): Date {
  const now = new Date();
  return getMonthDate(now.getFullYear(), now.getMonth() + 1);
}

export function getAdjacentMonth(date: Date, offset: number): Date {
  return getMonthDate(date.getFullYear(), date.getMonth() + 1 + offset);
}

export function formatMonthLabel(date: Date): string {
  return new Intl.DateTimeFormat("en-US", {
    month: "long",
    year: "numeric"
  }).format(date);
}

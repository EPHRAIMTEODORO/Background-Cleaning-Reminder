import { NextResponse } from "next/server";
import { AssignmentEmailService } from "@/services/AssignmentEmailService";
import { getMonthDate } from "@/services/month";

export async function POST(request: Request) {
  const body = (await request.json().catch(() => null)) as
    | { year?: unknown; month?: unknown }
    | null;

  if (
    !body ||
    typeof body.year !== "number" ||
    typeof body.month !== "number" ||
    !Number.isInteger(body.year) ||
    !Number.isInteger(body.month) ||
    body.month < 1 ||
    body.month > 12
  ) {
    return NextResponse.json(
      { error: "Provide a valid year and month." },
      { status: 400 }
    );
  }

  try {
    const date = getMonthDate(body.year, body.month);
    const result = await new AssignmentEmailService().sendForDate(date);

    return NextResponse.json(result);
  } catch (error) {
    console.error("Unable to send cleaning assignment emails.", error);

    return NextResponse.json(
      { error: "Unable to send assignment emails." },
      { status: 500 }
    );
  }
}

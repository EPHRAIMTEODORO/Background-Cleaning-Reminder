import { NextResponse } from "next/server";
import { AssignmentEmailService } from "@/services/AssignmentEmailService";
import { getCurrentMonthDate } from "@/services/month";

export async function GET(request: Request) {
  const cronSecret = process.env.CRON_SECRET;
  const authorization = request.headers.get("authorization");

  if (!cronSecret || authorization !== `Bearer ${cronSecret}`) {
    return NextResponse.json({ error: "Unauthorized." }, { status: 401 });
  }

  try {
    const result = await new AssignmentEmailService().sendForDate(
      getCurrentMonthDate()
    );

    return NextResponse.json({
      ...result,
      triggeredBy: "vercel-cron"
    });
  } catch (error) {
    console.error("Unable to send scheduled cleaning assignment emails.", error);

    return NextResponse.json(
      { error: "Unable to send scheduled assignment emails." },
      { status: 500 }
    );
  }
}

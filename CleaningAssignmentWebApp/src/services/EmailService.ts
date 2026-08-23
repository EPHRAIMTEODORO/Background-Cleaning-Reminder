import "server-only";

import { Resend } from "resend";
import type { EmailSendResult, RoomAssignment } from "@/types";

export class EmailService {
  private readonly resend: Resend;
  private readonly from: string;

  constructor() {
    const apiKey = process.env.RESEND_API_KEY;
    const from = process.env.EMAIL_FROM;

    if (!apiKey || !from) {
      throw new Error("Missing RESEND_API_KEY or EMAIL_FROM.");
    }

    this.resend = new Resend(apiKey);
    this.from = from;
  }

  async sendAssignmentEmails(
    roomAssignments: RoomAssignment[],
    monthLabel: string
  ): Promise<EmailSendResult> {
    const results = await Promise.allSettled(
      roomAssignments.flatMap(({ room, assignment }) =>
        room.people.map((person) => {
          const roommates = room.people
            .filter((roommate) => roommate.email !== person.email)
            .map((roommate) => roommate.name);

          return this.sendOneEmail({
            to: person.email,
            subject: `Cleaning Assignment - ${monthLabel}`,
            text: this.buildEmailText({
              personName: person.name,
              roomName: room.name,
              assignmentName: assignment.name,
              assignmentDescription: assignment.description,
              roommateNames: roommates
            })
          });
        })
      )
    );

    results.forEach((result) => {
      if (result.status === "rejected") {
        console.error("Failed to send cleaning assignment email.", result.reason);
      }
    });

    return {
      successful: results.filter((result) => result.status === "fulfilled").length,
      failed: results.filter((result) => result.status === "rejected").length
    };
  }

  private async sendOneEmail({
    to,
    subject,
    text
  }: {
    to: string;
    subject: string;
    text: string;
  }) {
    const response = await this.resend.emails.send({
      from: this.from,
      to,
      subject,
      text
    });

    if (response.error) {
      throw new Error(response.error.message);
    }

    return response.data;
  }

  private buildEmailText({
    personName,
    roomName,
    assignmentName,
    assignmentDescription,
    roommateNames
  }: {
    personName: string;
    roomName: string;
    assignmentName: string;
    assignmentDescription: string;
    roommateNames: string[];
  }): string {
    const roommateLine =
      roommateNames.length > 0
        ? `Your roommate ${roommateNames.join(", ")} has the same cleaning assignment.`
        : "Your room has this cleaning assignment.";

    return `Hello ${personName},

Your cleaning assignment is:

Room: ${roomName}
Assignment: ${assignmentName}

Cleaning instructions:

${assignmentDescription}

${roommateLine}

Thank you!`;
  }
}

import "server-only";

import { AssignmentService } from "@/services/AssignmentService";
import { EmailService } from "@/services/EmailService";
import { formatMonthLabel } from "@/services/month";
import type { EmailSendResult } from "@/types";

export class AssignmentEmailService {
  async sendForDate(date: Date): Promise<EmailSendResult> {
    const roomAssignments = new AssignmentService().getAssignments(date);

    return new EmailService().sendAssignmentEmails(
      roomAssignments,
      formatMonthLabel(date)
    );
  }
}

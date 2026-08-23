"use client";

import { useState } from "react";

interface SendEmailButtonProps {
  year: number;
  month: number;
  monthLabel: string;
  recipientCount: number;
}

interface SendEmailResponse {
  successful?: number;
  failed?: number;
  error?: string;
}

export function SendEmailButton({
  year,
  month,
  monthLabel,
  recipientCount
}: SendEmailButtonProps) {
  const [isSending, setIsSending] = useState(false);
  const [message, setMessage] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  async function handleSendEmails() {
    const shouldSend = window.confirm(
      `Send cleaning assignment emails for ${monthLabel} to all ${recipientCount} people?`
    );

    if (!shouldSend) {
      return;
    }

    setIsSending(true);
    setMessage(null);
    setError(null);

    try {
      const response = await fetch("/api/send-emails", {
        method: "POST",
        headers: {
          "Content-Type": "application/json"
        },
        body: JSON.stringify({ year, month })
      });
      const data = (await response.json()) as SendEmailResponse;

      if (!response.ok) {
        throw new Error(data.error ?? "Unable to send assignment emails.");
      }

      const successful = data.successful ?? 0;
      const failed = data.failed ?? 0;
      const successText =
        failed === 0
          ? `Emails sent successfully to ${successful} people.`
          : `${successful} emails sent successfully. ${failed} email${failed === 1 ? "" : "s"} failed.`;

      setMessage(successText);
    } catch (caughtError) {
      setError(
        caughtError instanceof Error
          ? caughtError.message
          : "Unable to send assignment emails."
      );
    } finally {
      setIsSending(false);
    }
  }

  return (
    <div className="space-y-3">
      <button
        className="inline-flex h-10 items-center justify-center rounded bg-teal-700 px-4 text-sm font-medium text-white hover:bg-teal-800 disabled:cursor-not-allowed disabled:bg-gray-400"
        disabled={isSending}
        onClick={handleSendEmails}
        type="button"
      >
        {isSending ? "Sending..." : "Send Assignment Emails"}
      </button>

      {message ? <p className="text-sm text-teal-700">{message}</p> : null}
      {error ? <p className="text-sm text-red-700">{error}</p> : null}
    </div>
  );
}

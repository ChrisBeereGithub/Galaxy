/**
 * Development-only POST /v1/fulfilment/email request. A successful response is
 * 204 with no body; SMTP acceptance does not guarantee delivery. A failed or
 * interrupted request may still have sent the message, so check before retrying.
 */
export type SendEmailRequest = {
  customerId: string;
  subject: string;
  body: string;
};

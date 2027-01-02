export type CustomerResponse = {
  customerId: string;
  email: string;
  fullName: string | null;
  phoneNumber: string | null;
  isGuest: boolean;
  createdAt: string;
  updatedAt: string;
};

/**
 * POST and PUT request: email is required. fullName and phoneNumber may be
 * omitted or null; on PUT, omitting them clears their existing values.
 * isGuest defaults to true, including on PUT. The server generates customerId
 * and createdAt on creation and sets updatedAt on creation and updates.
 */
export type CustomerRequest = {
  email: string;
  fullName?: string | null;
  phoneNumber?: string | null;
  isGuest?: boolean;
};

/** Email is matched exactly, ignoring case and surrounding spaces. */
export type CustomerFilter = {
  email?: string | null;
  isGuest?: boolean | null;
};

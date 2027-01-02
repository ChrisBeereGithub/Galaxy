import type { CustomerFilter, CustomerRequest, CustomerResponse } from '@/domain-models/fulfilment/customer.types';
import type { SendEmailRequest } from '@/domain-models/fulfilment/email.types';
import type { PagedResult } from '@/shared/paged-result.types';

type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Assert<T extends true> = T;

export type FulfilmentContractShapeChecks = [
  Assert<Equal<CustomerRequest, { email: string; fullName?: string | null; phoneNumber?: string | null; isGuest?: boolean }>>,
  Assert<Equal<CustomerResponse, { customerId: string; email: string; fullName: string | null; phoneNumber: string | null; isGuest: boolean; createdAt: string; updatedAt: string }>>,
  Assert<Equal<CustomerFilter, { email?: string | null; isGuest?: boolean | null }>>,
  Assert<Equal<SendEmailRequest, { customerId: string; subject: string; body: string }>>,
];

const customer: CustomerRequest = { email: 'customer@example.com' };
const customerWithNulls: CustomerRequest = { email: 'customer@example.com', fullName: null, phoneNumber: null, isGuest: false };
const customerFilter: CustomerFilter = { email: null, isGuest: true };
const customerPage: PagedResult<CustomerResponse> = { items: [], page: 1, pageSize: 10, totalCount: 0 };
const sendEmail: SendEmailRequest = { customerId: 'id', subject: 'Subject', body: '' };

// @ts-expect-error Email is required.
const invalidCustomer: CustomerRequest = { fullName: 'Customer' };
// @ts-expect-error Server-managed fields cannot be supplied in a request.
const invalidCustomerUpdatedAt: CustomerRequest = { email: 'customer@example.com', updatedAt: null };
// @ts-expect-error Nullable response fields may not be omitted.
const invalidResponse: CustomerResponse = { customerId: 'id', email: 'customer@example.com', isGuest: true, createdAt: '2026-01-01', updatedAt: '2026-01-01' };
// @ts-expect-error Guest status is boolean.
const invalidFilter: CustomerFilter = { isGuest: 'true' };
// @ts-expect-error The email body is required, even when empty.
const invalidEmail: SendEmailRequest = { customerId: 'id', subject: 'Subject' };

export { customer, customerWithNulls, customerFilter, customerPage, sendEmail, invalidCustomer, invalidCustomerUpdatedAt, invalidResponse, invalidFilter, invalidEmail };

import { CurrencyCode } from './payment.model';

export interface CreatePaymentRequest {
  amount: number;
  currency: CurrencyCode;
  clientRequestId: string;
}

export interface UpdatePaymentRequest {
  id: string;
  amount: number;
  currency: CurrencyCode;
}

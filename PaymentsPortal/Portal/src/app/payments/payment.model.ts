export type CurrencyCode = 'USD' | 'EUR' | 'INR' | 'GBP';
export type PaymentId = string;

export interface Payment {
  id: PaymentId;
  amount: number;
  currency: CurrencyCode;
  reference: string;
  createdAt: string;
  clientRequestId: string;
}

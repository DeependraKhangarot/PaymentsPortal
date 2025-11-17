import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, map, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

import { apiBaseUrl } from '../config';
import { CreatePaymentRequest, UpdatePaymentRequest } from './payment-request.model';
import { Payment, PaymentId } from './payment.model';

@Injectable({ providedIn: 'root' })
export class PaymentService {
  private readonly baseUrl = `${apiBaseUrl}/payments`;

  constructor(private readonly http: HttpClient) {}

  list(): Observable<Payment[]> {
    return this.http.get<Payment[]>(this.baseUrl).pipe(
      map((payments) => payments.map((payment) => this.normalizePayment(payment))),
      catchError((error) => this.handleError(error))
    );
  }

  fetch(id: PaymentId): Observable<Payment> {
    const target = String(id);
    return this.http.get<Payment>(`${this.baseUrl}/${target}`).pipe(
      map((payment) => this.normalizePayment(payment)),
      catchError(() =>
        this.list().pipe(
          map((payments) => {
            const payment = payments.find((p) => String(p.id) === target);
            if (!payment) {
              throw new Error('Payment not found');
            }
            return payment;
          })
        )
      ),
      catchError((error) => this.handleError(error))
    );
  }

  create(request: CreatePaymentRequest): Observable<Payment> {
    return this.http
      .post<Payment>(this.baseUrl, request)
      .pipe(catchError((error) => this.handleError(error)));
  }

  update(id: PaymentId, request: UpdatePaymentRequest): Observable<Payment> {
    return this.http
      .put<Payment>(`${this.baseUrl}/${id}`, request)
      .pipe(catchError((error) => this.handleError(error)));
  }

  remove(id: PaymentId): Observable<void> {
    return this.http
      .delete<void>(`${this.baseUrl}/${id}`)
      .pipe(catchError((error) => this.handleError(error)));
  }

  private handleError(error: HttpErrorResponse) {
    const message =
      typeof error.error === 'string'
        ? error.error
        : error.error?.message || error.message || 'An unexpected error occurred';
    return throwError(() => new Error(message));
  }

  private normalizePayment(raw: Payment): Payment {
    const idCandidate =
      (raw as any).id ??
      (raw as any).paymentId ??
      (raw as any).paymentID ??
      (raw as any).Id ??
      (raw as any).ID ??
      (raw as any).reference;
    const id = idCandidate != null && idCandidate !== '' ? String(idCandidate) : '';
    return {
      id,
      amount: Number(raw.amount),
      currency: raw.currency,
      reference: (raw as any).reference ?? '',
      createdAt: (raw as any).createdAt ?? (raw as any).created_at ?? '',
      clientRequestId: (raw as any).clientRequestId ?? (raw as any).client_request_id ?? ''
    };
  }
}

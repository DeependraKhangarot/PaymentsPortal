import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';

import { PaymentService } from './payment.service';
import { CurrencyCode, Payment } from './payment.model';

@Component({
  selector: 'app-payment-form',
  templateUrl: './payment-form.component.html',
  styleUrl: './payment-form.component.css',
  standalone: false
})
export class PaymentFormComponent implements OnInit, OnDestroy {
  form!: FormGroup;
  isEdit = false;
  payment?: Payment;
  loading = false;
  saving = false;
  deleting = false;
  statusMessage = '';

  readonly currencies: CurrencyCode[] = ['USD', 'EUR', 'INR', 'GBP'];
  private subscription?: Subscription;
  readonly clientRequestId = this.generateClientRequestId();

  constructor(
    private readonly fb: FormBuilder,
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly paymentService: PaymentService
  ) {}

  ngOnInit(): void {
    this.form = this.buildForm();

    this.subscription = this.route.paramMap.subscribe((params) => {
      const id = params.get('id');
      this.isEdit = !!id;
      const statePayment = history.state?.payment as Payment | undefined;
      if (statePayment) {
        this.applyPayment(statePayment);
      }
      if (id && (!statePayment || String(statePayment.id) !== String(id))) {
        this.loadPayment(id);
      }
    });
  }

  ngOnDestroy(): void {
    this.subscription?.unsubscribe();
  }

  get amountControl() {
    return this.form.get('amount');
  }

  get currencyControl() {
    return this.form.get('currency');
  }

  loadPayment(id: string): void {
    this.loading = true;
    this.paymentService.fetch(id).subscribe({
      next: (payment) => {
        this.applyPayment(payment);
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.statusMessage = 'Unable to load payment.';
      }
    });
  }

  submit(): void {
    if (this.form.invalid || this.saving) {
      this.form.markAllAsTouched();
      return;
    }

    const amount = Number(this.amountControl?.value);
    const currency = this.currencyControl?.value as CurrencyCode;
    this.saving = true;
    this.statusMessage = '';

    if (this.isEdit && this.payment) {
      const identifier = this.payment.id || this.payment.reference;
      this.paymentService
        .update(identifier, { id: identifier, amount, currency })
        .subscribe({
          next: (updated) => {
            this.payment = updated;
            this.saving = false;
            this.statusMessage = 'Payment updated successfully.';
          },
          error: (error) => {
            this.saving = false;
            this.statusMessage = error.message || 'Failed to update payment.';
          }
        });
      return;
    }

    this.paymentService
      .create({
        amount,
        currency,
        clientRequestId: this.clientRequestId
      })
      .subscribe({
        next: () => {
          this.saving = false;
          this.statusMessage = 'Payment created successfully.';
          this.router.navigate(['/payments']);
        },
        error: (error) => {
          this.saving = false;
          this.statusMessage = error.message || 'Failed to create payment.';
        }
      });
  }

  delete(): void {
    if (!this.payment) {
      return;
    }
    const confirmed = confirm(`Delete payment ${this.payment.reference}?`);
    if (!confirmed) {
      return;
    }
    this.deleting = true;
    const identifier = this.payment.id || this.payment.reference;
    this.paymentService.remove(identifier).subscribe({
      next: () => {
        this.deleting = false;
        this.router.navigate(['/payments']);
      },
      error: (error) => {
        this.deleting = false;
        this.statusMessage = error.message || 'Failed to delete payment.';
      }
    });
  }

  private buildForm(): FormGroup {
    return this.fb.group({
      amount: [null, [Validators.required, Validators.min(0.01)]],
      currency: [this.currencies[0], Validators.required]
    });
  }

  private generateClientRequestId(): string {
    return crypto.randomUUID();
  }

  private applyPayment(payment: Payment): void {
    this.payment = payment;
    this.form.patchValue({
      amount: payment.amount,
      currency: payment.currency
    });
  }
}

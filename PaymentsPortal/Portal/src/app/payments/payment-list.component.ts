import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';

import { Payment } from './payment.model';
import { PaymentService } from './payment.service';

@Component({
  selector: 'app-payment-list',
  templateUrl: './payment-list.component.html',
  styleUrl: './payment-list.component.css',
  standalone: false
})
export class PaymentListComponent implements OnInit {
  payments: Payment[] = [];
  loading = false;

  constructor(private readonly paymentService: PaymentService, private readonly router: Router) {}

  ngOnInit(): void {
    this.loadPayments();
  }

  loadPayments(): void {
    this.loading = true;
    this.paymentService.list().subscribe({
      next: (payments) => {
        this.payments = payments;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
      }
    });
  }

  goToCreate(): void {
    this.router.navigate(['/payments/new']);
  }

  editPayment(payment: Payment): void {
    const identifier = payment.id || payment.reference;
    this.router.navigate(['/payments', identifier], { state: { payment } });
  }

  deletePayment(payment: Payment): void {
    const confirmed = confirm(`Delete payment ${payment.reference}?`);
    if (!confirmed) {
      return;
    }
    const identifier = payment.id || payment.reference;
    this.paymentService.remove(identifier).subscribe({
      next: () => this.loadPayments(),
      error: () => {}
    });
  }
}

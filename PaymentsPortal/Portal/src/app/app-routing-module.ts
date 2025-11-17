import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AuthGuard } from './auth.guard';
import { PaymentFormComponent } from './payments/payment-form.component';
import { PaymentListComponent } from './payments/payment-list.component';

const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'payments' },
  {
    path: 'payments',
    canActivate: [AuthGuard],
    children: [
      { path: '', pathMatch: 'full', component: PaymentListComponent },
      { path: 'new', component: PaymentFormComponent },
      { path: ':id', component: PaymentFormComponent }
    ]
  },
  { path: '**', redirectTo: 'payments' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}

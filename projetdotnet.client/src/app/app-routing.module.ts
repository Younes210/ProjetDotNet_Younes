// src/app/app-routing.module.ts

import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { HomeComponent } from './pages/home/home.component';
import { LoginComponent } from './pages/login/login.component';
import { RegisterComponent } from './pages/register/register.component';
import { EventDetailComponent } from './pages/event-detail/event-detail.component';
import { AdminComponent } from './pages/admin/admin.component';
import { AuthGuard } from './guards/auth.guard';
import { AdminGuard } from './guards/admin.guard';
import { PaymentComponent } from './pages/payment/payment.component';
import { MyReservationsComponent } from './pages/my-reservations/my-reservations.component';
import { TicketComponent } from './pages/ticket/ticket.component';
import { DashboardComponent } from './pages/dashboard/dashboard.component';


const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'payment/:reservationId', component: PaymentComponent },
  { path: 'ticket/:reservationId', component: TicketComponent }, 
  { path: 'events/:id', component: EventDetailComponent },
  { path: 'my-reservations', component: MyReservationsComponent },


  {
    path: 'dashboard',
    component: DashboardComponent,
    canActivate: [AuthGuard]  // Optionnel : protéger la route
  },

  {
    path: 'admin',
    component: AdminComponent,
    canActivate: [AuthGuard, AdminGuard]
  },

  { path: '**', redirectTo: '' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }

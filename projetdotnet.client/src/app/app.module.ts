import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { JwtInterceptor } from './interceptors/jwt.interceptor';


import { AppComponent } from './app.component';
import { AppRoutingModule } from './app-routing.module';

import { HomeComponent } from './pages/home/home.component';
import { EventDetailComponent } from './pages/event-detail/event-detail.component';
import { LoginComponent } from './pages/login/login.component';
import { RegisterComponent } from './pages/register/register.component';
// + les autres composants (seat-map, etc.)
import { SeatMapComponent } from './shared/seat-map/seat-map.component';
import { AuthInterceptor } from './guards/auth.interceptor';
import { AdminComponent } from './pages/admin/admin.component';
import { PaymentComponent } from './pages/payment/payment.component';
import { MyReservationsComponent } from './pages/my-reservations/my-reservations.component';
import { TicketComponent } from './pages/ticket/ticket.component';
import { DashboardComponent } from './pages/dashboard/dashboard.component';
import { TicketScannerComponent } from './pages/ticketScanner/ticket-scanner.component';
import { EventsManagementComponent } from './pages/eventManagement/events-management.component';
import { ZonesManagementComponent } from './pages/zones-management/zones-management.component';



@NgModule({
  declarations: [
    AppComponent,
    HomeComponent,
    EventDetailComponent,
    LoginComponent,
    RegisterComponent,
    SeatMapComponent,
    AdminComponent,
    PaymentComponent,
    MyReservationsComponent,
    TicketComponent,
    DashboardComponent,
    TicketScannerComponent,
    EventsManagementComponent,
    ZonesManagementComponent,
    // ajoute ici d'autres composants si tu en as (Profile, Admin, Checkout...)
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    HttpClientModule,
    FormsModule
  ],
  providers: [
    {
      provide: HTTP_INTERCEPTORS,
      useClass: JwtInterceptor,
      multi: true
    }
  ],

  bootstrap: [AppComponent]
})
export class AppModule { }

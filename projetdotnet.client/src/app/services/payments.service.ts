import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class PaymentsService {
  private baseUrl = 'http://localhost:5295/api/payments';

  constructor(private http: HttpClient) { }

  processPayment(paymentData: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/process`, paymentData);
  }

  getPaymentByReservation(reservationId: number): Observable<any> {
    return this.http.get(`${this.baseUrl}/reservation/${reservationId}`);
  }
}

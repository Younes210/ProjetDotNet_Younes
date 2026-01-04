import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ReservationsService {
  private baseUrl = 'http://localhost:5295/api/reservations';

  constructor(private http: HttpClient) { }

  createReservation(eventId: number, seatIds: number[]): Observable<any> {
    return this.http.post(this.baseUrl, {
      eventId,
      seatIds
    });
  }

  getMyReservations(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/me`);
  }

  // 🆕 Récupérer une réservation par ID (pour la page de billet)
  getReservationById(reservationId: number): Observable<any> {
    return this.http.get(`${this.baseUrl}/${reservationId}`);
  }

  // 🆕 Annuler une réservation
  cancelReservation(reservationId: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${reservationId}/cancel`);
  }
}

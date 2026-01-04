import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class TicketsService {
  private baseUrl = 'http://localhost:5295/api/tickets';

  constructor(private http: HttpClient) { }

  // Générer un billet pour une réservation
  generateTicket(reservationId: number): Observable<any> {
    return this.http.post(`${this.baseUrl}/generate/${reservationId}`, {});
  }

  // Récupérer un billet par réservation
  getTicketByReservation(reservationId: number): Observable<any> {
    return this.http.get(`${this.baseUrl}/reservation/${reservationId}`);
  }

  // Télécharger le PDF du billet
  downloadTicketPdf(reservationId: number): Observable<Blob> {
    return this.http.get(`${this.baseUrl}/download/${reservationId}`, {
      responseType: 'blob'
    });
  }

  // Récupérer tous mes billets
  getMyTickets(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/my-tickets`);
  }

  // Valider un billet (pour les organisateurs)
  validateTicket(ticketNumber: string): Observable<any> {
    return this.http.post(`${this.baseUrl}/validate/${ticketNumber}`, {});
  }
}

import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {
  private baseUrl = 'http://localhost:5295/api';

  constructor(private http: HttpClient) { }

  // Statistiques globales (Admin)
  getGlobalStats(): Observable<any> {
    return this.http.get(`${this.baseUrl}/dashboard/global-stats`);
  }

  // Statistiques d'un événement
  getEventStats(eventId: number): Observable<any> {
    return this.http.get(`${this.baseUrl}/dashboard/event-stats/${eventId}`);
  }

  // Données graphique réservations
  getReservationsChart(eventId: number, days: number = 7): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/dashboard/reservations-chart/${eventId}?days=${days}`);
  }

  // Liste complète des réservations
  getAllReservations(eventId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/dashboard/all-reservations/${eventId}`);
  }

  // CRUD Événements (Admin)
  getAllEventsWithStats(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/eventsmanagement/all-with-stats`);
  }

  createEvent(eventData: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/eventsmanagement`, eventData);
  }

  updateEvent(eventId: number, eventData: any): Observable<any> {
    return this.http.put(`${this.baseUrl}/eventsmanagement/${eventId}`, eventData);
  }

  deleteEvent(eventId: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/eventsmanagement/${eventId}`);
  }

  // Valider un billet (déjà dans TicketsService mais on peut l'ajouter ici aussi)
  validateTicket(ticketNumber: string): Observable<any> {
    return this.http.post(`${this.baseUrl}/tickets/validate/${ticketNumber}`, {});
  }
  // Récupérer le résumé des zones d'un événement
  getZonesSummary(eventId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/eventsmanagement/${eventId}/zones-summary`);
  }

  // Mettre à jour les zones d'un événement
  updateSeatsZones(eventId: number, data: any): Observable<any> {
    return this.http.put(`${this.baseUrl}/eventsmanagement/${eventId}/update-zones`, data);
  }
}

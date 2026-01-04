import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Seat } from '../models/seat.model';

@Injectable({
  providedIn: 'root'
})
export class SeatsService {

  private baseUrl = "http://localhost:5295/api/seats";

  constructor(private http: HttpClient) { }

  getSeats(eventId: number): Observable<Seat[]> {
    return this.http.get<Seat[]>(`${this.baseUrl}/event/${eventId}`);
  }
}

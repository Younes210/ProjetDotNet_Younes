import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';

export interface SeatsUpdate {
  eventId: number;
  seatIds: number[];
}

@Injectable({
  providedIn: 'root'
})
export class SignalrSeatsService {

  private baseUrl = 'http://localhost:5295/hubs/seats';
  private connection?: signalR.HubConnection;

  // callbacks
  private onUpdateCallback?: (u: SeatsUpdate) => void;
  private onReleasedCallback?: (u: SeatsUpdate) => void;

  constructor() { }

  start(eventId: number, onUpdate: (u: SeatsUpdate) => void) {
    this.onUpdateCallback = onUpdate;

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(`${this.baseUrl}?eventId=${eventId}`, {
        withCredentials: true
      })
      .withAutomaticReconnect()
      .build();

    // 🔔 Écouter les mises à jour de sièges réservés
    this.connection.on('SeatsUpdated', (update: SeatsUpdate) => {
      if (this.onUpdateCallback) {
        this.onUpdateCallback(update);
      }
    });

    // 🆕 Écouter les sièges libérés (expiration ou annulation)
    this.connection.on('SeatsReleased', (update: SeatsUpdate) => {
      console.log('🔓 Sièges libérés:', update.seatIds);
      if (this.onReleasedCallback) {
        this.onReleasedCallback(update);
      }
    });

    this.connection.start()
      .then(() => console.log('✅ SignalR connecté'))
      .catch(err => console.error('❌ SignalR error', err));
  }

  // 🆕 Méthode pour écouter les sièges libérés
  onSeatsReleased(callback: (u: SeatsUpdate) => void) {
    this.onReleasedCallback = callback;
  }

  stop() {
    this.connection?.stop();
  }
}

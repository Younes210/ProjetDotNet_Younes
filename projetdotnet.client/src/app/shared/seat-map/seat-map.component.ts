import { Component, Input, OnDestroy, OnInit } from '@angular/core';
import { SeatsService } from '../../services/seats.service';
import { ReservationsService } from '../../services/reservations.service';
import { Seat } from '../../models/seat.model';
import { AuthService } from '../../services/auth.service';
import { SignalrSeatsService } from '../../services/signalr-seats.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-seat-map',
  templateUrl: './seat-map.component.html',
  styleUrls: ['./seat-map.component.css']
})
export class SeatMapComponent implements OnInit, OnDestroy {

  @Input() eventId!: number;

  // 🆕 ORGANISATION PAR ZONE TARIFAIRE (VIP, Premium, Standard)
  vipSeats: Seat[] = [];
  premiumSeats: Seat[] = [];
  standardSeats: Seat[] = [];

  allSeats: Seat[] = [];
  selected: Seat[] = [];
  loading = true;
  error?: string;

  showDialog = false;
  confirmation: any = null;

  constructor(
    private seatsService: SeatsService,
    private reservationsService: ReservationsService,
    public auth: AuthService,
    private signalrSeats: SignalrSeatsService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loading = true;

    // Charger les sièges
    this.seatsService.getSeats(this.eventId).subscribe({
      next: (seats) => {
        this.allSeats = seats;
        this.splitByZone(seats);
        this.loading = false;
      },
      error: () => {
        this.error = 'Impossible de charger les sièges.';
        this.loading = false;
      }
    });

    // Démarrer SignalR
    this.signalrSeats.start(this.eventId, (update) => {
      if (update.eventId !== this.eventId) return;

      this.allSeats.forEach(s => {
        if (update.seatIds.includes(s.id)) {
          s.status = 'Paye' as any;
        }
      });
      this.splitByZone(this.allSeats);
      this.selected = this.selected.filter(s => !update.seatIds.includes(s.id));
    });
  }

  ngOnDestroy(): void {
    this.signalrSeats.stop();
  }

  // 🆕 ORGANISATION PAR ZONES TARIFAIRES
  private splitByZone(seats: Seat[]) {
    this.vipSeats = seats.filter(s => s.zone === 'VIP');
    this.premiumSeats = seats.filter(s => s.zone === 'Premium');
    this.standardSeats = seats.filter(s => s.zone === 'Standard');
  }

  isBlocked(seat: Seat): boolean {
    return (
      seat.status === 'Temporaire' ||
      seat.status === 'Paye' ||
      seat.status === 1 ||
      seat.status === 2
    );
  }

  toggleSeat(seat: Seat) {
    if (this.isBlocked(seat)) return;

    const index = this.selected.findIndex(s => s.id === seat.id);
    if (index >= 0) {
      this.selected.splice(index, 1);
    } else {
      this.selected.push(seat);
    }
  }

  isSelected(seat: Seat): boolean {
    return this.selected.some(s => s.id === seat.id);
  }

  // 🆕 COULEUR SELON LA ZONE
  getSeatColor(seat: Seat): string {
    if (this.isBlocked(seat)) return '#b00020';
    if (this.isSelected(seat)) return '#0077ff';

    // Couleur selon la zone tarifaire
    return (seat as any).zoneColor || '#444';
  }

  get totalPrice(): number {
    return this.selected.reduce((total, s) => total + (s.price || 0), 0);
  }

  openConfirmDialog() {
    this.error = undefined;

    if (!this.auth.isLoggedIn) {
      this.error = 'Vous devez être connecté pour réserver.';
      return;
    }

    if (this.selected.length === 0) {
      this.error = 'Vous devez sélectionner au moins une place.';
      return;
    }

    this.showDialog = true;
  }

  confirmReservation() {
    const seatIds = this.selected.map(s => s.id);
    this.reservationsService.createReservation(this.eventId, seatIds)
      .subscribe({
        next: (res) => {
          this.router.navigate(['/payment', res.reservationId]);
          this.showDialog = false;
          this.selected = [];
        },
        error: () => {
          this.error = 'Erreur lors de la réservation.';
        }
      });
  }
}

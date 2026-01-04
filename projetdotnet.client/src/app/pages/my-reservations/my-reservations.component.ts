import { Component, OnInit } from '@angular/core';
import { Router, ActivatedRoute } from '@angular/router';
import { ReservationsService } from '../../services/reservations.service';

@Component({
  selector: 'app-my-reservations',
  templateUrl: './my-reservations.component.html',
  styleUrls: ['./my-reservations.component.css']
})
export class MyReservationsComponent implements OnInit {
  reservations: any[] = [];
  loading = true;
  error?: string;

  constructor(
    private reservationsService: ReservationsService,
    private router: Router,
    private route: ActivatedRoute
  ) { }

  ngOnInit(): void {
    this.loadReservations();

    // 🆕 Rechargement automatique quand on revient sur la page
    this.route.paramMap.subscribe(() => {
      this.loadReservations();
    });
  }

  loadReservations(): void {
    this.loading = true;
    this.error = undefined;

    this.reservationsService.getMyReservations().subscribe({
      next: (reservations) => {
        console.log('📋 Réservations chargées:', reservations); // Debug
        this.reservations = reservations;
        this.loading = false;
      },
      error: (err) => {
        console.error('❌ Erreur chargement réservations:', err); // Debug
        this.error = 'Erreur lors du chargement des réservations.';
        this.loading = false;
      }
    });
  }

  viewTicket(reservationId: number): void {
    console.log('🎫 Clic sur Voir mon billet - ID:', reservationId);
    console.log('🚀 Navigation vers /ticket/', reservationId);
    this.router.navigate(['/ticket', reservationId]);
  }

  cancelReservation(reservationId: number): void {
    if (!confirm('Êtes-vous sûr de vouloir annuler cette réservation ?')) {
      return;
    }

    this.reservationsService.cancelReservation(reservationId).subscribe({
      next: () => {
        alert('Réservation annulée avec succès.');
        this.loadReservations(); // Recharger la liste
      },
      error: () => {
        alert('Erreur lors de l\'annulation de la réservation.');
      }
    });
  }

  getStatusClass(status: string): string {
    console.log('🔍 Status reçu:', status); // Debug
    switch (status) {
      case 'Payee': return 'status-paid';
      case 'EnCours': return 'status-pending';
      case 'Annulee': return 'status-cancelled';
      default: return '';
    }
  }

  getStatusText(status: string): string {
    switch (status) {
      case 'Payee': return '✅ Payée';
      case 'EnCours': return '⏳ En cours';
      case 'Annulee': return '❌ Annulée';
      default: return status;
    }
  }

  canCancel(reservation: any): boolean {
    return reservation.status === 'EnCours';
  }

  canViewTicket(reservation: any): boolean {
    return reservation.status === 'Payee';
  }
}

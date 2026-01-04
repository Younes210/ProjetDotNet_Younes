import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { TicketsService } from '../../services/tickets.service';
import { DomSanitizer, SafeUrl } from '@angular/platform-browser';

@Component({
  selector: 'app-ticket',
  templateUrl: './ticket.component.html',
  styleUrls: ['./ticket.component.css']
})
export class TicketComponent implements OnInit {
  reservationId!: number;
  ticket: any = null;
  loading = true;
  error?: string;

  qrCodeImage: SafeUrl | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private ticketsService: TicketsService,
    private sanitizer: DomSanitizer
  ) { }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('reservationId');
    if (!id) {
      this.error = 'Réservation introuvable.';
      this.loading = false;
      return;
    }

    this.reservationId = parseInt(id, 10);
    this.loadTicket();
  }

  loadTicket(): void {
    this.ticketsService.getTicketByReservation(this.reservationId).subscribe({
      next: (ticket: any) => {
        this.ticket = ticket;

        // Convertir le QR code base64 en image affichable
        if (ticket.qrCodeBase64) {
          const imageUrl = `data:image/png;base64,${ticket.qrCodeBase64}`;
          this.qrCodeImage = this.sanitizer.bypassSecurityTrustUrl(imageUrl);
        }

        this.loading = false;
      },
      error: (err: any) => {
        console.error('❌ Erreur chargement billet:', err);

        if (err.status === 404) {
          this.error = 'Billet introuvable. La réservation n\'a peut-être pas été payée.';
        } else {
          this.error = 'Erreur lors du chargement du billet.';
        }

        this.loading = false;
      }
    });
  }

  generateTicket(): void {
    this.ticketsService.generateTicket(this.reservationId).subscribe({
      next: (ticket: any) => {
        this.ticket = ticket;

        if (ticket.qrCodeBase64) {
          const imageUrl = `data:image/png;base64,${ticket.qrCodeBase64}`;
          this.qrCodeImage = this.sanitizer.bypassSecurityTrustUrl(imageUrl);
        }

        this.loading = false;
      },
      error: () => {
        this.error = 'Erreur lors de la génération du billet.';
        this.loading = false;
      }
    });
  }

  downloadPDF(): void {
    if (!this.ticket) return;

    const ticketId = this.ticket.id;
    const url = `http://localhost:5295/api/tickets/${ticketId}/download-by-id`;

    window.open(url, '_blank');
  }

  goToMyReservations(): void {
    this.router.navigate(['/my-reservations']);
  }

  goHome(): void {
    this.router.navigate(['/']);
  }
}

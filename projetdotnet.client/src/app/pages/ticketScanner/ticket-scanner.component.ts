import { Component } from '@angular/core';
import { DashboardService } from '../../services/dashboard.service';


@Component({  
  selector: 'app-ticket-scanner',
  templateUrl: './ticket-scanner.component.html',
  styleUrls: ['./ticket-scanner.component.css']
})
export class TicketScannerComponent {
  ticketNumber = '';
  scanning = false;
  result: any = null;
  error?: string;

  recentScans: any[] = [];

  constructor(private dashboardService: DashboardService) { }

  scanTicket(): void {
    if (!this.ticketNumber.trim()) {
      this.error = 'Veuillez entrer un numéro de billet.';
      return;
    }

    this.scanning = true;
    this.error = undefined;
    this.result = null;

    this.dashboardService.validateTicket(this.ticketNumber.trim()).subscribe({
      next: (response) => {
        this.scanning = false;
        this.result = {
          success: true,
          message: response.message || 'Billet validé avec succès !',
          ticket: response.ticket
        };

        // Ajouter au historique
        this.recentScans.unshift({
          ticketNumber: this.ticketNumber,
          timestamp: new Date(),
          success: true,
          customerName: response.ticket?.reservation?.customerName || 'Inconnu'
        });

        // Limiter l'historique à 10
        if (this.recentScans.length > 10) {
          this.recentScans.pop();
        }

        // Réinitialiser le champ
        this.ticketNumber = '';

        // Audio de succès (optionnel)
        this.playSuccessSound();
      },
      error: (err) => {
        this.scanning = false;
        this.error = err.error || 'Erreur lors de la validation du billet.';

        this.result = {
          success: false,
          message: this.error
        };

        // Ajouter à l'historique
        this.recentScans.unshift({
          ticketNumber: this.ticketNumber,
          timestamp: new Date(),
          success: false,
          error: this.error
        });

        if (this.recentScans.length > 10) {
          this.recentScans.pop();
        }

        // Audio d'erreur (optionnel)
        this.playErrorSound();
      }
    });
  }

  playSuccessSound(): void {
    // Son de validation (optionnel)
    const audio = new Audio('assets/sounds/success.mp3');
    audio.play().catch(() => {
      // Ignorer si le son ne peut pas être joué
    });
  }

  playErrorSound(): void {
    // Son d'erreur (optionnel)
    const audio = new Audio('assets/sounds/error.mp3');
    audio.play().catch(() => {
      // Ignorer si le son ne peut pas être joué
    });
  }

  clearResult(): void {
    this.result = null;
    this.error = undefined;
  }
}

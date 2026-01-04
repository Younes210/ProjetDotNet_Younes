import { Component, OnInit, OnDestroy } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { interval, Subscription } from 'rxjs';
import { ReservationsService } from '../../services/reservations.service';
import { PaymentsService } from '../../services/payments.service';

@Component({
  selector: 'app-payment',
  templateUrl: './payment.component.html',
  styleUrls: ['./payment.component.css']
})
export class PaymentComponent implements OnInit, OnDestroy {
  reservationId!: number;
  reservation: any = null;

  // Timer
  timeLeft: number = 0;
  timerDisplay: string = '00:00';
  private timerSubscription?: Subscription;
  isExpired = false;

  // Payment
  selectedMethod: 'card' | 'qr' | 'paypal' = 'card';

  // Card form
  cardNumber = '';
  cardHolder = '';
  expiryDate = '';
  cvv = '';

  // UI states
  loading = false;
  processingPayment = false;
  paymentSuccess = false;
  error?: string;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private reservationsService: ReservationsService,
    private paymentsService: PaymentsService
  ) { }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('reservationId');
    if (!id) {
      this.error = 'Réservation introuvable.';
      return;
    }

    this.reservationId = parseInt(id, 10);
    this.loadReservation();
  }

  ngOnDestroy(): void {
    if (this.timerSubscription) {
      this.timerSubscription.unsubscribe();
    }
  }

  loadReservation(): void {
    this.loading = true;
    this.reservationsService.getReservationById(this.reservationId).subscribe({
      next: (reservation) => {
        this.reservation = reservation;
        this.loading = false;

        // Si déjà payée, rediriger directement vers le billet
        if (reservation.status === 'Payee') {
          this.router.navigate(['/ticket', this.reservationId]);
          return;
        }

        // Si annulée, afficher erreur
        if (reservation.status === 'Annulee') {
          this.error = 'Cette réservation a été annulée.';
          return;
        }

        // Démarrer le timer
        if (reservation.expiresAt) {
          this.startTimer(new Date(reservation.expiresAt));
        }
      },
      error: () => {
        this.error = 'Erreur lors du chargement de la réservation.';
        this.loading = false;
      }
    });
  }

  startTimer(expiresAt: Date): void {
    this.timerSubscription = interval(1000).subscribe(() => {
      const now = new Date().getTime();
      const expiry = expiresAt.getTime();
      const diff = expiry - now;

      if (diff <= 0) {
        this.isExpired = true;
        this.timerDisplay = 'EXPIRÉ';
        this.timerSubscription?.unsubscribe();

        // Rediriger après 3 secondes
        setTimeout(() => {
          this.router.navigate(['/']);
        }, 3000);
        return;
      }

      const minutes = Math.floor(diff / 60000);
      const seconds = Math.floor((diff % 60000) / 1000);
      this.timerDisplay = `${minutes.toString().padStart(2, '0')}:${seconds.toString().padStart(2, '0')}`;
      this.timeLeft = diff;
    });
  }

  selectMethod(method: 'card' | 'qr' | 'paypal'): void {
    this.selectedMethod = method;
    this.error = undefined;
  }

  useTestCard(cardNumber: string): void {
    this.cardNumber = cardNumber;
    this.cardHolder = 'TEST USER';
    this.expiryDate = '12/25';
    this.cvv = '123';
  }

  processPayment(): void {
    if (this.isExpired) {
      this.error = 'Cette réservation a expiré.';
      return;
    }

    this.processingPayment = true;
    this.error = undefined;

    const paymentData: any = {
      reservationId: this.reservationId,
      paymentMethod: this.getPaymentMethod()
    };

    if (this.selectedMethod === 'card') {
      if (!this.cardNumber || !this.cardHolder || !this.expiryDate || !this.cvv) {
        this.error = 'Veuillez remplir tous les champs.';
        this.processingPayment = false;
        return;
      }

      paymentData.cardNumber = this.cardNumber;
      paymentData.cardHolder = this.cardHolder;
      paymentData.expiryDate = this.expiryDate;
      paymentData.cvv = this.cvv;
    }

    this.paymentsService.processPayment(paymentData).subscribe({
      next: (result) => {
        this.processingPayment = false;
        this.paymentSuccess = true;

        // 🎯 REDIRECTION IMMÉDIATE VERS LE BILLET
        setTimeout(() => {
          this.router.navigate(['/ticket', this.reservationId]);
        }, 1500); // 1.5 secondes pour montrer le message de succès
      },
      error: (err) => {
        this.processingPayment = false;
        this.error = err.error?.message || 'Erreur lors du paiement. Veuillez réessayer.';
      }
    });
  }

  private getPaymentMethod(): number {
    switch (this.selectedMethod) {
      case 'card': return 0; // PaymentMethod.CarteBancaire
      case 'qr': return 1;   // PaymentMethod.QRCode
      case 'paypal': return 2; // PaymentMethod.Paypal
      default: return 0;
    }
  }
}

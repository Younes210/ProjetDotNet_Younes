import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { DashboardService } from '../../services/dashboard.service';
import { EventsService } from '../../services/events.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
  // Onglets
  activeTab: 'overview' | 'events' | 'scanner' | 'management' = 'overview';

  // Données
  globalStats: any = null;
  events: any[] = [];
  selectedEvent: any = null;
  eventStats: any = null;

  // États UI
  loading = true;
  error?: string;

  // Rôle utilisateur
  isAdmin = false;
  isOrganisateur = false;

  constructor(
    private dashboardService: DashboardService,
    private eventsService: EventsService,
    private authService: AuthService,
    private router: Router
  ) { }

  ngOnInit(): void {
    // Vérifier les rôles
    this.isAdmin = this.authService.isAdmin;
    this.isOrganisateur = this.authService.isOrganisateur;

    if (!this.isAdmin && !this.isOrganisateur) {
      this.router.navigate(['/']);
      return;
    }

    this.loadData();
  }

  loadData(): void {
    this.loading = true;

    // Charger les stats globales si Admin
    if (this.isAdmin) {
      this.dashboardService.getGlobalStats().subscribe({
        next: (stats) => {
          this.globalStats = stats;
          this.loading = false;
        },
        error: () => {
          this.error = 'Erreur lors du chargement des statistiques.';
          this.loading = false;
        }
      });
    }

    // Charger tous les événements
    this.dashboardService.getAllEventsWithStats().subscribe({
      next: (events) => {
        this.events = events;
        if (events.length > 0 && !this.selectedEvent) {
          this.selectEvent(events[0]);
        }
        this.loading = false;
      },
      error: () => {
        this.error = 'Erreur lors du chargement des événements.';
        this.loading = false;
      }
    });
  }

  selectEvent(event: any): void {
    this.selectedEvent = event;
    this.loadEventStats(event.id);
  }

  loadEventStats(eventId: number): void {
    this.dashboardService.getEventStats(eventId).subscribe({
      next: (stats) => {
        this.eventStats = stats;
      },
      error: () => {
        this.error = 'Erreur lors du chargement des statistiques de l\'événement.';
      }
    });
  }

  changeTab(tab: 'overview' | 'events' | 'scanner' | 'management'): void {
    this.activeTab = tab;
  }

  refreshData(): void {
    this.loadData();
    if (this.selectedEvent) {
      this.loadEventStats(this.selectedEvent.id);
    }
  }

}

import { Component, OnInit, Output, EventEmitter } from '@angular/core';
import { DashboardService } from '../../services/dashboard.service';

@Component({  
  selector: 'app-events-management',
  templateUrl: './events-management.component.html',
  styleUrls: ['./events-management.component.css']
})
export class EventsManagementComponent implements OnInit {
  @Output() eventChanged = new EventEmitter<void>();

  events: any[] = [];
  loading = true;
  error?: string;

  // Modal
  showModal = false;
  modalMode: 'create' | 'edit' = 'create';
  selectedEvent: any = null;
  selectedEventForZones: any = null;
  // Form
  formData = {
    name: '',
    description: '',
    date: '',
    venueName: '',
    rows: 5,
    seatsPerRow: 10,
    defaultPrice: 50

  };

  constructor(private dashboardService: DashboardService) { }

  ngOnInit(): void {
    this.loadEvents();
  }

  loadEvents(): void {
    this.loading = true;
    this.dashboardService.getAllEventsWithStats().subscribe({
      next: (events) => {
        this.events = events;
        this.loading = false;
      },
      error: () => {
        this.error = 'Erreur lors du chargement des événements.';
        this.loading = false;
      }
    });
  }

  openCreateModal(): void {
    this.modalMode = 'create';
    this.formData = {
      name: '',
      description: '',
      date: '',
      venueName: '',
      rows: 5,
      seatsPerRow: 10,
      defaultPrice: 50
    };
    this.showModal = true;
  }

  openEditModal(event: any): void {
    this.modalMode = 'edit';
    this.selectedEvent = event;

    // Convertir la date au format YYYY-MM-DDTHH:mm
    const eventDate = new Date(event.date);
    const dateString = eventDate.toISOString().slice(0, 16);

    this.formData = {
      name: event.name,
      description: event.description || '',
      date: dateString,
      venueName: event.venueName,
      rows: 5,
      seatsPerRow: 10,
      defaultPrice: 50
    };
    this.showModal = true;
  }

  closeModal(): void {
    this.showModal = false;
    this.selectedEvent = null;
    this.error = undefined;
  }

  submitForm(): void {
    if (this.modalMode === 'create') {
      this.createEvent();
    } else {
      this.updateEvent();
    }
  }

  createEvent(): void {
    this.loading = true;
    this.error = undefined;

    const eventData = {
      ...this.formData,
      date: new Date(this.formData.date).toISOString()
    };

    this.dashboardService.createEvent(eventData).subscribe({
      next: () => {
        this.loading = false;
        this.closeModal();
        this.loadEvents();
        this.eventChanged.emit();
        alert('Événement créé avec succès !');
      },
      error: (err) => {
        this.loading = false;
        this.error = err.error?.message || 'Erreur lors de la création de l\'événement.';
      }
    });
  }

  openZonesModal(event: any): void {
    this.selectedEventForZones = event;
  }

  closeZonesModal(): void {
    this.selectedEventForZones = null;
    this.loadEvents(); // Recharger la liste après modification
  }
  updateEvent(): void {
    if (!this.selectedEvent) return;

    this.loading = true;
    this.error = undefined;

    const eventData = {
      name: this.formData.name,
      description: this.formData.description,
      date: new Date(this.formData.date).toISOString(),
      venueName: this.formData.venueName
    };

    this.dashboardService.updateEvent(this.selectedEvent.id, eventData).subscribe({
      next: () => {
        this.loading = false;
        this.closeModal();
        this.loadEvents();
        this.eventChanged.emit();
        alert('Événement modifié avec succès !');
      },
      error: (err) => {
        this.loading = false;
        this.error = err.error || 'Erreur lors de la modification de l\'événement.';
      }
    });
  }

  deleteEvent(event: any): void {
    const confirmation = confirm(
      `Êtes-vous sûr de vouloir supprimer l'événement "${event.name}" ?\n\n` +
      `⚠️ Cette action est irréversible !`
    );

    if (!confirmation) return;

    this.dashboardService.deleteEvent(event.id).subscribe({
      next: () => {
        this.loadEvents();
        this.eventChanged.emit();
        alert('Événement supprimé avec succès !');
      },
      error: (err) => {
        alert(err.error || 'Erreur lors de la suppression de l\'événement.');
      }
    });
  }
}

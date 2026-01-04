import { Component, Input, OnInit } from '@angular/core';
import { DashboardService } from '../../services/dashboard.service';

@Component({
  selector: 'app-zones-management',
  templateUrl: './zones-management.component.html',
  styleUrls: ['./zones-management.component.css']
})
export class ZonesManagementComponent implements OnInit {
  @Input() eventId!: number;

  zonesSummary: any[] = [];
  loading = false;
  error?: string;

  // Formulaire de mise à jour
  updateForm = {
    rowStart: 1,
    rowEnd: 2,
    zone: 'VIP',
    price: 150
  };

  constructor(private dashboardService: DashboardService) { }

  ngOnInit(): void {
    this.loadZonesSummary();
  }

  loadZonesSummary(): void {
    this.loading = true;
    this.dashboardService.getZonesSummary(this.eventId).subscribe({
      next: (zones) => {
        this.zonesSummary = zones;
        this.loading = false;
      },
      error: () => {
        this.error = 'Erreur lors du chargement des zones.';
        this.loading = false;
      }
    });
  }

  updateZones(): void {
    if (this.updateForm.rowStart > this.updateForm.rowEnd) {
      alert('La rangée de début doit être inférieure ou égale à la rangée de fin.');
      return;
    }

    this.loading = true;
    this.dashboardService.updateSeatsZones(this.eventId, this.updateForm).subscribe({
      next: (result: any) => {
        alert(`✅ ${result.updatedSeats} sièges mis à jour !`);
        this.loadZonesSummary();
      },
      error: (err) => {
        alert(err.error || 'Erreur lors de la mise à jour.');
        this.loading = false;
      }
    });
  }

  selectPreset(preset: 'vip' | 'premium' | 'standard'): void {
    switch (preset) {
      case 'vip':
        this.updateForm.zone = 'VIP';
        this.updateForm.price = 150;
        this.updateForm.rowStart = 1;
        this.updateForm.rowEnd = 2;
        break;
      case 'premium':
        this.updateForm.zone = 'Premium';
        this.updateForm.price = 100;
        this.updateForm.rowStart = 3;
        this.updateForm.rowEnd = 4;
        break;
      case 'standard':
        this.updateForm.zone = 'Standard';
        this.updateForm.price = 50;
        this.updateForm.rowStart = 5;
        this.updateForm.rowEnd = 10;
        break;
    }
  }
}

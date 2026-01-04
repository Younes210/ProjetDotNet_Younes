import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { EventsService } from '../../services/events.service';
import { Event } from '../../models/event.model';

@Component({
  selector: 'app-event-detail',
  templateUrl: './event-detail.component.html'
})
export class EventDetailComponent implements OnInit {
  event?: Event;
  loading = true;
  error?: string;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private eventsService: EventsService
  ) { }

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id) {
      this.error = 'Gala introuvable.';
      this.loading = false;
      return;
    }

    this.eventsService.getEventById(id).subscribe({
      next: (ev) => {
        this.event = ev;
        this.loading = false;
      },
      error: () => {
        this.error = 'Erreur lors du chargement du gala.';
        this.loading = false;
      }
    });
  }

  goBack() {
    this.router.navigate(['/']);
  }

  showSeatMap = false;

  reserver() {
    this.showSeatMap = true;
  }

}

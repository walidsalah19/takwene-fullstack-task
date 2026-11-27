import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { TrackService } from '../services/track.service';
import { TrackStatus, TrackSummary } from '../models/track';

@Component({
  selector: 'app-track-list',
  templateUrl: './track-list.component.html',
  styleUrl: './track-list.component.css',
  standalone: false,
})
export class TrackListComponent implements OnInit {
  readonly statuses: TrackStatus[] = ['Draft', 'Submitted', 'Distributed'];
  tracks: TrackSummary[] = [];
  selectedStatus: TrackStatus | '' = '';
  loading = true;
  errorMessage = '';

  constructor(
    private readonly trackService: TrackService,
    private readonly changeDetector: ChangeDetectorRef,
  ) {}

  ngOnInit(): void {
    this.loadTracks();
  }

  onStatusChange(event: Event): void {
    const value = (event.target as HTMLSelectElement).value;
    this.selectedStatus = this.statuses.find((status) => status === value) ?? '';
    this.loadTracks();
  }

  private loadTracks(): void {
    this.loading = true;
    this.errorMessage = '';

    this.trackService.getTracks(this.selectedStatus || undefined).subscribe({
      next: (tracks) => {
        this.tracks = tracks;
        this.changeDetector.markForCheck();
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage = error.error?.detail ?? 'Tracks could not be loaded. Please try again.';
        this.loading = false;
        this.changeDetector.markForCheck();
      },
      complete: () => {
        this.loading = false;
        this.changeDetector.markForCheck();
      },
    });
  }
}

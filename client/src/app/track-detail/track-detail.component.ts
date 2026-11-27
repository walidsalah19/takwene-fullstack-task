import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { EMPTY, catchError, switchMap } from 'rxjs';
import { TrackDetail } from '../models/track';
import { TrackService } from '../services/track.service';

@Component({
  selector: 'app-track-detail',
  templateUrl: './track-detail.component.html',
  styleUrl: './track-detail.component.css',
  standalone: false,
})
export class TrackDetailComponent implements OnInit {
  track?: TrackDetail;
  loading = true;
  errorMessage = '';

  constructor(
    private readonly route: ActivatedRoute,
    private readonly trackService: TrackService,
    private readonly changeDetector: ChangeDetectorRef,
  ) {}

  ngOnInit(): void {
    this.route.paramMap
      .pipe(
        switchMap((params) => {
          this.loading = true;
          this.errorMessage = '';
          this.changeDetector.markForCheck();
          return this.trackService.getTrack(Number(params.get('id'))).pipe(
            catchError((error: HttpErrorResponse) => {
              this.errorMessage = error.error?.detail ?? 'Track details could not be loaded.';
              this.loading = false;
              this.changeDetector.markForCheck();
              return EMPTY;
            }),
          );
        }),
      )
      .subscribe({
        next: (track) => {
          this.track = track;
          this.loading = false;
          this.changeDetector.markForCheck();
        },
      });
  }
}

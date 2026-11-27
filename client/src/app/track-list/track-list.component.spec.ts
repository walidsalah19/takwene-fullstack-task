import { CommonModule } from '@angular/common';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { Subject } from 'rxjs';
import { TrackSummary } from '../models/track';
import { TrackService } from '../services/track.service';
import { TrackListComponent } from './track-list.component';

describe('TrackListComponent', () => {
  let fixture: ComponentFixture<TrackListComponent>;
  let tracksResponse: Subject<TrackSummary[]>;

  beforeEach(async () => {
    tracksResponse = new Subject<TrackSummary[]>();

    await TestBed.configureTestingModule({
      declarations: [TrackListComponent],
      imports: [CommonModule, RouterTestingModule],
      providers: [
        {
          provide: TrackService,
          useValue: { getTracks: () => tracksResponse.asObservable() },
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(TrackListComponent);
    fixture.autoDetectChanges();
  });

  it('renders tracks after the asynchronous request completes', async () => {
    tracksResponse.next([
      {
        id: 1,
        title: 'Bint El Balad',
        artistName: 'Nour El Masry',
        genre: 'Shaabi',
        status: 'Draft',
      },
    ]);
    tracksResponse.complete();

    await fixture.whenStable();

    expect(fixture.nativeElement.textContent).toContain('Bint El Balad');
    expect(fixture.nativeElement.textContent).toContain('Nour El Masry');
  });
});

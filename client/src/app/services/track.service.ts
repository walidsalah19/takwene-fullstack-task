import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { TrackDetail, TrackStatus, TrackSummary } from '../models/track';

@Injectable({ providedIn: 'root' })
export class TrackService {
  private readonly tracksUrl = `${environment.apiBaseUrl}/tracks`;

  constructor(private readonly http: HttpClient) {}

  getTracks(status?: TrackStatus): Observable<TrackSummary[]> {
    let params = new HttpParams();
    if (status) {
      params = params.set('status', status);
    }

    return this.http.get<TrackSummary[]>(this.tracksUrl, { params });
  }

  getTrack(id: number): Observable<TrackDetail> {
    return this.http.get<TrackDetail>(`${this.tracksUrl}/${id}`);
  }
}

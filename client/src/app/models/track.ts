export type TrackStatus = 'Draft' | 'Submitted' | 'Distributed';
export type DistributionStatus = 'Pending' | 'Live' | 'Rejected';

export interface TrackSummary {
  id: number;
  title: string;
  artistName: string;
  genre: string;
  status: TrackStatus;
}

export interface TrackDistribution {
  dspId: number;
  dspName: string;
  submittedAt: string;
  status: DistributionStatus;
}

export interface TrackDetail extends TrackSummary {
  artistId: number;
  isrc: string;
  releaseDate: string;
  distributions: TrackDistribution[];
}

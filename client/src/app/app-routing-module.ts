import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { TrackDetailComponent } from './track-detail/track-detail.component';
import { TrackListComponent } from './track-list/track-list.component';

const routes: Routes = [
  { path: '', component: TrackListComponent, pathMatch: 'full' },
  { path: 'tracks/:id', component: TrackDetailComponent },
  { path: '**', redirectTo: '' },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}

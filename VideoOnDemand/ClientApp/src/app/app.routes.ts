import { Routes } from '@angular/router';
import { HomeComponent } from './features/home/pages/home/home.component';
import { MovieSummaryComponent } from './features/movie/pages/movie-summary/movie-summary.component';
import { MoviePlayerComponent } from './features/movie/pages/movie-player/movie-player.component';
import { SeriesSummaryComponent } from './features/series/pages/series-summary/series-summary.component';
import { SeriesDetailsComponent } from './features/series/pages/series-details/series-details.component';
import { SeriesPlayerComponent } from './features/series/pages/series-player/series-player.component';
import { SearchSummaryComponent } from './features/search/pages/search-summary/search-summary.component';
import { MovieDetailsComponent } from './features/movie/pages/movie-details/movie-details.component';
import { DashboardSummaryComponent } from './features/dashboard/pages/dashboard-summary/dashboard-summary.component';
import { VideoNotFoundComponent } from './features/error/pages/video-not-found/video-not-found.component';
import { MovieListComponent } from './features/dashboard/pages/movie-list/movie-list.component';
import { MovieEditorComponent } from './features/dashboard/pages/movie-editor/movie-editor.component';
import { SeriesListComponent } from './features/dashboard/pages/series-list/series-list.component';
import { SeriesEditorComponent } from './features/dashboard/pages/series-editor/series-editor.component';
import { GenreListComponent } from './features/dashboard/pages/genre-list/genre-list.component';
import { MediaAssetListComponent } from './features/dashboard/pages/media-asset-list/media-asset-list.component';
import { TranscodeListComponent } from './features/dashboard/pages/transcode-list/transcode-list.component';
import { LoginComponent } from './features/auth/pages/login/login.component';
import { adminGuard } from './core/guards/admin.guard';
import { authGuard } from './core/guards/auth.guard';
import { ProfileComponent } from './features/profile/pages/profile/profile.component';

export const routes: Routes = [
  { path: '', redirectTo: 'home', pathMatch: 'full' },
  { path: 'home', component: HomeComponent },
  {
    path: 'movie',
    children: [
      { path: '', component: MovieSummaryComponent },
      { path: 'details/:id', component: MovieDetailsComponent },
      { path: 'details/player/:id', component: MoviePlayerComponent, canActivate:[authGuard] },
    ],
  },
  {
    path: 'series',
    children: [
      { path: '', component: SeriesSummaryComponent },
      { path: ':seriesId/details', component: SeriesDetailsComponent },
      { path: ':seriesId/player/:id', component: SeriesPlayerComponent, canActivate:[authGuard] },
    ],
  },
  {
    path: 'dashboard',
    canActivate: [adminGuard],
    canActivateChild: [adminGuard],
    children: [
      { path: '', component: DashboardSummaryComponent },
      { path: 'movie-list', component: MovieListComponent },
      { path: 'movie-editor', component: MovieEditorComponent },
      { path: 'series-list', component: SeriesListComponent },
      { path: 'series-editor/new', component: SeriesEditorComponent },
      { path: 'series-editor/edit/:id', component: SeriesEditorComponent },
      { path: 'genre-list', component: GenreListComponent },
      { path: 'media-asset-list', component: MediaAssetListComponent },
      { path: 'transcode-list', component: TranscodeListComponent },
    ],
  },
  { path: 'login', component: LoginComponent },
  { path: 'profile', component: ProfileComponent, canActivate: [authGuard] },
  { path: 'error/video-not-found', component: VideoNotFoundComponent },
];

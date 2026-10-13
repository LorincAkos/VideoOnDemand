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
import { MediaCreatorComponent } from './features/dashboard/pages/media-creator/media-creator.component';
import { VideoNotFoundComponent } from './features/error/pages/video-not-found/video-not-found.component';
import { MovieListComponent } from './features/dashboard/pages/movie-list/movie-list.component';

export const routes: Routes = [
    { path: '', redirectTo:'home', pathMatch:'full' },
    { path: 'home', component: HomeComponent },
    { path: 'movie', component: MovieSummaryComponent },
    { path: 'movie/details', component: MovieDetailsComponent },
    { path: 'movie/details/player/:id', component: MoviePlayerComponent },
    { path: 'series', component: SeriesSummaryComponent },
    { path: 'series/details', component: SeriesDetailsComponent },
    { path: 'series/details/player/:id', component: SeriesPlayerComponent },
    { path: 'search', component: SearchSummaryComponent },
    { path: 'dashboard', component: DashboardSummaryComponent },
    { path: 'dashboard/media-creator', component: MediaCreatorComponent },
    { path: 'dashboard/movie-list', component: MovieListComponent },
    { path: 'error/video-not-found', component: VideoNotFoundComponent },

];

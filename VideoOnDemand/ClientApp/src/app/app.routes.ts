import { Routes } from '@angular/router';
import { HomeComponent } from './features/home/pages/home/home.component';
import { MovieSummaryComponent } from './features/movie/pages/movie-summary/movie-summary.component';
import { MoviePlayerComponent } from './features/movie/pages/movie-player/movie-player.component';

export const routes: Routes = [
    { path: '', redirectTo:'home', pathMatch:'full' },
    { path: 'home', component: HomeComponent },
    { path: 'movie', component: MovieSummaryComponent },
    { path: 'player/:id', component: MoviePlayerComponent },
];

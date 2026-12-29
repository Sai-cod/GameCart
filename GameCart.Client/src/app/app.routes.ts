import { Routes } from '@angular/router';

import { Home } from './pages/home/home';
import { GameDetails } from './pages/game-details/game-details';
import { AdminDashboard } from './pages/admin-dashboard/admin-dashboard';
import { Games } from './pages/games/games';
import { Genres } from './pages/genres/genres'; 
import { Companies } from './pages/companies/companies';
import { Platforms } from './pages/platforms/platforms';

import { adminGuard } from './core/guards/role.guard';

export const routes: Routes = [
  { path: '', component: Home },

  { path: 'games/:id', component: GameDetails },

  { path: 'admin', component: AdminDashboard, canActivate: [adminGuard] },

  { path: 'admin/games', component: Games, canActivate: [adminGuard] },

  { path: 'admin/genres', component: Genres, canActivate: [adminGuard] },

  { path: 'admin/companies', component: Companies, canActivate: [adminGuard] },

  { path: 'admin/platforms', component: Platforms, canActivate: [adminGuard] },

  { path: '**', redirectTo: '' }
];
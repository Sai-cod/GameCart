
import { Routes } from '@angular/router';

import { Home } from './pages/home/home';
import { GameDetails } from './pages/game-details/game-details';
import { AdminDashboard } from './pages/admin-dashboard/admin-dashboard';

import { Games } from './pages/games/games';
import { Genres } from './pages/genres/genres';
import { Companies } from './pages/companies/companies';
import { Platforms } from './pages/platforms/platforms';
import { OperatingSystems } from './pages/operating-systems/operating-systems';
import { SystemRequirements } from './pages/system-requirements/system-requirements';
import { GameProfiles } from './pages/game-profiles/game-profiles';

import { CustomerRegister } from './pages/customer-register/customer-register';
import { CustomerLogin } from './pages/customer-login/customer-login';

import {
  adminGuard,
  customerGuard
} from './core/guards/role.guard';

export const routes: Routes = [
  // Public pages
  { path: '', component: Home },
  { path: 'games/:id', component: GameDetails },

  // Customer authentication
  { path: 'register', component: CustomerRegister },
  { path: 'login', component: CustomerLogin },

  // Admin pages
  { path: 'admin', component: AdminDashboard, canActivate: [adminGuard] },
  { path: 'admin/games', component: Games, canActivate: [adminGuard] },
  { path: 'admin/genres', component: Genres, canActivate: [adminGuard] },
  { path: 'admin/companies', component: Companies, canActivate: [adminGuard] },
  { path: 'admin/platforms', component: Platforms, canActivate: [adminGuard] },
  { path: 'admin/operating-systems', component: OperatingSystems, canActivate: [adminGuard] },
  { path: 'admin/system-requirements', component: SystemRequirements, canActivate: [adminGuard] },
  { path: 'admin/game-profiles', component: GameProfiles, canActivate: [adminGuard] },

  // Future Customer pages will use customerGuard.

  { path: '**', redirectTo: '' }
];

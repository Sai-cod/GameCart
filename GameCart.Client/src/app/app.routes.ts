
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
import { Cart } from './pages/cart/cart';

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

  // Customer Cart
  {
    path: 'cart',
    component: Cart,
    canActivate: [customerGuard]
  },

  // Admin area - authenticate once when entering
  {
    path: 'admin',
    canActivate: [adminGuard],
    children: [
      { path: '', component: AdminDashboard },
      { path: 'games', component: Games },
      { path: 'genres', component: Genres },
      { path: 'companies', component: Companies },
      { path: 'platforms', component: Platforms },
      { path: 'operating-systems', component: OperatingSystems },
      { path: 'system-requirements', component: SystemRequirements },
      { path: 'game-profiles', component: GameProfiles }
    ]
  },

  // Temporary Customer Guard test
  {
    path: 'customer-test',
    component: Home,
    canActivate: [customerGuard]
  },

  // Unknown routes
  { path: '**', redirectTo: '' }
];
  
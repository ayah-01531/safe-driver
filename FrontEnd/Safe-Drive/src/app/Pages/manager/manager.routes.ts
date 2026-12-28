import { Routes } from '@angular/router';

export const MANAGER_ROUTES: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  { path: 'dashboard', loadComponent: () => import('./manager-dashboard/manager-dashboard').then(m => m.ManagerDashboard) },
  { path: 'drivers', loadComponent: () => import('./drivers-list/drivers-list').then(m => m.DriversList) },
  { path: 'drivers/:id', loadComponent: () => import('./driver-details/driver-details').then(m => m.DriverDetails) },
  { path: 'events', loadComponent: () => import('../common/events-list/events-list').then(m => m.EventsList) },
  { path: 'trips', loadComponent: () => import('../common/trips-list/trips-list').then(m => m.TripsList) },
  { path: 'trips/:id', loadComponent: () => import('../common/trip-details/trip-details').then(m => m.TripDetails) },
  { path: 'coaching', loadComponent: () => import('./coaching/coaching').then(m => m.Coaching) },
  { path: 'profile', loadComponent: () => import('../common/profile/profile').then(m => m.Profile) },
];
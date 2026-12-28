import { Routes } from '@angular/router';

export const DRIVER_ROUTES: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  {
    path: 'dashboard',
    loadComponent: () =>
      import('./my-dashboard/my-dashboard').then(m => m.MyDashboard),
  },
  {
    path: 'active-trip',
    loadComponent: () =>
      import('./active-trip/active-trip').then(m => m.ActiveTrip),
  },
  {
    path: 'trips',
    loadComponent: () =>
      import('./my-trips/my-trips').then(m => m.MyTrips),
  },
  {
    path: 'trips/:id',
    loadComponent: () =>
      import('../common/trip-details/trip-details').then(m => m.TripDetails),
  },
  {
    path: 'events',
    loadComponent: () =>
      import('./my-events/my-events').then(m => m.MyEvents),
  },
  {
    path: 'coaching',
    loadComponent: () =>
      import('./my-coaching/my-coaching').then(m => m.MyCoaching),
  },
  {
    path: 'profile',
    loadComponent: () =>
      import('../common/profile/profile').then(m => m.Profile)
      }
];
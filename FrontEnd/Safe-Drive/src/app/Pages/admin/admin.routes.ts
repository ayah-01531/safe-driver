import { Routes } from '@angular/router';

export const ADMIN_ROUTES: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  { path: 'dashboard', loadComponent: () => import('./admin-dashboard/admin-dashboard').then(m => m.AdminDashboard) },
{
  path: 'users',
  loadComponent: () =>
    import('./users/users-list/users-list')
      .then(m => m.UsersList),
} ,
 { path: 'users/new', loadComponent: () => import('./users/user-form/user-form').then(m => m.UserForm) },
  { path: 'vehicles', loadComponent: () => import('./vehicles/vehicles-list/vehicles-list').then(m => m.VehiclesList) },
  { path: 'vehicles/new', loadComponent: () => import('./vehicles/vehicle-form/vehicle-form').then(m => m.VehicleForm) },
  { path: 'score-rules', loadComponent: () => import('./score-rules/score-rules').then(m => m.ScoreRules) },
  { path: 'jobs', loadComponent: () => import('./jobs/jobs').then(m => m.Jobs) },
];
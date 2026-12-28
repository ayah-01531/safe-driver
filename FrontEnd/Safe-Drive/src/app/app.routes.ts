import { Routes } from '@angular/router';
import { DashboardLayout } from './layouts/dashboard-layout/dashboard-layout';
import { adminGuard, authGuard, driverGuard, managerGuard } from './Core/guards/auth-guard';
import { PublicLayout } from './layouts/public-layout/public-layout';

export const routes: Routes = [
  {
  path: '',
    component: PublicLayout,
    children: [
      {
        path: '',
        pathMatch: 'full',
        loadComponent: () => import('./Pages/public/landing/landing').then(m => m.Landing),
      },
      {
        path: 'login',
        loadComponent: () => import('./Pages/Auth/login/login').then(m => m.Login),
      },
      {
        path: 'forbidden',
        loadComponent: () => import('./Pages/public/forbidden/forbidden').then(m => m.Forbidden),
      },
    ],
  },
   {
    path: 'admin',
    component: DashboardLayout,
    canActivate: [authGuard, adminGuard],
    data: { roles: ['Admin'] },
    loadChildren: () => import('./Pages/admin/admin.routes').then(m => m.ADMIN_ROUTES),
  },
  {
    path: 'manager',
    component: DashboardLayout,
    canActivate: [authGuard, managerGuard],
    data: { roles: ['SafetyManager'] },
    loadChildren: () => import('./Pages/manager/manager.routes').then(m => m.MANAGER_ROUTES),
  },
  {
    path: 'driver',
    component: DashboardLayout,
    canActivate: [authGuard, driverGuard],
    data: { roles: ['Driver'] },
    loadChildren: () => import('./Pages/driver/driver.routes').then(m => m.DRIVER_ROUTES),
  },

  {
    path: '**',
    loadComponent: () =>
      import('./Pages/public/not-found/not-found').then(m => m.NotFound),
  },
];

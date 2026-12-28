import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../Services/auth.services';

export const authGuard: CanActivateFn = (route, state) => {
  const Auth=inject(AuthService);
  const router=inject(Router);

  if(!Auth.isLoggedIn())return router.createUrlTree(['/login'])
  return true;
};
export const adminGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.isAdmin()) return router.createUrlTree(['/forbidden']);
  return true;
};
export const driverGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.isDriver()) return router.createUrlTree(['/forbidden']);
  return true;
};
export const managerGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.isManager()) return router.createUrlTree(['/forbidden']);
  return true;
};

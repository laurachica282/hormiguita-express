import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthStore } from './auth.store';

export const authGuard: CanActivateFn = (_ruta, estado) => {
  const auth = inject(AuthStore);
  const router = inject(Router);
  return auth.tokenVigente()
    ? true
    : router.createUrlTree(['/login'], { queryParams: { returnUrl: estado.url } });
};

export const invitadoGuard: CanActivateFn = () => {
  const auth = inject(AuthStore);
  const router = inject(Router);
  return auth.tokenVigente() ? router.createUrlTree(['/envios/nuevo']) : true;
};

export const coordinadorGuard: CanActivateFn = () => {
  const auth = inject(AuthStore);
  const router = inject(Router);
  return auth.esCoordinador() ? true : router.createUrlTree(['/envios/nuevo']);
};
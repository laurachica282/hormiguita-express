import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { API_URL } from '../config/api.config';
import { AuthStore } from './auth.store';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthStore);
  const apiUrl = inject(API_URL);
  const token = auth.token();
  const esNuestraApi = req.url.startsWith(apiUrl);
  const esLogin = req.url.endsWith('/auth/login');

  const peticion =
    token && esNuestraApi && !esLogin
      ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
      : req;

  return next(peticion).pipe(
    catchError((error: unknown) => {
      if (error instanceof HttpErrorResponse && error.status === 401 && !esLogin) {
        auth.cerrarSesion('expirada');
      }
      return throwError(() => error);
    }),
  );
};
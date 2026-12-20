import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { mensajeDesdeError } from './mensaje-error';
import { NotificacionesStore } from './notificaciones.store';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const notificaciones = inject(NotificacionesStore);
  return next(req).pipe(
    catchError((error: unknown) => {
      if (error instanceof HttpErrorResponse && error.status !== 401) {
        notificaciones.error(mensajeDesdeError(error));
      }
      return throwError(() => error);
    }),
  );
};
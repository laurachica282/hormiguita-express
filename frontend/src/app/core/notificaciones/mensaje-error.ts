import { HttpErrorResponse } from '@angular/common/http';

interface ProblemDetails {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}

export function mensajeDesdeError(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) return 'Ocurrió un error inesperado.';
  if (error.status === 0) return 'No hay conexión con el servidor. ¿Está encendido el backend?';

  const problema = (error.error ?? {}) as ProblemDetails;
  if (problema.errors) {
    const primero = Object.values(problema.errors).flat()[0];
    if (primero) return primero;
  }
  return problema.detail ?? problema.title ?? `Error ${error.status}`;
}
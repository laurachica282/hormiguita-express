import { HttpClient } from '@angular/common/http';
import { Injectable, Signal, inject } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { Observable, catchError, of, switchMap } from 'rxjs';
import { API_URL } from '../../../core/config/api.config';
import { Ciudad, ConfiguracionTarifas, EnvioResumen, EnvioRespuesta } from '../domain/envio.models';

export interface RegistrarEnvioRequest {
  remitente: object;
  destinatario: object;
  paquete: { pesoKg: number; largoM: number; anchoM: number; altoM: number; valorDeclarado: number };
}

@Injectable({ providedIn: 'root' })
export class EnviosApi {
  private readonly http = inject(HttpClient);
  private readonly url = inject(API_URL);

  configuracion(): Observable<ConfiguracionTarifas> {
    return this.http.get<ConfiguracionTarifas>(`${this.url}/configuracion/tarifas`);
  }

  ciudades(): Observable<Ciudad[]> {
    return this.http.get<Ciudad[]>(`${this.url}/configuracion/ciudades`);
  }

  registrar(request: RegistrarEnvioRequest): Observable<EnvioRespuesta> {
    return this.http.post<EnvioRespuesta>(`${this.url}/envios`, request);
  }

  obtener(numeroRemesa: string | number): Observable<EnvioRespuesta> {
    return this.http.get<EnvioRespuesta>(`${this.url}/envios/${numeroRemesa}`);
  }

  ventas(): Observable<EnvioResumen[]> {
    return this.http.get<EnvioResumen[]>(`${this.url}/reportes/ventas`);
  }
}

export function envioPorNumero(numero: Signal<string>): Signal<EnvioRespuesta | null | undefined> {
  const api = inject(EnviosApi);
  return toSignal(
    toObservable(numero).pipe(switchMap((n) => api.obtener(n).pipe(catchError(() => of(null))))),
    { initialValue: undefined },
  );
}
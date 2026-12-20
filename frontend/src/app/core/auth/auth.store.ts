import { Injectable, computed, effect, inject, signal } from '@angular/core';
import { Router } from '@angular/router';

export interface UsuarioSesion {
  nombreUsuario: string;
  nombreCompleto: string;
  rol: string;
}

export interface Sesion {
  token: string;
  expiraEn: number;
  usuario: UsuarioSesion;
}

const CLAVE = 'hormiguita.sesion';

@Injectable({ providedIn: 'root' })
export class AuthStore {
  private readonly router = inject(Router);
  private readonly _sesion = signal<Sesion | null>(leerSesionGuardada());

  readonly sesion = this._sesion.asReadonly();
  readonly token = computed(() => this._sesion()?.token ?? null);
  readonly usuario = computed(() => this._sesion()?.usuario ?? null);
  readonly estaAutenticado = computed(() => this._sesion() !== null);
  readonly esCoordinador = computed(() => this._sesion()?.usuario.rol === 'Coordinador');

  constructor() {
    effect((onCleanup) => {
      const sesion = this._sesion();
      if (!sesion) {
        sessionStorage.removeItem(CLAVE);
        return;
      }
      sessionStorage.setItem(CLAVE, JSON.stringify(sesion));
      const restante = Math.max(sesion.expiraEn - Date.now(), 0);
      const temporizador = setTimeout(() => this.cerrarSesion('expirada'), restante);
      onCleanup(() => clearTimeout(temporizador));
    });
  }

  tokenVigente(): boolean {
    const sesion = this._sesion();
    return !!sesion && sesion.expiraEn > Date.now();
  }

  iniciarSesion(sesion: Sesion): void {
    this._sesion.set(sesion);
  }

  cerrarSesion(motivo: 'manual' | 'expirada' = 'manual'): void {
    if (!this._sesion()) return;
    this._sesion.set(null);
    void this.router.navigate(['/login'], {
      queryParams: motivo === 'expirada' ? { expirada: 1 } : {},
    });
  }
}

function leerSesionGuardada(): Sesion | null {
  try {
    const crudo = sessionStorage.getItem(CLAVE);
    if (!crudo) return null;
    const sesion = JSON.parse(crudo) as Sesion;
    return sesion.expiraEn > Date.now() ? sesion : null;
  } catch {
    return null;
  }
}
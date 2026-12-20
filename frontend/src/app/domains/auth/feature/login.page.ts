import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { Router } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthStore } from '../../../core/auth/auth.store';
import { mensajeDesdeError } from '../../../core/notificaciones/mensaje-error';
import { AuthApi } from '../data-access/auth.api';

@Component({
  selector: 'app-login',
  template: `
    <div class="fondo">
      <form class="tarjeta" (submit)="ingresar($event)">
        <div class="buho" aria-hidden="true">{{ contrasenaEnfocada() ? '🙈' : '🦉' }}</div>
        <h1>Hormiguita Express</h1>
        <p class="sub">El búho guardián revisa tu pase antes de entrar al hormiguero.</p>

        @if (expirada()) {
          <div class="aviso info">⏰ Tu sesión expiró. Vuelve a ingresar.</div>
        }
        @if (error()) {
          <div class="aviso peligro">🐞 {{ error() }}</div>
        }

        <div class="campo">
          <label for="usuario">Usuario</label>
          <input id="usuario" autocomplete="username" [value]="usuario()" (input)="usuario.set(valor($event))" />
        </div>
        <div class="campo">
          <label for="clave">Contraseña</label>
          <input id="clave" type="password" autocomplete="current-password"
                 [value]="contrasena()" (input)="contrasena.set(valor($event))"
                 (focus)="contrasenaEnfocada.set(true)" (blur)="contrasenaEnfocada.set(false)" />
        </div>

        <button class="boton" type="submit" [disabled]="!puedeEnviar()">
          {{ cargando() ? 'Revisando pase…' : 'Entrar al hormiguero 🐜' }}
        </button>
      </form>
    </div>
  `,
  styles: `
    .fondo { min-height: 100vh; display: grid; place-items: center; padding: 1rem; }
    form { width: min(400px, 100%); display: flex; flex-direction: column; gap: 1rem; text-align: center; }
    .buho { font-size: 4.5rem; }
    .sub { color: var(--suave); margin: 0; }
    .campo { text-align: left; }
  `,
})
export class LoginPage {
  private readonly api = inject(AuthApi);
  private readonly auth = inject(AuthStore);
  private readonly router = inject(Router);

  readonly expirada = input<string>();
  readonly returnUrl = input<string>();

  protected readonly usuario = signal('');
  protected readonly contrasena = signal('');
  protected readonly cargando = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly contrasenaEnfocada = signal(false);

  protected readonly puedeEnviar = computed(
    () => this.usuario().trim().length > 0 && this.contrasena().length > 0 && !this.cargando(),
  );

  protected valor(e: Event): string {
    return (e.target as HTMLInputElement).value;
  }

  protected ingresar(e: Event): void {
    e.preventDefault();
    if (!this.puedeEnviar()) return;
    this.cargando.set(true);
    this.error.set(null);

    this.api
      .login(this.usuario().trim(), this.contrasena())
      .pipe(finalize(() => this.cargando.set(false)))
      .subscribe({
        next: (sesion) => {
          this.auth.iniciarSesion(sesion);
          void this.router.navigateByUrl(this.returnUrl() || '/envios/nuevo');
        },
        error: (err: HttpErrorResponse) => this.error.set(mensajeDesdeError(err)),
      });
  }
}
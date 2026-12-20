import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthStore } from '../auth/auth.store';

@Component({
  selector: 'app-shell',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <header class="barra no-imprimir">
      <a class="logo" routerLink="/envios/nuevo">
        <span class="caminando">🐜</span>
        <span>Hormiguita <b>Express</b></span>
      </a>
      <nav>
        <a routerLink="/envios/nuevo" routerLinkActive="activo">🐢 Nuevo envío</a>
        @if (auth.esCoordinador()) {
        <a routerLink="/reportes/ventas" routerLinkActive="activo">🐘 Reporte de ventas</a>
        }
      </nav>
      <div class="usuario">
      <span>🦉 {{ auth.usuario()?.nombreCompleto }} · {{ auth.usuario()?.rol }}</span>
        <button class="boton fantasma" type="button" (click)="auth.cerrarSesion()">Salir</button>
      </div>
    </header>
    <main class="contenido">
      <router-outlet />
    </main>
  `,
  styles: `
    .barra { position: sticky; top: 0; z-index: 20; display: flex; flex-wrap: wrap; gap: 1rem;
      align-items: center; justify-content: space-between; padding: .8rem 2rem;
      background: rgba(255, 255, 255, .8); backdrop-filter: blur(12px);
      border-bottom: 1px solid var(--borde); }
    .logo { display: flex; gap: .65rem; align-items: center; font-size: 1.05rem; font-weight: 600;
      color: var(--tierra-osc); text-decoration: none; letter-spacing: -.01em; }
    .logo .caminando { display: inline-grid; place-items: center; width: 2.3rem; height: 2.3rem;
      border-radius: 12px; background: var(--tierra-osc); font-size: 1.2rem; }
    .logo b { font-weight: 800; color: var(--hoja); }
    nav { display: flex; gap: .3rem; padding: .3rem; border-radius: 14px; background: #f1eee7; }
    nav a { color: var(--tierra); text-decoration: none; padding: .5rem 1rem; border-radius: 10px;
      font-weight: 600; font-size: .9rem; transition: background .15s, color .15s; }
    nav a:hover { color: var(--tierra-osc); }
    nav a.activo { background: white; color: var(--tierra-osc); box-shadow: var(--sombra); }
    .usuario { display: flex; gap: .7rem; align-items: center; font-size: .88rem; color: var(--suave); }
    .usuario .boton { padding: .5rem 1rem; }
    .contenido { max-width: 1180px; margin: 0 auto; padding: 2.2rem 1.25rem 4rem; }
  `,
})
export class ShellComponent {
  protected readonly auth = inject(AuthStore);
}
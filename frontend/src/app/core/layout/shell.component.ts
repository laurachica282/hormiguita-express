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
        <a routerLink="/reportes/ventas" routerLinkActive="activo">🐘 Reporte de ventas</a>
      </nav>
      <div class="usuario">
        <span>🦉 {{ auth.usuario()?.nombreCompleto }}</span>
        <button class="boton fantasma" type="button" (click)="auth.cerrarSesion()">Salir</button>
      </div>
    </header>
    <main class="contenido">
      <router-outlet />
    </main>
  `,
  styles: `
    .barra { display: flex; flex-wrap: wrap; gap: 1rem; align-items: center; justify-content: space-between;
      padding: .8rem 1.5rem; background: var(--tierra-osc); color: var(--miel-clara); }
    .logo { display: flex; gap: .5rem; align-items: center; font-size: 1.25rem; color: inherit; text-decoration: none; }
    .logo .caminando { font-size: 1.8rem; }
    nav { display: flex; gap: .4rem; flex-wrap: wrap; }
    nav a { color: var(--miel-clara); text-decoration: none; padding: .45rem .9rem; border-radius: 999px; font-weight: 700; }
    nav a.activo, nav a:hover { background: rgba(242, 177, 52, .25); }
    .usuario { display: flex; gap: .6rem; align-items: center; font-size: .9rem; }
    .usuario .boton { color: var(--miel-clara); border-color: rgba(255,255,255,.3); padding: .4rem 1rem; }
    .contenido { max-width: 1150px; margin: 0 auto; padding: 1.5rem 1rem 4rem; }
  `,
})
export class ShellComponent {
  protected readonly auth = inject(AuthStore);
}
import { Component, inject } from '@angular/core';
import { NotificacionesStore } from './notificaciones.store';

@Component({
  selector: 'app-notificaciones',
  template: `
    <div class="pila no-imprimir" aria-live="polite">
      @for (n of store.lista(); track n.id) {
        <div class="toast" [class.error]="n.tipo === 'error'">
          <span class="mascota">{{ n.tipo === 'error' ? '🐞' : '🐝' }}</span>
          <span class="texto">{{ n.mensaje }}</span>
          <button type="button" (click)="store.cerrar(n.id)" aria-label="Cerrar">✕</button>
        </div>
      }
    </div>
  `,
  styles: `
    .pila { position: fixed; right: 1rem; bottom: 1rem; display: flex; flex-direction: column; gap: .6rem; z-index: 50; max-width: 360px; }
    .toast { display: flex; gap: .7rem; align-items: center; padding: .8rem 1rem; border-radius: 14px;
      background: var(--hoja-clara); color: #2d5a2a; box-shadow: var(--sombra); border: 2px solid #c8e0bf; }
    .toast.error { background: var(--fresa-clara); color: #8a2a27; border-color: #f3c3c1; }
    .mascota { font-size: 1.5rem; }
    .texto { flex: 1; font-weight: 600; }
    button { border: none; background: transparent; cursor: pointer; font-size: 1rem; color: inherit; }
  `,
})
export class NotificacionesComponent {
  protected readonly store = inject(NotificacionesStore);
}
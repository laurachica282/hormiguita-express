import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { catchError, of } from 'rxjs';
import { CopPipe } from '../../../shared/cop.pipe';
import { EnviosApi } from '../../envios/data-access/envios.api';

@Component({
  selector: 'app-reporte-ventas',
  imports: [RouterLink, CopPipe],
  template: `
    <h1>Reporte de ventas</h1>
    <p class="intro">El elefante 🐘 recuerda cada envío. Desde aquí puedes reimprimir la guía o la factura.</p>

    <div class="resumen">
      <div class="tarjeta dato">
        <span class="mascota">📦</span>
        <div><small>Ventas</small><b>{{ filtradas().length }}</b></div>
      </div>
      <div class="tarjeta dato">
        <span class="mascota">💰</span>
        <div><small>Total facturado</small><b>{{ totalFacturado() | cop }}</b></div>
      </div>
      <div class="campo buscar">
        <label for="buscar">Buscar por remesa o ciudad</label>
        <input id="buscar" placeholder="1000001, Cali…" [value]="filtro()" (input)="filtro.set(valor($event))" />
      </div>
    </div>

    <div class="tarjeta tabla-contenedor">
      @if (ventas() === undefined) {
        <p class="vacio">🐘 Recordando…</p>
      } @else if (filtradas().length === 0) {
        <p class="vacio">Aún no hay ventas que mostrar 🍃</p>
      } @else {
        <table>
          <thead>
            <tr>
              <th>N.º Guía</th><th>Origen</th><th>Destino</th>
              <th class="num">Peso</th><th class="num">Valor declarado</th><th>Acciones</th>
            </tr>
          </thead>
          <tbody>
            @for (v of filtradas(); track v.numeroRemesa) {
              <tr>
                <td><span class="remesa">{{ v.numeroRemesa }}</span></td>
                <td><b>{{ v.origenCiudad }}</b><small>{{ v.origenDireccion }}</small></td>
                <td><b>{{ v.destinoCiudad }}</b><small>{{ v.destinoDireccion }}</small></td>
                <td class="num">{{ v.pesoKg }} kg</td>
                <td class="num">{{ v.valorDeclarado | cop }}</td>
                <td class="acciones">
                  <a class="boton fantasma" [routerLink]="['/documentos/remesa', v.numeroRemesa]">🖨️ Imprimir Guía</a>
                  <a class="boton secundario" [routerLink]="['/documentos/factura', v.numeroRemesa]">🧾 Imprimir Factura</a>
                </td>
              </tr>
            }
          </tbody>
        </table>
      }
    </div>
  `,
  styles: `
    .intro { color: var(--suave); margin-top: 0; margin-bottom: 1.6rem; }
    .resumen { display: flex; flex-wrap: wrap; gap: 1rem; align-items: end; margin-bottom: 1.25rem; }
    .dato { display: flex; align-items: center; gap: .9rem; padding: 1rem 1.3rem; min-width: 220px; }
    .dato div { display: flex; flex-direction: column; }
    .dato small { color: var(--suave); font-size: .78rem; font-weight: 500; }
    .dato b { font-size: 1.35rem; color: var(--tierra-osc); letter-spacing: -.02em; }
    .buscar { flex: 1; min-width: 240px; }
    .tabla-contenedor { overflow-x: auto; padding: .5rem; }
    table { width: 100%; border-collapse: collapse; min-width: 820px; }
    th { text-align: left; font-size: .72rem; text-transform: uppercase; letter-spacing: .06em;
      color: var(--suave); font-weight: 600; padding: .9rem 1rem; border-bottom: 1px solid var(--borde); }
    td { padding: 1rem; border-bottom: 1px solid #f1eee7; vertical-align: middle; font-size: .92rem; }
    tbody tr:last-child td { border-bottom: none; }
    tbody tr { transition: background .15s; }
    tbody tr:hover { background: #faf9f5; }
    td small { display: block; color: var(--suave); font-size: .8rem; margin-top: .15rem; }
    .num { text-align: right; }
    .remesa { display: inline-block; font-weight: 800; color: var(--hoja); background: var(--hoja-clara);
      padding: .3rem .65rem; border-radius: 8px; letter-spacing: .03em; }
    .acciones { display: flex; gap: .5rem; flex-wrap: wrap; }
    .acciones .boton { padding: .45rem .8rem; font-size: .8rem; }
    .vacio { color: var(--suave); text-align: center; padding: 2rem; }
  `,
})
export class ReporteVentasPage {
  private readonly api = inject(EnviosApi);

  protected readonly ventas = toSignal(this.api.ventas().pipe(catchError(() => of([]))));
  protected readonly filtro = signal('');

  protected readonly filtradas = computed(() => {
    const texto = this.filtro().trim().toLowerCase();
    const lista = this.ventas() ?? [];
    if (!texto) return lista;
    return lista.filter(
      (v) =>
        String(v.numeroRemesa).includes(texto) ||
        v.origenCiudad.toLowerCase().includes(texto) ||
        v.destinoCiudad.toLowerCase().includes(texto),
    );
  });

  protected readonly totalFacturado = computed(() => this.filtradas().reduce((suma, v) => suma + v.total, 0));

  protected valor(e: Event): string {
    return (e.target as HTMLInputElement).value;
  }
}
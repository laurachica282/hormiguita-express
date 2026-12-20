import { Component, input } from '@angular/core';
import { CopPipe } from '../../../../shared/cop.pipe';
import { ResultadoLiquidacion } from '../../domain/liquidacion';

@Component({
  selector: 'app-panel-liquidacion',
  imports: [CopPipe],
  template: `
    <aside class="tarjeta panel">
      <h2><span class="mascota">🐿️</span> La ardilla contadora</h2>
      @if (resultado(); as r) {
        @if (r.bloqueos.length) {
          <div class="aviso peligro">
            <b>🚫 Venta bloqueada</b>
            <ul>@for (b of r.bloqueos; track b) { <li>{{ b }}</li> }</ul>
          </div>
        }
        <dl>
          <dt>Volumen</dt><dd>{{ r.volumenM3 }} m³</dd>
          <dt>Kilos adicionales</dt><dd>{{ r.kgAdicionales }}</dd>
          <dt>1. Valor bruto (peso)</dt><dd>{{ r.valorBruto | cop }}</dd>
          <dt>2. % valor declarado</dt><dd>{{ r.porcentajeRecargo }}%</dd>
          <dt>3. Cargo valor declarado</dt><dd>{{ r.cargoValorDeclarado | cop }}</dd>
          <dt>4. Subtotal</dt><dd>{{ r.subtotal | cop }}</dd>
          <dt>5. IVA ({{ tasaIva() }}%)</dt><dd>{{ r.iva | cop }}</dd>
        </dl>
        <div class="total">
          <span>Total a pagar</span>
          <strong>{{ r.total | cop }}</strong>
        </div>
      } @else {
        <p class="vacio">Llena peso, medidas y valor declarado y yo hago las cuentas 🌰</p>
      }
    </aside>
  `,
  styles: `
    .panel { position: sticky; top: 1rem; }
    dl { display: grid; grid-template-columns: 1fr auto; gap: .45rem 1rem; margin: 1rem 0; }
    dt { color: var(--suave); }
    dd { margin: 0; font-weight: 700; text-align: right; }
    .total { display: flex; justify-content: space-between; align-items: center; padding: .9rem 1rem;
      border-radius: 12px; background: var(--miel-clara); border: 2px dashed var(--miel); }
    .total strong { font-size: 1.35rem; color: var(--tierra-osc); }
    .vacio { color: var(--suave); }
    ul { margin: .4rem 0 0; padding-left: 1.2rem; }
  `,
})
export class PanelLiquidacionComponent {
  readonly resultado = input<ResultadoLiquidacion | null>(null);
  readonly tasaIva = input(0);
}
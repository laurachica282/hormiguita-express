import { DatePipe, Location } from '@angular/common';
import { Component, inject, input } from '@angular/core';
import { CopPipe } from '../../../../shared/cop.pipe';
import { envioPorNumero } from '../../data-access/envios.api';

@Component({
    selector: 'app-factura',
    imports: [CopPipe, DatePipe],
    template: `
    <div class="barra no-imprimir">
      <button class="boton fantasma" type="button" (click)="volver()">← Volver</button>
      <button class="boton" type="button" (click)="imprimir()">🖨️ Imprimir</button>
    </div>

    @if (envio(); as e) {
      <article class="tarjeta documento">
        <header>
          <div><span class="mascota">🐜</span> <b>Hormiguita Express S.A.S.</b><br /><small>Factura de venta</small></div>
          <div class="numero">FACTURA N.º<br /><b>FV-{{ e.numeroRemesa }}</b></div>
        </header>
        <p class="fecha">Fecha: {{ e.fechaRegistro | date: 'dd/MM/yyyy h:mm a' }} · Remesa asociada: {{ e.numeroRemesa }}</p>

        <section>
          <h3>Facturado a (remitente)</h3>
          <p><b>{{ e.remitente.nombreCompleto }}</b></p>
          <p>{{ e.remitente.tipoDocumento }} {{ e.remitente.numeroDocumento }}</p>
          <p>{{ e.remitente.ciudadNombre }} — {{ e.remitente.direccion }}</p>
          <p>Tel. {{ e.remitente.telefono }}</p>
        </section>

        <h3>Detalle</h3>
        <table>
          <tr>
            <th>Flete {{ e.remitente.ciudadNombre }} → {{ e.destinatario.ciudadNombre }} ({{ e.paquete.pesoKg }} kg)</th>
            <td>{{ e.liquidacion.valorBruto | cop }}</td>
          </tr>
          <tr>
            <th>Cargo por valor declarado ({{ e.liquidacion.porcentajeRecargo }}%)</th>
            <td>{{ e.liquidacion.cargoValorDeclarado | cop }}</td>
          </tr>
          <tr><th>Subtotal</th><td>{{ e.liquidacion.subtotal | cop }}</td></tr>
          <tr><th>IVA ({{ e.liquidacion.porcentajeIva }}%)</th><td>{{ e.liquidacion.iva | cop }}</td></tr>
          <tr class="total"><th>TOTAL A PAGAR</th><td>{{ e.liquidacion.total | cop }}</td></tr>
        </table>
      </article>
    } @else if (envio() === null) {
      <div class="aviso peligro">🐞 No encontramos la remesa {{ numero() }}.</div>
    } @else {
      <p>🐜 Cargando factura…</p>
    }
  `,
    styleUrl: './documento.css',
})
export class FacturaPage {
    private readonly location = inject(Location);
    readonly numero = input.required<string>();
    protected readonly envio = envioPorNumero(this.numero);

    protected imprimir(): void {
        window.print();
    }

    protected volver(): void {
        this.location.back();
    }
}
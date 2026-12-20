import { DatePipe, Location } from '@angular/common';
import { Component, inject, input } from '@angular/core';
import { CopPipe } from '../../../../shared/cop.pipe';
import { envioPorNumero } from '../../data-access/envios.api';

@Component({
    selector: 'app-remesa',
    imports: [CopPipe, DatePipe],
    template: `
    <div class="barra no-imprimir">
      <button class="boton fantasma" type="button" (click)="volver()">← Volver</button>
      <button class="boton" type="button" (click)="imprimir()">🖨️ Imprimir</button>
    </div>

    @if (envio(); as e) {
      <article class="tarjeta documento">
        <header>
          <div><span class="mascota">🐜</span> <b>Hormiguita Express</b><br /><small>Guía de transporte</small></div>
          <div class="numero">REMESA N.º<br /><b>{{ e.numeroRemesa }}</b></div>
        </header>
        <p class="fecha">Fecha: {{ e.fechaRegistro | date: 'dd/MM/yyyy h:mm a' }}</p>

        <div class="dos">
          <section>
            <h3>Remitente (origen)</h3>
            <p><b>{{ e.remitente.nombreCompleto }}</b></p>
            <p>{{ e.remitente.tipoDocumento }} {{ e.remitente.numeroDocumento }}</p>
            <p>{{ e.remitente.ciudadNombre }} — {{ e.remitente.direccion }}</p>
            <p>Tel. {{ e.remitente.telefono }}</p>
          </section>
          <section>
            <h3>Destinatario (destino)</h3>
            <p><b>{{ e.destinatario.nombreCompleto }}</b></p>
            <p>{{ e.destinatario.tipoDocumento }} {{ e.destinatario.numeroDocumento }}</p>
            <p>{{ e.destinatario.ciudadNombre }} — {{ e.destinatario.direccion }}</p>
            <p>Tel. {{ e.destinatario.telefono }}</p>
          </section>
        </div>

        <h3>Paquete</h3>
        <table>
          <tr><th>Peso</th><td>{{ e.paquete.pesoKg }} kg</td></tr>
          <tr><th>Dimensiones</th><td>{{ e.paquete.largoM }} × {{ e.paquete.anchoM }} × {{ e.paquete.altoM }} m</td></tr>
          <tr><th>Volumen</th><td>{{ e.paquete.volumenM3 }} m³</td></tr>
          <tr><th>Valor declarado</th><td>{{ e.paquete.valorDeclarado | cop }}</td></tr>
        </table>
        <p class="firma">Recibido por: ______________________</p>
      </article>
    } @else if (envio() === null) {
      <div class="aviso peligro">🐞 No encontramos la remesa {{ numero() }}.</div>
    } @else {
      <p>🐜 Cargando guía…</p>
    }
  `,
    styleUrl: './documento.css',
})
export class RemesaPage {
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
import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, effect, inject, signal, untracked } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { catchError, finalize, of } from 'rxjs';
import { mensajeDesdeError } from '../../../../core/notificaciones/mensaje-error';
import { NotificacionesStore } from '../../../../core/notificaciones/notificaciones.store';
import { CopPipe } from '../../../../shared/cop.pipe';
import { SoloPermitirDirective } from '../../../../shared/solo-permitir.directive';
import { EnviosApi } from '../../data-access/envios.api';
import { EnvioRespuesta, IntervinienteForm, PaqueteForm, intervinienteVacio, paqueteVacio } from '../../domain/envio.models';
import { aNumero, calcularLiquidacion } from '../../domain/liquidacion';
import { sinErrores, validarInterviniente, validarPaquete } from '../../domain/validaciones';
import { IntervinienteFormComponent } from './interviniente-form.component';
import { PanelLiquidacionComponent } from './panel-liquidacion.component';

const CLAVE_BORRADOR = 'hormiguita.borrador-envio';
const formatoMiles = new Intl.NumberFormat('es-CO', { maximumFractionDigits: 0 });

interface Borrador {
  remitente: IntervinienteForm;
  destinatario: IntervinienteForm;
  paquete: PaqueteForm;
}

@Component({
  selector: 'app-registro-envio',
  imports: [IntervinienteFormComponent, PanelLiquidacionComponent, SoloPermitirDirective, RouterLink, CopPipe],
  template: `
    <h1>Nuevo envío</h1>
    <p class="intro">La tortuga carga el paquete, la ardilla hace las cuentas y la hormiga lo lleva.</p>

    <ol class="pasos">
      @for (p of pasos; track p.titulo; let i = $index) {
        <li [class.activo]="i === paso()" [class.hecho]="i < paso()">
          <button type="button" [disabled]="i > paso()" (click)="irA(i)">
            <span class="circulo">{{ i < paso() ? '✓' : p.mascota }}</span>
            <span class="texto"><small>Paso {{ i + 1 }}</small>{{ p.titulo }}</span>
          </button>
        </li>
      }
    </ol>

    <form class="disposicion" (submit)="registrar($event)">
      <div class="columna">
        @switch (paso()) {
          @case (0) {
            <app-interviniente-form titulo="Remitente — a su nombre sale la factura" mascota="🐝"
              prefijo="rem" [(datos)]="remitente" [ciudades]="ciudades()" [errores]="erroresRemitente()"
              [mostrarTodos]="intentado(0)" />
          }
          @case (1) {
            <app-interviniente-form titulo="Destinatario" mascota="🦊"
              prefijo="des" [(datos)]="destinatario" [ciudades]="ciudades()" [errores]="erroresDestinatario()"
              [mostrarTodos]="intentado(1)" />
          }
          @case (2) {
            <section class="tarjeta">
              <h2><span class="mascota">🐢</span> Paquete</h2>
              <div class="rejilla">
                @for (c of camposPaquete; track c.campo) {
                  <div class="campo" [class.con-error]="errorPaquete(c.campo)">
                    <label [for]="'paq-' + c.campo">{{ c.etiqueta }}</label>
                    <input [id]="'paq-' + c.campo" [soloPermitir]="c.tipo" [attr.inputmode]="c.tipo === 'decimal' ? 'decimal' : 'numeric'"
                           [placeholder]="c.ejemplo" [value]="valorMostrado(c.campo)" (input)="actualizarPaquete(c.campo, $event)" />
                    @if (errorPaquete(c.campo); as msg) { <span class="error">{{ msg }}</span> }
                  </div>
                }
              </div>
            </section>
          }
        }

        @if (errorServidor(); as msg) {
          <div class="aviso peligro">🐞 {{ msg }}</div>
        }

        <div class="acciones">
          @if (paso() > 0) {
            <button class="boton fantasma" type="button" (click)="atras()">← Atrás</button>
          } @else {
            <button class="boton fantasma" type="button" (click)="limpiar()">Limpiar</button>
          }
          @if (paso() < pasos.length - 1) {
            <button class="boton" type="button" (click)="siguiente()">Siguiente →</button>
          } @else {
            <button class="boton" type="submit" [disabled]="enviando() || bloqueado()">
              {{ enviando() ? 'La hormiga está cargando…' : 'Confirmar venta 🐜' }}
            </button>
          }
        </div>
      </div>

      <app-panel-liquidacion [resultado]="liquidacion()" [tasaIva]="config()?.tasaIva ?? 0" />
    </form>

    @if (ventaConfirmada(); as v) {
      <div class="velo" (click)="cerrarConfirmacion()">
        <div class="modal tarjeta" role="dialog" aria-modal="true" (click)="$event.stopPropagation()">
          <div class="desfile" aria-hidden="true"><span class="caminando">🐜📦</span></div>
          <h2 class="titulo-modal">¡Venta registrada!</h2>
          <p class="sub">La hormiga ya tiene el paquete. Número de remesa:</p>
          <div class="remesa">{{ v.numeroRemesa }}</div>
          <p class="sub">{{ v.remitente.ciudadNombre }} → {{ v.destinatario.ciudadNombre }} · Total <b>{{ v.liquidacion.total | cop }}</b></p>
          <div class="botones-modal">
            <a class="boton fantasma" [routerLink]="['/documentos/remesa', v.numeroRemesa]">🖨️ Imprimir Remesa</a>
            <a class="boton secundario" [routerLink]="['/documentos/factura', v.numeroRemesa]">🧾 Generar Factura</a>
          </div>
          <button class="boton" type="button" (click)="cerrarConfirmacion()">🐢 Registrar otro envío</button>
        </div>
      </div>
    }
  `,
  styles: `
    .intro { color: var(--suave); margin-top: 0; margin-bottom: 1.6rem; }
    .pasos { list-style: none; display: flex; gap: .6rem; padding: 0; margin: 0 0 1.6rem; flex-wrap: wrap; }
    .pasos li { flex: 1; min-width: 180px; }
    .pasos button { width: 100%; display: flex; align-items: center; gap: .8rem; padding: .8rem 1rem;
      border-radius: 16px; border: 1px solid var(--borde); background: white; font: inherit;
      text-align: left; cursor: pointer; color: var(--suave); transition: all .2s; }
    .pasos button:disabled { cursor: default; opacity: .7; }
    .circulo { display: grid; place-items: center; width: 2.4rem; height: 2.4rem; border-radius: 12px;
      background: #f1eee7; font-size: 1.15rem; flex-shrink: 0; transition: all .2s; }
    .texto { display: flex; flex-direction: column; font-weight: 700; color: var(--tierra-osc); font-size: .95rem; }
    .texto small { font-weight: 500; font-size: .72rem; color: var(--suave); text-transform: uppercase; letter-spacing: .06em; }
    .activo button { border-color: var(--hoja); box-shadow: 0 0 0 4px rgba(47, 107, 85, .1); }
    .activo .circulo { background: var(--hoja-clara); }
    .hecho .circulo { background: var(--hoja); color: white; font-weight: 800; }
    .disposicion { display: grid; gap: 1.5rem; grid-template-columns: minmax(0, 1fr) 340px; align-items: start; }
    .columna { display: flex; flex-direction: column; gap: 1.25rem; }
    .acciones { display: flex; justify-content: space-between; gap: .8rem; }
    .velo { position: fixed; inset: 0; z-index: 40; display: grid; place-items: center; padding: 1rem;
      background: rgba(28, 43, 36, .45); backdrop-filter: blur(4px); animation: aparecer .2s ease-out; }
    .modal { width: min(480px, 100%); text-align: center; display: flex; flex-direction: column; gap: .8rem;
      box-shadow: var(--sombra-alta); animation: subir .25s ease-out; }
    .desfile { font-size: 2.6rem; }
    .titulo-modal { justify-content: center; font-size: 1.5rem; margin: 0; }
    .sub { color: var(--suave); margin: 0; }
    .remesa { font-size: 2.4rem; font-weight: 800; letter-spacing: .08em; color: var(--hoja);
      background: var(--hoja-clara); border-radius: 14px; padding: .5rem 1rem; }
    .botones-modal { display: grid; grid-template-columns: 1fr 1fr; gap: .6rem; }
    @keyframes aparecer { from { opacity: 0; } to { opacity: 1; } }
    @keyframes subir { from { opacity: 0; transform: translateY(12px); } to { opacity: 1; transform: none; } }
    @media (max-width: 900px) { .disposicion { grid-template-columns: 1fr; } }
  `,
})
export class RegistroEnvioPage {
  private readonly api = inject(EnviosApi);
  private readonly notificaciones = inject(NotificacionesStore);

  protected readonly pasos = [
    { titulo: 'Remitente', mascota: '🐝' },
    { titulo: 'Destinatario', mascota: '🦊' },
    { titulo: 'Paquete', mascota: '🐢' },
  ];

  protected readonly config = toSignal(this.api.configuracion().pipe(catchError(() => of(null))), { initialValue: null });
  protected readonly ciudades = toSignal(this.api.ciudades().pipe(catchError(() => of([]))), { initialValue: [] });

  private readonly borrador = leerBorrador();
  protected readonly remitente = signal<IntervinienteForm>(this.borrador?.remitente ?? intervinienteVacio());
  protected readonly destinatario = signal<IntervinienteForm>(this.borrador?.destinatario ?? intervinienteVacio());
  protected readonly paquete = signal<PaqueteForm>(this.borrador?.paquete ?? paqueteVacio());
  protected readonly paso = signal(0);
  private readonly intentos = signal<ReadonlySet<number>>(new Set());
  protected readonly enviando = signal(false);
  protected readonly errorServidor = signal<string | null>(null);
  protected readonly ventaConfirmada = signal<EnvioRespuesta | null>(null);

  protected readonly erroresRemitente = computed(() => validarInterviniente(this.remitente()));
  protected readonly erroresDestinatario = computed(() => validarInterviniente(this.destinatario()));
  protected readonly erroresPaquete = computed(() => validarPaquete(this.paquete()));

  protected readonly liquidacion = computed(() => {
    const c = this.config();
    if (!c || !sinErrores(this.erroresPaquete())) return null;
    const p = this.paquete();
    return calcularLiquidacion(
      { pesoKg: aNumero(p.pesoKg), largoM: aNumero(p.largoM), anchoM: aNumero(p.anchoM), altoM: aNumero(p.altoM), valorDeclarado: aNumero(p.valorDeclarado) },
      c,
    );
  });

  protected readonly bloqueado = computed(() => (this.liquidacion()?.bloqueos.length ?? 0) > 0);

  private readonly pasoValido = computed(() => [
    sinErrores(this.erroresRemitente()),
    sinErrores(this.erroresDestinatario()),
    sinErrores(this.erroresPaquete()) && this.liquidacion() !== null && !this.bloqueado(),
  ]);

  protected readonly camposPaquete: { campo: keyof PaqueteForm; etiqueta: string; tipo: 'decimal' | 'pesos'; ejemplo: string }[] = [
    { campo: 'largoM', etiqueta: 'Largo (m)', tipo: 'decimal', ejemplo: '0.4' },
    { campo: 'anchoM', etiqueta: 'Ancho (m)', tipo: 'decimal', ejemplo: '0.3' },
    { campo: 'altoM', etiqueta: 'Alto (m)', tipo: 'decimal', ejemplo: '0.2' },
    { campo: 'pesoKg', etiqueta: 'Peso (kg)', tipo: 'decimal', ejemplo: '4' },
    { campo: 'valorDeclarado', etiqueta: 'Valor declarado (COP)', tipo: 'pesos', ejemplo: '80.000' },
  ];

  constructor() {
    effect(() => {
      const borrador: Borrador = { remitente: this.remitente(), destinatario: this.destinatario(), paquete: this.paquete() };
      sessionStorage.setItem(CLAVE_BORRADOR, JSON.stringify(borrador));
      untracked(() => this.errorServidor.set(null));
    });
  }

  protected intentado(paso: number): boolean {
    return this.intentos().has(paso);
  }

  protected siguiente(): void {
    const actual = this.paso();
    this.intentos.update((s) => new Set(s).add(actual));
    if (!this.pasoValido()[actual]) return;
    this.paso.set(actual + 1);
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  protected atras(): void {
    this.paso.update((p) => Math.max(p - 1, 0));
  }

  protected irA(paso: number): void {
    if (paso < this.paso()) this.paso.set(paso);
  }

  protected valorMostrado(campo: keyof PaqueteForm): string {
    const valor = this.paquete()[campo];
    return campo === 'valorDeclarado' ? formatearMiles(valor) : valor;
  }

  protected actualizarPaquete(campo: keyof PaqueteForm, e: Event): void {
    const caja = e.target as HTMLInputElement;
    let valor = caja.value;
    if (campo === 'valorDeclarado') {
      valor = valor.replace(/\D/g, '');
      caja.value = formatearMiles(valor);
    }
    this.paquete.update((p) => ({ ...p, [campo]: valor }));
  }

  protected errorPaquete(campo: keyof PaqueteForm): string | undefined {
    return this.intentado(2) || this.paquete()[campo] ? this.erroresPaquete()[campo] : undefined;
  }

  protected limpiar(): void {
    this.remitente.set(intervinienteVacio());
    this.destinatario.set(intervinienteVacio());
    this.paquete.set(paqueteVacio());
    this.intentos.set(new Set());
    this.paso.set(0);
  }

  protected cerrarConfirmacion(): void {
    this.ventaConfirmada.set(null);
  }

  protected registrar(e: Event): void {
    e.preventDefault();
    this.intentos.update((s) => new Set(s).add(2));
    const primeroInvalido = this.pasoValido().findIndex((v) => !v);
    if (primeroInvalido >= 0) {
      this.paso.set(primeroInvalido);
      this.intentos.update((s) => new Set(s).add(primeroInvalido));
      return;
    }
    if (this.enviando()) return;

    this.enviando.set(true);
    const p = this.paquete();
    this.api
      .registrar({
        remitente: limpiarInterviniente(this.remitente()),
        destinatario: limpiarInterviniente(this.destinatario()),
        paquete: {
          pesoKg: aNumero(p.pesoKg),
          largoM: aNumero(p.largoM),
          anchoM: aNumero(p.anchoM),
          altoM: aNumero(p.altoM),
          valorDeclarado: aNumero(p.valorDeclarado),
        },
      })
      .pipe(finalize(() => this.enviando.set(false)))
      .subscribe({
        next: (envio) => {
          this.limpiar();
          this.ventaConfirmada.set(envio);
          this.notificaciones.exito(`¡Venta registrada! Remesa N.º ${envio.numeroRemesa}`);
        },
        error: (err: HttpErrorResponse) => this.errorServidor.set(mensajeDesdeError(err)),
      });
  }
}

function formatearMiles(digitos: string): string {
  return digitos ? formatoMiles.format(Number(digitos)) : '';
}

function limpiarInterviniente(d: IntervinienteForm) {
  return {
    ...d,
    primerNombre: d.primerNombre.trim(),
    segundoNombre: d.segundoNombre.trim() || null,
    primerApellido: d.primerApellido.trim(),
    segundoApellido: d.segundoApellido.trim() || null,
    direccion: d.direccion.trim(),
  };
}

function leerBorrador(): Borrador | null {
  try {
    const crudo = sessionStorage.getItem(CLAVE_BORRADOR);
    return crudo ? (JSON.parse(crudo) as Borrador) : null;
  } catch {
    return null;
  }
}
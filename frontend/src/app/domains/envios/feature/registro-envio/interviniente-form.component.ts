import { Component, computed, input, model, signal } from '@angular/core';
import { SoloPermitirDirective } from '../../../../shared/solo-permitir.directive';
import { Ciudad, IntervinienteForm, TIPOS_DOCUMENTO, TipoDocumento } from '../../domain/envio.models';
import { ErroresInterviniente, REGLAS_DOCUMENTO } from '../../domain/validaciones';

type CampoNombre = 'primerNombre' | 'segundoNombre' | 'primerApellido' | 'segundoApellido';

@Component({
  selector: 'app-interviniente-form',
  imports: [SoloPermitirDirective],
  template: `
    <section class="tarjeta">
      <h2><span class="mascota">{{ mascota() }}</span> {{ titulo() }}</h2>
      <div class="rejilla">
        <div class="campo">
          <label [for]="id('tipo')">Tipo de documento</label>
          <select [id]="id('tipo')" (change)="cambiarTipo(valor($event))">
            @for (t of tipos; track t.valor) {
              <option [value]="t.valor" [selected]="t.valor === datos().tipoDocumento">{{ t.texto }}</option>
            }
          </select>
        </div>

        <div class="campo" [class.con-error]="error('numeroDocumento')">
          <label [for]="id('doc')">Número de documento</label>
          <input [id]="id('doc')" [soloPermitir]="entradaDocumento()" maxlength="15"
                 [attr.inputmode]="entradaDocumento() === 'numeros' ? 'numeric' : 'text'"
                 [value]="datos().numeroDocumento" (input)="actualizar('numeroDocumento', $event)"
                 (blur)="tocar('numeroDocumento')" />
          @if (error('numeroDocumento'); as msg) { <span class="error">{{ msg }}</span> }
        </div>

        @for (c of camposNombre; track c.campo) {
          <div class="campo" [class.con-error]="error(c.campo)">
            <label [for]="id(c.campo)">{{ c.etiqueta }} @if (!c.obligatorio) { <span class="opcional">(opcional)</span> }</label>
            <input [id]="id(c.campo)" [soloPermitir]="'letras'" maxlength="40"
                   [value]="datos()[c.campo]" (input)="actualizar(c.campo, $event)" (blur)="tocar(c.campo)" />
            @if (error(c.campo); as msg) { <span class="error">{{ msg }}</span> }
          </div>
        }

        <div class="campo" [class.con-error]="error('ciudadCodigo')">
          <label [for]="id('ciudad')">Ciudad</label>
          <select [id]="id('ciudad')" (change)="actualizar('ciudadCodigo', $event)" (blur)="tocar('ciudadCodigo')">
            <option value="" [selected]="!datos().ciudadCodigo">— Elige una ciudad —</option>
            @for (c of ciudades(); track c.codigo) {
              <option [value]="c.codigo" [selected]="c.codigo === datos().ciudadCodigo">{{ c.nombre }} ({{ c.departamento }})</option>
            }
          </select>
          @if (error('ciudadCodigo'); as msg) { <span class="error">{{ msg }}</span> }
        </div>

        <div class="campo" [class.con-error]="error('direccion')">
          <label [for]="id('dir')">Dirección</label>
          <input [id]="id('dir')" [soloPermitir]="'direccion'" maxlength="120" placeholder="Calle 45 # 12-30"
                 [value]="datos().direccion" (input)="actualizar('direccion', $event)" (blur)="tocar('direccion')" />
          @if (error('direccion'); as msg) { <span class="error">{{ msg }}</span> }
        </div>

        <div class="campo" [class.con-error]="error('telefono')">
          <label [for]="id('tel')">Teléfono</label>
          <input [id]="id('tel')" [soloPermitir]="'numeros'" inputmode="numeric" maxlength="15"
                 [value]="datos().telefono" (input)="actualizar('telefono', $event)" (blur)="tocar('telefono')" />
          @if (error('telefono'); as msg) { <span class="error">{{ msg }}</span> }
        </div>
      </div>
    </section>
  `,
})
export class IntervinienteFormComponent {
  readonly titulo = input.required<string>();
  readonly mascota = input('🐜');
  readonly prefijo = input.required<string>();
  readonly ciudades = input.required<Ciudad[]>();
  readonly errores = input.required<ErroresInterviniente>();
  readonly mostrarTodos = input(false);
  readonly datos = model.required<IntervinienteForm>();

  protected readonly tipos = TIPOS_DOCUMENTO;
  protected readonly camposNombre: { campo: CampoNombre; etiqueta: string; obligatorio: boolean }[] = [
    { campo: 'primerNombre', etiqueta: 'Primer nombre', obligatorio: true },
    { campo: 'segundoNombre', etiqueta: 'Segundo nombre', obligatorio: false },
    { campo: 'primerApellido', etiqueta: 'Primer apellido', obligatorio: true },
    { campo: 'segundoApellido', etiqueta: 'Segundo apellido', obligatorio: false },
  ];

  private readonly tocados = signal<ReadonlySet<keyof IntervinienteForm>>(new Set());

  protected readonly entradaDocumento = computed(() => REGLAS_DOCUMENTO[this.datos().tipoDocumento].entrada);

  protected id(campo: string): string {
    return `${this.prefijo()}-${campo}`;
  }

  protected valor(e: Event): string {
    return (e.target as HTMLInputElement | HTMLSelectElement).value;
  }

  protected actualizar(campo: keyof IntervinienteForm, e: Event): void {
    const valor = this.valor(e);
    this.datos.update((d) => ({ ...d, [campo]: valor }));
  }

  protected cambiarTipo(tipo: string): void {
    this.datos.update((d) => ({ ...d, tipoDocumento: tipo as TipoDocumento, numeroDocumento: '' }));
  }

  protected tocar(campo: keyof IntervinienteForm): void {
    this.tocados.update((s) => new Set(s).add(campo));
  }

  protected error(campo: keyof IntervinienteForm): string | undefined {
    return this.mostrarTodos() || this.tocados().has(campo) ? this.errores()[campo] : undefined;
  }
}
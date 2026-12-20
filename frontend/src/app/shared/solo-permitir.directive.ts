import { Directive, ElementRef, inject, input } from '@angular/core';

export type TipoEntrada = 'letras' | 'numeros' | 'decimal' | 'alfanumerico' | 'direccion' | 'pesos';

const PERMITIDO: Record<TipoEntrada, RegExp> = {
  letras: /^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ ]*$/,
  numeros: /^[0-9]*$/,
  decimal: /^[0-9]*([.,][0-9]{0,3})?$/,
  alfanumerico: /^[A-Za-z0-9]*$/,
  direccion: /^[A-Za-z0-9ÁÉÍÓÚÜÑáéíóúüñ#\- ]*$/,
  pesos: /^[0-9.]*$/,
};

@Directive({
  selector: 'input[soloPermitir]',
  host: {
    '(beforeinput)': 'alEscribir($event)',
    '(paste)': 'alPegar($event)',
  },
})
export class SoloPermitirDirective {
  readonly soloPermitir = input.required<TipoEntrada>();
  private readonly el = inject<ElementRef<HTMLInputElement>>(ElementRef);

  protected alEscribir(evento: Event): void {
    const datos = (evento as InputEvent).data;
    if (datos && !this.quedariaValido(datos)) evento.preventDefault();
  }

  protected alPegar(evento: Event): void {
    const texto = (evento as ClipboardEvent).clipboardData?.getData('text') ?? '';
    if (!this.quedariaValido(texto)) evento.preventDefault();
  }

  private quedariaValido(nuevo: string): boolean {
    const caja = this.el.nativeElement;
    const inicio = caja.selectionStart ?? caja.value.length;
    const fin = caja.selectionEnd ?? inicio;
    const resultado = caja.value.slice(0, inicio) + nuevo + caja.value.slice(fin);
    return PERMITIDO[this.soloPermitir()].test(resultado);
  }
}
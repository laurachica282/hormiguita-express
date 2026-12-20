import { IntervinienteForm, PaqueteForm, TipoDocumento } from './envio.models';
import { aNumero } from './liquidacion';

const SOLO_LETRAS = /^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+( [A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+)*$/;
const DIRECCION = /^[A-Za-z0-9ÁÉÍÓÚÜÑáéíóúüñ#\- ]+$/;
const TELEFONO = /^[0-9]{7,15}$/;

export const REGLAS_DOCUMENTO: Record<TipoDocumento, { patron: RegExp; mensaje: string; entrada: 'numeros' | 'alfanumerico' }> = {
  CC: { patron: /^[0-9]{6,10}$/, mensaje: 'La cédula debe tener entre 6 y 10 dígitos.', entrada: 'numeros' },
  CE: { patron: /^[A-Za-z0-9]{6,12}$/, mensaje: 'Entre 6 y 12 letras o números.', entrada: 'alfanumerico' },
  NIT: { patron: /^[0-9]{9,10}$/, mensaje: 'El NIT debe tener 9 o 10 dígitos, sin puntos ni guion.', entrada: 'numeros' },
  Pasaporte: { patron: /^[A-Za-z0-9]{5,15}$/, mensaje: 'Entre 5 y 15 letras o números.', entrada: 'alfanumerico' },
};

export type ErroresInterviniente = Partial<Record<keyof IntervinienteForm, string>>;
export type ErroresPaquete = Partial<Record<keyof PaqueteForm, string>>;

export function validarInterviniente(d: IntervinienteForm): ErroresInterviniente {
  const e: ErroresInterviniente = {};

  if (!d.numeroDocumento) e.numeroDocumento = 'El número de documento es obligatorio.';
  else if (!REGLAS_DOCUMENTO[d.tipoDocumento].patron.test(d.numeroDocumento))
    e.numeroDocumento = REGLAS_DOCUMENTO[d.tipoDocumento].mensaje;

  letrasObligatorio(d.primerNombre, 'primerNombre', 'El primer nombre', e);
  letrasOpcional(d.segundoNombre, 'segundoNombre', e);
  letrasObligatorio(d.primerApellido, 'primerApellido', 'El primer apellido', e);
  letrasOpcional(d.segundoApellido, 'segundoApellido', e);

  if (!d.ciudadCodigo) e.ciudadCodigo = 'Selecciona una ciudad.';

  if (!d.direccion.trim()) e.direccion = 'La dirección es obligatoria.';
  else if (!DIRECCION.test(d.direccion.trim())) e.direccion = 'Solo letras, números, espacios, # y -.';

  if (!d.telefono) e.telefono = 'El teléfono es obligatorio.';
  else if (!TELEFONO.test(d.telefono)) e.telefono = 'Entre 7 y 15 dígitos, sin espacios.';

  return e;
}

export function validarPaquete(p: PaqueteForm): ErroresPaquete {
  const e: ErroresPaquete = {};
  const positivo = (campo: keyof PaqueteForm, nombre: string) => {
    if (!p[campo]) e[campo] = `${nombre} es obligatorio.`;
    else if (aNumero(p[campo]) <= 0) e[campo] = `${nombre} debe ser mayor que 0.`;
  };
  positivo('largoM', 'El largo');
  positivo('anchoM', 'El ancho');
  positivo('altoM', 'El alto');
  positivo('pesoKg', 'El peso');
  positivo('valorDeclarado', 'El valor declarado');
  return e;
}

export const sinErrores = (errores: object): boolean => Object.keys(errores).length === 0;

function letrasObligatorio(valor: string, campo: keyof IntervinienteForm, nombre: string, e: ErroresInterviniente): void {
  const v = valor.trim();
  if (!v) e[campo] = `${nombre} es obligatorio.`;
  else if (!SOLO_LETRAS.test(v)) e[campo] = 'Solo letras (se permiten tildes y ñ).';
}

function letrasOpcional(valor: string, campo: keyof IntervinienteForm, e: ErroresInterviniente): void {
  const v = valor.trim();
  if (v && !SOLO_LETRAS.test(v)) e[campo] = 'Solo letras (se permiten tildes y ñ).';
}
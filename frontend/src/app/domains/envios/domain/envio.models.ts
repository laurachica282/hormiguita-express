export type TipoDocumento = 'CC' | 'CE' | 'NIT' | 'Pasaporte';

export const TIPOS_DOCUMENTO: { valor: TipoDocumento; texto: string }[] = [
  { valor: 'CC', texto: 'Cédula de ciudadanía' },
  { valor: 'CE', texto: 'Cédula de extranjería' },
  { valor: 'NIT', texto: 'NIT' },
  { valor: 'Pasaporte', texto: 'Pasaporte' },
];

export interface Ciudad {
  codigo: string;
  nombre: string;
  departamento: string;
}

export interface RangoValorDeclarado {
  desde: number;
  hasta: number;
  porcentaje: number;
}

export interface ConfiguracionTarifas {
  tarifaBase: number;
  pesoBaseKg: number;
  valorKgAdicional: number;
  volumenMaximoM3: number;
  valorDeclaradoMaximo: number;
  tasaIva: number;
  rangosValorDeclarado: RangoValorDeclarado[];
}

export interface IntervinienteForm {
  tipoDocumento: TipoDocumento;
  numeroDocumento: string;
  primerNombre: string;
  segundoNombre: string;
  primerApellido: string;
  segundoApellido: string;
  ciudadCodigo: string;
  direccion: string;
  telefono: string;
}

export interface PaqueteForm {
  pesoKg: string;
  largoM: string;
  anchoM: string;
  altoM: string;
  valorDeclarado: string;
}

export const intervinienteVacio = (): IntervinienteForm => ({
  tipoDocumento: 'CC',
  numeroDocumento: '',
  primerNombre: '',
  segundoNombre: '',
  primerApellido: '',
  segundoApellido: '',
  ciudadCodigo: '',
  direccion: '',
  telefono: '',
});

export const paqueteVacio = (): PaqueteForm => ({ pesoKg: '', largoM: '', anchoM: '', altoM: '', valorDeclarado: '' });

export interface IntervinienteRespuesta {
  tipoDocumento: TipoDocumento;
  numeroDocumento: string;
  primerNombre: string;
  segundoNombre: string | null;
  primerApellido: string;
  segundoApellido: string | null;
  nombreCompleto: string;
  ciudadCodigo: string;
  ciudadNombre: string;
  direccion: string;
  telefono: string;
}

export interface EnvioRespuesta {
  numeroRemesa: number;
  fechaRegistro: string;
  registradoPor: string;
  remitente: IntervinienteRespuesta;
  destinatario: IntervinienteRespuesta;
  paquete: { pesoKg: number; largoM: number; anchoM: number; altoM: number; volumenM3: number; valorDeclarado: number };
  liquidacion: {
    kgAdicionales: number;
    valorBruto: number;
    porcentajeRecargo: number;
    cargoValorDeclarado: number;
    subtotal: number;
    porcentajeIva: number;
    iva: number;
    total: number;
  };
}

export interface EnvioResumen {
  numeroRemesa: number;
  fechaRegistro: string;
  origenCiudad: string;
  origenDireccion: string;
  destinoCiudad: string;
  destinoDireccion: string;
  pesoKg: number;
  valorDeclarado: number;
  total: number;
}
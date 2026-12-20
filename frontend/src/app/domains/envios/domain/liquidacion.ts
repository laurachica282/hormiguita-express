import { ConfiguracionTarifas } from './envio.models';

export interface DatosPaquete {
  pesoKg: number;
  largoM: number;
  anchoM: number;
  altoM: number;
  valorDeclarado: number;
}

export interface ResultadoLiquidacion {
  volumenM3: number;
  kgAdicionales: number;
  valorBruto: number;
  porcentajeRecargo: number;
  cargoValorDeclarado: number;
  subtotal: number;
  iva: number;
  total: number;
  bloqueos: string[];
}

export function calcularLiquidacion(p: DatosPaquete, c: ConfiguracionTarifas): ResultadoLiquidacion {
  const volumenM3 = redondear(p.largoM * p.anchoM * p.altoM, 6);
  const bloqueos: string[] = [];

  if (volumenM3 > c.volumenMaximoM3) {
    bloqueos.push(`El paquete mide ${volumenM3} m³ y el máximo es ${c.volumenMaximoM3} m³.`);
  }
  if (p.valorDeclarado > c.valorDeclaradoMaximo) {
    bloqueos.push(`El valor declarado supera el tope de ${c.valorDeclaradoMaximo.toLocaleString('es-CO')} COP.`);
  }

  const rango = c.rangosValorDeclarado.find((r) => p.valorDeclarado > r.desde && p.valorDeclarado <= r.hasta);
  if (!rango && bloqueos.length === 0 && p.valorDeclarado > 0) {
    bloqueos.push('No hay porcentaje configurado para ese valor declarado.');
  }

  const kgAdicionales = p.pesoKg > c.pesoBaseKg ? Math.ceil(redondear(p.pesoKg - c.pesoBaseKg, 3)) : 0;
  const valorBruto = redondear(c.tarifaBase + kgAdicionales * c.valorKgAdicional);
  const porcentajeRecargo = rango?.porcentaje ?? 0;
  const cargoValorDeclarado = redondear((valorBruto * porcentajeRecargo) / 100);
  const subtotal = redondear(valorBruto + cargoValorDeclarado);
  const iva = redondear((subtotal * c.tasaIva) / 100);

  return {
    volumenM3,
    kgAdicionales,
    valorBruto,
    porcentajeRecargo,
    cargoValorDeclarado,
    subtotal,
    iva,
    total: redondear(subtotal + iva),
    bloqueos,
  };
}

export function redondear(valor: number, decimales = 2): number {
  const factor = 10 ** decimales;
  return Math.round((valor + Number.EPSILON) * factor) / factor;
}

export function aNumero(texto: string): number {
  const n = Number.parseFloat(texto.replace(',', '.'));
  return Number.isFinite(n) ? n : 0;
}
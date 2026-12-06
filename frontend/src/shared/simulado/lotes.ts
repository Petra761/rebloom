/*
 * Fotos, IA (clasificación y transcripción) y lotes del modo simulado
 * (docs/arquitectura/contrato.md). La "IA" simulada no mira la foto ni escucha
 * el audio: con foto sugiere cartón, con texto busca palabras y al dictar
 * devuelve una frase fija. Son datos de prueba, nunca resultados de la IA real.
 * Para mostrar los otros casos se puede forzar el resultado guardando en
 * localStorage "rebloom.simulado.ia" = NEED_NEW_PHOTO | UNRECOGNIZED | NO_DISPONIBLE.
 */
import type { Respuesta } from '../http/cliente'
import {
  ajustes,
  error,
  esRespuesta,
  exigirRol,
  leerLista,
  texto,
  type Manejador,
  type RutaSimulada,
} from './base'

const CLAVE_FOTOS = 'rebloom.simulado.fotos'
const CLAVE_LOTES = 'rebloom.simulado.lotes'
export const CLAVE_FORZAR_IA = 'rebloom.simulado.ia'

const MATERIALES = ['PET', 'CARDBOARD', 'MIXED', 'CONTAMINATED', 'UNKNOWN']
const CONTAMINACIONES = ['NONE', 'POSSIBLE', 'VISIBLE']
const UNIDADES = ['KG', 'BAG', 'BOX', 'SACK']

type LoteGuardado = {
  id: string
  generadorId: string
  fotoId: string
  clasificacionId: string | null
  material: string
  contaminacion: string
  descripcion: string
  cantidad: { valor: number; unidad: string }
  kgDeclarados: number | null
  ubicacion: { lat: number; lng: number }
  publicadoEn: string
}

const subirFoto: Manejador = ({ token, id }) => {
  const cuenta = exigirRol(token, 'GENERATOR')
  if (esRespuesta(cuenta)) return cuenta
  if (!id) return error(400, 'foto_invalida')
  const fotos = leerLista<string>(CLAVE_FOTOS)
  if (!fotos.includes(id)) localStorage.setItem(CLAVE_FOTOS, JSON.stringify([...fotos, id]))
  return { status: 201, datos: { id, recibidaEn: new Date().toISOString() } }
}

/** Textos que "redacta" la IA simulada, en el idioma pedido. */
const REDACCION = {
  es: {
    PET: [
      'Botellas plásticas, se ven secas',
      'Se ven botellas de plástico juntas',
      'Aplástalas para que ocupen menos',
    ],
    CARDBOARD: [
      'Cajas secas y aplastadas',
      'Se ven cajas apiladas, sin restos de comida',
      'Mantenlas dobladas hasta el retiro',
    ],
    MIXED: [
      'Material mezclado',
      'Hay más de un tipo de material junto',
      'Si puedes, sepáralo por tipo',
    ],
  },
  en: {
    PET: [
      'Plastic bottles, they look dry',
      'Plastic bottles can be seen together',
      'Crush them so they take less space',
    ],
    CARDBOARD: [
      'Dry, flattened boxes',
      'Stacked boxes, no food residue',
      'Keep them folded until pickup',
    ],
    MIXED: [
      'Mixed material',
      'More than one kind of material together',
      'If you can, sort it by type',
    ],
  },
} as const

function materialDelTexto(descripcion: string): 'PET' | 'CARDBOARD' | 'MIXED' | null {
  const t = descripcion.toLowerCase()
  if (/mezcl|mixed|varios|revuelto/.test(t)) return 'MIXED'
  if (/botell|pet|pl[aá]stic|bottle/.test(t)) return 'PET'
  if (/cart[oó]n|caja|cardboard|box/.test(t)) return 'CARDBOARD'
  return null
}

function contaminacionDelTexto(descripcion: string) {
  const t = descripcion.toLowerCase()
  if (/algo suci|poco suci|h[uú]med|a bit dirty|wet/.test(t)) return 'POSSIBLE'
  if (/suci|comida|grasa|dirty|food|grease/.test(t)) return 'VISIBLE'
  return 'NONE'
}

const clasificar: Manejador = ({ datos, token }) => {
  const cuenta = exigirRol(token, 'GENERATOR')
  if (esRespuesta(cuenta)) return cuenta
  const d = (datos ?? {}) as Record<string, unknown>
  const fotoId = texto(d.fotoId) || null
  const descripcion = texto(d.descripcion)
  if (!fotoId && !descripcion) return error(400, 'datos_invalidos', { campos: ['fotoId'] })
  const idioma = d.idioma === 'en' ? 'en' : 'es'

  const forzado = localStorage.getItem(CLAVE_FORZAR_IA)
  if (forzado === 'NO_DISPONIBLE') return error(503, 'ia_no_disponible')

  let resultado = 'OK'
  let material: 'PET' | 'CARDBOARD' | 'MIXED' | null = 'CARDBOARD'
  let confianza: number | null = 0.86
  if (descripcion && !fotoId) {
    material = materialDelTexto(descripcion)
    confianza = null
    if (!material) resultado = 'UNRECOGNIZED'
  }
  if (forzado === 'NEED_NEW_PHOTO' || forzado === 'UNRECOGNIZED') resultado = forzado
  if (resultado !== 'OK') material = null

  const [visto, observacion, recomendacion] = material ? REDACCION[idioma][material] : ['', '', '']
  // Con solo texto no hay nada "visto": se queda con el nombre del material.
  const estadoVisual = fotoId ? visto : visto.split(',')[0]
  return {
    status: 201,
    datos: {
      id: crypto.randomUUID(),
      fotoId,
      resultado,
      material: material ?? 'UNKNOWN',
      contaminacion: material ? contaminacionDelTexto(descripcion) : 'NONE',
      estadoVisual,
      confianza: material ? confianza : null,
      observaciones: observacion ? [observacion] : [],
      recomendacion,
      modelo: 'simulado/sin-ia',
    },
  }
}

/** Límite del audio a transcribir, como el backend. */
const LIMITE_AUDIO = 10 * 1024 * 1024

const FRASE_DICTADA = {
  es: 'Tengo cinco bolsas de botellas de soda aplastadas',
  en: 'I have five bags of crushed soda bottles',
} as const

const transcribir: Manejador = ({ datos, token }) => {
  const cuenta = exigirRol(token, 'GENERATOR')
  if (esRespuesta(cuenta)) return cuenta
  const d = (datos ?? {}) as Record<string, unknown>
  const audio = d.audio as { tamano?: number } | undefined
  const campos: string[] = []
  if (!audio?.tamano) campos.push('audio')
  if (d.idioma !== 'es' && d.idioma !== 'en') campos.push('idioma')
  if (campos.length) return error(400, 'datos_invalidos', { campos })
  if ((audio?.tamano ?? 0) > LIMITE_AUDIO) return error(413, 'audio_muy_grande')
  if (localStorage.getItem(CLAVE_FORZAR_IA) === 'NO_DISPONIBLE')
    return error(503, 'ia_no_disponible')
  const idioma = d.idioma as 'es' | 'en'
  return {
    status: 200,
    datos: { texto: FRASE_DICTADA[idioma], idioma, modelo: 'simulado/sin-ia' },
  }
}

/** Redondea a una cuadrícula de unos 200 m, como el backend. */
const aproximar = (v: number) => Math.round(v / 0.002) * 0.002

function resumen(l: LoteGuardado) {
  return {
    id: l.id,
    estado: 'PUBLISHED',
    material: l.material,
    contaminacion: l.contaminacion,
    fotoUrl: `/api/lotes/fotos/${l.fotoId}`,
    cantidad: l.cantidad,
    kgDeclarados: l.kgDeclarados,
    valorEstimado: null,
    ubicacionAproximada: {
      lat: aproximar(l.ubicacion.lat),
      lng: aproximar(l.ubicacion.lng),
      radioMetros: 300,
    },
    publicadoEn: l.publicadoEn,
  }
}

function detalle(l: LoteGuardado) {
  return {
    ...resumen(l),
    descripcion: l.descripcion,
    ubicacionExacta: l.ubicacion,
    reserva: null,
    recepcion: null,
    clasificacion: null,
    version: 1,
  }
}

const crearLote: Manejador = ({ datos, token }) => {
  const cuenta = exigirRol(token, 'GENERATOR')
  if (esRespuesta(cuenta)) return cuenta
  const d = (datos ?? {}) as Record<string, unknown>
  const cantidad = (d.cantidad ?? {}) as Record<string, unknown>
  const ubicacion = (d.ubicacion ?? {}) as Record<string, unknown>

  const campos: string[] = []
  if (!texto(d.id)) campos.push('id')
  if (!texto(d.fotoId)) campos.push('fotoId')
  if (!MATERIALES.includes(d.material as string)) campos.push('material')
  if (!CONTAMINACIONES.includes(d.contaminacion as string)) campos.push('contaminacion')
  if (typeof cantidad.valor !== 'number' || cantidad.valor <= 0) campos.push('cantidad.valor')
  if (!UNIDADES.includes(cantidad.unidad as string)) campos.push('cantidad.unidad')
  if (typeof ubicacion.lat !== 'number' || typeof ubicacion.lng !== 'number')
    campos.push('ubicacion')
  if (campos.length) return error(400, 'datos_invalidos', { campos })

  const lotes = leerLista<LoteGuardado>(CLAVE_LOTES)
  // Misma clave, misma respuesta: un reintento desde la cola no duplica el lote.
  const existente = lotes.find((l) => l.id === d.id)
  if (existente) return { status: 201, datos: detalle(existente) }
  // Como el backend: la foto tiene que haber llegado antes (la cola respeta el orden).
  if (!leerLista<string>(CLAVE_FOTOS).includes(texto(d.fotoId))) return error(404, 'no_encontrado')

  const lote: LoteGuardado = {
    id: texto(d.id),
    generadorId: cuenta.id,
    fotoId: texto(d.fotoId),
    clasificacionId: texto(d.clasificacionId) || null,
    material: d.material as string,
    contaminacion: d.contaminacion as string,
    descripcion: texto(d.descripcion),
    cantidad: { valor: cantidad.valor as number, unidad: cantidad.unidad as string },
    kgDeclarados: typeof d.kgDeclarados === 'number' ? d.kgDeclarados : null,
    ubicacion: { lat: ubicacion.lat as number, lng: ubicacion.lng as number },
    publicadoEn: new Date().toISOString(),
  }
  localStorage.setItem(CLAVE_LOTES, JSON.stringify([...lotes, lote]))
  return { status: 201, datos: detalle(lote) }
}

const misLotes: Manejador = ({ token }) => {
  const cuenta = exigirRol(token, 'GENERATOR')
  if (esRespuesta(cuenta)) return cuenta
  const mios = leerLista<LoteGuardado>(CLAVE_LOTES)
    .filter((l) => l.generadorId === cuenta.id)
    .sort((a, b) => b.publicadoEn.localeCompare(a.publicadoEn))
  return { status: 200, datos: mios.map(resumen) }
}

const verLote: Manejador = ({ token, params }): Respuesta => {
  const cuenta = exigirRol(token, 'GENERATOR')
  if (esRespuesta(cuenta)) return cuenta
  const lote = leerLista<LoteGuardado>(CLAVE_LOTES).find(
    (l) => l.id === params[0] && l.generadorId === cuenta.id,
  )
  return lote ? { status: 200, datos: detalle(lote) } : error(404, 'no_encontrado')
}

export const RUTAS_LOTES: RutaSimulada[] = [
  { metodo: 'POST', patron: /^\/api\/lotes\/fotos$/, manejar: subirFoto },
  {
    metodo: 'POST',
    patron: /^\/api\/ia\/clasificaciones$/,
    manejar: clasificar,
    demora: () => ajustes.demoraIaMs,
  },
  {
    metodo: 'POST',
    patron: /^\/api\/ia\/transcripciones$/,
    manejar: transcribir,
    demora: () => ajustes.demoraIaMs,
  },
  { metodo: 'POST', patron: /^\/api\/lotes$/, manejar: crearLote },
  { metodo: 'GET', patron: /^\/api\/lotes\/mios$/, manejar: misLotes },
  { metodo: 'GET', patron: /^\/api\/lotes\/([\w-]+)$/, manejar: verLote },
]

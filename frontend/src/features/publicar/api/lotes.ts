import { enviar, pedir } from '../../../shared/http/cliente'
import { actualizarBorrador } from '../hooks/borrador'
import type { BorradorLote, Clasificacion, FotoRecibida, LoteCreado, Transcripcion } from '../types'
import { crearLoteDto } from './equivalencias'

/**
 * POST /api/lotes/fotos, si la foto aún no salió del teléfono.
 * Sin red queda en la cola (el lote irá detrás). Devuelve el borrador actualizado
 * o el código de error si el servidor rechazó la foto.
 */
export async function subirFotoSiFalta(
  b: BorradorLote,
): Promise<{ borrador: BorradorLote } | { codigo: string }> {
  if (!b.foto || !b.fotoId || b.fotoEstado !== 'local') return { borrador: b }
  const r = await enviar<FotoRecibida>({
    metodo: 'POST',
    ruta: '/api/lotes/fotos',
    id: b.fotoId,
    cuerpo: [
      { nombre: 'foto', valor: b.foto, nombreArchivo: `${b.fotoId}.jpg` },
      { nombre: 'idCliente', valor: b.fotoId },
      { nombre: 'capturadaEn', valor: new Date().toISOString() },
    ],
  })
  if (r.estado === 'error') return { codigo: r.codigo }
  const fotoEstado = r.estado === 'pendiente' ? 'en_cola' : 'enviada'
  return { borrador: await actualizarBorrador({ fotoEstado }) }
}

export type ResultadoClasificacion =
  { estado: 'ok'; clasificacion: Clasificacion } | { estado: 'error'; codigo: string }

/** POST /api/ia/clasificaciones con la foto o con el texto. Necesita red: no se encola. */
export async function clasificar(entrada: {
  fotoId?: string
  descripcion?: string
  idioma: 'es' | 'en'
}): Promise<ResultadoClasificacion> {
  const r = await pedir<Clasificacion>({
    metodo: 'POST',
    ruta: '/api/ia/clasificaciones',
    datos: entrada,
    encolable: false,
  })
  if (r.estado === 'enviado') return { estado: 'ok', clasificacion: r.datos }
  if (r.estado === 'error') return { estado: 'error', codigo: r.codigo }
  return { estado: 'error', codigo: 'ia_no_disponible' }
}

export type ResultadoTranscripcion =
  { estado: 'ok'; texto: string } | { estado: 'error'; codigo: string }

/**
 * POST /api/ia/transcripciones: pasa el audio dictado a texto. Necesita red: no se encola.
 * El backend reconoce el formato por la extensión del nombre del archivo.
 */
export async function transcribir(
  audio: Blob,
  extension: string,
  idioma: 'es' | 'en',
): Promise<ResultadoTranscripcion> {
  const r = await enviar<Transcripcion>({
    metodo: 'POST',
    ruta: '/api/ia/transcripciones',
    encolable: false,
    cuerpo: [
      { nombre: 'audio', valor: audio, nombreArchivo: `voz.${extension}` },
      { nombre: 'idioma', valor: idioma },
    ],
  })
  if (r.estado === 'enviado') return { estado: 'ok', texto: r.datos.texto ?? '' }
  if (r.estado === 'error') return { estado: 'error', codigo: r.codigo }
  return { estado: 'error', codigo: 'ia_no_disponible' }
}

export type ResultadoPublicacion =
  { estado: 'publicado' | 'pendiente'; loteId: string } | { estado: 'error'; codigo: string }

/**
 * Publica el borrador: primero la foto (si falta subirla) y después POST /api/lotes.
 * Sin red las dos quedan en la cola, en ese orden. Al terminar, borra el borrador.
 */
export async function publicarBorrador(
  b: BorradorLote,
  ubicacion: { lat: number; lng: number },
  descripcion: string,
): Promise<ResultadoPublicacion> {
  const foto = await subirFotoSiFalta(b)
  if ('codigo' in foto) return { estado: 'error', codigo: foto.codigo }
  // El contrato exige la foto; las pantallas no dejan publicar sin ella.
  const { fotoId } = foto.borrador
  if (!fotoId) return { estado: 'error', codigo: 'datos_invalidos' }

  const r = await pedir<LoteCreado>({
    metodo: 'POST',
    ruta: '/api/lotes',
    id: b.id,
    datos: crearLoteDto({ ...foto.borrador, fotoId }, ubicacion, descripcion),
  })
  if (r.estado === 'error') return { estado: 'error', codigo: r.codigo }
  // El borrador lo descarta la pantalla "Publicado" al abrirse: si se descartara
  // aquí, la pantalla del paso vería que no hay borrador y volvería a la cámara.
  return { estado: r.estado === 'pendiente' ? 'pendiente' : 'publicado', loteId: b.id }
}

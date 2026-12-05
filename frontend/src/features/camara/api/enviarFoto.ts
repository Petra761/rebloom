import { enviar } from '../../../shared/http/cliente'
import type { FotoRecibida } from '../types'

/** POST /api/lotes/fotos según docs/arquitectura/contrato.md. */
export function enviarFoto(foto: Blob) {
  const id = crypto.randomUUID()
  return enviar<FotoRecibida>({
    metodo: 'POST',
    ruta: '/api/lotes/fotos',
    id,
    cuerpo: [
      { nombre: 'foto', valor: foto, nombreArchivo: `${id}.jpg` },
      { nombre: 'idCliente', valor: id },
      { nombre: 'capturadaEn', valor: new Date().toISOString() },
    ],
  })
}

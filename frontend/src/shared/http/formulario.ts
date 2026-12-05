import type { CampoGuardado } from '../offline/db'

export function aFormData(campos: CampoGuardado[]): FormData {
  const datos = new FormData()
  for (const c of campos) {
    if (typeof c.valor === 'string') datos.append(c.nombre, c.valor)
    else datos.append(c.nombre, c.valor, c.nombreArchivo)
  }
  return datos
}

/** Lee el `codigo` de un ProblemDetails; si no hay, usa el estado HTTP. */
export async function leerCodigoDeError(respuesta: Response): Promise<string> {
  try {
    const cuerpo = (await respuesta.json()) as { codigo?: string }
    if (cuerpo.codigo) return cuerpo.codigo
  } catch {
    // Sin cuerpo JSON.
  }
  return `http_${respuesta.status}`
}

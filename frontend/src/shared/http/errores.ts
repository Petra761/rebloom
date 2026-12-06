/**
 * Códigos de error del contrato (docs/arquitectura/contrato.md, "Errores")
 * más los que produce el propio cliente. Cada uno tiene su texto en
 * common/{es,en}.json, bajo "errores".
 */
export const CODIGOS_ERROR = [
  'datos_invalidos',
  'foto_invalida',
  'no_autenticado',
  'credenciales_invalidas',
  'sin_permiso',
  'no_encontrado',
  'email_en_uso',
  'lote_no_disponible',
  'transicion_invalida',
  'clave_en_uso',
  'foto_muy_grande',
  'audio_muy_grande',
  'formato_no_soportado',
  'ia_no_disponible',
  // Del cliente: sin red y la acción no se puede encolar, o el servidor no respondió.
  'sin_conexion',
  'servidor_no_disponible',
] as const

export type CodigoError = (typeof CODIGOS_ERROR)[number]

/** Clave i18n del mensaje de un código; los desconocidos usan un mensaje general. */
export function claveDeError(codigo: string): `errores.${string}` {
  return (CODIGOS_ERROR as readonly string[]).includes(codigo)
    ? `errores.${codigo}`
    : 'errores.desconocido'
}

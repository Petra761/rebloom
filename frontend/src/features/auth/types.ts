import type { Rol } from '../../shared/sesion/sesion'

/** Roles que se pueden elegir al registrarse (el contrato no permite ADMIN). */
export type RolDeRegistro = Exclude<Rol, 'ADMIN'>

/** RegistroDto del contrato. */
export type RegistroDto = {
  nombre: string
  email: string
  contrasena: string
  rol: RolDeRegistro
  idioma: 'es' | 'en'
  centro?: {
    nombre: string
    zona: string
    ubicacion: { lat: number; lng: number }
  }
}

/** Rol en la dirección de la pantalla de datos (/registro/negocio, ...). */
export const ROL_EN_RUTA = {
  negocio: 'GENERATOR',
  reciclador: 'RECYCLER',
  centro: 'COLLECTION_CENTER',
} as const satisfies Record<string, RolDeRegistro>

export type RolEnRuta = keyof typeof ROL_EN_RUTA

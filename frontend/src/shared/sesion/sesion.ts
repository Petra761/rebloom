import { useSyncExternalStore } from 'react'
import { borrarDatosLocales } from '../offline/db'

/** Roles del contrato (docs/arquitectura/contrato.md, "Códigos fijos"). */
export type Rol = 'GENERATOR' | 'RECYCLER' | 'COLLECTION_CENTER' | 'ADMIN'

export type Usuario = {
  id: string
  nombre: string
  rol: Rol
  idioma: 'es' | 'en'
  centroId: string | null
}

/** SesionDto del contrato. */
export type Sesion = {
  token: string
  /** ISO 8601 UTC. */
  expiraEn: string
  usuario: Usuario
}

const CLAVE = 'rebloom.sesion'
/** Último usuario que entró en este teléfono: si cambia, se borran sus datos. */
const CLAVE_ULTIMO = 'rebloom.ultimo-usuario'

function vigente(s: Sesion | null): Sesion | null {
  return s && Date.parse(s.expiraEn) > Date.now() ? s : null
}

function leerGuardada(): Sesion | null {
  try {
    const texto = localStorage.getItem(CLAVE)
    return texto ? vigente(JSON.parse(texto) as Sesion) : null
  } catch {
    return null
  }
}

let actual = leerGuardada()
const oyentes = new Set<() => void>()

function cambiar(nueva: Sesion | null) {
  actual = nueva
  if (nueva) localStorage.setItem(CLAVE, JSON.stringify(nueva))
  else localStorage.removeItem(CLAVE)
  for (const avisar of oyentes) avisar()
}

/** Sesión vigente, o null si no hay o ya venció. */
export function obtenerSesion(): Sesion | null {
  if (actual && !vigente(actual)) cambiar(null)
  return actual
}

export function obtenerToken(): string | null {
  return obtenerSesion()?.token ?? null
}

/**
 * Guarda la sesión recibida al entrar o registrarse.
 * Si entra otro usuario, borra lo que dejó el anterior (cola y copias).
 */
export async function guardarSesion(sesion: Sesion) {
  const ultimo = localStorage.getItem(CLAVE_ULTIMO)
  if (ultimo && ultimo !== sesion.usuario.id) await borrarDatosLocales()
  localStorage.setItem(CLAVE_ULTIMO, sesion.usuario.id)
  cambiar(sesion)
}

/**
 * El servidor respondió 401: el token venció. Se pide entrar otra vez,
 * pero la cola se conserva para enviarla cuando vuelva el mismo usuario.
 */
export function expirarSesion() {
  cambiar(null)
}

/**
 * Cierre de sesión pedido por el usuario: borra el token y todos los datos del teléfono.
 * `envolver` permite aplicar el cambio dentro de una View Transition.
 */
export async function cerrarSesion(envolver: (cambio: () => void) => void = (c) => c()) {
  await borrarDatosLocales()
  localStorage.removeItem(CLAVE_ULTIMO)
  envolver(() => cambiar(null))
}

function suscribir(avisar: () => void) {
  oyentes.add(avisar)
  return () => oyentes.delete(avisar)
}

export function useSesion(): Sesion | null {
  return useSyncExternalStore(suscribir, obtenerSesion)
}

/** Pantalla de inicio de cada rol. */
export function rutaInicio(rol: Rol): string {
  switch (rol) {
    case 'RECYCLER':
      return '/oportunidades'
    case 'COLLECTION_CENTER':
      return '/centro'
    default:
      return '/negocio'
  }
}

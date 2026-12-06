import { pedir, type ResultadoEnvio } from '../../../shared/http/cliente'
import { procesarCola } from '../../../shared/offline/sincronizador'
import { guardarSesion, type Sesion } from '../../../shared/sesion/sesion'
import type { RegistroDto } from '../types'

/** Guarda la sesión y retoma la cola que haya quedado esperando al usuario. */
async function alRecibir(r: ResultadoEnvio<Sesion>) {
  if (r.estado === 'enviado') {
    await guardarSesion(r.datos)
    void procesarCola()
  }
  return r
}

/** POST /api/auth/login. Sin red no se encola: se avisa. */
export async function entrar(email: string, contrasena: string) {
  return alRecibir(
    await pedir<Sesion>({
      metodo: 'POST',
      ruta: '/api/auth/login',
      datos: { email, contrasena },
      encolable: false,
    }),
  )
}

/** POST /api/auth/registro. Sin red no se encola: se avisa. */
export async function registrar(datos: RegistroDto) {
  return alRecibir(
    await pedir<Sesion>({ metodo: 'POST', ruta: '/api/auth/registro', datos, encolable: false }),
  )
}

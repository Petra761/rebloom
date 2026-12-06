import { useState, type FormEvent } from 'react'
import { useTranslation } from 'react-i18next'
import { Aviso, Boton, CampoTexto, EnlaceBoton, Logo } from '../../../components'
import { MODO_SIMULADO } from '../../../shared/http/cliente'
import { claveDeError } from '../../../shared/http/errores'
import { useNavegar } from '../../../shared/movimiento/transiciones'
import { useConexion } from '../../../shared/offline/useConexion'
import { rutaInicio } from '../../../shared/sesion/sesion'
import { CONTRASENA_DEMO } from '../../../shared/simulado/simulado'
import { entrar } from '../api/auth'
import './auth.css'

/** Inicio de sesión (prototipo "Acceso · inicio de sesión"). Sin red se deshabilita con aviso. */
export function EntrarPage() {
  const { t } = useTranslation('auth')
  const enLinea = useConexion()
  const navegar = useNavegar()
  const [email, setEmail] = useState('')
  const [contrasena, setContrasena] = useState('')
  const [enviando, setEnviando] = useState(false)
  // Cada intento fallido remonta el aviso y los campos para que vuelvan a sacudirse.
  const [error, setError] = useState<{ codigo: string; intento: number }>()

  async function alEnviar(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    setEnviando(true)
    const r = await entrar(email.trim(), contrasena)
    setEnviando(false)
    if (r.estado === 'enviado') navegar(rutaInicio(r.datos.usuario.rol), 'avanzar', true)
    else if (r.estado === 'error')
      setError((anterior) => ({ codigo: r.codigo, intento: (anterior?.intento ?? 0) + 1 }))
  }

  const credenciales = error?.codigo === 'credenciales_invalidas'

  return (
    <form className="pagina pagina-movil auth" onSubmit={alEnviar}>
      <Logo etiqueta={t('app.nombre', { ns: 'common' })} className="auth-logo" animado />
      <h1 className="pagina-titulo auth-titulo" tabIndex={-1} data-titulo-pagina="">
        {t('entrar.titulo')}
      </h1>

      <div className="pagina-contenido">
        {!enLinea && (
          <Aviso tipo="alerta" icono="sin-conexion">
            {t('entrar.sin_conexion')}
          </Aviso>
        )}
        {error && (
          <Aviso key={error.intento} tipo="error">
            {t(claveDeError(error.codigo), { ns: 'common' })}
          </Aviso>
        )}

        <CampoTexto
          key={`email-${error?.intento ?? 0}`}
          etiqueta={t('entrar.correo')}
          id="email"
          name="email"
          type="email"
          autoComplete="username"
          spellCheck={false}
          enterKeyHint="next"
          required
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          invalido={credenciales}
        />
        <CampoTexto
          key={`contrasena-${error?.intento ?? 0}`}
          etiqueta={t('entrar.contrasena')}
          id="current-password"
          name="password"
          type="password"
          autoComplete="current-password"
          enterKeyHint="done"
          required
          value={contrasena}
          onChange={(e) => setContrasena(e.target.value)}
          invalido={credenciales}
        />

        {MODO_SIMULADO && (
          <Aviso tipo="info" icono="prueba" titulo={t('entrar.demo_titulo')}>
            {t('entrar.demo_texto', { contrasena: CONTRASENA_DEMO })}
          </Aviso>
        )}
      </div>

      <div className="pagina-pie">
        <Boton type="submit" variante="principal" disabled={!enLinea} cargando={enviando}>
          {t('entrar.boton')}
        </Boton>
        <EnlaceBoton a="/registro" variante="texto">
          {t('entrar.crear_cuenta')}
        </EnlaceBoton>
      </div>
    </form>
  )
}

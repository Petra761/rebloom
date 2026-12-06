import { useState, type FormEvent } from 'react'
import { useTranslation } from 'react-i18next'
import { Navigate, useParams } from 'react-router'
import { Aviso, Boton, CampoTexto } from '../../../components'
import { claveDeError } from '../../../shared/http/errores'
import { useNavegar } from '../../../shared/movimiento/transiciones'
import { useConexion } from '../../../shared/offline/useConexion'
import { rutaInicio } from '../../../shared/sesion/sesion'
import { registrar } from '../api/auth'
import { CabeceraRegistro } from '../components/CabeceraRegistro'
import { CampoUbicacion } from '../components/CampoUbicacion'
import { useUbicacion } from '../../../shared/ubicacion/useUbicacion'
import { ROL_EN_RUTA, type RegistroDto, type RolEnRuta } from '../types'
import './auth.css'

/**
 * Registro, paso 2. Negocio y reciclador: nombre, correo y contraseña.
 * Centro de acopio: correo, contraseña, nombre del centro, zona y ubicación.
 */
export function RegistroDatosPage() {
  const { rol: enRuta } = useParams()
  if (!enRuta || !(enRuta in ROL_EN_RUTA)) return <Navigate to="/registro" replace />
  return <FormularioDatos rolEnRuta={enRuta as RolEnRuta} />
}

function FormularioDatos({ rolEnRuta }: { rolEnRuta: RolEnRuta }) {
  const { t, i18n } = useTranslation('auth')
  const enLinea = useConexion()
  const navegar = useNavegar()
  const { ubicacion, pedir: pedirUbicacion } = useUbicacion()
  const rol = ROL_EN_RUTA[rolEnRuta]
  const esCentro = rol === 'COLLECTION_CENTER'

  const [nombre, setNombre] = useState('')
  const [email, setEmail] = useState('')
  const [contrasena, setContrasena] = useState('')
  const [zona, setZona] = useState('')
  const [enviando, setEnviando] = useState(false)
  const [faltaUbicacion, setFaltaUbicacion] = useState(false)
  const [error, setError] = useState<{ codigo: string; intento: number }>()

  async function alEnviar(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    if (esCentro && ubicacion.estado !== 'lista') {
      setFaltaUbicacion(true)
      return
    }

    const datos: RegistroDto = {
      nombre: nombre.trim(),
      email: email.trim(),
      contrasena,
      rol,
      idioma: i18n.resolvedLanguage === 'en' ? 'en' : 'es',
    }
    if (esCentro && ubicacion.estado === 'lista') {
      datos.centro = {
        nombre: nombre.trim(),
        zona: zona.trim(),
        ubicacion: { lat: ubicacion.lat, lng: ubicacion.lng },
      }
    }

    setEnviando(true)
    const r = await registrar(datos)
    setEnviando(false)
    if (r.estado === 'enviado') navegar(rutaInicio(r.datos.usuario.rol), 'avanzar', true)
    else if (r.estado === 'error')
      setError((anterior) => ({ codigo: r.codigo, intento: (anterior?.intento ?? 0) + 1 }))
  }

  const intento = error?.intento ?? 0
  const emailEnUso = error?.codigo === 'email_en_uso'

  const campoNombre = (
    <CampoTexto
      etiqueta={t(
        esCentro
          ? 'registro.nombre_centro'
          : rol === 'GENERATOR'
            ? 'registro.nombre_negocio'
            : 'registro.nombre_persona',
      )}
      id="nombre"
      name={rol === 'RECYCLER' ? 'name' : 'organization'}
      autoComplete={rol === 'RECYCLER' ? 'name' : 'organization'}
      enterKeyHint="next"
      required
      value={nombre}
      onChange={(e) => setNombre(e.target.value)}
    />
  )

  return (
    <form className="pagina pagina-movil auth" onSubmit={alEnviar}>
      <CabeceraRegistro volverA={`/registro?rol=${rolEnRuta}`} paso={2} total={2} />
      <h1 className="pagina-titulo" tabIndex={-1} data-titulo-pagina="">
        {t('registro.datos_titulo')}
      </h1>

      <div className="pagina-contenido registro-datos">
        {!enLinea && (
          <Aviso tipo="alerta" icono="sin-conexion">
            {t('registro.sin_conexion')}
          </Aviso>
        )}
        {error && (
          <Aviso key={intento} tipo="error">
            {t(claveDeError(error.codigo), { ns: 'common' })}
          </Aviso>
        )}

        {!esCentro && campoNombre}
        <CampoTexto
          key={`email-${intento}`}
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
          invalido={emailEnUso}
        />
        <CampoTexto
          etiqueta={t('entrar.contrasena')}
          ayuda={t('registro.contrasena_ayuda')}
          id="new-password"
          name="new-password"
          type="password"
          autoComplete="new-password"
          minLength={8}
          enterKeyHint={esCentro ? 'next' : 'done'}
          required
          value={contrasena}
          onChange={(e) => setContrasena(e.target.value)}
        />
        {esCentro && (
          <>
            {campoNombre}
            <CampoTexto
              etiqueta={t('registro.zona')}
              id="zona"
              name="zona"
              autoComplete="address-level3"
              enterKeyHint="done"
              required
              value={zona}
              onChange={(e) => setZona(e.target.value)}
            />
            <CampoUbicacion
              ubicacion={ubicacion}
              onPedir={() => {
                setFaltaUbicacion(false)
                pedirUbicacion()
              }}
              error={faltaUbicacion ? t('ubicacion.falta') : undefined}
            />
          </>
        )}
      </div>

      <div className="pagina-pie">
        <Boton type="submit" variante="principal" disabled={!enLinea} cargando={enviando}>
          {t('registro.boton')}
        </Boton>
      </div>
    </form>
  )
}

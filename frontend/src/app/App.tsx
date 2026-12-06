import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import { Outlet } from 'react-router'
import {
  Banda,
  BarraApp,
  BotonIcono,
  DialogoConfirmacion,
  EstadoRed,
  Logo,
  SelectorIdioma,
} from '../components'
import { MODO_SIMULADO } from '../shared/http/cliente'
import { transicionar } from '../shared/movimiento/transiciones'
import { useFocoAlNavegar } from '../shared/movimiento/useFocoAlNavegar'
import { useConexion, usePendientes } from '../shared/offline/useConexion'
import { cerrarSesion, useSesion } from '../shared/sesion/sesion'
import './app.css'

export function App() {
  const { t } = useTranslation()
  const enLinea = useConexion()
  const sesion = useSesion()
  const pendientes = usePendientes()
  const [confirmando, setConfirmando] = useState(false)
  useFocoAlNavegar()

  // Al cerrar sesión, la pantalla de entrar llega como un "volver".
  function salir() {
    void cerrarSesion((cambio) => transicionar(cambio, 'volver'))
  }

  return (
    <div className="app">
      <BarraApp
        inicio={<Logo etiqueta={t('app.nombre')} animado />}
        fin={
          <>
            <EstadoRed />
            <SelectorIdioma />
            {sesion && (
              <BotonIcono
                icono="salir"
                etiqueta={t('sesion.cerrar')}
                onClick={() => (pendientes > 0 ? setConfirmando(true) : salir())}
              />
            )}
          </>
        }
      />
      {!enLinea && <Banda tipo="sin-conexion">{t('conexion.banda_sin_conexion')}</Banda>}
      {MODO_SIMULADO && <Banda tipo="prueba">{t('modo_prueba')}</Banda>}
      <main className="app-contenido">
        <Outlet />
      </main>
      <DialogoConfirmacion
        abierto={confirmando}
        titulo={t('sesion.confirmar_titulo')}
        textoCancelar={t('sesion.quedarse')}
        textoConfirmar={t('sesion.confirmar')}
        onCerrar={(confirmado) => {
          setConfirmando(false)
          if (confirmado) salir()
        }}
      >
        {t('sesion.confirmar_pendientes', { count: pendientes })}
      </DialogoConfirmacion>
    </div>
  )
}

import { useState, type FormEvent } from 'react'
import { useTranslation } from 'react-i18next'
import { useSearchParams } from 'react-router'
import { Boton, GrupoOpciones, type OpcionDeGrupo } from '../../../components'
import { useNavegar } from '../../../shared/movimiento/transiciones'
import { CabeceraRegistro } from '../components/CabeceraRegistro'
import { ROL_EN_RUTA, type RolEnRuta } from '../types'
import './auth.css'

const ICONO = { negocio: 'tienda', reciclador: 'camion', centro: 'peso' } as const

/** Registro, paso 1: "¿Quién eres?" con los tres roles como radios nativos. */
export function RegistroRolPage() {
  const { t } = useTranslation('auth')
  const navegar = useNavegar()
  const [parametros] = useSearchParams()
  const previo = parametros.get('rol')
  const [rol, setRol] = useState<RolEnRuta | undefined>(
    previo && previo in ROL_EN_RUTA ? (previo as RolEnRuta) : undefined,
  )

  const opciones: OpcionDeGrupo<RolEnRuta>[] = (Object.keys(ROL_EN_RUTA) as RolEnRuta[]).map(
    (valor) => ({
      valor,
      icono: ICONO[valor],
      etiqueta: t(`registro.roles.${ROL_EN_RUTA[valor]}`),
      descripcion: t(`registro.roles.${ROL_EN_RUTA[valor]}_descripcion`),
    }),
  )

  function alEnviar(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    if (rol) navegar(`/registro/${rol}`)
  }

  return (
    <form className="pagina pagina-movil auth" onSubmit={alEnviar}>
      <CabeceraRegistro volverA="/entrar" paso={1} total={2} />
      <h1 className="pagina-titulo" tabIndex={-1} data-titulo-pagina="">
        {t('registro.rol_titulo')}
      </h1>
      <div className="pagina-contenido registro-roles">
        <GrupoOpciones
          leyenda={<span className="visualmente-oculto">{t('registro.rol_leyenda')}</span>}
          nombre="rol"
          opciones={opciones}
          valor={rol}
          onCambiar={setRol}
          disposicion="lista"
        />
      </div>
      <div className="pagina-pie">
        <Boton type="submit" variante="principal" iconoFinal="flecha" disabled={!rol}>
          {t('registro.continuar')}
        </Boton>
      </div>
    </form>
  )
}

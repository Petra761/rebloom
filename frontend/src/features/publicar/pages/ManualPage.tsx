import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import { Aviso, Boton, Contador, GrupoOpciones, Icono } from '../../../components'
import { claveDeError } from '../../../shared/http/errores'
import { useNavegar } from '../../../shared/movimiento/transiciones'
import { useConexion } from '../../../shared/offline/useConexion'
import {
  contaminacionDe,
  CONTAMINACION_DE_LIMPIEZA,
  limpiezaDe,
  materialDe,
  TIPOS_DE_MATERIAL,
  UNIDAD_DE_ENVASE,
} from '../api/equivalencias'
import { FotoLote } from '../components/FotoLote'
import { LineaUbicacion } from '../components/LineaUbicacion'
import { PantallaPaso } from '../components/PantallaPaso'
import { guardarBorrador, nuevoBorrador, useBorrador } from '../hooks/borrador'
import { usePublicar } from '../hooks/usePublicar'
import type { BorradorLote, Envase, Limpieza, MaterialElegible } from '../types'
import './publicar.css'

const MATERIALES: { valor: MaterialElegible; icono: 'botella' | 'carton' | 'bolsa' | 'alerta' }[] =
  [
    { valor: 'PET', icono: 'botella' },
    { valor: 'CARDBOARD', icono: 'carton' },
    { valor: 'MIXED', icono: 'bolsa' },
    { valor: 'UNKNOWN', icono: 'alerta' },
  ]
const ENVASES: Envase[] = ['bolsa_grande', 'bolsa_chica', 'bolsa_yute', 'caja', 'saco']
const LIMPIEZAS: Limpieza[] = ['limpio', 'algo_sucio', 'sucio']

/**
 * Formulario manual en dos niveles (prototipo "Formulario manual"): alternativa
 * sin IA y camino sin conexión. Si la IA sugirió algo, empieza con eso para corregirlo.
 */
export function ManualPage() {
  const borrador = useBorrador()
  const [vacio] = useState(() => nuevoBorrador())
  if (borrador === undefined) return null
  return <Formulario borrador={borrador ?? vacio} />
}

function Formulario({ borrador }: { borrador: BorradorLote }) {
  const { t, i18n } = useTranslation('publicar')
  const enLinea = useConexion()
  const envio = usePublicar()
  const navegar = useNavegar()
  const conSugerencia = Boolean(borrador.material || borrador.clasificacion?.resultado === 'OK')

  const [material, setMaterial] = useState<MaterialElegible | undefined>(
    conSugerencia || borrador.clasificacion ? materialDe(borrador) : undefined,
  )
  const [tipo, setTipo] = useState(borrador.tipo)
  const [envase, setEnvase] = useState(borrador.envase)
  const [limpieza, setLimpieza] = useState<Limpieza | undefined>(
    borrador.contaminacion || borrador.clasificacion?.resultado === 'OK'
      ? limpiezaDe(contaminacionDe(borrador))
      : undefined,
  )
  const [valor, setValor] = useState(borrador.cantidad.valor)
  const [falta, setFalta] = useState(0)

  const tipos = material ? TIPOS_DE_MATERIAL[material] : undefined
  // Dentro de una frase el material va en minúscula, salvo la sigla PET.
  const enFrase = (m: MaterialElegible) =>
    m === 'PET' ? t('materiales.PET') : t(`materiales.${m}`).toLocaleLowerCase(i18n.language)

  function elegirMaterial(m: MaterialElegible) {
    setMaterial(m)
    if (!TIPOS_DE_MATERIAL[m]?.includes(tipo ?? '')) setTipo(undefined)
  }

  /** Guarda lo elegido y va a la cámara; al tomar la foto vuelve aquí. */
  async function tomarFoto() {
    await guardarBorrador({
      ...borrador,
      material,
      contaminacion: limpieza ? CONTAMINACION_DE_LIMPIEZA[limpieza] : undefined,
      tipo,
      envase,
      cantidad: { valor, unidad: envase ? UNIDAD_DE_ENVASE[envase] : borrador.cantidad.unidad },
      volverA: 'manual',
    })
    navegar('/negocio', 'volver')
  }

  async function publicar() {
    if (!borrador.foto) return void tomarFoto()
    if (!material || !envase || !limpieza) {
      setFalta((f) => f + 1)
      return
    }
    const completo: BorradorLote = {
      ...borrador,
      volverA: undefined,
      material,
      contaminacion: CONTAMINACION_DE_LIMPIEZA[limpieza],
      tipo,
      envase,
      cantidad: { valor, unidad: UNIDAD_DE_ENVASE[envase] },
    }
    await guardarBorrador(completo)
    const descripcion =
      borrador.descripcion ||
      [
        t(`manual.envases_plural.${envase}`, { count: valor }),
        tipo && material ? t(`manual.tipos.${material}.${tipo}`) : undefined,
      ]
        .filter(Boolean)
        .join(' · ')
    await envio.publicar(completo, descripcion)
  }

  // La clasificación dice de dónde se vino: de la foto (revisar) o del texto (interpretación).
  const volverA = borrador.clasificacion
    ? borrador.clasificacion.fotoId
      ? '/negocio/revisar'
      : '/negocio/interpretacion'
    : borrador.descripcion
      ? '/negocio/escribir'
      : '/negocio'

  return (
    <PantallaPaso
      volverA={volverA}
      titulo={t('manual.titulo')}
      onEnviar={(e) => {
        e.preventDefault()
        void publicar()
      }}
      pie={
        // El contrato exige una foto del lote: sin ella, el paso que sigue es tomarla.
        borrador.foto ? (
          <Boton
            type="submit"
            variante="principal"
            icono={enLinea ? undefined : 'reloj'}
            disabled={!envio.puedePublicar}
            cargando={envio.publicando}
          >
            {enLinea ? t('manual.publicar') : t('manual.publicar_sin_red')}
          </Boton>
        ) : (
          <Boton type="submit" variante="principal" icono="camara">
            {t('foto_requerida.tomar')}
          </Boton>
        )
      }
    >
      {!enLinea && (
        <Aviso tipo="alerta" icono="sin-conexion">
          {t('manual.sin_conexion_ia')}
        </Aviso>
      )}
      {envio.error && (
        <Aviso key={envio.error.intento} tipo="error">
          {t(claveDeError(envio.error.codigo), { ns: 'common' })}
        </Aviso>
      )}
      {falta > 0 && (
        <Aviso key={`falta-${falta}`} tipo="error">
          {t('manual.falta')}
        </Aviso>
      )}
      {borrador.foto && <FotoLote foto={borrador.foto} tamano="mini" />}

      <GrupoOpciones
        leyenda={t('manual.paso_material')}
        nombre="material"
        disposicion="cuadricula"
        valor={material}
        onCambiar={elegirMaterial}
        opciones={MATERIALES.map(({ valor, icono }) => ({
          valor,
          icono,
          etiqueta: t(`materiales.${valor}`),
          punteada: valor === 'UNKNOWN',
        }))}
      />

      {material && tipos && (
        <div className="manual-tipo" key={material}>
          <GrupoOpciones
            leyenda={t('manual.paso_tipo', { material: enFrase(material) })}
            nombre="tipo"
            disposicion="fichas"
            valor={tipo}
            onCambiar={setTipo}
            opciones={tipos.map((v) => ({
              valor: v,
              etiqueta: t(`manual.tipos.${material}.${v}`),
            }))}
          />
        </div>
      )}

      <GrupoOpciones
        leyenda={t('manual.paso_envase')}
        nombre="envase"
        disposicion="fichas"
        valor={envase}
        onCambiar={setEnvase}
        opciones={ENVASES.map((v) => ({
          valor: v,
          icono: v === 'caja' ? 'caja' : 'bolsa',
          etiqueta: t(`manual.envases.${v}`),
        }))}
      />

      <div className="linea separada manual-cantidad">
        <Contador etiqueta={t('manual.cuantos')} valor={valor} min={1} onCambiar={setValor} />
        <span className="etiqueta-provisional">
          <Icono nombre="editar" tamano="sm" />
          {t('manual.lista_provisional')}
        </span>
      </div>

      <GrupoOpciones
        leyenda={t('manual.paso_limpieza')}
        nombre="limpieza"
        disposicion="tres"
        valor={limpieza}
        onCambiar={setLimpieza}
        opciones={LIMPIEZAS.map((v) => ({ valor: v, etiqueta: t(`manual.limpieza.${v}`) }))}
      />

      <LineaUbicacion ubicacion={envio.ubicacion} onReintentar={envio.pedirUbicacion} />
      {!borrador.foto && (
        <Aviso tipo="info" icono="camara">
          {t('foto_requerida.texto')}
        </Aviso>
      )}
    </PantallaPaso>
  )
}

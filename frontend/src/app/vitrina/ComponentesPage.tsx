import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import {
  Aviso,
  Banda,
  Boton,
  BotonIcono,
  CampoTexto,
  Chip,
  ChipEstado,
  ChipMaterial,
  Contador,
  EstadoCentrado,
  GrupoOpciones,
  ICONO_MATERIAL,
  Icono,
  Pagina,
  Tarjeta,
  TarjetaEsqueleto,
  type EstadoLote,
  type Material,
} from '../../components'

const ESTADOS: EstadoLote[] = [
  'borrador',
  'publicado',
  'pendiente',
  'reservado',
  'recogido',
  'entregado',
  'recibido',
  'rechazado',
  'cerrado',
]
const MATERIALES: Material[] = ['PET', 'CARDBOARD', 'MIXED', 'CONTAMINATED', 'UNKNOWN']

const LOTES = [
  { id: 'a', cantidad: 8, material: 'CARDBOARD' as const, km: 1.2 },
  { id: 'b', cantidad: 4, material: 'PET' as const, km: 2 },
  { id: 'c', cantidad: 2, material: 'MIXED' as const, km: 3.4 },
]

export function ComponentesPage() {
  const { t, i18n } = useTranslation('vitrina')
  const km = new Intl.NumberFormat(i18n.resolvedLanguage, { maximumFractionDigits: 1 })

  const [cargando, setCargando] = useState(false)
  const [estado, setEstado] = useState(0)
  const [material, setMaterial] = useState(0)
  const [correo, setCorreo] = useState('pepe@')
  const [validado, setValidado] = useState(false)
  const [tipoMaterial, setTipoMaterial] = useState<Material>('PET')
  const [tipo, setTipo] = useState<string>('soda')
  const [limpieza, setLimpieza] = useState<string>('limpio')
  const [bolsas, setBolsas] = useState(5)
  const [ronda, setRonda] = useState(0)
  const [elegido, setElegido] = useState('a')
  const [rondaResultado, setRondaResultado] = useState(0)

  function simularEnvio() {
    setCargando(true)
    setTimeout(() => setCargando(false), 2200)
  }

  const correoInvalido = validado && !/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(correo)

  return (
    <Pagina titulo={t('nav.componentes')}>
      <section className="vitrina-seccion">
        <h2>{t('secciones.botones')}</h2>
        <Boton variante="principal" icono="hoja" cargando={cargando} onClick={simularEnvio}>
          {cargando ? t('botones.cargando') : t('botones.principal')}
        </Boton>
        <Boton variante="secundario" icono="camara">
          {t('botones.secundario')}
        </Boton>
        <div className="vitrina-fila">
          <Boton variante="texto" ancho="auto" icono="editar">
            {t('botones.texto')}
          </Boton>
          <Boton variante="secundario" ancho="auto" icono="sin-conexion" disabled>
            {t('botones.deshabilitado')}
          </Boton>
          <BotonIcono icono="editar" etiqueta={t('botones.editar')} />
        </div>
      </section>

      <section className="vitrina-seccion">
        <h2>{t('secciones.chips')}</h2>
        <div className="vitrina-fila">
          <ChipEstado estado={ESTADOS[estado]}>{t(`estados.${ESTADOS[estado]}`)}</ChipEstado>
          <Boton
            variante="secundario"
            ancho="auto"
            iconoFinal="flecha"
            onClick={() => setEstado((estado + 1) % ESTADOS.length)}
          >
            {t('chips.siguiente_estado')}
          </Boton>
        </div>
        <div className="vitrina-fila">
          <ChipMaterial material={MATERIALES[material]}>
            {t(`materiales.${MATERIALES[material]}`)}
          </ChipMaterial>
          <Boton
            variante="secundario"
            ancho="auto"
            iconoFinal="flecha"
            onClick={() => setMaterial((material + 1) % MATERIALES.length)}
          >
            {t('chips.siguiente_material')}
          </Boton>
        </div>
        <div className="vitrina-fila">
          <Chip variante="ia" icono="ia">
            {t('chips.ia')}
          </Chip>
          <Chip variante="estimado">{t('chips.estimado')}</Chip>
          <Chip variante="confirmado" icono="check">
            {t('chips.confirmado')}
          </Chip>
          <Chip variante="prueba" icono="prueba">
            {t('chips.prueba')}
          </Chip>
          <Chip variante="pendiente-envio" icono="sincronizar" animacionIcono="continua">
            {t('chips.pendiente_envio')}
          </Chip>
        </div>
      </section>

      <section className="vitrina-seccion">
        <h2>{t('secciones.avisos')}</h2>
        <Aviso tipo="info" icono="camara" titulo={t('avisos.info_titulo')}>
          {t('avisos.info')}
        </Aviso>
        <Aviso tipo="alerta" icono="reportar" titulo={t('avisos.alerta_titulo')}>
          {t('avisos.alerta')}
        </Aviso>
        <Aviso tipo="error" titulo={t('avisos.error_titulo')}>
          {t('avisos.error')}
        </Aviso>
        <Aviso tipo="exito" titulo={t('avisos.exito_titulo')}>
          {t('avisos.exito')}
        </Aviso>
        <div className="vitrina-bandas">
          <Banda tipo="prueba">{t('avisos.banda_prueba')}</Banda>
          <Banda tipo="sin-conexion">{t('avisos.banda_sin_conexion')}</Banda>
        </div>
      </section>

      <section className="vitrina-seccion">
        <h2>{t('secciones.formulario')}</h2>
        <CampoTexto
          etiqueta={t('formulario.correo')}
          ayuda={t('formulario.correo_ayuda')}
          error={correoInvalido ? t('formulario.correo_error') : undefined}
          type="email"
          inputMode="email"
          value={correo}
          onChange={(e) => setCorreo(e.target.value)}
        />
        <Boton variante="secundario" ancho="auto" icono="check" onClick={() => setValidado(true)}>
          {t('formulario.validar')}
        </Boton>
        <GrupoOpciones
          leyenda={t('formulario.material')}
          nombre="vitrina-material"
          valor={tipoMaterial}
          onCambiar={setTipoMaterial}
          opciones={(['PET', 'CARDBOARD', 'MIXED', 'UNKNOWN'] as Material[]).map((m) => ({
            valor: m,
            etiqueta: m === 'UNKNOWN' ? t('formulario.no_se') : t(`materiales.${m}`),
            icono: ICONO_MATERIAL[m],
            punteada: m === 'UNKNOWN',
          }))}
        />
        <GrupoOpciones
          leyenda={t('formulario.tipo')}
          nombre="vitrina-tipo"
          disposicion="fichas"
          valor={tipo}
          onCambiar={setTipo}
          opciones={[
            { valor: 'agua', etiqueta: t('formulario.tipo_agua') },
            { valor: 'soda', etiqueta: t('formulario.tipo_soda') },
            { valor: 'aceite', etiqueta: t('formulario.tipo_aceite') },
          ]}
        />
        <GrupoOpciones
          leyenda={t('formulario.limpieza')}
          nombre="vitrina-limpieza"
          disposicion="tres"
          valor={limpieza}
          onCambiar={setLimpieza}
          opciones={[
            { valor: 'limpio', etiqueta: t('formulario.limpio') },
            { valor: 'algo', etiqueta: t('formulario.algo_sucio') },
            { valor: 'sucio', etiqueta: t('formulario.sucio') },
          ]}
        />
        <Contador etiqueta={t('formulario.bolsas')} valor={bolsas} onCambiar={setBolsas} min={1} />
      </section>

      <section className="vitrina-seccion">
        <div className="vitrina-cabecera">
          <h2>{t('secciones.tarjetas')}</h2>
          <Boton
            variante="secundario"
            ancho="auto"
            icono="sincronizar"
            onClick={() => setRonda(ronda + 1)}
          >
            {t('tarjetas.recargar')}
          </Boton>
        </div>
        <p className="vitrina-ayuda">{t('tarjetas.elegir')}</p>
        <div className="vitrina-lista" key={ronda}>
          {LOTES.map((lote, i) => (
            <Tarjeta
              key={lote.id}
              indice={i}
              interactiva
              elegida={elegido === lote.id}
              role="button"
              tabIndex={0}
              aria-pressed={elegido === lote.id}
              onClick={() => setElegido(lote.id)}
              onKeyDown={(e) => {
                if (e.key === 'Enter' || e.key === ' ') {
                  e.preventDefault()
                  setElegido(lote.id)
                }
              }}
              className="vitrina-lote"
            >
              <span
                className={`vitrina-lote-foto m-${lote.material === 'CARDBOARD' ? 'carton' : lote.material === 'PET' ? 'pet' : 'mezclado'}`}
              >
                <Icono nombre={ICONO_MATERIAL[lote.material]} tamano="xl" />
              </span>
              <span className="vitrina-lote-datos">
                <b>
                  {t('tarjetas.lote', {
                    cantidad: lote.cantidad,
                    material: t(`materiales.${lote.material}`),
                  })}
                </b>
                <span className="vitrina-ayuda vitrina-con-icono">
                  <Icono nombre="ubicacion" tamano="sm" />
                  {t('tarjetas.zona', { km: km.format(lote.km) })}
                </span>
                <ChipEstado estado={elegido === lote.id ? 'reservado' : 'publicado'}>
                  {t(`estados.${elegido === lote.id ? 'reservado' : 'publicado'}`)}
                </ChipEstado>
              </span>
            </Tarjeta>
          ))}
        </div>
      </section>

      <section className="vitrina-seccion">
        <h2>{t('secciones.carga')}</h2>
        <TarjetaEsqueleto />
        <TarjetaEsqueleto />
      </section>

      <section className="vitrina-seccion">
        <div className="vitrina-cabecera">
          <h2>{t('secciones.resultado')}</h2>
          <Boton
            variante="secundario"
            ancho="auto"
            icono="sincronizar"
            onClick={() => setRondaResultado(rondaResultado + 1)}
          >
            {t('resultado.repetir')}
          </Boton>
        </div>
        <Tarjeta key={rondaResultado}>
          <EstadoCentrado icono="check" titulo={t('resultado.titulo')}>
            {t('resultado.texto')}
          </EstadoCentrado>
        </Tarjeta>
      </section>
    </Pagina>
  )
}

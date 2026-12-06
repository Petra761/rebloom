import { useTranslation } from 'react-i18next'
import { Contador, GrupoOpciones } from '../../../components'
import type { Cantidad, Unidad } from '../types'

type Props = {
  cantidad: Cantidad
  onCambiar: (cantidad: Cantidad) => void
  unidades?: Unidad[]
}

/** "¿Cuánto hay?": contador y unidad (cajas o bolsas). */
export function SelectorCantidad({ cantidad, onCambiar, unidades = ['BOX', 'BAG'] }: Props) {
  const { t } = useTranslation('publicar')
  return (
    <fieldset className="selector-cantidad">
      <legend className="campo-etiqueta">{t('cantidad.titulo')}</legend>
      <div className="par-botones">
        <Contador
          etiqueta={<span className="visualmente-oculto">{t('cantidad.titulo')}</span>}
          valor={cantidad.valor}
          min={1}
          onCambiar={(valor) => onCambiar({ ...cantidad, valor })}
        />
        <GrupoOpciones
          leyenda={<span className="visualmente-oculto">{t('cantidad.titulo')}</span>}
          nombre="unidad"
          disposicion="cuadricula"
          valor={cantidad.unidad}
          onCambiar={(unidad) => onCambiar({ ...cantidad, unidad })}
          opciones={unidades.map((u) => ({ valor: u, etiqueta: t(`cantidad.unidades.${u}`) }))}
        />
      </div>
    </fieldset>
  )
}

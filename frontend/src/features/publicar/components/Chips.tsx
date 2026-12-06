import { useTranslation } from 'react-i18next'
import { Icono, type NombreIcono } from '../../../components'
import type { Contaminacion } from '../types'

const CONTAMINACION: Record<Contaminacion, { clase: string; icono: NombreIcono }> = {
  NONE: { clase: 'e-publicado', icono: 'check' },
  POSSIBLE: { clase: 'e-pendiente', icono: 'alerta' },
  VISIBLE: { clase: 'e-rechazado', icono: 'alerta' },
}

/** Contaminación sugerida o elegida: siempre ícono y texto. */
export function ChipContaminacion({ valor }: { valor: Contaminacion }) {
  const { t } = useTranslation('publicar')
  const { clase, icono } = CONTAMINACION[valor]
  return (
    <span className={`chip ${clase}`}>
      <Icono nombre={icono} tamano="sm" />
      <span>{t(`contaminacion.${valor}`)}</span>
    </span>
  )
}

/** Marca de contenido generado por IA (chip lima). */
export function ChipIa({ children }: { children: string }) {
  return (
    <span className="chip chip-ia">
      <Icono nombre="ia" tamano="sm" animacion="entrar" />
      <span>{children}</span>
    </span>
  )
}

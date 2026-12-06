import { useTranslation } from 'react-i18next'
import type { To } from 'react-router'
import { BotonVolver } from '../../../components'

type Props = {
  volverA: To
  /** Paso actual, desde 1. */
  paso: number
  total: number
}

/** Volver, "Crear cuenta" y la barra de pasos; el paso recién alcanzado se llena al entrar. */
export function CabeceraRegistro({ volverA, paso, total }: Props) {
  const { t } = useTranslation('auth')
  return (
    <div className="registro-cabecera">
      <div className="registro-cabecera-fila">
        <BotonVolver a={volverA} />
        <span className="registro-cabecera-titulo">{t('registro.barra')}</span>
      </div>
      <div className="pasos" role="img" aria-label={t('registro.paso', { actual: paso, total })}>
        {Array.from({ length: total }, (_, i) => (
          <span
            key={i}
            data-hecho={i < paso || undefined}
            data-actual={i === paso - 1 || undefined}
          />
        ))}
      </div>
    </div>
  )
}

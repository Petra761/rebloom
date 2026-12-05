import type { RefObject } from 'react'
import { useTranslation } from 'react-i18next'

type Props = { videoRef: RefObject<HTMLVideoElement | null>; visible: boolean }

export function VistaPrevia({ videoRef, visible }: Props) {
  const { t } = useTranslation('camara')
  return (
    <video
      ref={videoRef}
      className="camara-medio"
      hidden={!visible}
      aria-label={t('vista_previa_alt')}
      playsInline
      muted
    />
  )
}

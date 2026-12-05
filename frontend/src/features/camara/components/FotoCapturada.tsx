import { useEffect, useMemo } from 'react'
import { useTranslation } from 'react-i18next'

export function FotoCapturada({ foto }: { foto: Blob }) {
  const { t } = useTranslation('camara')
  const url = useMemo(() => URL.createObjectURL(foto), [foto])
  useEffect(() => () => URL.revokeObjectURL(url), [url])
  return <img className="camara-medio" src={url} alt={t('foto_alt')} />
}

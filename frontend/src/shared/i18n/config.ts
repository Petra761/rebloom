import i18n, { type Resource } from 'i18next'
import LanguageDetector from 'i18next-browser-languagedetector'
import { initReactI18next } from 'react-i18next'
import commonEn from './common/en.json'
import commonEs from './common/es.json'

export const IDIOMAS = ['es', 'en'] as const
export type Idioma = (typeof IDIOMAS)[number]

/** Textos de una feature: su espacio de nombres y sus archivos es/en. */
export type TextosDeFeature = {
  espacio: string
  es: Record<string, unknown>
  en: Record<string, unknown>
}

/**
 * Inicia i18next. Las features no se importan aquí (shared no depende de features):
 * app/ las pasa al arrancar.
 */
export function iniciarI18n(features: TextosDeFeature[]) {
  const resources: Resource = {
    es: { common: commonEs },
    en: { common: commonEn },
  }
  for (const f of features) {
    resources.es[f.espacio] = f.es
    resources.en[f.espacio] = f.en
  }

  i18n.on('languageChanged', (idioma) => {
    document.documentElement.lang = idioma
  })

  return i18n
    .use(LanguageDetector)
    .use(initReactI18next)
    .init({
      resources,
      supportedLngs: [...IDIOMAS],
      nonExplicitSupportedLngs: true,
      load: 'languageOnly',
      fallbackLng: 'es',
      defaultNS: 'common',
      interpolation: { escapeValue: false },
      detection: {
        order: ['localStorage', 'navigator'],
        lookupLocalStorage: 'rebloom.idioma',
        caches: ['localStorage'],
      },
    })
}

export { i18n }

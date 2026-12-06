import type { TextosDeFeature } from '../../shared/i18n/config'
import en from './i18n/en.json'
import es from './i18n/es.json'

export const textosPublicar: TextosDeFeature = { espacio: 'publicar', es, en }

/** Pantallas de la feature, en un archivo aparte que se descarga al entrar como negocio. */
export const cargarPaginasPublicar = () => import('./pages')

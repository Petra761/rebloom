import type { TextosDeFeature } from '../../shared/i18n/config'
import en from './i18n/en.json'
import es from './i18n/es.json'

export { EntrarPage } from './pages/EntrarPage'
export { RegistroDatosPage } from './pages/RegistroDatosPage'
export { RegistroRolPage } from './pages/RegistroRolPage'

export const textosAuth: TextosDeFeature = { espacio: 'auth', es, en }

import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { RouterProvider } from 'react-router'
import { textosAuth } from '../features/auth'
import { textosPublicar } from '../features/publicar'
import { iniciarI18n } from '../shared/i18n/config'
import { iniciarSincronizador } from '../shared/offline/sincronizador'
import '../shared/styles/base.css'
import { router } from './rutas'

await iniciarI18n([textosAuth, textosPublicar])
iniciarSincronizador()

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <RouterProvider router={router} />
  </StrictMode>,
)

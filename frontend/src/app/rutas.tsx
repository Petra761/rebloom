import { createBrowserRouter, type RouteObject } from 'react-router'
import { EntrarPage, RegistroDatosPage, RegistroRolPage } from '../features/auth'
import { cargarPaginasPublicar } from '../features/publicar'
import { Inicio, InicioProvisional, RequiereSesion, SoloSinSesion } from './Acceso'
import { App } from './App'
import { NegocioLayout } from './NegocioLayout'

// Pantallas de publicar: se cargan aparte, al entrar como negocio.
const publicar = cargarPaginasPublicar

const negocio: RouteObject[] = [
  { index: true, lazy: async () => ({ Component: (await publicar()).CamaraPage }) },
  { path: 'escribir', lazy: async () => ({ Component: (await publicar()).EscribirPage }) },
  {
    path: 'interpretacion',
    lazy: async () => ({ Component: (await publicar()).InterpretacionPage }),
  },
  { path: 'revisar', lazy: async () => ({ Component: (await publicar()).RevisarPage }) },
  { path: 'manual', lazy: async () => ({ Component: (await publicar()).ManualPage }) },
  { path: 'publicado', lazy: async () => ({ Component: (await publicar()).PublicadoPage }) },
  // Mis lotes (bloque 3b) y precios (bloque 5), provisionales.
  { path: 'lotes', element: <InicioProvisional /> },
  { path: 'precios', element: <InicioProvisional /> },
]

// Vitrina de componentes: solo en desarrollo, cargada aparte (no entra al build).
const vitrina: RouteObject[] = import.meta.env.DEV
  ? [
      {
        path: 'vitrina',
        lazy: async () => ({ Component: (await import('./vitrina/VitrinaLayout')).VitrinaLayout }),
        children: [
          {
            index: true,
            lazy: async () => ({ Component: (await import('./vitrina/IconosPage')).IconosPage }),
          },
          {
            path: 'componentes',
            lazy: async () => ({
              Component: (await import('./vitrina/ComponentesPage')).ComponentesPage,
            }),
          },
          {
            path: 'movimiento',
            lazy: async () => ({
              Component: (await import('./vitrina/MovimientoPage')).MovimientoPage,
            }),
          },
          {
            path: 'detalle',
            lazy: async () => ({
              Component: (await import('./vitrina/MovimientoPage')).DetallePage,
            }),
          },
        ],
      },
    ]
  : []

export const router = createBrowserRouter([
  {
    element: <App />,
    children: [
      { index: true, element: <Inicio /> },
      {
        element: <SoloSinSesion />,
        children: [
          { path: 'entrar', element: <EntrarPage /> },
          { path: 'registro', element: <RegistroRolPage /> },
          { path: 'registro/:rol', element: <RegistroDatosPage /> },
        ],
      },
      {
        element: <RequiereSesion roles={['GENERATOR', 'ADMIN']} />,
        children: [{ path: 'negocio', element: <NegocioLayout />, children: negocio }],
      },
      // Inicios provisionales de cada rol: se reemplazan en sus bloques.
      {
        element: <RequiereSesion roles={['RECYCLER']} />,
        children: [{ path: 'oportunidades', element: <InicioProvisional /> }],
      },
      {
        element: <RequiereSesion roles={['COLLECTION_CENTER']} />,
        children: [{ path: 'centro', element: <InicioProvisional /> }],
      },
      ...vitrina,
    ],
  },
])

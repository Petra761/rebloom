import { createBrowserRouter, Navigate } from 'react-router'
import { CamaraPage } from '../features/camara'
import { App } from './App'

export const router = createBrowserRouter([
  {
    element: <App />,
    children: [
      { index: true, element: <Navigate to="/camara" replace /> },
      { path: 'camara', element: <CamaraPage /> },
    ],
  },
])

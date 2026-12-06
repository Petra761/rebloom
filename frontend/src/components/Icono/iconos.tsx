import type { ReactNode } from 'react'

/*
 * Íconos propios de ReBloom (docs/diseno/recursos/iconos/iconos.svg), en línea para
 * poder animar sus partes. Cuadrícula 24x24, trazo 2.5, puntas redondeadas.
 * Cada parte animable lleva data-p; icono.css define qué hace cada una.
 * Las partes con data-trazo se dibujan (pathLength=1).
 */
export const ICONOS = {
  camara: (
    <>
      <path d="M4 8.5h3l1.6-2.5h6.8L17 8.5h3a1 1 0 0 1 1 1V18a1 1 0 0 1-1 1H4a1 1 0 0 1-1-1V9.5a1 1 0 0 1 1-1z" />
      <circle data-p="lente" cx="12" cy="13.5" r="3.5" />
      <path data-p="destello" d="M18 4.5v.01" />
    </>
  ),
  peso: (
    <>
      <path d="M5 20h14M12 4v16" />
      <g data-p="brazo">
        <path d="M6 8h12" />
        <path d="M6 8l-3 6a3 3 0 0 0 6 0zM18 8l-3 6a3 3 0 0 0 6 0z" />
      </g>
    </>
  ),
  carton: (
    <>
      <path d="M3 8l9-4 9 4v9l-9 4-9-4z" />
      <path d="M3 8l9 4 9-4M12 12v9" />
      <path data-p="cinta" d="M7.5 6l9 4" />
    </>
  ),
  botella: (
    <>
      <path d="M10 3h4v3l2 3v10a2 2 0 0 1-2 2h-4a2 2 0 0 1-2-2V9l2-3z" />
      <path data-p="nivel" d="M8 13h8" />
    </>
  ),
  lata: (
    <>
      <path d="M7 5h10M7 19h10M7 5v14M17 5v14" />
      <path d="M7 5c0-1 2-1.5 5-1.5s5 .5 5 1.5M7 19c0 1 2 1.5 5 1.5s5-.5 5-1.5M10 10l4 4" />
    </>
  ),
  ia: (
    <>
      <path data-p="estrella" d="M12 3l1.8 5.2L19 10l-5.2 1.8L12 17l-1.8-5.2L5 10l5.2-1.8z" />
      <path data-p="chispa" d="M19 16v4M17 18h4" />
    </>
  ),
  check: (
    <>
      <circle data-p="circulo" data-trazo="" pathLength={1} cx="12" cy="12" r="9" />
      <path data-p="marca" data-trazo="" pathLength={1} d="M8 12.5l3 3 5-6" />
    </>
  ),
  alerta: (
    <>
      <path d="M12 4l9 16H3z" />
      <path data-p="signo" d="M12 10v4M12 17.5v.01" />
    </>
  ),
  'sin-conexion': (
    <>
      <path data-p="corte" data-trazo="" pathLength={1} d="M3 3l18 18" />
      <path data-p="onda3" d="M8.5 16.5a5 5 0 0 1 7 0" />
      <path data-p="onda2" d="M5 12.5a10 10 0 0 1 4-2.4M19 12.5a10 10 0 0 0-5.5-3.2" />
      <path data-p="onda1" d="M2 9a15 15 0 0 1 4.5-3M22 9a15 15 0 0 0-8-3.8" />
      <path d="M12 20v.01" />
    </>
  ),
  sincronizar: (
    <>
      <path d="M20 11a8 8 0 0 0-14-4L4 9M4 13a8 8 0 0 0 14 4l2-2" />
      <path d="M4 4v5h5M20 20v-5h-5" />
    </>
  ),
  qr: (
    <>
      <rect x="3" y="3" width="7" height="7" rx="1" />
      <rect x="14" y="3" width="7" height="7" rx="1" />
      <rect x="3" y="14" width="7" height="7" rx="1" />
      <path d="M14 14h3v3M21 14v.01M14 21h3M21 17v4" />
      <path data-p="barrido" d="M1.5 12h21" />
    </>
  ),
  historial: (
    <>
      <path d="M4 12a8 8 0 1 0 2.5-5.8L4 8.5" />
      <path d="M4 4v4.5h4.5" />
      <path data-p="aguja" d="M12 8v4l3 2" />
    </>
  ),
  ubicacion: (
    <>
      <path d="M12 21s7-6 7-11.5A7 7 0 0 0 5 9.5C5 15 12 21 12 21z" />
      <circle data-p="punto" cx="12" cy="9.5" r="2.5" />
    </>
  ),
  idioma: (
    <>
      <circle cx="12" cy="12" r="9" />
      <path d="M3 12h18" />
      <path data-p="meridianos" d="M12 3c3 3 3 15 0 18M12 3c-3 3-3 15 0 18" />
    </>
  ),
  hoja: (
    <>
      <path d="M5 19c0-8 4-14 15-14 0 10-5 15-12 15" />
      <path data-p="nervio" d="M5 19c3-5 6-8 10-10" />
    </>
  ),
  dinero: (
    <>
      <rect x="3" y="6" width="18" height="12" rx="2" />
      <circle data-p="moneda" cx="12" cy="12" r="2.5" />
      <path d="M6.5 12v.01M17.5 12v.01" />
    </>
  ),
  camion: (
    <>
      <path data-p="velocidad" d="M-1.5 9h2M-0.5 12.5h1.5" />
      <path d="M3 6h11v10H3zM14 10h4l3 3v3h-7" />
      <circle data-p="rueda1" cx="7.5" cy="17.5" r="1.8" />
      <circle data-p="rueda2" cx="17" cy="17.5" r="1.8" />
    </>
  ),
  flecha: <path d="M5 12h14M13 6l6 6-6 6" />,
  cerrar: <path d="M6 6l12 12M18 6L6 18" />,
  editar: (
    <>
      <path d="M4 20l1-4L16 5l3 3L8 19z" />
      <path d="M14 7l3 3" />
    </>
  ),
  mapa: (
    <>
      <path d="M9 4L3 6.5v13L9 17l6 3 6-2.5v-13L15 7z" />
      <path d="M9 4v13M15 7v13" />
    </>
  ),
  reserva: (
    <>
      <rect x="5" y="11" width="14" height="9" rx="2" />
      <path data-p="arco" d="M8 11V8a4 4 0 0 1 8 0v3" />
      <path d="M12 15v2" />
    </>
  ),
  reloj: (
    <>
      <circle cx="12" cy="13" r="8" />
      <path d="M9 3h6" />
      <path data-p="aguja" d="M12 9v4l2.5 2" />
    </>
  ),
  tienda: (
    <>
      <path
        data-p="toldo"
        d="M4 9l1.5-5h13L20 9M4 9a2.7 2.7 0 0 0 5.3 0 2.7 2.7 0 0 0 5.4 0A2.7 2.7 0 0 0 20 9"
      />
      <path d="M4 9v11h16V9M10 20v-5h4v5" />
    </>
  ),
  admin: (
    <>
      <path d="M12 3l8 3v5.5c0 4.5-3.2 8-8 9.5-4.8-1.5-8-5-8-9.5V6z" />
      <path data-p="marca" data-trazo="" pathLength={1} d="M8.5 12l2.5 2.5 4.5-5" />
    </>
  ),
  grafico: (
    <>
      <path d="M4 4v16h16" />
      <path data-p="barra1" d="M8 16v-4" />
      <path data-p="barra2" d="M12 16V8" />
      <path data-p="barra3" d="M16 16v-6" />
    </>
  ),
  filtro: <path d="M4 5h16l-6 7.5V19l-4 1.5v-8z" />,
  microfono: (
    <>
      <rect data-p="capsula" x="9" y="3" width="6" height="11" rx="3" />
      <path d="M5.5 11.5a6.5 6.5 0 0 0 13 0M12 18v3" />
      <path data-p="ondas" d="M2 8v5M22 8v5" />
    </>
  ),
  reportar: (
    <>
      <path d="M5 21V4" />
      <path data-p="bandera" d="M5 5h12l-2.5 4L17 13H5" />
    </>
  ),
  prueba: (
    <>
      <path d="M9 3h6M10 3v6l-5 9a2 2 0 0 0 1.8 3h10.4a2 2 0 0 0 1.8-3l-5-9V3" />
      <path data-p="liquido" d="M7.5 15h9" />
    </>
  ),
  caja: (
    <>
      <path data-p="tapa" d="M3 7l2-3h14l2 3" />
      <path d="M3 7v13h18V7M3 7h18M10 11h4" />
    </>
  ),
  bolsa: (
    <>
      <path d="M8 3h8l-1 3 3 3v10a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2V9l3-3z" />
      <path d="M9 6h6" />
    </>
  ),
  salir: (
    <>
      <path d="M10 4H6a2 2 0 0 0-2 2v12a2 2 0 0 0 2 2h4" />
      <path data-p="salida" d="M14 8l4 4-4 4M18 12H9" />
    </>
  ),
} satisfies Record<string, ReactNode>

export type NombreIcono = keyof typeof ICONOS

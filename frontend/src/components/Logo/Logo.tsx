import { useId } from 'react'
import './logo.css'

type Props = {
  /** Texto accesible (normalmente t('app.nombre')). */
  etiqueta: string
  /** completo: ícono y nombre. icono: solo el símbolo. */
  variante?: 'completo' | 'icono'
  /** Los tres pétalos naranjas brotan y la hoja se mece al aparecer. */
  animado?: boolean
  className?: string
}

/** Logo de ReBloom (docs/diseno/recursos/logo), en línea para animar sus partes. */
export function Logo({ etiqueta, variante = 'completo', animado = false, className }: Props) {
  const id = useId()
  const g = (nombre: string) => `${id}-${nombre}`
  const caja = variante === 'completo' ? '260 130 1010 700' : '500 130 560 500'

  return (
    <svg
      viewBox={caja}
      className={['logo', `logo-${variante}`, className].filter(Boolean).join(' ')}
      data-animado={animado || undefined}
      role="img"
      aria-label={etiqueta}
    >
      {/* Colores de marca del archivo del logo: es un recurso, no estilo de interfaz */}
      <defs>
        <linearGradient
          id={g('cuenco')}
          x1="540"
          y1="400"
          x2="880"
          y2="190"
          gradientUnits="userSpaceOnUse"
        >
          <stop offset="0" stopColor="#05583A" />
          <stop offset="0.45" stopColor="#2F7A1B" />
          <stop offset="1" stopColor="#8CC026" />
        </linearGradient>
        <linearGradient
          id={g('hoja')}
          x1="560"
          y1="590"
          x2="740"
          y2="320"
          gradientUnits="userSpaceOnUse"
        >
          <stop offset="0" stopColor="#05583A" />
          <stop offset="0.5" stopColor="#4A9A2E" />
          <stop offset="1" stopColor="#8CC026" />
        </linearGradient>
        <linearGradient
          id={g('pierna')}
          x1="680"
          y1="470"
          x2="950"
          y2="590"
          gradientUnits="userSpaceOnUse"
        >
          <stop offset="0" stopColor="#05583A" />
          <stop offset="0.6" stopColor="#2F7A1B" />
          <stop offset="1" stopColor="#8CC026" />
        </linearGradient>
        <linearGradient
          id={g('gota')}
          x1="900"
          y1="150"
          x2="1030"
          y2="340"
          gradientUnits="userSpaceOnUse"
        >
          <stop offset="0" stopColor="#F57407" />
          <stop offset="1" stopColor="#FFB116" />
        </linearGradient>
      </defs>
      <path
        fill={`url(#${g('cuenco')})`}
        d="M530 340V268C530 220 570 181 625 181H750C830 181 900 245 902 322C898 365 850 402 790 402C770 402 755 400 745 398C780 385 806 355 806 328C806 300 785 280 750 279H640C590 282 555 305 530 340Z"
      />
      <path
        className="logo-hoja"
        fill={`url(#${g('hoja')})`}
        d="M747 300C745 360 725 410 680 445C650 465 610 470 590 495C575 515 580 545 600 575L618 595C575 585 548 545 548 500C548 440 590 390 680 352C640 358 580 380 548 420C525 450 518 495 540 532C522 495 515 440 535 395C560 335 650 312 747 300Z"
      />
      <path
        fill={`url(#${g('pierna')})`}
        d="M745 398C790 410 850 405 902 322C905 380 880 420 838 442C820 450 805 455 795 458C830 475 900 540 955 563C920 585 890 598 855 597C790 595 745 565 705 520C690 500 680 485 665 475C700 460 730 430 745 398Z"
      />
      <g fill={`url(#${g('gota')})`}>
        <path
          className="logo-gota"
          d="M917 146C935 146 940 165 936 185C932 210 922 235 910 250C905 245 895 215 892 190C890 165 900 146 917 146Z"
        />
        <path
          className="logo-gota"
          d="M930 278C940 255 975 215 1000 203C1020 195 1035 210 1030 228C1025 248 990 265 950 277C940 280 932 281 930 278Z"
        />
        <path
          className="logo-gota"
          d="M935 308C935 302 980 300 1005 305C1025 310 1032 330 1022 343C1010 355 985 350 965 338C950 328 940 318 935 308Z"
        />
      </g>
      {variante === 'completo' && (
        <text
          className="logo-nombre"
          x="765"
          y="800"
          textAnchor="middle"
          fontFamily="'Baloo 2','Nunito',system-ui,sans-serif"
          fontWeight="800"
          fontSize="215"
          letterSpacing="-4"
        >
          <tspan fill="#05583A">Re</tspan>
          <tspan fill="#F57407">Bloom</tspan>
        </text>
      )}
    </svg>
  )
}

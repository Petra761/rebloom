import react from '@vitejs/plugin-react'
import basicSsl from '@vitejs/plugin-basic-ssl'
import { defineConfig, loadEnv } from 'vite'
import { VitePWA } from 'vite-plugin-pwa'

/** Ruta del mismo origen que Vite reenvía al backend en el modo "https". */
const RUTA_REENVIO = '/servidor'

// El modo "https" (pnpm dev:https o pnpm dev:red) sirve en la red local con certificado
// local: la cámara solo funciona en contexto seguro, así que hace falta para el celular.
// Si VITE_API_URL apunta a localhost, el celular no llegaría (localhost es él mismo) y
// la página HTTPS no puede llamar a una API HTTP. Por eso la app llama a /servidor en el
// mismo origen y Vite lo reenvía al backend dentro de la PC.
export default defineConfig(({ mode }) => {
  const apiUrl = loadEnv(mode, process.cwd(), 'VITE_').VITE_API_URL ?? ''
  const reenviar =
    mode === 'https' && /^https?:\/\/(localhost|127\.0\.0\.1)(:\d+)?\/?$/.test(apiUrl)

  return {
    define: reenviar ? { 'import.meta.env.VITE_API_URL': JSON.stringify(RUTA_REENVIO) } : {},
    server: reenviar
      ? {
          proxy: {
            [RUTA_REENVIO]: {
              target: apiUrl,
              changeOrigin: true,
              rewrite: (ruta: string) => ruta.slice(RUTA_REENVIO.length),
            },
          },
        }
      : {},
    plugins: [
      react(),
      mode === 'https' && basicSsl(),
      VitePWA({
        registerType: 'autoUpdate',
        includeAssets: ['favicon.svg', 'favicon-32.png', 'apple-touch-icon.png'],
        workbox: {
          // Fuentes e íconos también en el precache, para abrir sin conexión.
          globPatterns: ['**/*.{js,css,html,svg,png,woff2}'],
        },
        // Colores de docs/diseno/recursos/tokens.css (fondo y bosque).
        manifest: {
          name: 'ReBloom',
          short_name: 'ReBloom',
          start_url: '/',
          display: 'standalone',
          background_color: '#f6fbef',
          theme_color: '#05583a',
          icons: [
            { src: 'icon-192.png', sizes: '192x192', type: 'image/png', purpose: 'any' },
            { src: 'icon-512.png', sizes: '512x512', type: 'image/png', purpose: 'any' },
            {
              src: 'icon-192-maskable.png',
              sizes: '192x192',
              type: 'image/png',
              purpose: 'maskable',
            },
            {
              src: 'icon-512-maskable.png',
              sizes: '512x512',
              type: 'image/png',
              purpose: 'maskable',
            },
            { src: 'icon-any.svg', sizes: 'any', type: 'image/svg+xml', purpose: 'any' },
          ],
        },
      }),
    ],
  }
})

import react from '@vitejs/plugin-react'
import basicSsl from '@vitejs/plugin-basic-ssl'
import { defineConfig } from 'vite'
import { VitePWA } from 'vite-plugin-pwa'

// El modo "https" (pnpm dev:https) sirve con certificado local: la cámara solo
// funciona en contexto seguro, así que hace falta para probar desde el celular.
export default defineConfig(({ mode }) => ({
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
}))

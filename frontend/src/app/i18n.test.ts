import { describe, expect, it } from 'vitest'

// Todos los archivos de idioma de la app (common y cada feature).
const archivos = import.meta.glob<Record<string, unknown>>('/src/**/i18n/**/{es,en}.json', {
  eager: true,
  import: 'default',
})

function claves(objeto: Record<string, unknown>, prefijo = ''): string[] {
  return Object.entries(objeto).flatMap(([clave, valor]) =>
    valor && typeof valor === 'object'
      ? claves(valor as Record<string, unknown>, `${prefijo}${clave}.`)
      : [`${prefijo}${clave}`],
  )
}

const carpetas = [
  ...new Set(Object.keys(archivos).map((ruta) => ruta.replace(/\/(es|en)\.json$/, ''))),
]

describe('archivos de idioma', () => {
  it('encuentra archivos', () => {
    expect(carpetas.length).toBeGreaterThan(0)
  })

  it.each(carpetas)('%s tiene las mismas claves en es y en', (carpeta) => {
    const es = archivos[`${carpeta}/es.json`]
    const en = archivos[`${carpeta}/en.json`]
    expect(es, `falta ${carpeta}/es.json`).toBeDefined()
    expect(en, `falta ${carpeta}/en.json`).toBeDefined()
    expect(claves(en).sort()).toEqual(claves(es).sort())
  })
})

import { vi } from 'vitest'

/** localStorage en memoria para las pruebas (vitest corre en Node). */
export function localStorageEnMemoria(): Storage {
  const datos = new Map<string, string>()
  return {
    get length() {
      return datos.size
    },
    clear: () => datos.clear(),
    getItem: (k) => datos.get(k) ?? null,
    key: (i) => [...datos.keys()][i] ?? null,
    removeItem: (k) => void datos.delete(k),
    setItem: (k, v) => void datos.set(k, String(v)),
  }
}

/** Lo mínimo del navegador que usan sesión, cliente y simulador. */
export function simularNavegador({ enLinea = true } = {}) {
  vi.stubGlobal('localStorage', localStorageEnMemoria())
  vi.stubGlobal('navigator', { onLine: enLinea })
  vi.stubGlobal('document', { documentElement: { lang: 'es' } })
}

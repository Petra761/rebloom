---
name: idiomas
description: Úsala al configurar i18n, al agregar o cambiar cualquier texto visible para el usuario (interfaz, errores, correos, mensajes de bots, respuestas de la IA) o al revisar que la app esté completa en español e inglés.
---

# Idiomas: español e inglés

**Antes de escribir código**, la idea de implementación debe estar aprobada por el usuario (ver `AGENTS.md`). La guía completa está en `docs/guias/idiomas.md`.

## Configuración inicial (una vez por aplicación)

1. Instalar `i18next`, `react-i18next` y `i18next-browser-languagedetector`.
2. Crear `src/shared/i18n/config.ts`: idiomas `es` y `en`, respaldo `es`, detección por navegador y guardado de la elección en `localStorage`.
3. Crear `src/shared/i18n/common/es.json` y `en.json` para textos de toda la app.
4. Un selector de idioma visible en el layout. Al cambiar, actualizar `document.documentElement.lang`.
5. Agregar el script de comprobación de claves (abajo) y llamarlo desde el CI.

## Al agregar textos

- Cada feature tiene `src/features/<feature>/i18n/es.json` y `en.json`, registrados como namespace con el nombre de la feature.
- Escribe **los dos idiomas en el mismo cambio**. Nunca dejes una clave solo en uno.
- Claves descriptivas: `<feature>.<pantalla>.<elemento>`. Nada de `texto1` ni la frase como clave.
- Interpolación para datos (`"saludo": "Hola, {{nombre}}"`) y plurales con `_one` / `_other`. No concatenes cadenas.
- Fechas, horas, números y monedas con `Intl.DateTimeFormat` / `Intl.NumberFormat` y el idioma activo.
- Textos alternativos y `aria-label` también se traducen.

## Backend

- Errores: ProblemDetails con un `codigo` estable (`cupo_agotado`). El frontend traduce `errores.<codigo>`.
- Textos que el backend envía solo (correos, bots, PDF): plantillas en `Plantillas/es/` y `Plantillas/en/`, elegidas por el idioma del perfil o `Accept-Language`.
- IA: el prompt indica el idioma de respuesta; los casos de evaluación existen en ambos idiomas.

## Script de comprobación de claves

Compara cada par `es.json` / `en.json` y falla si a uno le falta una clave. Ejemplo para `scripts/comprobar-idiomas.mjs` en la raíz del frontend:

```js
import { globSync, readFileSync } from "node:fs";

const claves = (obj, prefijo = "") =>
  Object.entries(obj).flatMap(([k, v]) =>
    typeof v === "object" ? claves(v, `${prefijo}${k}.`) : [`${prefijo}${k}`],
  );

let fallos = 0;
for (const es of globSync("src/**/i18n/**/es.json")) {
  const en = es.replace(/es\.json$/, "en.json");
  const a = new Set(claves(JSON.parse(readFileSync(es, "utf8"))));
  const b = new Set(claves(JSON.parse(readFileSync(en, "utf8"))));
  for (const k of a) if (!b.has(k)) { console.error(`${en}: falta ${k}`); fallos++; }
  for (const k of b) if (!a.has(k)) { console.error(`${es}: falta ${k}`); fallos++; }
}
process.exit(fallos ? 1 : 0);
```

`fs.globSync` necesita Node 22 o superior. Se expone como `"i18n:check"` en el `package.json` del frontend.

## Revisión

- Busca texto escrito directo en JSX: cadenas entre etiquetas o en `placeholder`, `title`, `alt`, `aria-label` que no pasen por `t()`.
- Recorre la app en inglés: ninguna pantalla mezcla idiomas, nada se corta por el largo del texto.
- Comprueba un error del backend en los dos idiomas.

## Cierre

`pnpm i18n:check`, build y Prettier en verde. Muestra la salida.

Si todo pasó, recomienda el commit al usuario con los archivos y el mensaje sugerido (ver "Commits" en `AGENTS.md`). No lo hagas tú.

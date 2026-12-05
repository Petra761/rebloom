---
name: crear-feature
description: Úsala al crear o ampliar una feature, página o componente en frontend/src.
---

# Crear una feature

**Antes de escribir código**, la idea de implementación debe estar aprobada por el usuario (ver `AGENTS.md`).

## Propuesta que se aprueba

Nombre de la feature, pantallas, endpoints que consume, componentes que reutiliza o crea y archivos compartidos que toca. Además:

- El prototipo aprobado de cada pantalla en `docs/diseno/prototipos/`. Si no existe, primero la skill `direccion-visual`.
- Qué hace cada acción sin conexión: funciona con datos guardados, queda pendiente o se deshabilita (skill `sin-conexion`).

## Estructura

```
src/features/<feature>/
  components/   solo de esta feature
  hooks/
  api/          llamadas de la feature, usando el cliente de shared/
  pages/
  i18n/         es.json y en.json de la feature
  types.ts
  index.ts      lo único que se puede importar desde fuera
```

Crea solo las carpetas que tengan archivos.

## Reglas

- Una feature no importa de otra.
- Antes de crear un componente, busca en `src/components/`.
- Lo que usan dos o más features pasa a `components/` (visual) o `shared/` (lo demás). Pregunta antes de moverlo.
- `components/` y `shared/` no importan de `features/`.
- Toda pantalla que cargue datos muestra carga, error, vacío y sin conexión.
- **Idiomas:** ningún texto escrito directo; todo con `t('clave')`, en español e inglés en el mismo cambio. Fechas y números con `Intl`. Errores de la API traducidos por su `codigo` (skill `idiomas`).
- **Diseño:** fiel al prototipo aprobado y solo con valores de los *design tokens*. Nada de colores, tamaños o tipografías sueltos.
- **Sin conexión:** las escrituras pasan por el cliente HTTP de `shared/`, que encola sin red y envía `Idempotency-Key`. La interfaz muestra si cada elemento está sincronizado, pendiente o con error.
- **Accesibilidad:** foco visible, etiquetas en los controles, tamaños táctiles cómodos y respeto por "reducir movimiento".
- **IA:** si la pantalla muestra algo generado por IA, se indica, y el usuario puede corregirlo.
- Ninguna clave en el frontend; solo variables públicas de `frontend/.env.example`.
- La ruta se registra en `src/app/`, que es compartido.

## Cierre

Compila, abre la pantalla y comprueba el flujo en celular y escritorio, en los dos idiomas y con la red desactivada. Corre `pnpm i18n:check` y aplica Prettier. Muestra lo que se ejecutó.

Si todo pasó, recomienda el commit al usuario con los archivos y el mensaje sugerido (ver "Commits" en `AGENTS.md`). No lo hagas tú.

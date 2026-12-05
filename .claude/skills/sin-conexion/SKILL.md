---
name: sin-conexion
description: Úsala al hacer que la app funcione sin internet (PWA, caché, cola de acciones pendientes, sincronización, idempotencia en el backend) o al agregar una acción que el usuario pueda hacer sin conexión.
---

# Sin conexión

**Antes de escribir código**, la idea de implementación debe estar aprobada por el usuario (ver `AGENTS.md`). La guía completa está en `docs/guias/sin-conexion.md`.

## Propuesta que se aprueba

Lista de pantallas y acciones con su comportamiento sin red:

| Acción | Sin conexión | Al reconectar | Conflicto posible |
|---|---|---|---|
| Ver listado | Muestra la última copia | Refresca | No |
| Crear registro | Se guarda en la cola, "pendiente" | Se envía | Sí: el servidor puede rechazarlo |
| Pagar / usar IA | Deshabilitado con aviso | — | — |

Lo que depende de datos compartidos (cupos, stock, saldos) nunca se confirma sin el servidor.

## Frontend (web)

1. **Abrir sin red:** `vite-plugin-pwa` con `registerType: "autoUpdate"`, precache del build y manifest con los íconos de la dirección visual.
2. **Datos ya cargados:** TanStack Query con `persistQueryClient` sobre IndexedDB, o lecturas guardadas en Dexie.
3. **Cola:** tabla `pendientes` en IndexedDB (Dexie) con `{ id (UUID), metodo, url, cuerpo, creadoEn, intentos, estado, error }`.
4. **Cliente HTTP en `shared/`:** si es una escritura y no hay red (o falla por red), la guarda en la cola y devuelve un resultado "pendiente". Toda escritura lleva `Idempotency-Key: <id>`, haya red o no.
5. **Sincronizador en `shared/`:** al recuperar la red (`online`), al abrir la app y cada cierto tiempo, envía la cola **en orden**.
   - 2xx: borra de la cola y refresca las consultas afectadas.
   - Error de red o 5xx: reintenta con espera creciente.
   - 4xx de negocio (409, 422): marca `error`, no reintenta y lo muestra al usuario.
6. **Interfaz:** indicador global de conexión y contador de pendientes; en cada elemento, su estado (sincronizado, pendiente, error) con opción de reintentar o descartar.
7. Textos de estos estados en los dos idiomas (skill `idiomas`).

## Móvil

La misma lógica, con SQLite para la cola y los datos, y la API de red del sistema para detectar conexión.

## Backend

- Middleware o filtro de idempotencia: guarda `Idempotency-Key` con la respuesta durante un tiempo (por ejemplo, 24 h). Si la clave se repite, devuelve la misma respuesta sin ejecutar de nuevo.
- Los ids que crea el cliente (UUID) se aceptan como id del registro cuando tiene sentido.
- Para detectar cambios concurrentes, un campo de versión (`xmin` en PostgreSQL o un `RowVersion`) y respuesta 409 con el estado actual.
- Las reglas de negocio se validan igual que con conexión: la cola no salta validaciones.

## Pruebas

- DevTools → Network → Offline: abrir la app, hacer acciones, recargar, volver a conectar. Cada acción llega **una sola vez**.
- Enviar dos veces la misma `Idempotency-Key` al backend: un solo registro.
- Conflicto: dos pestañas cambian lo mismo sin red; al reconectar, una recibe 409 y la interfaz lo explica.
- Probar en el build de producción, no en el servidor de desarrollo (el service worker no funciona igual).

## Cierre

Muestra los pasos ejecutados y lo que se vio en cada uno.

Si todo pasó, recomienda el commit al usuario con los archivos y el mensaje sugerido (ver "Commits" en `AGENTS.md`). No lo hagas tú.

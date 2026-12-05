# Sin conexión

Fecha de redacción: 05-12-2026

Si se cae internet, la aplicación no se corta: sigue mostrando lo que ya tenía, guarda lo que el usuario hace y lo envía cuando vuelve la conexión.

## Cómo funciona

```mermaid
sequenceDiagram
    participant U as Usuario
    participant A as App
    participant L as Almacenamiento local
    participant S as Backend
    U->>A: Hace una acción
    A->>L: Guarda la acción en la cola con un id único
    A-->>U: Muestra "pendiente de enviar"
    Note over A,S: Sin conexión: la cola espera
    A->>S: Al volver la red, envía la cola en orden (con Idempotency-Key)
    S-->>A: Acepta, rechaza o pide resolver un conflicto
    A->>L: Quita de la cola y actualiza los datos
    A-->>U: Muestra el resultado final
```

## Piezas

| Pieza                       | Web                                                        | Móvil                         |
| --------------------------- | ---------------------------------------------------------- | ----------------------------- |
| Abrir sin red               | PWA con `vite-plugin-pwa` (service worker)                 | La app ya está instalada      |
| Datos ya cargados           | Caché de consultas persistida (TanStack Query o IndexedDB) | SQLite o almacenamiento local |
| Cola de acciones pendientes | IndexedDB (por ejemplo, con Dexie)                         | SQLite                        |
| Saber si hay red            | `navigator.onLine` y fallos de red reales                  | API de red del sistema        |

## Reglas

- **Cada acción tiene un id único creado en el cliente** (UUID). Se envía como `Idempotency-Key`; el backend guarda las claves ya procesadas y no repite la operación si llega dos veces.
- **La cola se envía en orden** y reintenta con espera creciente. Un error de negocio (409, 422) no se reintenta: se muestra al usuario.
- **El servidor decide.** Lo que depende de datos compartidos (cupos, stock, saldos) no se confirma sin conexión: queda **pendiente** hasta que el servidor responda.
- **Conflictos:** por defecto gana el servidor y se avisa al usuario de qué cambió. Si el proyecto necesita otra política, se decide y se anota en `docs/arquitectura/decisiones.md`.
- **Siempre visible:** un indicador de "sin conexión", y en cada elemento si está sincronizado, pendiente o con error.
- **Qué no funciona sin red** (pagos, IA, inicio de sesión nuevo) se dice en la interfaz y se deshabilita, en lugar de fallar en silencio.
- **Datos sensibles:** lo que se guarda en el dispositivo es lo mínimo necesario y se borra al cerrar sesión.

## Comprobación

- Probar con la red desactivada en las herramientas del navegador: abrir la app, hacer acciones, volver a conectar y ver que se envían una sola vez.
- Probar el caso de conflicto: dos dispositivos cambian lo mismo sin conexión.
- La skill `sin-conexion` tiene el detalle de implementación.

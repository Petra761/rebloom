# IA en el producto

Fecha de redacción: 05-12-2026

Todo proyecto incluye al menos un uso real de IA. No se trata de la IA que ayuda a programar, sino de la que usa el usuario final.

## Opciones

| Opción            | Qué hace                                                                                     | Cuándo conviene                                                  |
| ----------------- | -------------------------------------------------------------------------------------------- | ---------------------------------------------------------------- |
| Extracción        | Convierte texto libre, voz o imágenes en datos estructurados                                 | Los usuarios escriben como hablan (mensajes, formularios largos) |
| Asistente         | Conversa con el usuario y ejecuta acciones a través de herramientas del backend              | Hay tareas de varios pasos o usuarios poco técnicos              |
| Análisis de datos | Responde preguntas sobre los datos del sistema ("¿qué semana vendí más?") y propone acciones | El sistema acumula datos útiles para decidir                     |
| Servidor MCP      | Expone las operaciones del backend como herramientas que cualquier agente externo puede usar | Se quiere conectar la app con agentes (Claude u otros)           |

**Recomendación por defecto:** construir las operaciones como **herramientas** del backend una sola vez y reutilizarlas en el asistente, en el análisis de datos y en un servidor MCP.

```mermaid
flowchart LR
    U[Usuario en la app] --> AS[Asistente]
    AG[Agente externo] --> MCP[Servidor MCP]
    AS --> H[Herramientas del backend]
    MCP --> H
    H --> SV[Servicios]
    SV --> DB[(Base de datos)]
```

## Reglas

- **Los números salen del sistema, no del modelo.** La IA elige qué herramienta usar y redacta, pero cifras, cupos, precios y estados vienen de consultas reales.
- **La IA no decide reglas de negocio.** Lo que se puede o no hacer lo valida el servicio, igual que si la acción viniera de un formulario.
- **Toda salida del modelo se valida** contra un esquema antes de usarse. Si no pasa, se rechaza o se pide aclaración.
- **Acciones que cambian datos** (crear, borrar, pagar) piden confirmación del usuario antes de ejecutarse.
- **Un solo lugar para el prompt y el esquema**, compartido por todos los proveedores. Se cambia ahí, no en cada integración.
- **Proveedor intercambiable** detrás de una interfaz. Se prefiere uno con plan gratuito para la demo y otro como respaldo.
- **Sin conexión o sin cuota:** la app sigue funcionando sin la IA, con un camino manual.
- **Idiomas:** responde en el idioma del usuario. Ver [Idiomas](./idiomas.md).
- **Claves** solo en `backend/.env`. Ninguna llamada a un modelo sale del frontend. Ver [Secretos](./secretos.md).
- **Datos personales:** se envía al modelo lo mínimo necesario.

## Servidor MCP

- Vive dentro de `backend/`, como un proyecto o servicio más, y llama a los mismos servicios que la API. No accede a la base de datos por su cuenta.
- Cada herramienta tiene nombre, descripción clara y esquema de entrada y salida.
- Requiere autenticación: un agente solo ve los datos del usuario que lo conectó.
- Las herramientas de solo lectura se exponen primero; las que escriben, después y con confirmación.

## Evaluación

La rúbrica pide comparar con una alternativa sin IA y medir con casos de prueba. La skill `evidencia-ia` guía cómo hacerlo. Los resultados se anotan en `docs/ia/evidencia.md`; lo que no se midió se marca `sin medir`.

## Skills

- `ia-producto`: elegir la opción, diseñar herramientas, asistente y servidor MCP.
- `evidencia-ia`: casos de prueba, métricas y comparación.
- `claude-api` (viene con Claude Code): si el proveedor es Claude.

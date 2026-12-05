---
name: ia-producto
description: Úsala al decidir o construir la IA que usa el usuario final - extracción de datos, asistente con herramientas, análisis de datos o servidor MCP para conectar agentes externos. No es para la IA que ayuda a programar.
---

# IA en el producto

**Antes de escribir código**, la idea de implementación debe estar aprobada por el usuario (ver `AGENTS.md`). La guía está en `docs/guias/ia-en-el-producto.md`.

## 1. Elegir el uso

Lee `docs/producto/` y propone **una o dos** opciones que resuelvan un problema real del usuario, no IA de adorno:

| Opción | Pregunta que la justifica |
|---|---|
| Extracción | ¿El usuario escribe, habla o fotografía en vez de llenar formularios? |
| Asistente | ¿Hay tareas de varios pasos que se piden mejor conversando? |
| Análisis de datos | ¿El sistema guarda datos con los que el usuario podría decidir mejor? |
| Servidor MCP | ¿Tiene valor que un agente externo opere la app por el usuario? |

Recomendación por defecto: **herramientas del backend** reutilizadas por el asistente y por un servidor MCP. Indica también la alternativa sin IA que se usará para comparar (rúbrica).

## 2. Herramientas del backend

- Carpeta `backend/Herramientas/` (o el nombre que fije la arquitectura). Cada herramienta llama a un **servicio existente**; nunca al repositorio ni a la base directamente.
- Cada una con: nombre en `snake_case`, descripción que diga cuándo usarla, esquema JSON de entrada y salida, y si es de **solo lectura** o **escribe**.
- Empieza por las de solo lectura. Las que escriben exigen confirmación del usuario antes de ejecutarse.
- Las herramientas de análisis ejecutan consultas agregadas (conteos, sumas, tendencias por periodo) y devuelven números. El modelo los explica; no los calcula.
- Toda herramienta respeta los permisos del usuario que la invoca.

## 3. Asistente o análisis de datos

- Bucle de herramientas: el modelo recibe el mensaje, elige herramientas, el backend las ejecuta y devuelve el resultado, el modelo responde.
- Un solo archivo de instrucciones y esquemas compartido por todos los proveedores. Proveedor detrás de una interfaz (`IProveedorIA`); uno gratuito como principal y otro de respaldo.
- Validar toda salida contra su esquema. Lo que no valida se rechaza o se pide aclaración.
- Responder en el idioma del usuario (skill `idiomas`).
- Límite de pasos por conversación, tiempo de espera y mensaje claro si la IA no está disponible. La app sigue funcionando por el camino manual.
- Claves solo en `backend/.env` (skill `secretos`). El frontend habla con el backend, nunca con el proveedor.
- En la interfaz: indicar que la respuesta viene de IA, mostrar de qué datos salió y permitir corregir.

## 4. Servidor MCP

- Proyecto dentro de `backend/` que reutiliza los servicios y las mismas herramientas. Comparte `backend/.env`.
- SDK oficial de MCP para el lenguaje del backend (para .NET, `ModelContextProtocol`); transporte HTTP para conectarlo desde clientes remotos y stdio para pruebas locales. Comprueba la versión actual en la documentación antes de instalar.
- Autenticación obligatoria: token por usuario. Un agente solo ve los datos de quien lo conectó.
- Documentar en `docs/ia/mcp.md`: cómo conectarlo desde Claude u otro cliente, lista de herramientas y ejemplo de uso para la demo.
- Probar con el inspector de MCP antes de conectarlo a un agente.

## 5. Evaluación

Usa la skill `evidencia-ia`: casos normales y difíciles en los dos idiomas, alternativa sin IA, métricas definidas antes de ejecutar y resultados en `docs/ia/evidencia.md`. No se inventa ningún número.

## Cierre

Muestra una conversación real de punta a punta (pregunta, herramientas llamadas, respuesta) y el resultado de la evaluación.

Si todo pasó, recomienda el commit al usuario con los archivos y el mensaje sugerido (ver "Commits" en `AGENTS.md`). No lo hagas tú.

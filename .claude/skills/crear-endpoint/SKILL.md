---
name: crear-endpoint
description: Úsala al crear o modificar un endpoint, servicio, repositorio, entidad o migración en backend/.
---

# Crear un endpoint

**Antes de escribir código**, la idea de implementación debe estar aprobada por el usuario (ver `AGENTS.md`).

Lee `docs/arquitectura/vision-general.md` y sigue el estilo del código existente.

## Propuesta que se aprueba

Ruta y método, entrada y salida, reglas de negocio, errores (con su `codigo`), cambios en la base, variables de entorno nuevas y archivos que se tocan. Marca los archivos compartidos.

Si el endpoint cambia el contrato acordado (`docs/arquitectura/contrato.md`), dilo: hay que avisar al equipo antes.

## Orden de implementación

1. `Models/`: la entidad, si hace falta.
2. `Data/`: configuración en el `DbContext`.
3. `Dtos/`: entrada y salida. Nunca se expone una entidad.
4. `Repositories/`: interfaz e implementación. Solo acceso a datos.
5. `Services/`: interfaz e implementación. Aquí van las reglas de negocio.
6. `Controllers/`: recibe HTTP, llama al servicio y devuelve el resultado. Usamos controladores, no Minimal APIs.
7. Registra las dependencias en `Program.cs`.

Un archivo por clase. Para convenciones HTTP usa la skill `dotnet-webapi`; para tablas, `postgresql-table-design`.

## Reglas

- **Errores con código, no con frases:** ProblemDetails con un `codigo` estable en `snake_case` (`cupo_agotado`) y los datos necesarios en `detalle`. El frontend lo traduce. Si el código es nuevo, avisa para que se agregue a los archivos de idioma.
- **Textos que envía el backend** (correos, bots, PDF): desde `Plantillas/es/` y `Plantillas/en/`, según el idioma del usuario o `Accept-Language` (skill `idiomas`).
- **Idempotencia:** los endpoints que crean o cambian datos aceptan `Idempotency-Key`; si la clave se repite, devuelven la misma respuesta sin ejecutar de nuevo. Acepta ids generados por el cliente (UUID) cuando tenga sentido (skill `sin-conexion`).
- **Concurrencia:** si dos personas pueden cambiar lo mismo, campo de versión y 409 con el estado actual. Lo que no se puede sobrevender (cupos, stock) se bloquea en la transacción.
- **IA:** si el endpoint usa IA, la salida del modelo se valida contra su esquema y las reglas de negocio las decide el servicio, no el modelo. Si conviene exponerlo como herramienta para el asistente o el servidor MCP, propónlo (skill `ia-producto`).
- **Variables de entorno:** las nuevas van a `backend/.env.example` en el mismo cambio y se leen por configuración tipada (skill `secretos`).
- **Pruebas:** al menos una prueba rápida de la regla de negocio principal en el servicio. Las que hoy fallan a propósito llevan la categoría `Diagnostico`.

## Migraciones

- Pregunta antes de crear una. Solo una persona del equipo puede crearla a la vez.
- Antes, trae los cambios del repositorio.
- Nunca edites ni borres una migración que ya esté compartida.

## Cierre

Compila, corre las pruebas, prueba el endpoint (incluido un error y una petición repetida con la misma `Idempotency-Key` si aplica) y muestra las respuestas obtenidas. Aplica CSharpier.

Si todo pasó, recomienda el commit al usuario con los archivos y el mensaje sugerido (ver "Commits" en `AGENTS.md`). No lo hagas tú.

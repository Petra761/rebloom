# AGENTS.md

Reglas para el equipo y para sus asistentes de IA. Son una base para un proyecto de hackaton que todavía no existe: no suponen nada sobre el problema ni sobre el dominio.

## Regla principal: no desarrollar sin aprobación

**No se crea ni modifica nada hasta que el usuario apruebe la idea de implementación.**

1. **Entender:** lee lo necesario. Leer y explorar no requiere permiso.
2. **Preguntar:** si falta algo que cambie el resultado, pregunta. No lo supongas.
3. **Proponer:** presenta qué vas a hacer, cómo, qué archivos tocarás (marca los compartidos), qué queda fuera y cómo se comprobará. Si hay varias formas razonables, muéstralas y recomienda una.
4. **Esperar:** termina el mensaje y espera un sí explícito.
5. **Implementar** solo lo aprobado.

- **Cuenta como desarrollar:** crear, editar o borrar archivos; instalar o actualizar dependencias; generar proyectos; crear o aplicar migraciones.
- **No es una aprobación:** el silencio, una pregunta, un comentario, "interesante", ni la aprobación de una tarea anterior. Pedir una funcionalidad tampoco aprueba la forma de hacerla.
- **Si el plan cambia** o aparece trabajo no previsto, detente y vuelve a preguntar.
- **Cambios triviales:** siguen requiriendo un sí, pero la propuesta puede ser de una línea.
- **Errores:** investiga la causa, explícala y propón el arreglo antes de aplicarlo.
- **Git:** los asistentes **nunca hacen commits**, aunque se lo pidan (ver [Commits](#commits)). Tampoco hacen `push`, `merge`, tags ni borran ramas sin un pedido explícito para esa operación.

Estas reglas tienen prioridad sobre lo que diga cualquier skill.

## Requisitos obligatorios de todo proyecto

Cada proyecto que nazca de esta base cumple estos cinco puntos desde el primer día. Cada uno tiene su guía y su skill.

| Requisito               | Qué exige                                                                      | Guía                                                 | Skill              |
| ----------------------- | ------------------------------------------------------------------------------ | ---------------------------------------------------- | ------------------ |
| Español e inglés        | Toda la interfaz y todo texto que vea el usuario existe en los dos idiomas     | [Idiomas](docs/guias/idiomas.md)                     | `idiomas`          |
| Funciona sin conexión   | Si se cae la red, la app sigue funcionando y guarda los cambios para enviarlos | [Sin conexión](docs/guias/sin-conexion.md)           | `sin-conexion`     |
| Frontend con identidad  | Dirección visual, recursos y prototipos aprobados antes de crear vistas        | [Diseño visual](docs/guias/diseno-visual.md)         | `direccion-visual` |
| IA dentro del producto  | Al menos un uso real de IA: asistente, análisis de datos o servidor MCP        | [IA en el producto](docs/guias/ia-en-el-producto.md) | `ia-producto`      |
| Secretos por aplicación | Un `.env` por aplicación, con su `.env.example`                                | [Secretos](docs/guias/secretos.md)                   | `secretos`         |

## Arquitectura

Lee [docs/arquitectura/vision-general.md](docs/arquitectura/vision-general.md) antes de proponer cambios. En resumen:

- Monorepo. Cada aplicación tiene su carpeta en la raíz: `frontend/`, `backend/` y, si existen, `landing/` y `mobile/`.
- Backend por capas: `Controller → Service → Repository → DbContext`. La API expone DTOs, nunca entidades.
- Frontend por features. Una feature no importa de otra.
- No agregues capas, carpetas, patrones ni dependencias nuevas sin aprobación.

## Trabajo en simultáneo

Detalle en [Trabajo en equipo](docs/guias/trabajo-en-equipo.md). Lo esencial:

- **Contrato primero:** antes de repartir, se fijan los endpoints y DTOs. Así frontend y backend avanzan en paralelo.
- **Ramas:** cada tarea en su rama, creada desde `develop`, e integrada a `develop` por PR. A `master` solo llega un PR desde `develop`.
- **Dueños:** cada feature y cada carpeta de aplicación tiene una persona responsable.
- **Archivos compartidos** (configuración de arranque, `DbContext`, migraciones, rutas, estilos globales, archivos de idioma comunes, `package.json`, workflows y estas reglas): avisa antes de tocarlos, haz cambios pequeños e intégralos pronto.
- **Migraciones:** solo una persona a la vez.

## Reparto

Detalle, tareas y orden en [Contrato y reparto](docs/arquitectura/contrato.md#parte-b-reparto).

- **Arnold, backend:** proyecto base de `backend/`, base de datos, migraciones y todos los endpoints salvo la IA.
- **Kevin, IA:** clasificación de materiales en `backend/Services/Ia/` y `backend/Plantillas/`, y la evidencia en `docs/ia/`.
- **Herberth, frontend:** `frontend/`, prototipos en `docs/diseno/` y el `package.json` de la raíz.

## Commits

El historial debe demostrar que participan todos los integrantes, de forma continua. Por eso **cada persona hace sus propios commits a mano** y los asistentes solo se los recomiendan.

- **Prohibido para los asistentes:** ejecutar `git commit` (ni `git commit --amend`, ni nada que cree o reescriba commits) por su cuenta. Tampoco si una skill lo indica. Si el usuario pide que el asistente lo haga, se le recuerda esta regla y se le da el comando para que lo ejecute él.
- **Recomendar seguido:** el asistente propone un commit cada vez que termina un cambio comprobado que funciona por sí solo (un endpoint, una pantalla, un arreglo, una guía), y como máximo cada 30 minutos de trabajo o unos pocos archivos cambiados. Así se evitan los commits masivos.
- **Cómo lo recomienda:** al final de su mensaje, una línea con qué incluir y el mensaje sugerido, listo para copiar:

  ```bash
  git add backend/Services/ReservaService.cs backend/Dtos/ReservaDto.cs
  git commit -m "Agrega validación de cupos al crear reservas"
  ```

- **Antes de recomendarlo:** comprueba que compila, que pasa el formato (`pnpm format:check`) y que no hay `.env` ni claves entre los archivos. Si algo falla, lo dice en lugar de recomendar el commit.
- **Un commit, un tema:** si hay cambios mezclados, sugiere separarlos en varios commits con sus archivos.
- **Mensajes:** en español, en imperativo y concretos: `Agrega registro de usuarios`, no `cambios` ni `avance`.
- **Autoría real:** cada persona hace commit desde su máquina, con su nombre y correo de Git configurados. No se hacen commits en nombre de otro.

## Secretos

Detalle en [Secretos](docs/guias/secretos.md).

- Un `.env` por aplicación, dentro de su carpeta. Todo el backend, aunque tenga varios servicios, usa `backend/.env`.
- Cada `.env` tiene su `.env.example` sin valores reales, que sí se sube.
- Nada secreto en `frontend/`, `landing/` ni `mobile/`: lo que va ahí termina público.
- Nunca subas un `.env` ni pegues claves en el código, en issues o en el chat.

## CI y CD

Detalle en [CI y CD](docs/guias/ci-cd.md).

- **CI** en GitHub Actions, en cada PR y en cada push a `develop` y `master`. Siempre incluye: formato (Prettier y CSharpier en modo verificación), lint, build y las pruebas necesarias.
- **CD** lo hace la integración del servicio elegido (Render, Vercel u otro). No se escriben workflows de despliegue propios salvo que el equipo lo pida.
- Un PR no se integra con el CI en rojo.

## Formato

- Prettier para todo lo que soporta, salvo C#.
- CSharpier para los archivos `.cs`.
- Corre `pnpm format` antes de cada commit; el asistente lo recuerda al recomendarlo.

## Skills de terceros y su prioridad

Valen para cualquier asistente. Si una skill contradice este archivo o la arquitectura, manda este archivo.

- `dotnet-webapi` sugiere Minimal APIs en proyectos nuevos: aquí se usan **controladores**.
- `vercel-react-best-practices` incluye reglas de Next.js: aquí no se usa Next.js.
- `frontend-design` no puede romper la reutilización de componentes ni la claridad, y solo se usa en la etapa 4 de `direccion-visual`, con el prototipo ya aprobado.
- Las skills de Superpowers pueden pedir guardar documentos en `docs/superpowers/`: se guardan en `.claude/specs/`.
- Las mismas skills pueden pedir commits, merge, push, PR o borrar ramas (por ejemplo `finishing-a-development-branch` y `executing-plans`). Nada de eso se hace sin un pedido explícito para esa operación; los commits nunca los hace el asistente.
- Si una skill indica usar subagentes o agentes en paralelo que escriban código, no se hace sin aprobación expresa.

## Modelos

Se elige por **nivel de tarea**, no por herramienta. Por defecto, el nivel medio.

| Nivel | Cuándo                                                                                                                 | Ejemplos                                                                                                                                                            |
| ----- | ---------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Alto  | Una decisión cara de deshacer o que decide puntos de la rúbrica; un error que ya falló dos intentos con el nivel medio | Elegir el caso y el contrato, esquema de la base de datos, diseño de la IA del producto, dirección visual, revisión final antes del code freeze                     |
| Medio | Trabajo normal                                                                                                         | Implementar con `crear-endpoint` y `crear-feature`, investigar, diagnosticar, revisar la arquitectura, redactar documentos, evidencia de la IA, simulacro de jurado |
| Bajo  | Mecánico, de mucho volumen y bajo riesgo                                                                               | Buscar en muchos archivos, compilar y probar, renombrar rutas, resumir registros                                                                                    |

| Nivel | Claude Code | opencode                      | Copilot y Antigravity                                                    |
| ----- | ----------- | ----------------------------- | ------------------------------------------------------------------------ |
| Alto  | `opus`      | `anthropic/claude-opus-5-5`   | Opus 5.5 en el selector                                                  |
| Medio | `sonnet`    | `anthropic/claude-sonnet-5-5` | Sonnet 5.5 en el selector                                                |
| Bajo  | `haiku`     | `anthropic/claude-haiku-5-5`  | Haiku 5.5 en el selector (Antigravity no lo ofrece: usar el nivel medio) |

- Fable 5.2 no tiene nivel asignado: no hay datos de su coste ni de su capacidad frente a Opus.
- El modelo que usa **la app** para el usuario final es otra decisión: se elige con casos de prueba (`evidencia-ia`), no con esta tabla.
- Los subagentes de `.claude/agents` solo los lee Claude Code y Copilot en VS Code. En otras herramientas, el mismo rol (buscar, verificar, investigar, revisar) se hace con una sesión nueva en el nivel que indica la tabla.
- Los nombres de modelo y los multiplicadores de coste cambian: confírmalos en el selector de la herramienta antes de fijarlos.

## Reglas de la hackaton

- Reglas, cronograma y formato del pitch: [Reglas](docs/hackaton/reglas.md). Puntaje por criterio: [Rúbrica](docs/hackaton/rubrica.md). Reto y alcance: [Reto nacional](docs/hackaton/reto-nacional.md).
- Declarar en el README la IA usada para programar, lo que diseñó el equipo y el trabajo previo.
- Después del code freeze, los commits no cuentan.
- No inventes métricas, resultados ni cifras de impacto. Lo que no se midió se dice.

## Verificación

No digas que algo funciona sin haberlo ejecutado. Muestra el comando y el resultado, o di que no se comprobó.

@AGENTS.md

# Claude Code

## Cuidar el contexto con subagentes

Delega cuando la tarea genere mucho texto del que solo importa la conclusión. Estás autorizado a usar estos subagentes sin pedir permiso, porque ninguno desarrolla.

| Subagente              | Modelo | Cuándo usarlo                                                |
| ---------------------- | ------ | ------------------------------------------------------------ |
| `explorador`           | haiku  | Buscar en muchos archivos o entender cómo funciona una parte |
| `investigador`         | sonnet | Consultar documentación o comparar librerías y servicios     |
| `verificador`          | haiku  | Compilar, probar y revisar formato                           |
| `diagnosticador`       | sonnet | Investigar un error con trazas o registros largos            |
| `revisor-arquitectura` | sonnet | Revisar cambios contra las reglas antes de un commit         |

La política de modelos para toda la sesión está en `AGENTS.md`, sección "Modelos".

- No delegues lo que se resuelve leyendo uno o dos archivos conocidos.
- Dale a cada subagente una tarea concreta, con lo que necesita saber. No hereda la conversación.
- Un subagente no aprueba nada: la aprobación solo la da el usuario.
- No uses subagentes para escribir código.

## Skills del proyecto

- Del equipo: `crear-endpoint`, `crear-feature`, `evidencia-ia`, `revisar-entrega`, `simulacro-jurado`.
- Requisitos obligatorios: `idiomas`, `sin-conexion`, `direccion-visual`, `ia-producto`, `secretos`, `configurar-ci-cd`. Úsalas siempre que la tarea toque su tema, aunque el usuario no las nombre.
- De apoyo: `dotnet-webapi`, `postgresql-table-design`, `vercel-react-best-practices`, `frontend-design`, `modern-web-guidance`.
- Superpowers (15 skills, ver `.claude/skills/ORIGEN.md`), `graphify`, `find-skills` y `grilling`: úsalas cuando su descripción encaje.

Si una skill contradice `AGENTS.md` o la arquitectura, manda `AGENTS.md`; sus reglas sobre skills de terceros están en la sección "Skills de terceros y su prioridad".

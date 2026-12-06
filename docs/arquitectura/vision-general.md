# Visión general de la arquitectura

Monorepo con React, .NET 10 y PostgreSQL. Las carpetas de código **todavía no existen**: aquí se define dónde irá cada cosa. No supone nada sobre el problema que se resolverá.

## Carpetas del repositorio

```
/
├── frontend/              aplicación React, con su .env
├── backend/               API .NET 10 y, si hay, servicios y servidor MCP; un solo .env
├── landing/               solo si hay landing, con su .env
├── mobile/                solo si hay app móvil, con su .env
├── docs/                  documentos, en .md y por categoría
├── .github/workflows/     CI (el CD lo hace el servicio de despliegue)
├── .claude/               skills, subagentes, ajustes y specs
├── .agents/skills         enlace a .claude/skills para otros asistentes
├── .config/               herramientas de .NET (CSharpier)
├── AGENTS.md              reglas del equipo
├── CLAUDE.md              reglas propias de Claude Code
├── README.md
└── package.json           comandos de la raíz
```

## Backend

```
backend/
├── Controllers/    reciben HTTP y llaman a un servicio
├── Services/       reglas de negocio e integración con la IA
├── Herramientas/   operaciones expuestas a la IA y al servidor MCP (si hay)
├── Plantillas/     textos que envía el backend, por idioma (es/, en/)
├── Repositories/   acceso a datos con EF Core
├── Models/         entidades
├── Dtos/           lo que entra y sale de la API
├── Data/           DbContext y migraciones
└── Program.cs      configuración y dependencias
```

Flujo: `Controller → Service → Repository → DbContext → PostgreSQL`.

| Regla                  | Detalle                                                                                        |
| ---------------------- | ---------------------------------------------------------------------------------------------- |
| Controladores delgados | Sin lógica de negocio ni acceso a la base                                                      |
| Solo DTOs hacia fuera  | Las entidades no salen de la API                                                               |
| Un archivo por clase   | Cada interfaz va en la carpeta de su implementación                                            |
| Errores                | Se devuelven como ProblemDetails con un `codigo` que el frontend traduce                       |
| Idempotencia           | Las operaciones que crean o cambian datos aceptan `Idempotency-Key`, para la cola sin conexión |

## Frontend

```
frontend/src/
├── features/<feature>/
│   ├── components/   solo de esta feature
│   ├── hooks/
│   ├── api/          llamadas de la feature
│   ├── pages/
│   ├── i18n/         es.json y en.json de la feature
│   ├── types.ts
│   └── index.ts      lo público de la feature
├── components/       componentes reutilizables
├── shared/           cliente HTTP, i18n, cola sin conexión, estilos y tokens
└── app/              rutas y layout
```

| Regla             | Detalle                                                                  |
| ----------------- | ------------------------------------------------------------------------ |
| Features aisladas | Una feature no importa de otra                                           |
| Compartir         | Lo que usan dos o más pasa a `components/` o `shared/`                   |
| Puerta de entrada | Desde fuera solo se importa por `index.ts`                               |
| Dirección         | `components/` y `shared/` no importan de `features/`                     |
| API               | Las llamadas usan el cliente HTTP de `shared/`, que encola si no hay red |
| Textos            | Ninguno escrito directo: todo pasa por `t('clave')`                      |
| Estilos           | Solo valores de los _design tokens_                                      |

## Documentos

```
docs/
├── hackaton/             reglas, rúbrica y reto nacional
├── guias/                reglas obligatorias: idiomas, sin conexión, diseño, IA, secretos, CI y CD, equipo
├── diseno/               dirección visual, recursos y prototipos aprobados
├── arquitectura/contrato.md
├── arquitectura/vision-general.md
├── arquitectura/decisiones.md
├── producto/problema-y-alcance.md
├── producto/impacto-y-viabilidad.md
├── ia/evidencia.md
├── ia/mcp.md             solo si hay servidor MCP
├── ia/uso-responsable.md
├── demo/demostracion.md
└── diagramas/
    ├── arquitectura.puml
    └── base-de-datos.dbml
```

Por ahora existen este documento y las guías de `docs/guias/`.

- Diagrama del README: **Mermaid**, obligatorio.
- Diagramas complejos: **PlantUML** (`.puml`).
- Base de datos: **DBML**.

## Herramientas

- Comandos desde la raíz con `package.json` y pnpm.
- Previstos: `pnpm dev`, `pnpm format`, `pnpm format:check`, `pnpm lint`, `pnpm build`, `pnpm test`.
- Prettier formatea lo que soporta, sin tocar C#. Los `.cs` usan solo CSharpier.

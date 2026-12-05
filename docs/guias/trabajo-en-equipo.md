# Trabajo en equipo

Fecha de redacción: 05-12-2026

Cómo trabajan varias personas y varios asistentes de IA a la vez sin pisarse.

## Orden de arranque

```mermaid
flowchart TD
    A[Elegir problema y alcance] --> B[Fijar el contrato: endpoints, DTOs y modelo de datos]
    B --> C[Repartir features y dueños]
    C --> D1[Frontend con datos de prueba]
    C --> D2[Backend contra el contrato]
    C --> D3[Dirección visual y prototipos]
    D1 --> E[Integrar en develop]
    D2 --> E
    D3 --> D1
```

1. **Contrato primero.** Antes de repartir se escriben los endpoints, los DTOs de entrada y salida y las tablas principales. Se guardan en `docs/arquitectura/contrato.md` (o en el OpenAPI que genere el backend).
2. **Repartir.** Cada feature tiene un dueño. El reparto se anota en `AGENTS.md`.
3. **Avanzar en paralelo.** El frontend trabaja con datos de prueba que respetan el contrato; el backend lo implementa. Si el contrato cambia, se avisa antes de cambiarlo.

## Commits

Cada integrante hace sus propios commits a mano, con su nombre y correo de Git. Los asistentes de IA tienen prohibido hacerlos: solo los recomiendan cada vez que termina un cambio comprobado, para que el historial muestre la participación de todos y no haya commits masivos. Detalle en `AGENTS.md`.

## Ramas y PR

- Cada tarea va en su rama, creada desde `develop`: `feature/<nombre>`, `fix/<nombre>`, `docs/<nombre>`.
- Las ramas viven poco: se integran a `develop` por PR en cuanto la tarea funciona, aunque sea pequeña.
- Antes de abrir el PR: `pnpm format`, CI en verde en local y la rama actualizada con `develop`.
- Otra persona revisa el PR. Si nadie puede, el autor lo integra con el CI en verde y lo avisa.
- Issues en la descripción del PR: `Closes #N` si queda resuelto del todo; `Refs #N` si avanza en parte.
- A `master` solo llega un PR desde `develop`, con versión nueva.

## Dueños y archivos compartidos

- Cada carpeta de aplicación (`frontend/`, `backend/`, `landing/`, `mobile/`) y cada feature tiene un dueño. Se puede reflejar en `.github/CODEOWNERS`.
- Los archivos compartidos se tocan con cambios pequeños que se integran pronto, y avisando antes:
  - configuración de arranque del backend, `DbContext` y migraciones;
  - rutas, layout y estilos globales del frontend, y los _design tokens_;
  - archivos de idioma comunes (`common`);
  - `package.json`, workflows de CI, `.env.example` y estas reglas.
- **Migraciones:** solo una persona a la vez. Se avisa al empezar y al integrar.

## Asistentes de IA en paralelo

- Cada asistente trabaja en su propia rama o worktree, nunca dos en los mismos archivos.
- Una tarea por asistente, con su propuesta aprobada antes de escribir código.
- El asistente no hace commits: los recomienda y la persona los ejecuta.
- Lo que un asistente afirma (pruebas que pasan, cifras) se comprueba con la salida real antes de darlo por bueno.

## Comunicación

- Al empezar algo compartido: avisar en el canal del equipo qué archivo se toca.
- Al integrar algo que cambia el contrato, las variables de entorno o las dependencias: avisar para que los demás actualicen.
- Las claves se pasan por un canal privado, nunca en el repositorio.

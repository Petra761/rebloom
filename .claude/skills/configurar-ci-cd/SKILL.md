---
name: configurar-ci-cd
description: Úsala al crear o cambiar el CI en GitHub Actions (formato con Prettier y CSharpier, lint, build, pruebas, secretos) o al conectar el despliegue continuo con el servicio elegido (Render, Vercel u otro).
---

# Configurar CI y CD

**Antes de escribir código**, la idea de implementación debe estar aprobada por el usuario (ver `AGENTS.md`). La guía está en `docs/guias/ci-cd.md`.

## CI

1. Copia [ci.yml](ci.yml) a `.github/workflows/ci.yml`.
2. Borra los jobs de aplicaciones que no existan y duplica el de `frontend` para `landing/` o `mobile/` si existen.
3. Ajusta los comandos a los scripts reales de cada `package.json` y proyecto. Si un script no existe (`lint`, `test`, `i18n:check`), créalo o pregunta; no borres el paso en silencio.
4. Comprueba que existan los requisitos de la plantilla:
   - `packageManager` en el `package.json` raíz (lo usa `pnpm/action-setup`).
   - `.config/dotnet-tools.json` con CSharpier.
   - Pruebas de diagnóstico marcadas con `[Trait("Category", "Diagnostico")]` (o el equivalente del framework de pruebas).
5. Corre en local lo mismo que el CI antes de subirlo: `pnpm format:check`, lint, build y pruebas. Muestra la salida.

Reglas que no se negocian:

- El paso de **formato siempre está**: Prettier y CSharpier en modo verificación.
- Corren en cada PR y en cada push a `develop` y `master`.
- Solo bloquean las pruebas rápidas y estables. Las de diagnóstico van con `continue-on-error` y suben su informe.
- Nada de rendimiento en el CI.
- Ningún secreto en el workflow. Si una prueba necesita uno, va en *GitHub Secrets* y se pide al usuario que lo cargue.

## CD

**No se escribe un workflow de despliegue.** Se usa la integración del servicio que el equipo eligió. Si no está elegido, pregunta y anota la decisión en `docs/arquitectura/decisiones.md`.

### Vercel (frontend o landing)

- El usuario importa el repositorio en el panel de Vercel; tú preparas lo que va en el repositorio.
- Directorio raíz: `frontend/` (o `landing/`). Framework: Vite. Salida: `dist`.
- Si es SPA con rutas del cliente, `vercel.json` con la reescritura a `index.html`.
- Variables `VITE_*` copiadas de `frontend/.env.example` al panel.
- Rama de producción: `master`. Las vistas previas por PR vienen activadas.

### Render (backend, base de datos, workers)

- `render.yaml` (Blueprint) en la raíz: un servicio por aplicación con `rootDir`, `autoDeploy: true` y `branch: master`. Para .NET, servicio Docker con un `Dockerfile` en `backend/`.
- Base de datos con `fromDatabase` para la cadena de conexión.
- Variables secretas con `sync: false` (se cargan a mano en el panel) y los nombres de `backend/.env.example`.
- Activar en el panel desplegar solo cuando pasan los checks, si está disponible.
- Si están instaladas, usa las skills de Render (`render-blueprints`, `render-deploy`, `render-env-vars`).

### Otro servicio

Usa su integración con GitHub. Mismo criterio: `master` a producción, variables en el panel, sin workflows propios.

## Cierre

- Muestra el resultado local de cada paso del CI.
- Indica qué debe hacer el usuario en el panel del servicio (conectar el repositorio, cargar variables), porque eso no lo puedes hacer tú.
- No hagas push ni abras PR sin autorización explícita.

Si todo pasó, recomienda el commit al usuario con los archivos y el mensaje sugerido (ver "Commits" en `AGENTS.md`). No lo hagas tú.

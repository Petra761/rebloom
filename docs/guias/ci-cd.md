# CI y CD

Fecha de redacción: 05-12-2026

Qué se comprueba en cada cambio y cómo llega el código a producción.

```mermaid
flowchart LR
    A[Rama de trabajo] -->|PR| B[develop]
    B -->|PR con versión| C[master]
    A -. CI .-> V{Formato, lint, build, pruebas}
    B -. CI .-> V
    C -. CI .-> V
    B -->|integración del servicio| P[Entorno de pruebas]
    C -->|integración del servicio| Q[Producción]
```

## CI: GitHub Actions

Se ejecuta en cada PR y en cada push a `develop` y `master`. La plantilla está en la skill `configurar-ci-cd`.

| Paso                   | Comando de ejemplo                                           | Bloquea |
| ---------------------- | ------------------------------------------------------------ | ------- |
| Formato del frontend   | `pnpm exec prettier --check .`                               | Sí      |
| Formato de C#          | `dotnet csharpier check .`                                   | Sí      |
| Lint                   | `pnpm -r lint`                                               | Sí      |
| Build                  | `pnpm -r build` y `dotnet build`                             | Sí      |
| Pruebas rápidas        | `pnpm -r test` y `dotnet test`                               | Sí      |
| Idiomas completos      | Comprobación de claves faltantes entre `es` y `en`           | Sí      |
| Secretos               | `gitleaks`                                                   | Sí      |
| Pruebas de diagnóstico | Las que hoy fallan a propósito porque detectan un fallo real | No      |

- El paso de formato **siempre** está: Prettier para lo que soporta y CSharpier para C#. El atajo de la raíz es `pnpm format:check`.
- Solo se corren las pruebas **necesarias y estables**. Las lentas o inestables no bloquean.
- Las pruebas de diagnóstico van en un job aparte con `continue-on-error: true` y suben su informe como artefacto. Cuando el fallo se corrige, pasan a bloquear.
- Las mediciones de rendimiento no van en el CI, porque la CPU compartida falsea los tiempos. Se miden en local, con una línea base.
- Si una aplicación no existe (por ejemplo, no hay `mobile/`), su job se elimina del workflow.
- Un PR no se integra con el CI en rojo.

## CD: integración del servicio de despliegue

El despliegue lo hace el propio servicio al detectar cambios en la rama. **No se escriben workflows de despliegue propios** salvo que el equipo lo pida.

| Servicio | Cómo se conecta                                                                            | Bueno para                      |
| -------- | ------------------------------------------------------------------------------------------ | ------------------------------- |
| Vercel   | Importar el repositorio y fijar el directorio raíz (`frontend/` o `landing/`)              | Frontend y landing estáticos    |
| Render   | Un `render.yaml` (Blueprint) en la raíz con `rootDir` por servicio y `autoDeploy` activado | Backend, base de datos, workers |
| Otro     | Usar la integración con GitHub que ofrezca el servicio                                     | Según el caso                   |

- **Qué rama despliega a dónde:** `master` a producción. `develop` a un entorno de pruebas, si el servicio lo permite sin costo.
- **Esperar al CI:** activar en el servicio la opción de desplegar solo cuando los checks pasan, si la tiene.
- **Variables:** se cargan en el panel del servicio, copiando los nombres del `.env.example` de cada aplicación. Ver [Secretos](./secretos.md).
- **Vistas previas por PR:** se activan si el servicio las ofrece gratis.
- El servicio se elige al empezar el proyecto y se anota en `docs/arquitectura/decisiones.md`.
- ReBloom usa Render para todo (API, base y frontend): pasos en [Despliegue en Render](./despliegue-render.md).

## Versiones

- Cada PR de `develop` a `master` lleva una versión nueva (semver), y el título la nombra: `Versión 1.2.0`.
- Ningún push, PR, merge remoto ni tag sin autorización explícita para esa operación concreta.

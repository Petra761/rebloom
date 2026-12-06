# ReBloom

> Ayudamos a **las personas recicladoras de base de Santa Cruz de la Sierra** a identificar qué materiales reciclables recoger, dónde encontrarlos y qué centros de acopio ofrecen mejores condiciones de compra, mediante publicaciones simplificadas de comercios, clasificación asistida por IA y consulta de oportunidades incluso con conectividad limitada.

Proyecto de la **Hackathon Nacional 2026**. Reto: _De la basura al recurso: gestionar mejor los residuos de Bolivia._

## Índice

- [Problema y solución](#problema-y-solución)
- [Actores](#actores)
- [Arquitectura](#arquitectura)
- [Requisitos del proyecto](#requisitos-del-proyecto)
- [Estado actual](#estado-actual)
- [Tecnologías](#tecnologías)
- [Cómo ejecutar en local](#cómo-ejecutar-en-local)
- [Cuentas de demostración](#cuentas-de-demostración)
- [Despliegue](#despliegue)
- [Equipo](#equipo)
- [Declaración de uso de IA](#declaración-de-uso-de-ia)
- [Trabajo previo](#trabajo-previo)
- [Documentación](#documentación)

## Problema y solución

Los negocios de los barrios generan cada día cartón y botellas PET que terminan mezclados con la basura porque no saben dónde entregarlos ni quién puede retirarlos. Al mismo tiempo, las personas recicladoras recorren las calles sin saber dónde hay material disponible.

**ReBloom** es una aplicación web progresiva (PWA) que conecta a los negocios generadores con las personas recicladoras y los centros de acopio:

1. El negocio fotografía o describe su material; la IA propone una clasificación preliminar y el negocio la confirma.
2. El lote aparece con una ubicación aproximada.
3. La persona recicladora lo reserva (el servidor valida la reserva), lo recoge y lo entrega.
4. El centro de acopio confirma el peso real y la cantidad aceptada.
5. El indicador principal son los **kilogramos recibidos y aceptados** por los centros de acopio.

Caso inicial: PET y cartón en una zona urbana de Santa Cruz de la Sierra. Detalle completo en [Problema y alcance](docs/producto/problema-y-alcance.md).

## Actores

| Actor                       | Qué hace en ReBloom                                                            |
| --------------------------- | ------------------------------------------------------------------------------ |
| Negocio generador           | Publica material con foto o texto, confirma la clasificación y sigue el retiro |
| Persona recicladora de base | Consulta lotes cercanos, reserva, recoge y compara precios                     |
| Centro de acopio            | Publica precios y requisitos, confirma peso y recepción                        |
| Administración              | Supervisa usuarios, organizaciones e indicadores                               |

## Arquitectura

Monorepo con frontend React, backend .NET 10 y PostgreSQL.

```mermaid
flowchart LR
    subgraph Cliente["frontend/ — PWA React"]
        UI["Features<br/>(auth, publicar)"]
        Cola["Cola sin conexión<br/>IndexedDB + Dexie"]
        SW["Service Worker"]
        UI --> Cola
    end

    subgraph API["backend/ — API .NET 10"]
        C["Controllers"] --> S["Services"]
        S --> R["Repositories"]
        R --> D["DbContext (EF Core)"]
        S --> IA["Services/Ia<br/>clasificador"]
    end

    DB[("PostgreSQL")]
    Groq["Groq<br/>visión y transcripción"]

    Cola -- "HTTP + Idempotency-Key" --> C
    D --> DB
    IA --> Groq
```

- Backend por capas: `Controller → Service → Repository → DbContext`. La API expone DTOs y devuelve los errores como ProblemDetails con un `codigo` que traduce el frontend.
- Frontend por features: una feature no importa de otra.

Más detalle en [Visión general](docs/arquitectura/vision-general.md), [Contrato y reparto](docs/arquitectura/contrato.md) y [Base de datos](docs/arquitectura/explicacion-base-de-datos.md).

## Requisitos del proyecto

| Requisito              | Cómo se cumple                                                                                                       |
| ---------------------- | -------------------------------------------------------------------------------------------------------------------- |
| Español e inglés       | `i18next` y `react-i18next`; cada feature tiene su `es.json` y `en.json`. Las plantillas de la IA están por idioma   |
| Funciona sin conexión  | PWA con Service Worker, datos y acciones pendientes en IndexedDB (Dexie) y `Idempotency-Key` en el backend           |
| IA dentro del producto | Clasificación de PET y cartón a partir de foto o texto, con detección de contaminación visible y confirmación humana |
| Secretos por app       | `backend/.env` y `frontend/.env`, cada uno con su `.env.example`                                                     |

Guías: [Idiomas](docs/guias/idiomas.md), [Sin conexión](docs/guias/sin-conexion.md), [IA en el producto](docs/guias/ia-en-el-producto.md), [Secretos](docs/guias/secretos.md), [Diseño visual](docs/guias/diseno-visual.md).

## Estado actual

- **Frontend:** pantallas del negocio (entrar, registrarse y publicar un lote con foto, texto o formulario manual).
- **Backend:** autenticación, lotes, fotos, reservas, operaciones del lote (recoger, entregar, recibir), centros, precios, impacto e IA (clasificación y transcripción).
- Reservar, recoger, entregar y recibir todavía se hacen por la API (Scalar o [`backend/Rebloom.Api.http`](backend/Rebloom.Api.http)) hasta que existan sus pantallas.
- **Evidencia de la IA:** pendiente. No se publican métricas de precisión ni de tiempo hasta medirlas con los casos de prueba.

## Tecnologías

| Parte         | Tecnologías                                                                                                           |
| ------------- | --------------------------------------------------------------------------------------------------------------------- |
| Frontend      | React 19, Vite 8, TypeScript, React Router, i18next, Dexie, vite-plugin-pwa, Vitest, oxlint, fuentes Baloo 2 y Nunito |
| Backend       | .NET 10 (controladores), EF Core con Npgsql, JWT Bearer, Scalar (OpenAPI), DotNetEnv                                  |
| Base de datos | PostgreSQL 16 (con `docker-compose.yml` en local)                                                                     |
| IA            | Groq: modelo con visión para clasificar y Whisper para transcribir audio                                              |
| Formato       | Prettier y CSharpier                                                                                                  |

Todas son librerías y herramientas open source o servicios con plan gratuito.

## Cómo ejecutar en local

### Requisitos

- Node.js y pnpm
- SDK de .NET 10
- Docker (para PostgreSQL)

### Pasos

1. Instala las dependencias:

   ```bash
   pnpm install
   ```

2. Crea los archivos de entorno a partir de sus ejemplos y completa los valores:

   ```bash
   cp backend/.env.example backend/.env
   cp frontend/.env.example frontend/.env
   ```

   - `backend/.env`: contraseña de PostgreSQL, `JWT_CLAVE` (32 caracteres o más), `DB_INICIALIZAR=true` y `SEED_CONTRASENA_DEMO=demo1234` para cargar los datos de demostración.
   - `IA_PROVEEDOR=falso` responde una clasificación fija sin gastar cuota; `IA_PROVEEDOR=groq` usa la IA real y necesita `GROQ_API_KEY` y `GROQ_MODEL`.
   - `frontend/.env`: `VITE_API_URL` con la URL del backend. Si se deja vacía, el frontend funciona en **modo simulado**, sin servidor.

3. Levanta la base de datos:

   ```bash
   docker compose up -d
   ```

4. Arranca el backend (documentación de la API en `/scalar`):

   ```bash
   pnpm dev:backend
   ```

5. Arranca el frontend:

   ```bash
   pnpm dev
   ```

### Comandos

| Comando              | Qué hace                                 |
| -------------------- | ---------------------------------------- |
| `pnpm dev`           | Frontend en modo desarrollo              |
| `pnpm dev:backend`   | Backend con recarga automática           |
| `pnpm build`         | Compila el frontend                      |
| `pnpm build:backend` | Compila el backend                       |
| `pnpm lint`          | Lint del frontend                        |
| `pnpm test`          | Pruebas del frontend                     |
| `pnpm test:backend`  | Pruebas del backend                      |
| `pnpm format`        | Formatea con Prettier y CSharpier        |
| `pnpm format:check`  | Verifica el formato sin cambiar archivos |

## Cuentas de demostración

Hay una cuenta de administración y tres por actor, todas con correo `@demo.bo` y la contraseña pública `demo1234`. Solo contienen datos de prueba. Lista completa, precios de demostración y recorrido sugerido en [Cuentas y datos de demostración](docs/hackaton/cuentas-demo.md).

## Despliegue

| Aplicación | Servicio        | URL             |
| ---------- | --------------- | --------------- |
| Frontend   | _Por completar_ | _Por completar_ |
| Backend    | Render          | _Por completar_ |

## Equipo

| Integrante | Responsabilidad                                                       |
| ---------- | --------------------------------------------------------------------- |
| Arnold     | Backend: proyecto base, base de datos, migraciones y endpoints        |
| Kevin      | IA del producto: clasificación de materiales, plantillas y evidencia  |
| Herberth   | Frontend: aplicación, prototipos de diseño y configuración de la raíz |

## Declaración de uso de IA

Según las reglas de la hackaton, declaramos la IA generativa usada para programar.

- **Herramienta:** Claude Code.
- **Para qué se usó:** apoyo para escribir y revisar código del frontend y del backend, redactar documentación y pruebas, e investigar librerías. Todo cambio pasó por la aprobación de un integrante, y cada integrante hizo sus propios commits.
- **Qué diseñó el equipo:** el caso y el alcance del MVP, los actores y el flujo de un lote, el contrato de la API, el modelo de datos, la dirección visual, y dónde se usa IA en el producto y dónde no.

La IA que usa la aplicación para el usuario final (Groq) es una decisión aparte y se evalúa con casos de prueba.

## Trabajo previo

Antes del evento se preparó solo una base de trabajo, sin código del producto: reglas del equipo ([AGENTS.md](AGENTS.md)), guías en [`docs/guias/`](docs/guias/) y la configuración de skills y subagentes en `.claude/`. El caso, el diseño y todo el código de ReBloom se hicieron durante la hackaton.

## Documentación

- Hackaton: [Reglas](docs/hackaton/reglas.md), [Rúbrica](docs/hackaton/rubrica.md), [Reto nacional](docs/hackaton/reto-nacional.md)
- Producto: [Problema y alcance](docs/producto/problema-y-alcance.md)
- Arquitectura: [Visión general](docs/arquitectura/vision-general.md), [Contrato](docs/arquitectura/contrato.md), [Plan del backend](docs/arquitectura/plan-backend.md), [Base de datos](docs/arquitectura/explicacion-base-de-datos.md)
- Diseño: [Dirección visual](docs/diseno/direccion-visual.md)
- Guías del equipo: [Trabajo en equipo](docs/guias/trabajo-en-equipo.md), [CI y CD](docs/guias/ci-cd.md)

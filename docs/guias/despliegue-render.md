# Despliegue en Render

Fecha de redacción: 06-12-2026

Todo ReBloom se despliega en Render con el Blueprint [`render.yaml`](../../render.yaml) de la raíz. Render vuelve a desplegar solo cada vez que llega un commit a `master`.

| Recurso       | Tipo                          | Qué contiene                                                                 |
| ------------- | ----------------------------- | ---------------------------------------------------------------------------- |
| `grapy-db`    | PostgreSQL (free, ya existía) | Compartida con otro proyecto; ReBloom usa solo su esquema `rebloom`          |
| `rebloom-api` | Web service, Docker (free)    | La API .NET, construida con [`backend/Dockerfile`](../../backend/Dockerfile) |
| `rebloom-web` | Static site                   | El frontend (PWA) compilado con Vite                                         |

## Cómo funciona

- **API:** Render no tiene .NET nativo, por eso va en Docker. [`backend/docker-entrypoint.sh`](../../backend/docker-entrypoint.sh) escucha en el `PORT` que da Render y arma `ConnectionStrings__Default` con `DB_HOST`, `DB_PORT`, `DB_NAME`, `DB_USER` y `DB_PASSWORD`, que Render toma de `grapy-db` (Npgsql no acepta la URL `postgres://`).
- **Base compartida:** Render solo permite una base free activa por cuenta y ya existía `grapy-db`. ReBloom crea todas sus tablas, enums e historial de migraciones en el esquema `rebloom`, así que no toca las de otro proyecto. La API está en `oregon`, la misma región de la base, para usar la red interna. `grapy-db` vence el 28-12-2026: después hay que crear otra base y cambiar el nombre en `render.yaml`.
- **Migraciones y datos demo:** `DB_INICIALIZAR=true` aplica las migraciones al arrancar y, si la base no tiene usuarios, carga las cuentas de [cuentas-demo.md](../hackaton/cuentas-demo.md).
- **Health check:** Render consulta `GET /api/salud`.
- **Frontend:** se compila con pnpm; todas las rutas se reescriben a `index.html` (React Router) y `sw.js` e `index.html` no se cachean, para que la PWA reciba las versiones nuevas.
- `JWT_CLAVE` la genera Render. Las demás variables salen de `backend/.env.example` y `frontend/.env.example`.

## Primer despliegue

1. Con `render.yaml` ya en `master`, en el panel de Render: **New → Blueprint**, elegir el repositorio y la rama `master`. La base `grapy-db` tiene que existir en la misma cuenta.
2. Render pide las variables marcadas con `sync: false`:

   | Variable               | Servicio      | Valor                                             |
   | ---------------------- | ------------- | ------------------------------------------------- |
   | `GROQ_API_KEY`         | `rebloom-api` | Clave de https://console.groq.com/keys            |
   | `GROQ_MODEL`           | `rebloom-api` | Modelo de Groq con visión (el mismo que en local) |
   | `SEED_CONTRASENA_DEMO` | `rebloom-api` | `demo1234`                                        |
   | `CORS_ORIGENES`        | `rebloom-api` | `https://rebloom-web.onrender.com` (ver paso 4)   |
   | `VITE_API_URL`         | `rebloom-web` | `https://rebloom-api.onrender.com` (ver paso 4)   |

3. **Apply**. Render crea la base, la API y el sitio.
4. Si Render asignó otras URLs (el nombre ya estaba tomado y agrega un sufijo), corrige `CORS_ORIGENES` y `VITE_API_URL` en **Environment** de cada servicio con las URLs reales, con `https://` y sin barra final. `VITE_API_URL` se lee al compilar: después de cambiarla, **Manual Deploy → Clear build cache & deploy** en `rebloom-web`.
5. Comprueba `https://<rebloom-api>.onrender.com/api/salud` → `{"estado":"ok"}` y entra al sitio con una cuenta demo.

## Limitaciones del plan free

- La API se duerme tras 15 minutos sin tráfico; la primera petición tarda unos segundos en despertarla. Antes de la demo, abre `/api/salud`.
- La base free vence a los 30 días de creada (`grapy-db`: 28-12-2026).
- El disco del contenedor se borra en cada despliegue: por eso las fotos se guardan en PostgreSQL.

## Probar la imagen en local

```bash
docker compose up -d postgres
docker build -t rebloom-api ./backend
docker run --rm -p 8080:8080 --env-file backend/.env -e DB_INICIALIZAR=true \
  -e ConnectionStrings__Default="Host=host.docker.internal;Port=5432;Database=rebloom;Username=rebloom;Password=<la de tu .env>" \
  rebloom-api
```

Luego `curl http://localhost:8080/api/salud`.

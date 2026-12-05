# Secretos

Fecha de redacción: 05-12-2026

Cómo se guardan las claves y la configuración de cada aplicación del monorepo.

## Un `.env` por aplicación

Cada aplicación tiene un solo `.env`, dentro de su carpeta. No hay `.env` en la raíz.

```text
/
├── frontend/
│   ├── .env            no se sube
│   └── .env.example    se sube
├── backend/            todos los servicios del backend comparten este archivo
│   ├── .env
│   ├── .env.example
│   ├── servicio-a/
│   └── servicio-b/
├── landing/            solo si existe
│   ├── .env
│   └── .env.example
└── mobile/             solo si existe
    ├── .env
    └── .env.example
```

| Aplicación | Archivo         | Qué contiene                                                   | ¿Puede tener secretos? |
| ---------- | --------------- | -------------------------------------------------------------- | ---------------------- |
| Backend    | `backend/.env`  | Cadena de conexión, claves de IA, tokens de servicios externos | Sí                     |
| Frontend   | `frontend/.env` | URL de la API, identificadores públicos                        | **No**                 |
| Landing    | `landing/.env`  | URL de la API o del formulario, analítica pública              | **No**                 |
| Móvil      | `mobile/.env`   | URL de la API, identificadores públicos                        | **No**                 |

> Todo lo que se empaqueta en el frontend, la landing o la app móvil se puede leer desde el navegador o el dispositivo. Si una clave tiene que estar oculta, la llamada se hace desde el backend.

## Reglas

- **`.env.example` siempre al día:** cada variable que lee el código aparece ahí, con un valor de ejemplo o vacío y un comentario de para qué sirve. Quien agrega una variable la agrega también al ejemplo, en el mismo commit.
- **Nombres:** en mayúsculas y con guion bajo. En Vite, las variables públicas llevan el prefijo `VITE_`; ninguna variable con ese prefijo puede ser secreta.
- **Backend con varios servicios:** todos leen `backend/.env`. Si un servicio necesita una variable propia, lleva el nombre del servicio como prefijo (`PAGOS_URL`).
- **Docker Compose:** cada servicio declara `env_file` apuntando al `.env` de su aplicación (`env_file: ./backend/.env`).
- **.NET:** carga `backend/.env` al arrancar (por ejemplo, con `DotNetEnv`) y lo expone por `IConfiguration`. El código no lee variables de entorno sueltas.
- **Producción:** los valores reales se cargan en el panel del servicio de despliegue, no en archivos.
- **Nunca** se sube un `.env`, ni se pegan claves en el código, en issues, en commits o en el chat con un asistente.

## Protecciones

- `.gitignore` excluye `.env` en cualquier carpeta y deja pasar `.env.example`.
- `.claude/settings.json` impide que Claude Code lea cualquier `.env`.
- El CI corre `gitleaks` para detectar claves subidas por error.
- Si una clave se sube, se considera filtrada: se revoca y se genera otra, aunque el commit se borre.

## Para empezar en una máquina nueva

Desde la raíz del proyecto, por cada aplicación:

```bash
cp backend/.env.example backend/.env
```

Después se completan los valores, que se piden al responsable de cada aplicación por un canal privado.

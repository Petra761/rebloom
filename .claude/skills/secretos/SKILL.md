---
name: secretos
description: Úsala al agregar, renombrar o quitar una variable de entorno, al crear una aplicación nueva en el monorepo (frontend, backend, landing, mobile), al configurar Docker o el despliegue, o al revisar que no se filtren claves.
---

# Secretos y variables de entorno

**Antes de escribir código**, la idea de implementación debe estar aprobada por el usuario (ver `AGENTS.md`). La guía está en `docs/guias/secretos.md`.

**No leas ningún `.env`.** Trabaja siempre con los `.env.example`. Si necesitas saber si una variable tiene valor, pregúntale al usuario.

## Dónde va cada variable

| Aplicación | Archivo | Secretos |
|---|---|---|
| Backend (todos sus servicios y el servidor MCP) | `backend/.env` | Sí |
| Frontend | `frontend/.env` | No |
| Landing | `landing/.env` | No |
| Móvil | `mobile/.env` | No |

No hay `.env` en la raíz. Si una clave se necesita en el frontend, el diseño está mal: la llamada se mueve al backend.

## Al agregar una variable

1. Agrégala al `.env.example` de su aplicación, en el mismo cambio que el código que la lee, con un comentario y un valor de ejemplo falso:
   ```bash
   # Clave del proveedor de IA principal. Se obtiene en el panel del proveedor.
   IA_API_KEY=
   ```
2. En el frontend o móvil, solo variables públicas, con el prefijo del framework (`VITE_`).
3. En el backend con varios servicios, prefijo del servicio si es propia de uno (`PAGOS_URL`).
4. Léela por configuración tipada (`IConfiguration` / opciones en .NET, `import.meta.env` en Vite), en un solo lugar, y falla al arrancar si falta una obligatoria.
5. Avisa al equipo: es un archivo compartido.
6. Recuérdale al usuario cargarla en el panel del servicio de despliegue.

## Al crear una aplicación nueva

- Crea su carpeta con `.env.example`.
- En `docker-compose.yml`, `env_file: ./<aplicación>/.env`.
- En .NET, cargar `backend/.env` al arrancar (por ejemplo, `DotNetEnv`) solo en desarrollo; en producción las variables vienen del servicio.
- Comprueba que `.gitignore` tenga `.env` y `.env.*` con la excepción `!.env.example`.

## Revisión

- `git ls-files | grep -E '(^|/)\.env($|\.)' | grep -v '\.example$'` no debe devolver nada.
- Cada variable leída en el código aparece en el `.env.example` de su aplicación, y viceversa.
- Ninguna variable con prefijo público (`VITE_`) contiene algo secreto.
- `gitleaks detect` sin hallazgos (el CI también lo corre).
- Si una clave se subió alguna vez: avisa al usuario para que la revoque. Borrar el commit no basta.

Si todo pasó, recomienda el commit al usuario con los archivos y el mensaje sugerido (ver "Commits" en `AGENTS.md`). No lo hagas tú.

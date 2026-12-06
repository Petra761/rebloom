#!/bin/sh
# Arranque de la API en el contenedor.
set -e

# Render inyecta PORT; en local se usa 8080.
export ASPNETCORE_HTTP_PORTS="${PORT:-8080}"

# Render entrega los datos de la base por separado (DB_HOST, DB_PORT, ...) y Npgsql
# no acepta la URL postgres://. Si no hay cadena de conexión, se arma con esas variables.
if [ -z "${ConnectionStrings__Default:-}" ] && [ -n "${DB_HOST:-}" ]; then
  export ConnectionStrings__Default="Host=${DB_HOST};Port=${DB_PORT:-5432};Database=${DB_NAME};Username=${DB_USER};Password=${DB_PASSWORD}"
fi

exec dotnet Rebloom.Api.dll

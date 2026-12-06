# Imagen de la API para Render (ver docs/guias/despliegue-render.md).
# Contexto de build: la carpeta backend/.

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Primero solo el csproj, para cachear la restauración de paquetes.
COPY Rebloom.Api.csproj ./
RUN dotnet restore Rebloom.Api.csproj

COPY . ./
RUN dotnet publish Rebloom.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish ./
COPY docker-entrypoint.sh ./
# Por si el script llega con saltos de línea CRLF desde Windows.
RUN sed -i 's/\r$//' docker-entrypoint.sh

ENV ASPNETCORE_ENVIRONMENT=Production
USER $APP_UID

ENTRYPOINT ["sh", "/app/docker-entrypoint.sh"]

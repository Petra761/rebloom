# Contrato y reparto del trabajo

Fecha de redacción: 05-12-2026

> **Versión 1, acordada para empezar a trabajar en paralelo.** Sale de `docs/producto/problema-y-alcance.md`. Cualquier cambio a la parte A se hace por PR que revisan los tres integrantes, y se avisa en el canal del equipo antes de integrarlo.
>
> **Versión 1.1:** el modelo de datos remite al DBML, y `motivoRechazo` pasa a ser obligatorio si hay kg rechazados.

## Índice

- [Parte A: contrato técnico](#parte-a-contrato-técnico)
  - [Convenciones](#convenciones)
  - [Códigos fijos](#códigos-fijos)
  - [Modelo de datos](#modelo-de-datos)
  - [Endpoints](#endpoints)
  - [Errores](#errores)
  - [Sin conexión](#sin-conexión)
  - [Decisiones por defecto](#decisiones-por-defecto)
- [Parte B: reparto](#parte-b-reparto)
  - [Arnold: backend](#arnold-backend)
  - [Kevin: IA](#kevin-ia)
  - [Herberth: frontend](#herberth-frontend)
  - [Orden y dependencias](#orden-y-dependencias)
  - [Ramas y archivos compartidos](#ramas-y-archivos-compartidos)
- [Cobertura del documento de producto](#cobertura-del-documento-de-producto)

---

# Parte A: contrato técnico

## Convenciones

| Tema          | Regla                                                                                                                                                            |
| ------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Base          | `VITE_API_URL` en el frontend, sin barra final. Todas las rutas empiezan con `/api`                                                                              |
| Formato       | JSON, propiedades en español y `camelCase`. Los valores de los códigos fijos van en inglés y mayúsculas                                                          |
| Fechas        | ISO 8601 en UTC (`2026-12-05T18:20:00Z`)                                                                                                                         |
| Ids           | UUID. Los lotes, fotos y acciones sin conexión usan un UUID creado en el cliente                                                                                 |
| Autenticación | JWT en `Authorization: Bearer <token>`. Todo endpoint pide token salvo `auth/registro`, `auth/login` y `salud`                                                   |
| Idempotencia  | Todo `POST` y `PUT` lleva `Idempotency-Key: <uuid>`. Si la clave se repite en 24 h, el backend devuelve la respuesta guardada sin repetir la operación           |
| CORS          | Permite el origen del frontend, los métodos usados y los encabezados `Authorization`, `Content-Type` e `Idempotency-Key` (el navegador hace un `OPTIONS` previo) |
| Idioma        | `Accept-Language: es` o `en`. Si hay usuario, manda el idioma de su perfil. La API no devuelve frases para la interfaz, salvo los textos que redacta la IA       |
| Errores       | `ProblemDetails` con un campo `codigo` que el frontend traduce. Ver [Errores](#errores)                                                                          |
| Listas        | Máximo 100 elementos, ordenadas de la más reciente a la más antigua. Sin paginación en el MVP                                                                    |
| Dinero y peso | Bolivianos y kilogramos, como número decimal (`1.20`, `76.5`)                                                                                                    |

## Códigos fijos

| Grupo                | Valores                                                                                                            |
| -------------------- | ------------------------------------------------------------------------------------------------------------------ |
| Rol                  | `GENERATOR` (negocio generador), `RECYCLER` (persona recicladora), `COLLECTION_CENTER` (centro de acopio), `ADMIN` |
| Material             | `PET`, `CARDBOARD`, `MIXED` (mezclado), `CONTAMINATED`, `UNKNOWN` (no identificado)                                |
| Contaminación        | `NONE` (no se observa), `POSSIBLE` (posible), `VISIBLE` (evidente)                                                 |
| Unidad de cantidad   | `KG`, `BAG` (bolsa), `BOX` (caja), `SACK` (saco)                                                                   |
| Estado del lote      | `PUBLISHED`, `RESERVED`, `COLLECTED`, `DELIVERED`, `RECEIVED`, `PARTIALLY_REJECTED`, `CLOSED`                      |
| Estado de la reserva | `CONFIRMED`, `EXPIRED`, `CANCELLED`, `COMPLETED`                                                                   |
| Resultado de la IA   | `OK`, `NEED_NEW_PHOTO` (foto insuficiente o cerrada), `UNRECOGNIZED` (no reconoce el material)                     |
| Reporte de recogida  | `NOT_AVAILABLE` (no estaba), `CONTENT_MISMATCH` (no coincidía con lo publicado)                                    |

**Estados que solo existen en el celular.** "Borrador" y "Reserva pendiente" del documento de producto no se guardan en el servidor:

- **Borrador:** lote aún no publicado, guardado en IndexedDB. Se publica con `POST /api/lotes`.
- **Reserva pendiente:** reserva en la cola sin conexión o esperando respuesta. Para el servidor el lote sigue `PUBLISHED` hasta que confirma la reserva. Así una reserva sin validar nunca se ve como `RESERVED`.

**Transiciones del lote** (las valida el backend; cualquier otra devuelve 409 `transicion_invalida`):

```mermaid
stateDiagram-v2
    [*] --> PUBLISHED: el negocio publica
    PUBLISHED --> RESERVED: reserva confirmada
    RESERVED --> PUBLISHED: la reserva expira o se cancela
    RESERVED --> COLLECTED: recogida
    RESERVED --> CLOSED: recogida con reporte NOT_AVAILABLE
    COLLECTED --> DELIVERED: entrega en un centro
    DELIVERED --> RECEIVED: el centro acepta todo
    DELIVERED --> PARTIALLY_REJECTED: el centro rechaza una parte
    PUBLISHED --> CLOSED: el negocio lo retira
    RECEIVED --> [*]
    PARTIALLY_REJECTED --> [*]
    CLOSED --> [*]
```

`RECEIVED` y `PARTIALLY_REJECTED` son estados finales de una operación terminada. `CLOSED` es un lote que terminó sin llegar a un centro.

## Modelo de datos

El detalle está en `docs/arquitectura/base-de-datos.dbml` y su explicación en `docs/arquitectura/explicacion-base-de-datos.md`, de los que Arnold es dueño. Los nombres de tablas y columnas pueden variar; los DTOs y las reglas de esta sección, no.

| Entidad del contrato | Dónde se guarda                                                                                                             |
| -------------------- | --------------------------------------------------------------------------------------------------------------------------- |
| `Usuario`            | `usuarios`. El registro crea además la organización del usuario (`organizaciones`) y su membresía (`miembros_organizacion`) |
| `CentroAcopio`       | `organizaciones` de tipo `centro_acopio`. Su id es el `centroId` de la API                                                  |
| `Precio`             | `precios_centro`, con historial: un solo precio vigente por (centro, material). El `PUT` cierra el vigente y crea uno nuevo |
| `Foto`               | `fotos` (`bytea`, id creado en el celular). Existe antes que el lote                                                        |
| `Clasificacion`      | `clasificaciones_ia`, con quién la pidió. Existe antes que el lote                                                          |
| `Lote`               | `lotes`, con la ubicación exacta aparte en `ubicaciones_lote`                                                               |
| `Reserva`            | `reservas`. `kgRecogidos` y `nota` van en `recogidas`, `reporte` en `incidencias` y `centroEntregaId` en `entregas`         |
| `Recepcion`          | Columnas de recepción de `entregas`                                                                                         |
| `ClaveIdempotencia`  | `claves_idempotencia`, con un hash del cuerpo para detectar `409 clave_en_uso`                                              |

Además hay tablas internas sin DTO propio: `zonas`, `materiales`, `historial_estados_lote` y las de evaluación de la IA (`casos_prueba_ia`, `resultados_prueba_ia`).

- `material` y `contaminacion` del lote son **los que confirmó el negocio**; la sugerencia original de la IA queda en `Clasificacion` para medir cuántas veces se corrigió.
- Solo puede haber **una reserva `CONFIRMED` por lote**. La reserva se crea en una transacción que comprueba el estado del lote y su `version` (sin esto, dos recicladores podrían reservar el mismo lote).
- Una reserva `CONFIRMED` vence a los **30 minutos** si no hay recogida. El vencimiento se aplica al consultar o reservar el lote, sin tareas programadas.
- Los kg publicados (`kgDeclarados`), recogidos (`Reserva.kgRecogidos`) y aceptados (`Recepcion.kgAceptados`) se guardan por separado y nunca se mezclan.

## Endpoints

### Sistema

| Método y ruta    | Quién      | Respuesta                |
| ---------------- | ---------- | ------------------------ |
| `GET /api/salud` | cualquiera | `200 { "estado": "ok" }` |

### Autenticación

| Método y ruta             | Quién      | Entrada                     | Respuesta        |
| ------------------------- | ---------- | --------------------------- | ---------------- |
| `POST /api/auth/registro` | cualquiera | `RegistroDto`               | `201 SesionDto`  |
| `POST /api/auth/login`    | cualquiera | `{ "email", "contrasena" }` | `200 SesionDto`  |
| `GET /api/auth/yo`        | con token  | —                           | `200 UsuarioDto` |

```jsonc
// RegistroDto
{ "nombre": "Tienda Don Pepe", "email": "pepe@demo.bo", "contrasena": "…", "rol": "GENERATOR", "idioma": "es" }
// El registro no permite rol ADMIN. Un COLLECTION_CENTER registra además su centro:
// "centro": { "nombre": "Acopio Norte", "zona": "Equipetrol", "ubicacion": { "lat": -17.76, "lng": -63.19 } }

// SesionDto
{ "token": "eyJ…", "expiraEn": "2026-12-06T18:20:00Z", "usuario": UsuarioDto }

// UsuarioDto
{ "id": "uuid", "nombre": "Tienda Don Pepe", "rol": "GENERATOR", "idioma": "es", "centroId": null }
```

### Fotos

| Método y ruta               | Quién       | Entrada                       | Respuesta                    |
| --------------------------- | ----------- | ----------------------------- | ---------------------------- |
| `POST /api/lotes/fotos`     | `GENERATOR` | `multipart/form-data` (abajo) | `201 { "id", "recibidaEn" }` |
| `GET /api/lotes/fotos/{id}` | con token   | —                             | `200 image/jpeg`             |

Campos del `POST` (ya los envía `frontend/src/features/camara`):

| Campo         | Valor                                                                          |
| ------------- | ------------------------------------------------------------------------------ |
| `foto`        | Archivo `image/jpeg`, lado mayor ≤ 1280 px, nombre `<uuid>.jpg`, máximo 2 MB   |
| `idCliente`   | UUID creado en el celular; es el id de la foto y el valor de `Idempotency-Key` |
| `capturadaEn` | Fecha y hora ISO 8601 en UTC                                                   |

### IA

| Método y ruta                  | Quién       | Entrada                                                                      | Respuesta              |
| ------------------------------ | ----------- | ---------------------------------------------------------------------------- | ---------------------- |
| `POST /api/ia/clasificaciones` | `GENERATOR` | `{ "fotoId"?, "descripcion"?, "idioma" }` (al menos uno de los dos primeros) | `201 ClasificacionDto` |
| `POST /api/ia/transcripciones` | `GENERATOR` | `multipart/form-data`: `audio` (archivo) e `idioma` (`es` o `en`)            | `200 TranscripcionDto` |

```jsonc
// ClasificacionDto
{
  "id": "uuid",
  "fotoId": "uuid",
  "resultado": "OK", // OK | NEED_NEW_PHOTO | UNRECOGNIZED
  "material": "CARDBOARD", // UNKNOWN si resultado ≠ OK
  "contaminacion": "NONE",
  "estadoVisual": "Cajas secas y aplastadas", // redactado por la IA en "idioma"
  "confianza": 0.86, // null si el proveedor no la da
  "observaciones": ["Se ven cajas apiladas, sin restos de comida"],
  "recomendacion": "Mantén las cajas secas y dobladas hasta el retiro",
  "modelo": "proveedor/modelo-usado",
}
```

- La IA **no** devuelve peso, precio ni valor: esos datos vienen de la cantidad declarada y de los precios guardados.
- Con `NEED_NEW_PHOTO` el frontend pide otra foto; con `UNRECOGNIZED`, pasa al formulario manual.
- Sin IA disponible (sin cuota, sin proveedor o tiempo agotado) responde `503` con `codigo: "ia_no_disponible"` y el frontend usa el formulario manual.

```jsonc
// TranscripcionDto
{
  "texto": "Ocho cajas de cartón secas y aplastadas", // puede venir vacío si no se entendió nada
  "idioma": "es",
  "modelo": "proveedor/modelo-usado",
}
```

- Sirve para dictar la descripción: el usuario **revisa o corrige** el texto y el frontend lo envía como `descripcion` a `POST /api/ia/clasificaciones`.
- `audio`: webm, ogg, mp4, m4a, mp3, mpeg, wav o flac, hasta 10 MB. El formato se reconoce por la extensión del nombre del archivo (por ejemplo `voz.webm`), así que el frontend debe ponerle nombre a la grabación.
- El audio no se guarda. Sin conexión no está disponible: el frontend muestra el campo de texto.
- Errores: `400 datos_invalidos` con `campos: ["audio"]` y/o `["idioma"]`, `413 audio_muy_grande` y `503 ia_no_disponible` (igual que la clasificación).

### Lotes

| Método y ruta                                 | Quién                   | Entrada                                     | Respuesta                                                        |
| --------------------------------------------- | ----------------------- | ------------------------------------------- | ---------------------------------------------------------------- |
| `POST /api/lotes`                             | `GENERATOR`             | `CrearLoteDto`                              | `201 LoteDetalleDto`                                             |
| `GET /api/lotes?material=&lat=&lng=&radioKm=` | `RECYCLER`              | filtros opcionales; `radioKm` por defecto 5 | `200 LoteResumenDto[]` solo `PUBLISHED`                          |
| `GET /api/lotes/mios`                         | `GENERATOR`, `RECYCLER` | —                                           | `200 LoteResumenDto[]`: los publicados por mí, o los que reservé |
| `GET /api/lotes/{id}`                         | con token               | —                                           | `200 LoteDetalleDto`                                             |
| `POST /api/lotes/{id}/cierre`                 | `GENERATOR` dueño       | —                                           | `200 LoteDetalleDto` (`CLOSED`; solo desde `PUBLISHED`)          |

```jsonc
// CrearLoteDto (el id lo crea el celular; puede llegar desde la cola sin conexión)
{
  "id": "uuid",
  "fotoId": "uuid",
  "clasificacionId": "uuid",       // null si se usó el formulario manual
  "material": "CARDBOARD",         // lo confirmado por el negocio
  "contaminacion": "NONE",
  "descripcion": "8 cajas grandes",
  "cantidad": { "valor": 8, "unidad": "BOX" },
  "kgDeclarados": null,            // opcional
  "ubicacion": { "lat": -17.7833, "lng": -63.1821 }
}

// LoteResumenDto
{
  "id": "uuid",
  "estado": "PUBLISHED",
  "material": "CARDBOARD",
  "contaminacion": "NONE",
  "fotoUrl": "/api/lotes/fotos/uuid",
  "cantidad": { "valor": 8, "unidad": "BOX" },
  "kgDeclarados": null,
  "valorEstimado": null,           // ValorEstimadoDto o null si no hay kgDeclarados
  "ubicacionAproximada": { "lat": -17.784, "lng": -63.182, "radioMetros": 300 },
  "distanciaKm": 1.2,              // solo si se envió lat y lng
  "publicadoEn": "2026-12-05T18:20:00Z"
}

// ValorEstimadoDto (calculado por el backend: kgDeclarados × mejor precio vigente del material)
{ "montoBs": 96.0, "precioPorKg": 1.2, "centroId": "uuid", "esDemo": true }

// LoteDetalleDto = LoteResumenDto + :
{
  "descripcion": "8 cajas grandes",
  "ubicacionExacta": null,         // { lat, lng } solo para el dueño o quien tiene la reserva CONFIRMED
  "reserva": null,                 // ReservaDto vigente, visible para el dueño y el reciclador que reservó
  "recepcion": null,               // RecepcionDto cuando existe
  "clasificacion": null,           // ClasificacionDto, solo para el dueño
  "version": 3
}
```

**Ubicación aproximada:** el backend redondea las coordenadas a una cuadrícula de unos 200 m (`latAprox`, `lngAprox`) al crear el lote, y siempre devuelve esa ubicación con `radioMetros: 300`. La exacta nunca sale en los listados.

### Operación del lote

| Método y ruta                            | Quién                             | Entrada                                                                      | Respuesta                                                                   |
| ---------------------------------------- | --------------------------------- | ---------------------------------------------------------------------------- | --------------------------------------------------------------------------- |
| `POST /api/lotes/{id}/reservas`          | `RECYCLER`                        | —                                                                            | `201 ReservaDto` (lote pasa a `RESERVED`)                                   |
| `DELETE /api/lotes/{id}/reservas/actual` | `RECYCLER` que reservó            | —                                                                            | `204` (lote vuelve a `PUBLISHED`)                                           |
| `POST /api/lotes/{id}/recogida`          | `RECYCLER` que reservó            | `{ "kgRecogidos"?, "reporte"?, "nota"? }`                                    | `200 LoteDetalleDto` (`COLLECTED`, o `CLOSED` si `reporte = NOT_AVAILABLE`) |
| `POST /api/lotes/{id}/entrega`           | `RECYCLER` que reservó            | `{ "centroId" }`                                                             | `200 LoteDetalleDto` (`DELIVERED`)                                          |
| `POST /api/lotes/{id}/recepcion`         | `COLLECTION_CENTER` de ese centro | `{ "kgRecibidos", "kgAceptados", "motivoRechazo"?, "precioPorKgAplicado"? }` | `201 RecepcionDto` (lote `RECEIVED` o `PARTIALLY_REJECTED`)                 |

```jsonc
// ReservaDto
{ "id": "uuid", "loteId": "uuid", "estado": "CONFIRMED", "creadaEn": "…", "expiraEn": "2026-12-05T18:50:00Z" }

// RecepcionDto
{
  "id": "uuid", "loteId": "uuid", "centroId": "uuid",
  "kgRecibidos": 76.0, "kgAceptados": 70.0, "kgRechazados": 6.0,
  "motivoRechazo": "Cartón húmedo", "precioPorKgAplicado": 1.2, "creadaEn": "…"
}
```

- `kgRechazados` lo calcula el backend (`kgRecibidos − kgAceptados`). Si es mayor que 0, el lote queda `PARTIALLY_REJECTED`.
- `motivoRechazo` es obligatorio si `kgRechazados > 0`; si falta, el backend responde `400 datos_invalidos`.
- `CONTENT_MISMATCH` en la recogida deja el lote `COLLECTED` y guarda el reporte; el centro decide al recibir.

### Centros, precios e impacto

| Método y ruta                             | Quién               | Entrada                                                               | Respuesta                                             |
| ----------------------------------------- | ------------------- | --------------------------------------------------------------------- | ----------------------------------------------------- |
| `GET /api/centros`                        | con token           | —                                                                     | `200 CentroDto[]`                                     |
| `GET /api/precios?material=`              | con token           | —                                                                     | `200 PrecioDto[]`, de mayor a menor precio            |
| `PUT /api/centros/mio/precios/{material}` | `COLLECTION_CENTER` | `{ "precioPorKg", "calidadRequerida", "cantidadMinimaKg", "fuente" }` | `200 PrecioDto` (actualiza `actualizadoEn`)           |
| `GET /api/centros/mio/entregas`           | `COLLECTION_CENTER` | —                                                                     | `200 LoteResumenDto[]` en `DELIVERED` hacia mi centro |
| `GET /api/impacto`                        | con token           | —                                                                     | `200 ImpactoDto`                                      |

```jsonc
// CentroDto
{ "id": "uuid", "nombre": "Acopio Norte", "zona": "Equipetrol", "ubicacion": { "lat": -17.76, "lng": -63.19 }, "verificado": true, "esDemo": true }

// PrecioDto
{
  "centroId": "uuid", "centroNombre": "Acopio Norte", "material": "PET",
  "precioPorKg": 1.5, "calidadRequerida": "Botellas limpias, sin tapa",
  "cantidadMinimaKg": 5, "fuente": "Cotización telefónica", "actualizadoEn": "2026-12-05T15:00:00Z", "esDemo": false
}

// ImpactoDto (solo cuenta operaciones; los kg aceptados son el indicador principal)
{
  "lotesPublicados": 12, "lotesReservados": 7, "lotesRecogidos": 5,
  "kgPublicados": 140.0, "kgRecogidos": 96.0, "kgAceptados": 80.0, "kgRechazados": 6.0,
  "valorReferencialBs": 96.0, "incluyeDatosDemo": true, "calculadoEn": "…"
}
```

## Errores

Todos como `ProblemDetails` con `codigo`. El frontend tiene una traducción por código, en español e inglés.

| Estado | `codigo`                 | Cuándo                                                                       |
| ------ | ------------------------ | ---------------------------------------------------------------------------- |
| 400    | `datos_invalidos`        | Falta un campo o no tiene el formato; `detalle.campos` lista cuáles          |
| 400    | `foto_invalida`          | Falta la foto o no se puede leer                                             |
| 401    | `no_autenticado`         | Sin token o vencido                                                          |
| 401    | `credenciales_invalidas` | Email o contraseña incorrectos                                               |
| 403    | `sin_permiso`            | El rol o el usuario no puede hacer esa acción                                |
| 404    | `no_encontrado`          | El recurso no existe o no es visible para ese usuario                        |
| 409    | `email_en_uso`           | Registro con un email ya usado                                               |
| 409    | `lote_no_disponible`     | Reserva de un lote que ya no está `PUBLISHED`                                |
| 409    | `transicion_invalida`    | Acción que no corresponde al estado actual; `detalle.estadoActual` lo indica |
| 409    | `clave_en_uso`           | La `Idempotency-Key` ya se usó con otro cuerpo o en otra ruta                |
| 413    | `foto_muy_grande`        | La foto supera 2 MB                                                          |
| 413    | `audio_muy_grande`       | El audio a transcribir supera 10 MB                                          |
| 415    | `formato_no_soportado`   | La foto no es JPEG                                                           |
| 503    | `ia_no_disponible`       | La IA no responde, no tiene cuota o no está configurada                      |

Un fallo de red o un `5xx` hace que el frontend deje la acción en la cola y la reintente con la misma `Idempotency-Key`. Un `4xx` no se reintenta: se muestra al usuario.

## Sin conexión

| Acción                                                      | Sin conexión                                                     | Al reconectar                                                       |
| ----------------------------------------------------------- | ---------------------------------------------------------------- | ------------------------------------------------------------------- |
| Abrir la app                                                | Desde el service worker                                          | —                                                                   |
| Ver lotes, precios, centros e impacto                       | Última copia guardada, con su fecha                              | Se refresca                                                         |
| Tomar foto y llenar el formulario                           | Funciona; queda como borrador local                              | —                                                                   |
| Clasificar con IA                                           | Deshabilitada, con aviso; se usa el formulario manual            | Se puede pedir la clasificación del borrador                        |
| Publicar lote (`POST /api/lotes/fotos` y `POST /api/lotes`) | En la cola, "pendiente de enviar"                                | Se envía en orden: primero la foto, después el lote                 |
| Reservar                                                    | En la cola, se muestra "Pendiente de validar", nunca "Reservado" | El servidor confirma o responde `409 lote_no_disponible`            |
| Recogida, entrega, recepción, precio                        | En la cola, "pendiente de enviar"                                | Se envía; si el estado cambió, `409 transicion_invalida` y se avisa |
| Registro e inicio de sesión                                 | Deshabilitados, con aviso                                        | —                                                                   |

El token y los datos guardados en el celular se borran al cerrar sesión.

## Decisiones por defecto

Se pueden cambiar con el mismo procedimiento que el contrato.

| Decisión                                                                                            | Motivo                                                                                      |
| --------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------- |
| Fotos en PostgreSQL (`bytea`, JPEG de unos 300 KB)                                                  | No hace falta otro servicio y no se pierden en Render, donde el disco se borra al reiniciar |
| `docker-compose.yml` solo para PostgreSQL local                                                     | Los tres levantan la misma base con un comando                                              |
| Sin código ni QR de entrega: el reciclador elige el centro y el centro ve sus entregas en una lista | El documento de producto no los pide y simplifica la demo                                   |
| El vencimiento de reservas se aplica al leer o reservar, sin tareas programadas                     | Menos piezas para el MVP                                                                    |
| Sin rol de administrador en la interfaz: existe en los datos iniciales                              | El alcance esencial pide tres tipos de usuario                                              |

---

# Parte B: reparto

Cada uno es dueño de su carpeta y de sus documentos. Un asistente de IA trabaja en una sola tarea por vez, en la rama de su dueño, con la propuesta aprobada antes de escribir código.

## Arnold: backend

Dueño de `backend/` (salvo `Services/Ia/` y `Plantillas/`, que son de Kevin), de las migraciones, de `docs/arquitectura/base-de-datos.dbml` y de `docs/arquitectura/explicacion-base-de-datos.md`.

### 1. Proyecto base (primero, antes que todo lo demás)

Rama `feature/backend-base`. Es lo que desbloquea a Kevin y la integración del frontend.

- [ ] Solución .NET 10 Web API **con controladores** en `backend/`, con las carpetas de `docs/arquitectura/vision-general.md`: `Controllers/`, `Services/`, `Herramientas/`, `Plantillas/`, `Repositories/`, `Models/`, `Dtos/`, `Data/`.
- [ ] EF Core con Npgsql y `AppDbContext` en `Data/`.
- [ ] Lectura de `backend/.env` con DotNetEnv, expuesto por `IConfiguration`. `backend/.env.example` con todas las variables comentadas (ver abajo).
- [ ] `docker-compose.yml` en la raíz, solo con PostgreSQL y `env_file: ./backend/.env`.
- [ ] Manejo global de errores: toda excepción o validación sale como `ProblemDetails` con `codigo`. Una excepción de negocio propia (`ErrorDeNegocio(codigo, estado, detalle)`) para no repetir código en los controladores.
- [ ] Filtro de idempotencia para `POST` y `PUT`, con la tabla `ClaveIdempotencia`.
- [ ] CORS desde `CORS_ORIGENES`, con los encabezados de la tabla de convenciones.
- [ ] JWT con roles y política por rol. `GET /api/salud` sin token.
- [ ] OpenAPI con interfaz de prueba en desarrollo, y un archivo `.http` con un ejemplo por endpoint.
- [ ] CSharpier como herramienta local (`.config/dotnet-tools.json`) y los scripts del backend en el `package.json` de la raíz (`dev:backend`, `build:backend`, `test:backend`, y CSharpier dentro de `format` y `format:check`), avisando antes.
- [ ] Proyecto de pruebas (`backend.Tests`) con al menos una prueba que corra en el CI.

Variables de `backend/.env.example` que crea Arnold (Kevin agrega las de la IA):

| Variable                                            | Para qué                                                                                 |
| --------------------------------------------------- | ---------------------------------------------------------------------------------------- |
| `ConnectionStrings__Default`                        | Cadena de conexión a PostgreSQL                                                          |
| `POSTGRES_USER`, `POSTGRES_PASSWORD`, `POSTGRES_DB` | Base local de `docker-compose`                                                           |
| `JWT_CLAVE`                                         | Clave para firmar los tokens (al menos 32 caracteres)                                    |
| `JWT_EMISOR`                                        | Emisor de los tokens                                                                     |
| `JWT_HORAS`                                         | Duración del token (24 por defecto)                                                      |
| `CORS_ORIGENES`                                     | Orígenes permitidos, separados por coma (`http://localhost:5173,https://localhost:5173`) |

### 2. Base de datos

- [ ] Entidades del [modelo de datos](#modelo-de-datos) y la primera migración. **Solo Arnold crea migraciones**; avisa al empezar y al integrar.
- [ ] Datos iniciales (seed): una cuenta de demo por rol, 2 centros con precios de PET y cartón marcados `esDemo: true` (o reales, con fuente y fecha, si Kevin los consigue), y 3 lotes publicados de ejemplo en Santa Cruz.
- [ ] `docs/arquitectura/base-de-datos.dbml` y `docs/arquitectura/explicacion-base-de-datos.md`.

### 3. Endpoints, en este orden

Cada grupo en su rama `feature/backend-<grupo>` y su PR, con `crear-endpoint`:

1. [ ] Autenticación y fotos (el frontend ya envía fotos con este contrato).
2. [ ] Interfaz `IClasificadorMateriales` en `Services/Ia/` con una implementación **falsa** que devuelve un `ClasificacionDto` fijo, y el `IaController`. Así el frontend integra la IA antes de que Kevin termine.
3. [ ] Lotes: crear, listar con distancia y ubicación aproximada, mis lotes, detalle, cierre.
4. [ ] Reservas atómicas con expiración de 30 minutos y cancelación.
5. [ ] Recogida, entrega y recepción, con sus transiciones.
6. [ ] Centros, precios, entregas del centro e impacto.

### 4. Cierre

- [ ] Trabajo `backend` en el CI: CSharpier en verificación, build y pruebas (skill `configurar-ci-cd`).
- [ ] Despliegue del backend y la base (Render u otro) con las variables cargadas en el panel.

## Kevin: IA

Dueño de `backend/Services/Ia/` (salvo la interfaz, que la crea Arnold y se cambia de acuerdo con él), `backend/Plantillas/`, `docs/ia/` y los datos de prueba de la IA. Trabaja con las skills `ia-producto` y `evidencia-ia`.

### 1. Mientras Arnold arma la base

- [ ] Elegir proveedor y modelo de visión con un primer lote de casos de prueba, y uno de respaldo. Ninguna llamada al modelo sale del frontend.
- [ ] Reunir **20 a 30 fotos reales** de PET, cartón, mezclado y contaminado, etiquetadas por una persona, sin personas, documentos ni placas. Verificar las licencias si se usan TrashNet o TACO.
- [ ] Escribir el prompt y el esquema JSON de salida, en un solo lugar compartido por los proveedores.
- [ ] Conseguir precios reales de al menos dos centros, con fuente y fecha, para el seed de Arnold.

### 2. Implementación (sobre la base de Arnold)

Rama `feature/ia-clasificacion`.

- [ ] Implementación real de `IClasificadorMateriales`, detrás de una interfaz de proveedor intercambiable.
- [ ] Validar toda respuesta del modelo contra el esquema. Si no pasa, reintenta una vez y luego devuelve `UNRECOGNIZED`.
- [ ] Responder en el idioma del pedido (`es` o `en`).
- [ ] Resolver `NEED_NEW_PHOTO` (foto cerrada, borrosa o ambigua) y `UNRECOGNIZED`.
- [ ] Clasificar también desde `descripcion` sin foto.
- [ ] Tiempo límite (por ejemplo, 15 s) y `503 ia_no_disponible` sin proveedor, sin cuota o con tiempo agotado.
- [ ] Guardar cada `Clasificacion` para medir después cuántas corrigió el negocio.
- [ ] Agregar a `backend/.env.example` sus variables (proveedor, modelo, claves y tiempo límite), avisando a Arnold.
- [ ] Registrar su servicio en `Program.cs` avisando a Arnold (cambio de una línea).

### 3. Evidencia y uso responsable

- [ ] `docs/ia/evidencia.md`: los mismos casos con IA y con el formulario manual. Métricas: acierto por material, falsas aceptaciones, detección de mezclado, registros corregidos y tiempo de publicación. Lo que no se midió se marca `sin medir`.
- [ ] `docs/ia/uso-responsable.md`: supervisión humana, privacidad de las fotos y qué no decide la IA.
- [ ] Casos de evaluación en los dos idiomas.
- [ ] Solo si sobra tiempo: asistente con herramientas o servidor MCP, reutilizando los servicios de Arnold.

## Herberth: frontend

Dueño de `frontend/`, de `docs/diseno/` y del `package.json` de la raíz. Trabaja con `crear-feature`, `direccion-visual`, `idiomas` y `sin-conexion`.

### 1. Antes de las vistas

- [ ] Prototipos de la etapa 3 (`docs/diseno/prototipos/`) de las pantallas clave: publicar con IA, formulario manual, oportunidades (lista y mapa), detalle y reserva, recogida y entrega, recepción del centro, precios e impacto. Con celular y escritorio, en los dos idiomas y con los estados de carga, vacío, error y sin conexión. **No se crean vistas reales sin prototipo aprobado.**
- [ ] Ampliar `frontend/src/shared/`:
  - Cliente HTTP con cuerpo JSON y token, además del multipart actual.
  - Caché de lecturas en IndexedDB para ver datos sin red, con la fecha de la última actualización.
  - Cola que respeta el orden (foto antes que lote) y traduce los `codigo` de error.
  - Modo simulado (sin `VITE_API_URL`) que responde con datos que respetan este contrato, para avanzar sin backend.

### 2. Features

Cada una en `frontend/src/features/<feature>` y en su rama `feature/frontend-<feature>`:

- [ ] `auth`: registro, inicio de sesión, cierre de sesión y redirección por rol.
- [ ] `publicar`: la cámara actual, clasificación con IA, confirmar o corregir, formulario manual (alternativa sin IA y modo sin conexión), borradores locales y publicación.
- [ ] `oportunidades`: lista con filtros y mapa con Leaflet y OpenStreetMap (dependencia nueva, a aprobar). Áreas aproximadas, nunca un pin exacto antes de la reserva.
- [ ] `reservas`: reservar, "Pendiente de validar" frente a "Reservado", cuenta regresiva, cancelar, recogida y entrega.
- [ ] `centro`: entregas recibidas, confirmar recepción y actualizar precios.
- [ ] `precios`: tablero con fuente, fecha y aviso de precio desactualizado.
- [ ] `impacto`: dashboard con las cuatro series separadas y "Datos de prueba" cuando corresponda.

### 3. Cierre

- [ ] Workflow de CI en `.github/workflows/` con el trabajo `frontend` (formato, lint, build y pruebas). Arnold agrega el trabajo `backend` al mismo archivo.
- [ ] Despliegue del frontend (Vercel u otro) con `VITE_API_URL`.
- [ ] Recorrido completo de la app en inglés buscando textos sin traducir.

## Orden y dependencias

| Momento | Arnold                                                          | Kevin                                                        | Herberth                                                     |
| ------- | --------------------------------------------------------------- | ------------------------------------------------------------ | ------------------------------------------------------------ |
| 1       | Proyecto base, `docker-compose`, autenticación y fotos          | Proveedor, prompt, esquema y fotos de prueba; precios reales | Prototipos y `shared/` en modo simulado                      |
| 2       | Clasificador falso, lotes y reservas                            | Clasificación real sobre la base de Arnold                   | `auth`, `publicar` y `oportunidades` contra el backend real  |
| 3       | Recogida, entrega, recepción, precios e impacto; CI del backend | Evidencia y uso responsable                                  | `reservas`, `centro`, `precios` e `impacto`; CI del frontend |
| 4       | Ensayo de la demo completa con la red cortada, los tres juntos  |                                                              |                                                              |

| Quién espera | Qué necesita                                                            | De quién               |
| ------------ | ----------------------------------------------------------------------- | ---------------------- |
| Kevin        | Proyecto base con `IClasificadorMateriales` e `IaController`            | Arnold (momento 1 y 2) |
| Herberth     | Backend desplegado o corriendo en local con el seed                     | Arnold (momento 2)     |
| Arnold       | Precios reales para el seed (si no llegan, usa datos de demo rotulados) | Kevin (momento 1)      |
| Todos        | Este contrato integrado en `develop`                                    | Herberth (ahora)       |

## Ramas y archivos compartidos

- Ramas desde `develop`: `feature/backend-<grupo>`, `feature/ia-<tema>`, `feature/frontend-<feature>`, `docs/<tema>`. PR a `develop` en cuanto la tarea funciona.
- Commits a mano, cada uno los suyos, seguido y con mensajes en español.

| Archivo                                                      | Dueño          | Regla                                          |
| ------------------------------------------------------------ | -------------- | ---------------------------------------------- |
| `docs/arquitectura/contrato.md`                              | los tres       | Solo cambia por PR revisado por los tres       |
| `backend/Program.cs`                                         | Arnold         | Kevin avisa antes de registrar su servicio     |
| `backend/Data/` y migraciones                                | Arnold         | Solo Arnold crea migraciones                   |
| `backend/.env.example`                                       | Arnold         | Kevin agrega sus variables avisando            |
| `backend/Services/Ia/IClasificadorMateriales.cs`             | Arnold y Kevin | Se cambia de acuerdo entre los dos             |
| `package.json` y `pnpm-workspace.yaml` de la raíz            | Herberth       | Arnold agrega los scripts del backend avisando |
| `docker-compose.yml`                                         | Arnold         | —                                              |
| `.github/workflows/`                                         | Herberth       | Arnold agrega el trabajo del backend           |
| `frontend/src/shared/`, rutas, estilos y `common` de idiomas | Herberth       | —                                              |

---

## Cobertura del documento de producto

Cada función esencial de `docs/producto/problema-y-alcance.md` (sección 10) y dónde queda:

| Funcionalidad esencial                  | Endpoint                                                  | Responsable                                           |
| --------------------------------------- | --------------------------------------------------------- | ----------------------------------------------------- |
| Registro de los tres tipos de usuario   | `auth/registro`, `auth/login`                             | Arnold, Herberth (`auth`)                             |
| Publicación con fotografía y texto      | `lotes/fotos`, `lotes`                                    | Arnold, Herberth (`publicar`)                         |
| Clasificación mediante IA               | `ia/clasificaciones`                                      | Kevin, Herberth (`publicar`)                          |
| Confirmación humana                     | `CrearLoteDto` guarda lo confirmado                       | Herberth (`publicar`)                                 |
| Mapa y listado de oportunidades         | `GET lotes`                                               | Arnold, Herberth (`oportunidades`)                    |
| Reservas con validación del servidor    | `lotes/{id}/reservas`                                     | Arnold, Herberth (`reservas`)                         |
| Confirmación de recolección             | `lotes/{id}/recogida`, `entrega`                          | Arnold, Herberth (`reservas`)                         |
| Tablero de precios de centros de acopio | `precios`, `centros/mio/precios`                          | Arnold, Herberth (`precios`, `centro`)                |
| Confirmación de peso y recepción        | `lotes/{id}/recepcion`, `centros/mio/entregas`            | Arnold, Herberth (`centro`)                           |
| Dashboard de impacto                    | `impacto`                                                 | Arnold, Herberth (`impacto`)                          |
| Español e inglés                        | `Accept-Language`, `codigo` de errores, `idioma` en la IA | los tres                                              |
| Consulta offline de datos guardados     | caché de lecturas                                         | Herberth (`shared/`)                                  |
| Borradores y sincronización             | cola con `Idempotency-Key`                                | Herberth (`shared/`), Arnold (filtro de idempotencia) |

Los 9 estados del lote del documento de producto quedan cubiertos: 7 en el servidor (`PUBLISHED` a `CLOSED`) y 2 solo en el celular (borrador y reserva pendiente).

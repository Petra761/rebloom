# Plan del backend por partes

Fecha de redacción: 05-12-2026

Divide el trabajo de `backend/` en partes que se implementan, prueban e integran una a una. **No reemplaza al contrato:** rutas, DTOs, códigos de error y estados están en [contrato.md](contrato.md) (Parte A), y el modelo de datos en [base-de-datos.dbml](base-de-datos.dbml). Si una parte necesita cambiar algo de eso, se cambia primero el contrato por PR revisado por los tres.

Dueño: Arnold, salvo `backend/Services/Ia/` (excepto la interfaz) y `backend/Plantillas/`, que son de Kevin.

## Índice

- [Cómo se trabaja cada parte](#cómo-se-trabaja-cada-parte)
- [Dependencias](#dependencias)
- [Parte 0: proyecto base](#parte-0-proyecto-base)
- [Parte 1: base de datos, idempotencia y seed](#parte-1-base-de-datos-idempotencia-y-seed)
- [Parte 2: autenticación y fotos](#parte-2-autenticación-y-fotos)
- [Parte 3: IA con clasificador falso](#parte-3-ia-con-clasificador-falso)
- [Parte 4: lotes](#parte-4-lotes)
- [Parte 5: reservas](#parte-5-reservas)
- [Parte 6: recogida, entrega y recepción](#parte-6-recogida-entrega-y-recepción)
- [Parte 7: centros, precios e impacto](#parte-7-centros-precios-e-impacto)
- [Parte 8: CI y despliegue](#parte-8-ci-y-despliegue)
- [Opcional: entrar con Google](#opcional-entrar-con-google)
- [Archivos compartidos](#archivos-compartidos)

## Cómo se trabaja cada parte

1. Rama `feature/backend-<parte>` desde `develop`.
2. Propuesta aprobada antes de escribir código (skill `crear-endpoint`).
3. Orden por capas: `Models → Data → Dtos → Repositories → Services → Controllers → Program.cs`. Un archivo por clase; los controladores solo llaman al servicio; la API devuelve DTOs, nunca entidades.
4. Errores: el servicio lanza `ErrorDeNegocio(CodigosError.X, estado, detalle)`; el manejador global lo convierte en `ProblemDetails` con `codigo`. No se arman respuestas de error en los controladores.
5. Autorización: sin atributo, todo endpoint pide token. Los públicos llevan `[AllowAnonymous]`; los de un rol, `[Authorize(Policy = Politicas.X)]`. Lo que depende del dueño del recurso (por ejemplo, "el reciclador que reservó") se comprueba en el servicio y responde `403 sin_permiso` o `404 no_encontrado`.
6. Un ejemplo por endpoint en `backend/Rebloom.Api.http`.
7. Terminado = compila, `pnpm test:backend` pasa, `dotnet csharpier check backend` pasa, se probó a mano un caso correcto, un error y (si aplica) una repetición con la misma `Idempotency-Key`. Después se recomienda el commit y se abre el PR.

## Dependencias

```mermaid
flowchart LR
    P0[0 Base] --> P1[1 BD, idempotencia, seed]
    P1 --> P2[2 Auth y fotos]
    P2 --> P3[3 IA falsa]
    P2 --> P4[4 Lotes]
    P3 --> P4
    P4 --> P5[5 Reservas]
    P5 --> P6[6 Recogida, entrega, recepción]
    P4 --> P7[7 Centros, precios, impacto]
    P6 --> P7
    P7 --> P8[8 CI y despliegue]
    P3 -.desbloquea.-> K[Kevin: IA real]
    P2 -.desbloquea.-> H[Herberth: auth y publicar]
```

La parte 8 (CI) puede adelantarse en cuanto exista la parte 0; conviene hacerlo pronto.

---

## Parte 0: proyecto base

**Estado: hecha** (rama `backend`).

| Pieza                                                          | Dónde                                                                                             |
| -------------------------------------------------------------- | ------------------------------------------------------------------------------------------------- |
| Solución .NET 10 con controladores                             | `backend/Rebloom.slnx`, `backend/Rebloom.Api.csproj`                                              |
| Arranque y dependencias                                        | `backend/Program.cs`                                                                              |
| Errores con `codigo`                                           | `Infraestructura/ErrorDeNegocio.cs`, `CodigosError.cs`, `Problemas.cs`, `ManejadorErrores.cs`     |
| JWT con claim `rol`, políticas y token obligatorio por defecto | `Infraestructura/JwtOpciones.cs`, `Roles.cs`, `Politicas.cs`, `ExtensionesServicios.cs`           |
| CORS desde `CORS_ORIGENES`                                     | `Infraestructura/ExtensionesServicios.cs`                                                         |
| OpenAPI con Bearer + interfaz Scalar en desarrollo             | `/openapi/v1.json`, `/scalar`                                                                     |
| EF Core + Npgsql                                               | `Data/AppDbContext.cs` (sin entidades todavía)                                                    |
| `GET /api/salud`                                               | `Controllers/SaludController.cs`, `Dtos/SaludDto.cs`                                              |
| Variables                                                      | `backend/.env.example`; se cargan con DotNetEnv                                                   |
| PostgreSQL local                                               | `docker-compose.yml` en la raíz                                                                   |
| Pruebas                                                        | `backend/backend.Tests/` (xUnit + `WebApplicationFactory`)                                        |
| Herramientas                                                   | `.config/dotnet-tools.json` (CSharpier, dotnet-ef)                                                |
| Scripts                                                        | `pnpm dev:backend`, `build:backend`, `test:backend`; `format` y `format:check` incluyen CSharpier |

`error_interno` (500) es un código nuevo que no está en el contrato: hay que sumarlo a la tabla de errores y a los idiomas del frontend.

## Parte 1: base de datos, idempotencia y seed

**Estado: hecha** (rama `backend`). **Desbloquea:** todo lo demás.

- **Models:** una entidad por tabla del DBML (18) y los 16 enums. Los que salen en la API llevan `[PgName("PUBLISHED")]` con el código del contrato; los internos quedan en español (`centro_acopio`).
- **Data:** enums nativos de PostgreSQL registrados en `AppDbContext.ConfigurarNpgsql`, esquema `rebloom`, extensión `citext`. Una configuración por entidad en `Data/Configuraciones/`; columnas, claves e índices pasan a `snake_case` en `AppDbContext`.
- **Reglas en la base:** `CHECK` de pesos, motivo de rechazo, tamaño de foto, entrada de la IA y coordenadas; índices únicos parciales `uq_reserva_activa_por_lote` y `uq_precio_vigente`; `entregas.lote_id` único; `version` del lote como token de concurrencia; triggers `tocar_actualizado_en` y `validar_tipo_organizacion`.
- **Migración `Inicial`** en `Data/Migraciones/`, con los 5 materiales. La reserva y su vencimiento se hicieron en el backend sin funciones SQL (parte 5) y las partes 4 y 7 no usan vistas (consultas de EF Core); solo las de evaluación de la IA quedan para su parte.
- **Idempotencia:** `Infraestructura/IdempotenciaMiddleware.cs` → `IdempotenciaService` → `ClaveIdempotenciaRepository`, en todo `POST` y `PUT` con usuario.
  - Sin encabezado `Idempotency-Key` válido → `400 datos_invalidos` con `campos: ["Idempotency-Key"]`.
  - Misma clave y usuario, misma ruta y mismo hash del cuerpo → devuelve el estado y la respuesta guardados sin ejecutar.
  - Misma clave con otra ruta u otro cuerpo → `409 clave_en_uso`.
  - Solo se guardan las respuestas 2xx: un 4xx no cambió nada y un 5xx debe reintentarse, así que repetirlos es inofensivo.
  - En multipart se hashean los campos y los archivos, no los bytes crudos, porque el separador cambia en cada envío.
  - Claves de más de 24 h se tratan como nuevas y se borran al consultar.
  - En `auth/registro` y `auth/login` (sin usuario) no aplica.
- **Seed** (`Data/SemillaDatos.cs`): con `DB_INICIALIZAR=true` aplica las migraciones y, si no hay usuarios, carga 4 zonas de Santa Cruz, 10 cuentas `@demo.bo` (un admin y tres por actor), 6 organizaciones, 6 precios de PET y cartón y 7 lotes `PUBLISHED` con foto. Detalle en [cuentas-demo.md](../hackaton/cuentas-demo.md). Todo con `es_dato_prueba`. La contraseña sale de `SEED_CONTRASENA_DEMO`.
- **Pruebas:** `backend.Tests/BaseDatos/` con Testcontainers (PostgreSQL 16 en Docker): materiales de la migración, reserva doble rechazada, trigger de tipo de organización, enums con los códigos del contrato, idempotencia (repetición, otro cuerpo, sin encabezado, error de validación, multipart) y seed sin duplicar. Requieren Docker en marcha.

## Parte 2: autenticación y fotos

**Estado: hecha** (rama `backend`). **Desbloquea:** a Herberth (`auth` y la cámara, que ya envía fotos).

| Pieza                | Dónde                                                                                                                        |
| -------------------- | ---------------------------------------------------------------------------------------------------------------------------- |
| Controladores        | `Controllers/AutenticacionController.cs` (`api/auth`), `Controllers/FotosController.cs` (`api/lotes/fotos`)                  |
| Servicios            | `Services/AutenticacionService.cs`, `TokenService.cs`, `FotoService.cs`                                                      |
| Repositorios         | `Repositories/UsuarioRepository.cs`, `ZonaRepository.cs`, `FotoRepository.cs`                                                |
| DTOs                 | `RegistroDto`, `CentroRegistroDto`, `UbicacionDto`, `LoginDto`, `SesionDto`, `UsuarioDto`, `SubirFotoDto`, `FotoRecibidaDto` |
| Códigos del contrato | `Infraestructura/Roles.cs` (`DeRol`, `ARol`) e `Infraestructura/Idiomas.cs`: los DTOs llevan `rol` e `idioma` como texto     |
| Pruebas              | `backend.Tests/BaseDatos/AutenticacionTests.cs` y `FotosTests.cs`                                                            |

Decisiones que el contrato no detallaba:

- La `zona` del centro se busca por nombre (activa, sin distinguir mayúsculas). Si no existe, `zona_id` queda `null`; no se crean zonas desde el registro.
- Un `RECYCLER` no tiene organización. Un `GENERATOR` recibe una organización `negocio` con su nombre.
- Una foto cuyo id ya es de otro usuario responde `409 clave_en_uso`, porque `idCliente` es la `Idempotency-Key`.
- `recibidaEn` se trunca a microsegundos (precisión de PostgreSQL) para que la respuesta no cambie al repetirla.
- Si Kestrel corta un cuerpo demasiado grande antes del controlador, `ManejadorErrores` responde `413 foto_muy_grande`.

| Endpoint                    | Reglas                                                                                                                                                                                                             | Errores                                                                                                                                 |
| --------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | --------------------------------------------------------------------------------------------------------------------------------------- |
| `POST /api/auth/registro`   | Rol distinto de `ADMIN`. Crea usuario, organización (`negocio` o `centro_acopio` con los datos de `centro`) y membresía responsable, en una transacción. Email sin distinguir mayúsculas. Devuelve `201 SesionDto` | `400 datos_invalidos`, `409 email_en_uso`                                                                                               |
| `POST /api/auth/login`      | Verifica el hash. Devuelve `SesionDto`                                                                                                                                                                             | `401 credenciales_invalidas`                                                                                                            |
| `GET /api/auth/yo`          | `UsuarioDto` con `centroId` si es centro                                                                                                                                                                           | `401 no_autenticado`                                                                                                                    |
| `POST /api/lotes/fotos`     | Solo `GENERATOR`. Multipart con `foto`, `idCliente`, `capturadaEn`. El id de la foto es `idCliente`. Si ya existe con el mismo usuario, devuelve la misma respuesta                                                | `400 foto_invalida`, `413 foto_muy_grande` (> 2 MB), `415 formato_no_soportado` (no JPEG, se mira la firma `FF D8 FF`, no solo el tipo) |
| `GET /api/lotes/fotos/{id}` | Con token. Devuelve `image/jpeg` con caché                                                                                                                                                                         | `404 no_encontrado` (también si está oculta)                                                                                            |

- **Services:** `AutenticacionService` (hash con `IPasswordHasher<Usuario>`, ya registrado en la parte 1; viene con ASP.NET Core), `TokenService` (firma con `JwtOpciones`; claims `sub`, `rol`, `idioma`, `centroId`), `FotoService`.
- **Límite de tamaño:** `[RequestSizeLimit]` algo mayor que 2 MB para poder responder `413` con código.
- **Pruebas:** registro con email repetido, login incorrecto, foto no JPEG.

## Parte 3: IA con clasificador falso

**Estado: hecha** (rama `backend`). **Desbloquea:** a Kevin (implementación real) y la pantalla de publicar.

| Pieza                   | Dónde                                                                                                                          |
| ----------------------- | ------------------------------------------------------------------------------------------------------------------------------ |
| Interfaz compartida     | `Services/Ia/IClasificadorMateriales.cs`, `EntradaClasificacion.cs`, `ResultadoClasificacion.cs`, `IaNoDisponibleException.cs` |
| Clasificador falso      | `Services/Ia/ClasificadorFalso.cs` (`IA_PROVEEDOR=falso`)                                                                      |
| Servicio y controlador  | `Services/ClasificacionService.cs`, `Controllers/IaController.cs`                                                              |
| Repositorios            | `Repositories/ClasificacionRepository.cs`, `MaterialRepository.cs` (este lo reutiliza la parte 4)                              |
| Configuración y códigos | `Infraestructura/IaOpciones.cs` (`IA_PROVEEDOR`, `IA_TIEMPO_LIMITE_SEGUNDOS`), `Infraestructura/CodigosIa.cs`                  |
| Pruebas                 | `backend.Tests/BaseDatos/ClasificacionTests.cs`, con `ClasificadorDePrueba`                                                    |

**Para Kevin:** su clasificador implementa `IClasificadorMateriales` y se registra en `Program.cs` con una clave, junto al falso: `AddKeyedScoped<IClasificadorMateriales, SuClase>("nombre")`. Se activa con `IA_PROVEEDOR=nombre`. Debe respetar el `CancellationToken` (el servicio igual lo corta al agotarse el tiempo) y lanzar `IaNoDisponibleException` si el proveedor no puede responder. Sus variables (modelo, claves) van a `backend/.env.example`, avisando.

Reglas que aplica el servicio sobre la salida, sea cual sea el clasificador:

- Material fuera del catálogo o modelo vacío → `503 ia_no_disponible`, sin guardar.
- Resultado distinto de `OK` → material `UNKNOWN`.
- Confianza fuera de 0 a 1 → `null`.
- `respuestaCruda` que no es JSON → se guarda como cadena JSON (la columna es `jsonb`).
- Foto ajena u oculta → `404 no_encontrado`. Con foto y texto, `tipo_entrada = foto` y el texto queda en `texto_entrada`.

- `Services/Ia/IClasificadorMateriales.cs` (archivo de Arnold y Kevin): recibe bytes de foto opcionales, descripción opcional e idioma; devuelve un resultado interno (no el DTO).
- `Services/Ia/ClasificadorFalso.cs`: respuesta fija `OK / CARDBOARD / NONE` con textos en `es` o `en`. Se elige por configuración (`IA_PROVEEDOR=falso`, nueva variable en `.env.example`).
- `ClasificacionService`: valida la entrada (al menos `fotoId` o `descripcion`; la foto debe ser del usuario), llama al clasificador con tiempo límite, guarda `clasificaciones_ia` con quién la pidió y devuelve `201 ClasificacionDto`.
- `IaController`: `POST /api/ia/clasificaciones`, solo `GENERATOR`.
- Si el clasificador lanza tiempo agotado o "sin proveedor" → `503 ia_no_disponible` y no se guarda nada.
- **Pruebas:** con el falso devuelve `OK`; un clasificador que falla da `503`.

## Parte 4: lotes

**Estado: hecha** (rama `backend`). Sin migración: la distancia se calcula con una caja de coordenadas en SQL y Haversine en C#.

| Pieza                | Dónde                                                                                                                                                           |
| -------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Controlador          | `Controllers/LotesController.cs` (`api/lotes`)                                                                                                                  |
| Servicios            | `Services/LoteService.cs`; en `Services/Lotes/`: `TransicionesLote.cs`, `AccionLote.cs`, `VencimientoReservas.cs`, `Distancia.cs`, `UbicacionAproximada.cs`     |
| Repositorios         | `LoteRepository.cs`, `PrecioRepository.cs`, `OrganizacionRepository.cs` (nuevos); `ClasificacionRepository.BuscarAsync`                                         |
| DTOs                 | `CrearLoteDto`, `CantidadDto`, `LoteResumenDto`, `LoteDetalleDto`, `UbicacionAproximadaDto`, `ValorEstimadoDto`, `ReservaDto`, `RecepcionDto`, `FiltroLotesDto` |
| Códigos del contrato | `Infraestructura/CodigosLote.cs` (estado del lote, unidad, estado de la reserva)                                                                                |
| Pruebas              | `backend.Tests/TransicionesLoteTests.cs` (sin Docker) y `backend.Tests/BaseDatos/LotesTests.cs`                                                                 |

**Para las partes 5 y 6:** cada cambio de estado llama `TransicionesLote.Aplicar(lote, AccionLote.X, usuarioId, origen, ahora)`, agrega el historial devuelto con `ILoteRepository.AgregarHistorial` y guarda con `GuardarCambiosAsync`. Si devuelve `false`, otra petición cambió el lote (choque de `version`): se responde `TransicionesLote.TransicionInvalida(estadoActual)`. Antes de leer o reservar se llama `IVencimientoReservas.VencerAsync(loteId)`. Para responder `LoteDetalleDto` se usa `ILoteService.ObtenerAsync`.

Decisiones que el contrato no detallaba:

- Las transiciones se validan por **acción**, no por estado destino: `CLOSED` se alcanza desde `PUBLISHED` (`Retirar`) y desde `RESERVED` (`ReportarNoDisponible`), y el cierre no puede cerrar un lote reservado.
- `distanciaKm` se calcula con la ubicación **aproximada**, para no revelar la exacta. `radioKm` debe ser > 0 y ≤ 50; `lat` y `lng` van juntos.
- Un id de lote que ya es de otro usuario responde `409 clave_en_uso` (igual que las fotos); del mismo usuario devuelve el lote existente.
- La clasificación queda `aceptada` si el material confirmado es el propuesto y `corregida` si no (la contaminación no cuenta, por el `CHECK` de la base). Una clasificación ya decidida o de otra foto da `400 datos_invalidos` con `campos: ["clasificacionId"]`.
- Un generador sin negocio recibe `403 sin_permiso`. `zona_id` del lote queda vacío.
- Detalle: el dueño siempre; un reciclador si está `PUBLISHED` o tiene una reserva suya `CONFIRMED`/`COMPLETED`; un centro si hay una entrega a su centro. Si no, `404`.
- `GET /api/lotes/mios` del reciclador: lotes con una reserva suya `CONFIRMED` o `COMPLETED`.
- La respuesta repetida por `Idempotency-Key` pasa por `jsonb`: es el mismo JSON, pero puede cambiar espacios y orden de las claves.

| Endpoint                      | Reglas                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |
| ----------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `POST /api/lotes`             | Solo `GENERATOR`. Id del cliente (si ya existe del mismo usuario, idempotente). La foto debe existir y ser suya; la clasificación, si viene, también. Guarda lo confirmado por el negocio y marca la decisión en la clasificación (`aceptada` o `corregida`). `metodo_publicacion` según haya `clasificacionId`. Redondea la ubicación a la cuadrícula de ~200 m (`latitud_aprox`, `longitud_aprox`) y guarda la exacta en `ubicaciones_lote`. Registra el historial `→ PUBLISHED` |
| `GET /api/lotes`              | Solo `RECYCLER`. Solo `PUBLISHED`, filtro por `material`; con `lat`/`lng` calcula `distanciaKm` (Haversine) y filtra por `radioKm` (5 por defecto). Máximo 100, más recientes primero                                                                                                                                                                                                                                                                                              |
| `GET /api/lotes/mios`         | `GENERATOR`: los que publicó. `RECYCLER`: los que reservó                                                                                                                                                                                                                                                                                                                                                                                                                          |
| `GET /api/lotes/{id}`         | Visibilidad: `ubicacionExacta` y `reserva` solo para el dueño y el reciclador con reserva `CONFIRMED`; `clasificacion` solo para el dueño                                                                                                                                                                                                                                                                                                                                          |
| `POST /api/lotes/{id}/cierre` | Solo el dueño y solo desde `PUBLISHED` → `CLOSED`                                                                                                                                                                                                                                                                                                                                                                                                                                  |

- **Máquina de estados:** una clase (`Services/Lotes/TransicionesLote.cs`) con las transiciones del diagrama del contrato. Cualquier otra lanza `409 transicion_invalida` con `detalle.estadoActual`. Cada cambio incrementa `version` y escribe `historial_estados_lote`. La usan también las partes 5 y 6.
- **`valorEstimado`:** si hay `kgDeclarados`, `kg × mejor precio vigente` del material; `null` si no hay precio.
- **Vencimiento de reservas:** antes de leer un lote, se vencen las reservas `CONFIRMED` con `expira_en` pasada (ver parte 5); conviene dejar el método listo aquí.
- **Pruebas:** ubicación aproximada nunca igual a la exacta en listados; cierre desde un estado no permitido da 409.

## Parte 5: reservas

**Estado: hecha** (rama `backend`). Sin migración ni funciones SQL (opción aprobada): la reserva, el cambio del lote y el historial van en un solo `SaveChanges`.

| Pieza       | Dónde                                                                                                             |
| ----------- | ----------------------------------------------------------------------------------------------------------------- |
| Controlador | `Controllers/ReservasController.cs` (`api/lotes/{loteId}/reservas`)                                               |
| Servicio    | `Services/ReservaService.cs` (usa `TransicionesLote` y `IVencimientoReservas` de la parte 4)                      |
| Repositorio | `ILoteRepository.AgregarReserva`; `GuardarCambiosAsync` devuelve `false` también con `uq_reserva_activa_por_lote` |
| Pruebas     | `backend.Tests/BaseDatos/ReservasTests.cs`                                                                        |

Decisiones que el contrato no detallaba:

- Dos reservas a la vez: la segunda falla por el token `version` del lote o por el índice único (el insert espera a que la primera termine) y recibe `409 lote_no_disponible`.
- Si el mismo reciclador ya tiene la reserva vigente del lote (reintento con otra `Idempotency-Key`), recibe esa reserva con `201`.
- Lote inexistente → `404`; lote que no está `PUBLISHED` → `409 lote_no_disponible`.
- La idempotencia solo cubre `POST` y `PUT`: repetir una cancelación ya aplicada da `404`, como dice el contrato.
- Una cancelación que choca con otro cambio del lote da `409 transicion_invalida` con `estadoActual`.
- No hay límite de reservas simultáneas por reciclador (el contrato no lo pide).

| Endpoint                                 | Reglas                                                                                                                                                                                                           | Errores                                                                                                            |
| ---------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------ |
| `POST /api/lotes/{id}/reservas`          | Solo `RECYCLER`. En una transacción: vence reservas pasadas, comprueba que el lote está `PUBLISHED`, crea la reserva `CONFIRMED` (`expira_en = ahora + 30 min`), pasa el lote a `RESERVED` comprobando `version` | `409 lote_no_disponible` si no está `PUBLISHED` o si otra transacción ganó (choque de concurrencia o índice único) |
| `DELETE /api/lotes/{id}/reservas/actual` | Solo el reciclador que reservó. Reserva `CANCELLED`, lote vuelve a `PUBLISHED`. `204`                                                                                                                            | `404 no_encontrado` si no tiene reserva vigente                                                                    |

- Vencimiento sin tareas programadas: al leer o reservar, una reserva `CONFIRMED` vencida pasa a `EXPIRED` y el lote vuelve a `PUBLISHED`, con historial `origen = sistema`.
- **Pruebas:** dos reservas simultáneas sobre el mismo lote: una `201` y otra `409` (prueba con base real o con dos contextos); reserva vencida libera el lote.

## Parte 6: recogida, entrega y recepción

**Estado: hecha** (rama `backend`). Sin migración.

| Pieza        | Dónde                                                                                                                                                     |
| ------------ | --------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Controlador  | `Controllers/OperacionLoteController.cs` (`api/lotes/{loteId}/recogida`, `/entrega`, `/recepcion`)                                                        |
| Servicio     | `Services/OperacionLoteService.cs` (usa `TransicionesLote`, `IVencimientoReservas` e `ILoteService.ObtenerAsync`)                                         |
| Repositorios | `ILoteRepository.AgregarRecogida`, `AgregarEntrega`, `AgregarIncidencia`; `IPrecioRepository.BuscarVigenteAsync`; `IOrganizacionRepository.EsCentroAsync` |
| DTOs         | `RegistrarRecogidaDto`, `RegistrarEntregaDto`, `RegistrarRecepcionDto`; `CodigosLote.AReporte`                                                            |
| Pruebas      | `backend.Tests/BaseDatos/OperacionLoteTests.cs`                                                                                                           |

Decisiones que el contrato no detallaba:

- Recogida sin reserva del reciclador en el lote → `404`; con una reserva que ya no está vigente (vencida, cancelada o usada) → `409 transicion_invalida` con `estadoActual`.
- `peso_fue_medido` queda `false`: el contrato no dice si se pesó con balanza. Con `NOT_AVAILABLE` se ignora `kgRecogidos`.
- La incidencia (`no_disponible` o `contenido_no_coincide`) guarda la `nota` como descripción y apunta a la reserva.
- Entrega: sin reserva del reciclador → `404`; lote que no está `COLLECTED` → `409`; recogida de otro reciclador → `404`; `centroId` que no es un `centro_acopio` → `400 datos_invalidos` (no se exige que esté verificado).
- Recepción: `kgRecibidos > 0`, `0 ≤ kgAceptados ≤ kgRecibidos`, pesos y precio con 2 decimales como máximo (para cumplir el `CHECK` aceptado + rechazado = recibido). Otro centro → `404`.
- Sin `precioPorKgAplicado` se usa el vigente del centro para el material y se guarda `precio_aplicado_id`; sin precio, precio y valor quedan `null`. `valor_referencial_bob = kgAceptados × precio`, redondeado a 2 decimales.
- Un reintento con otra `Idempotency-Key` cuando el lote ya cambió recibe `409 transicion_invalida`.
- Las incidencias no se pueden revisar ni resolver por la API (el contrato no lo pide).

| Endpoint                         | Reglas                                                                                                                                                                                                                                                                                                                                           |
| -------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `POST /api/lotes/{id}/recogida`  | Solo el reciclador que reservó. Sin `reporte` o con `CONTENT_MISMATCH`: crea `recogidas`, reserva `COMPLETED`, lote `COLLECTED`; con `CONTENT_MISMATCH` además crea la incidencia. Con `NOT_AVAILABLE`: crea la incidencia, no crea recogida, reserva `COMPLETED`, lote `CLOSED`                                                                 |
| `POST /api/lotes/{id}/entrega`   | Solo el reciclador de la recogida. El centro debe existir. Crea `entregas` (`entregada`), lote `DELIVERED`                                                                                                                                                                                                                                       |
| `POST /api/lotes/{id}/recepcion` | Solo `COLLECTION_CENTER` miembro del centro de la entrega. `kgAceptados ≤ kgRecibidos`; `kgRechazados = recibidos − aceptados`; si es > 0, `motivoRechazo` obligatorio (`400 datos_invalidos`) y lote `PARTIALLY_REJECTED`, si no `RECEIVED`. Calcula `valor_referencial_bob` con el precio aplicado o el vigente del centro. `201 RecepcionDto` |

- Todas pasan por `TransicionesLote` (409 `transicion_invalida` si el estado no corresponde).
- **Pruebas:** recepción con rechazo sin motivo da 400; `NOT_AVAILABLE` deja el lote `CLOSED`; entrega antes de recogida da 409.

## Parte 7: centros, precios e impacto

**Estado: hecha** (rama `backend`). Sin migración ni vistas: todo con consultas de EF Core.

| Pieza         | Dónde                                                                                                                                                                                                                                                                                     |
| ------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Controladores | `Controllers/CentrosController.cs` (`api/centros`, `mio/precios/{material}`, `mio/entregas`), `PreciosController.cs`, `ImpactoController.cs`                                                                                                                                              |
| Servicios     | `Services/CentroService.cs`, `PrecioService.cs`, `ImpactoService.cs`; `ILoteService.ListarEntregadosAMiCentroAsync`                                                                                                                                                                       |
| Repositorios  | `ImpactoRepository.cs` (nuevo, devuelve `TotalesImpacto`); `PrecioRepository.ListarVigentesAsync` y `ReemplazarVigenteAsync`; `OrganizacionRepository.ListarCentrosAsync` y `BuscarCentroDeAsync`; `MaterialRepository.EsComerciableAsync`; `LoteRepository.ListarEntregadosACentroAsync` |
| DTOs          | `CentroDto`, `PrecioDto`, `ActualizarPrecioDto`, `ImpactoDto`                                                                                                                                                                                                                             |
| Pruebas       | `backend.Tests/BaseDatos/CentrosPreciosTests.cs`, `ImpactoTests.cs` (ayudas en `ApiDePrueba.cs`)                                                                                                                                                                                          |

Decisiones que el contrato no detallaba:

- `organizaciones` no tiene un campo de activa: `GET /api/centros` lista todos los centros, del más reciente al más antiguo (convención de listas). `ubicacion` es `null` si el centro no tiene coordenadas.
- `PUT` de precio: el centro es el del que el usuario es miembro (`403 sin_permiso` si no tiene). En una transacción cierra el vigente y después inserta el nuevo; si otra petición gana a la vez (`uq_precio_vigente`), reintenta hasta 3 veces. El precio nuevo es dato de prueba si el centro lo es. Precio y cantidad mínima ≥ 0 con 2 decimales; `CONTAMINATED` y `UNKNOWN` no son comerciables (`400`).
- `GET /api/precios` con un material que no existe → `400 datos_invalidos`.
- `GET /api/centros/mio/entregas`: lotes `DELIVERED` hacia mi centro, de la entrega más reciente a la más antigua.
- `ImpactoDto` es global. `lotesPublicados`: todos los lotes. `lotesReservados`: lotes con al menos una reserva (aunque haya vencido o se haya cancelado). `lotesRecogidos`: lotes con recogida. `kgAceptados`, `kgRechazados` y `valorReferencialBs` salen solo de las entregas recibidas. `incluyeDatosDemo` si algún lote es dato de prueba.

| Endpoint                                  | Reglas                                                                                                                                                                   |
| ----------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `GET /api/centros`                        | Organizaciones `centro_acopio` activas, con `verificado` y `esDemo`                                                                                                      |
| `GET /api/precios?material=`              | Precios vigentes (`vigente_hasta IS NULL`), de mayor a menor                                                                                                             |
| `PUT /api/centros/mio/precios/{material}` | Solo `COLLECTION_CENTER`. En una transacción cierra el vigente (`vigente_hasta = ahora`) e inserta uno nuevo. Material válido y comerciable, si no `400 datos_invalidos` |
| `GET /api/centros/mio/entregas`           | Lotes `DELIVERED` hacia mi centro                                                                                                                                        |
| `GET /api/impacto`                        | Conteos y kg por separado (publicados, recogidos, aceptados, rechazados), `valorReferencialBs` sumando recepciones, `incluyeDatosDemo` si entra algún dato de prueba     |

- **Pruebas:** el `PUT` deja un solo precio vigente; el impacto no mezcla kg publicados con aceptados.

## Parte 8: CI y despliegue

**Rama:** `feature/backend-ci` (puede ir justo después de la parte 0).

- Trabajo `backend` en el workflow de `.github/workflows/` (archivo de Herberth; se agrega el trabajo avisando), con la skill `configurar-ci-cd`: `setup-dotnet` 10, `dotnet tool restore`, `dotnet csharpier check backend`, `dotnet build backend/Rebloom.slnx`, `dotnet test backend/Rebloom.slnx`.
- Despliegue en Render (skill `render:render-deploy`): servicio web del backend y PostgreSQL gestionado. Variables cargadas en el panel (las de `.env.example`), migraciones aplicadas al desplegar.
- Comprobar `GET /api/salud` en la URL pública y pasarle la URL a Herberth para `VITE_API_URL`.

## Opcional: entrar con Google

Solo si sobra tiempo y los tres lo aprueban por PR al contrato: `POST /api/auth/google` recibe el `id_token` de Google, lo valida y emite **el mismo JWT** de la parte 2. Nueva variable `GOOGLE_CLIENT_ID`. Sin conexión no se puede usar, así que el login con email sigue siendo el principal.

## Archivos compartidos

| Archivo                                          | Regla                                                     |
| ------------------------------------------------ | --------------------------------------------------------- |
| `backend/Program.cs`                             | De Arnold. Kevin avisa antes de registrar su clasificador |
| `backend/Data/` y migraciones                    | Solo Arnold crea migraciones, una a la vez                |
| `backend/.env.example`                           | De Arnold; Kevin agrega sus variables avisando            |
| `backend/Services/Ia/IClasificadorMateriales.cs` | Se cambia de acuerdo entre Arnold y Kevin                 |
| `package.json` de la raíz                        | De Herberth; los scripts del backend se tocan avisando    |
| `.github/workflows/`                             | De Herberth; Arnold agrega el trabajo `backend`           |
| `docs/arquitectura/contrato.md`                  | Solo por PR revisado por los tres                         |

# ReBloom — Explicación de la base de datos y de sus relaciones

> **Para quién es este documento:** para cualquier persona del equipo y también para un asistente de IA que necesite entender el modelo de datos antes de escribir código, consultas o migraciones.
>
> **Archivos que acompaña:** `docs/arquitectura/base-de-datos.dbml` (diagrama para dbdiagram.io). Los dos describen el mismo modelo: 18 tablas, 42 relaciones y 16 enums. El esquema ejecutable lo generan las migraciones de EF Core del backend; las funciones, vistas y triggers de la sección 9 se agregan con SQL dentro de esas migraciones. Estado actual: la migración `Inicial` crea las 18 tablas, los enums, las reglas de la sección 8 y los triggers `tocar_actualizado_en` y `validar_tipo_organizacion`; `reservar_lote`, `expirar_reservas` y las vistas llegan con las partes del backend que las usan (ver `docs/arquitectura/plan-backend.md`).
>
> **Qué manda:** `docs/arquitectura/contrato.md`. Este modelo detalla su sección "Modelo de datos": los nombres de tablas y columnas pueden variar, los DTOs y las reglas del contrato no. Las referencias del tipo **§5** apuntan al documento _ReBloom — Problema y alcance_ (05-12-2026).

---

## Índice

1. [Qué problema resuelve la base de datos](#1-qué-problema-resuelve-la-base-de-datos)
2. [El recorrido de un lote en una frase](#2-el-recorrido-de-un-lote-en-una-frase)
3. [Convenciones del esquema](#3-convenciones-del-esquema)
4. [Las tablas, una por una](#4-las-tablas-una-por-una)
5. [Las relaciones y por qué existen](#5-las-relaciones-y-por-qué-existen)
6. [Qué pasa al borrar: la política de borrado](#6-qué-pasa-al-borrar-la-política-de-borrado)
7. [Decisiones de diseño que no son obvias](#7-decisiones-de-diseño-que-no-son-obvias)
8. [Reglas que la base de datos hace cumplir](#8-reglas-que-la-base-de-datos-hace-cumplir)
9. [Funciones y vistas](#9-funciones-y-vistas)
10. [Limitaciones conocidas](#10-limitaciones-conocidas)
11. [Resumen para una IA: invariantes del modelo](#11-resumen-para-una-ia-invariantes-del-modelo)

---

## 1. Qué problema resuelve la base de datos

ReBloom conecta a tres tipos de actores de Santa Cruz de la Sierra:

- **Negocios generadores** (`GENERATOR`): tiendas o comercios que tienen cartón o botellas PET y quieren que alguien se los lleve.
- **Personas recicladoras de base** (`RECYCLER`): recogen ese material y lo venden.
- **Centros de acopio** (`COLLECTION_CENTER`): compran el material, lo pesan y publican sus precios.

Además existe un **administrador** (`ADMIN`) que solo está en los datos iniciales: no tiene interfaz en el MVP.

La base de datos tiene que responder, con datos verificables, a una pregunta central del §11:

> **¿Cuántos kilogramos de material reciclable recibieron y aceptaron los centros de acopio?**

Para poder responderla con honestidad, el modelo separa siempre tres cantidades que nunca se mezclan:

| Cantidad                      | Quién la informa                     | Dónde se guarda              | En la API                   |
| ----------------------------- | ------------------------------------ | ---------------------------- | --------------------------- |
| Kg **declarados** al publicar | El negocio (aproximado, opcional)    | `lotes.peso_declarado_kg`    | `kgDeclarados`              |
| Kg **recogidos**              | El reciclador (balanza o estimación) | `recogidas.peso_recogido_kg` | `kgRecogidos`               |
| Kg **aceptados**              | El centro de acopio (balanza)        | `entregas.peso_aceptado_kg`  | `kgAceptados` (`Recepcion`) |

Solo la tercera cuenta como impacto real.

---

## 2. El recorrido de un lote en una frase

Un **negocio** toma una **foto** y la sube. La **IA** propone qué material es y el negocio lo **confirma** al publicar el **lote**. Un **reciclador** lo **reserva** por 30 minutos, lo **recoge** y lo **entrega** a un **centro de acopio**, que registra el peso **recibido, aceptado y rechazado** con su **precio**.

Cada palabra en negrita es una tabla. La foto y la clasificación existen **antes** que el lote, porque así lo pide el contrato: `POST /api/lotes/fotos` → `POST /api/ia/clasificaciones` → `POST /api/lotes`.

```
usuarios (generador) ── miembros_organizacion ── organizaciones (negocio)
        │ sube                                          │ publica
        ▼                                               ▼
      fotos ◄──── clasificaciones_ia ◄──────────────── lotes ── ubicaciones_lote (exacta, privada)
        ▲                                               │ se reserva
        └─────────────── foto_id ───────────────────────┤
                                                        ▼
                                  usuarios (reciclador) ► reservas
                                                        │ 1 a 1
                                                        ▼
                                                     recogidas
                                                        │ 1 a 1
                                                        ▼
                                                     entregas ──► organizaciones (centro de acopio)
                                                        └───────► precios_centro (precio aplicado)
```

---

## 3. Convenciones del esquema

| Convención                         | Significado                                                                                                                                                                                                                                            |
| ---------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Esquema `rebloom`                  | Todas las tablas viven en un solo esquema. No hay microservicios (§12).                                                                                                                                                                                |
| Nombres en español y `snake_case`  | `peso_aceptado_kg`, `organizacion_id`. Las columnas `*_id` siempre son claves foráneas o primarias. La API los expone en `camelCase` según el contrato.                                                                                                |
| UUID del cliente                   | `lotes.id` y `fotos.id` los crea el celular, sin `default` en el servidor. Así una foto o un lote creado sin conexión conserva su id al sincronizarse.                                                                                                 |
| `id UUID` del servidor             | El resto de las tablas que crea la app usan `gen_random_uuid()`. Las tablas internas o de catálogo usan enteros (`serial`).                                                                                                                            |
| Idempotencia                       | No hay `client_id` por tabla: todo `POST` y `PUT` lleva `Idempotency-Key`, y la respuesta se guarda en `claves_idempotencia` durante 24 h (§8).                                                                                                        |
| `*_en TIMESTAMPTZ`                 | Fechas siempre con zona horaria y en UTC en la API: `creado_en`, `publicado_en`, `recibido_en`.                                                                                                                                                        |
| `capturada_en` / `*_en_cliente`    | Hora que informó el dispositivo. Se guarda aparte de la hora del servidor porque los relojes de los celulares pueden estar mal.                                                                                                                        |
| `es_dato_prueba BOOLEAN`           | Marca datos de demostración para no mezclarlos con datos reales (§9). En la API es `esDemo` o `incluyeDatosDemo`.                                                                                                                                      |
| Enums con los códigos del contrato | Los enums que salen en la API (`rol_usuario`, `estado_lote`, `estado_reserva`, `unidad_cantidad`, `contaminacion`, `resultado_ia`) usan los mismos valores en inglés y mayúsculas, para no mapearlos en EF Core. Los enums internos quedan en español. |
| Códigos de material en inglés      | `PET`, `CARDBOARD`, `MIXED`, `CONTAMINATED`, `UNKNOWN`, en la tabla `materiales`. El texto visible lo traduce i18next con la clave `materials.<codigo>` (§7).                                                                                          |
| Pesos en `NUMERIC(10,2)`           | Números exactos, sin errores de redondeo de coma flotante. Bolivianos y kilogramos, como en el contrato.                                                                                                                                               |

---

## 4. Las tablas, una por una

Las 18 tablas se agrupan en cinco módulos.

### 4.1 Geografía y actores

**`zonas`** — Barrios o áreas de trabajo de Santa Cruz. El registro de un centro manda la zona como texto (`"Equipetrol"`); el backend la busca por nombre y, si no existe, la crea. Permite replicar el sistema en otros departamentos sin cambiar el modelo (§10).

**`usuarios`** — Toda persona que inicia sesión. Su `rol` es `GENERATOR`, `RECYCLER`, `COLLECTION_CENTER` o `ADMIN`. El **email es obligatorio y único** porque el inicio de sesión es por email. **No tiene domicilio**: del reciclador solo se guarda la zona donde trabaja (§9). El teléfono es opcional, privado y nunca se publica.

**`organizaciones`** — Los negocios generadores y los centros de acopio. El campo `tipo` dice cuál es. **El registro crea una automáticamente**: un `GENERATOR` obtiene su negocio (con su nombre) y un `COLLECTION_CENTER` obtiene su centro con los datos de `centro` del `RegistroDto`. Para un centro, el `id` de la organización es el `centroId` de `UsuarioDto` y de `CentroDto`. El campo `verificada` se muestra en `CentroDto`, pero **no impide publicar precios**, porque en el MVP no hay quien verifique desde la interfaz.

**`miembros_organizacion`** — Tabla puente que dice qué usuarios actúan en nombre de qué organización. El registro crea la membresía responsable de quien se registra.

### 4.2 Catálogo

**`materiales`** — Lista cerrada de materiales del MVP. `es_comerciable` indica si tiene precio de compra (PET y cartón sí; mezclado, contaminado y desconocido no).

### 4.3 Fotos, IA y lotes

**`fotos`** — La imagen JPEG guardada en la propia base (`bytea`, lado mayor de 1280 px, máximo 2 MB). Pertenece al usuario que la subió y **no depende de un lote**: se sube antes de publicarlo. Su `id` es el `idCliente` que manda el celular.

**`clasificaciones_ia`** — Cada vez que la IA analiza una foto o un texto queda un registro con su `resultado` (`OK`, `NEED_NEW_PHOTO`, `UNRECOGNIZED`), su propuesta (material, contaminación, confianza, estado visual, observaciones, recomendación) y el modelo usado. Se crea **antes** del lote, a nombre de quien la pidió. Cuando el negocio publica el lote, el backend completa aparte la decisión humana (aceptada o corregida) y el material confirmado. Si la IA no está disponible, la API responde `503 ia_no_disponible` y no se guarda nada.

**`lotes`** — El corazón del modelo. Un lote es un conjunto de material que un negocio ofrece. Guarda el estado, la foto, la clasificación usada (si hubo), el material y la contaminación **confirmados por la persona**, la cantidad declarada y una **ubicación aproximada** pública. Nace directamente en `PUBLISHED`: el borrador solo existe en el celular.

**`ubicaciones_lote`** — La ubicación **exacta** del lote. Está separada para poder protegerla (ver §7.1).

### 4.4 Operación y precios

**`reservas`** — Un reciclador aparta un lote por **30 minutos** (`expira_en`).

**`recogidas`** — El reciclador confirma que retiró el material, con el peso si lo midió y una nota.

**`entregas`** — El reciclador lleva el material a un centro de acopio (`POST .../entrega`). La misma fila guarda después la **recepción** del centro (`POST .../recepcion`): peso recibido, aceptado, rechazado, motivo y precio aplicado. La API la expone como `RecepcionDto`.

**`precios_centro`** — Precio por kg que publica cada centro para cada material, con calidad requerida, cantidad mínima, **fuente** y fecha. Es un **histórico**: el `PUT` del contrato no sobrescribe, sino que cierra el precio vigente y crea uno nuevo.

### 4.5 Soporte, trazabilidad y evaluación

**`incidencias`** — Reportes de problemas. Guarda el `reporte` de la recogida (`NOT_AVAILABLE` → `no_disponible`, `CONTENT_MISMATCH` → `contenido_no_coincide`) y deja lugar para otros tipos (contaminado, información privada).

**`historial_estados_lote`** — Bitácora de cada cambio de estado de un lote: de qué estado a cuál, quién lo hizo y desde dónde (app, sincronización sin conexión, sistema o admin).

**`claves_idempotencia`** — La `Idempotency-Key` de cada `POST` y `PUT`, con la ruta, un hash del cuerpo y la respuesta que se dio, para responder igual si llega repetida. Se borra a las 24 h.

**`casos_prueba_ia`** — Las 20 a 30 fotos reales etiquetadas por una persona (§6).

**`resultados_prueba_ia`** — El resultado de cada caso con el método **con IA** y **sin IA**, incluyendo el tiempo de publicación, para comparar ambos métodos con los mismos datos. Alimenta `docs/ia/evidencia.md`.

---

## 5. Las relaciones y por qué existen

El modelo tiene **42 relaciones** (claves foráneas). Para cada una se indica:

- **Cardinalidad**: `N:1` (muchos a uno) o `1:1` (uno a uno).
- **Obligatoria**: si la columna admite `NULL` o no.
- **Al borrar el padre**: `RESTRINGIR` (no se permite borrar el padre si tiene hijos), `CASCADA` (se borran los hijos) o `NULL` (el hijo queda sin referencia). La lógica general se explica en la sección 6.
- **Por qué existe**: la razón de negocio.

### 5.1 Geografía

| #   | Relación                            | Card. | Obligatoria | Al borrar  | Por qué existe                                                                                                                            |
| --- | ----------------------------------- | ----- | ----------- | ---------- | ----------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | `usuarios.zona_id → zonas.id`       | N:1   | No          | Restringir | Zona donde trabaja un reciclador. Reemplaza deliberadamente al domicilio, que no se guarda (§9).                                          |
| 2   | `organizaciones.zona_id → zonas.id` | N:1   | No          | Restringir | Ubica negocios y centros. Es la `zona` de `CentroDto` y sirve para las estadísticas por zona (§11).                                       |
| 3   | `lotes.zona_id → zonas.id`          | N:1   | No          | Restringir | Agrupa lotes por zona para estadísticas y un índice auxiliar. La búsqueda del contrato es por distancia (`radioKm`), así que es opcional. |

### 5.2 Actores

| #   | Relación                                                    | Card. | Obligatoria | Al borrar  | Por qué existe                                                                                                                                                                   |
| --- | ----------------------------------------------------------- | ----- | ----------- | ---------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 4   | `miembros_organizacion.organizacion_id → organizaciones.id` | N:1   | Sí          | Cascada    | Junto con la #5 forma un **muchos a muchos**: un negocio puede tener varios empleados. El registro crea la primera membresía. La membresía no tiene sentido sin la organización. |
| 5   | `miembros_organizacion.usuario_id → usuarios.id`            | N:1   | Sí          | Cascada    | La otra mitad del muchos a muchos. Separa "persona que inicia sesión" de "organización que publica" (§4).                                                                        |
| 6   | `organizaciones.verificada_por → usuarios.id`               | N:1   | No          | Restringir | Qué administrador verificó la organización. Hoy solo se carga en los datos iniciales; `verificado` sale en `CentroDto`.                                                          |

### 5.3 Fotos y clasificación con IA

| #   | Relación                                                     | Card. | Obligatoria | Al borrar  | Por qué existe                                                                                                                                                                      |
| --- | ------------------------------------------------------------ | ----- | ----------- | ---------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 7   | `fotos.usuario_id → usuarios.id`                             | N:1   | Sí          | Restringir | La foto se sube antes del lote, así que pertenece a quien la subió. Permite comprobar que solo el dueño la use al publicar.                                                         |
| 8   | `clasificaciones_ia.solicitado_por → usuarios.id`            | N:1   | Sí          | Restringir | La clasificación también existe antes del lote. Este vínculo permite que solo su dueño la vea (`clasificacion` en `LoteDetalleDto`) y la use en `CrearLoteDto`.                     |
| 9   | `clasificaciones_ia.foto_id → fotos.id`                      | N:1   | No          | NULL       | Qué foto se analizó. Es opcional porque se puede clasificar solo con la `descripcion`. Una foto puede clasificarse varias veces (foto borrosa, reintento).                          |
| 10  | `clasificaciones_ia.material_propuesto → materiales.codigo`  | N:1   | Sí          | Restringir | Lo que **dijo la IA**. Es `UNKNOWN` cuando el resultado no es `OK`.                                                                                                                 |
| 11  | `clasificaciones_ia.material_confirmado → materiales.codigo` | N:1   | No          | Restringir | Lo que **decidió la persona** al publicar. Tener dos columnas (#10 y #11) permite medir cuántas veces se corrigió a la IA y cumplir que su clasificación es una recomendación (§9). |
| 12  | `clasificaciones_ia.decidido_por → usuarios.id`              | N:1   | No          | Restringir | Quién aceptó o corrigió la propuesta. Es `NULL` hasta que se publica un lote con esa clasificación.                                                                                 |

### 5.4 Lotes

| #   | Relación                                         | Card.   | Obligatoria | Al borrar  | Por qué existe                                                                                                                                             |
| --- | ------------------------------------------------ | ------- | ----------- | ---------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 13  | `lotes.organizacion_id → organizaciones.id`      | N:1     | Sí          | Restringir | El lote pertenece al **negocio**. El backend la toma de la membresía del generador. Un trigger impide que una organización `centro_acopio` publique lotes. |
| 14  | `lotes.creado_por → usuarios.id`                 | N:1     | Sí          | Restringir | Es el `generadorId`: quién confirmó la publicación. Prueba la supervisión humana (§9) y decide quién es "dueño" en los permisos del contrato.              |
| 15  | `lotes.foto_id → fotos.id`                       | N:1     | Sí          | Restringir | La foto del lote (`fotoUrl`). Va del lote a la foto porque la foto existe primero.                                                                         |
| 16  | `lotes.clasificacion_id → clasificaciones_ia.id` | N:1     | No          | Restringir | La clasificación usada al publicar. Es `NULL` si se usó el formulario manual. Va del lote a la clasificación porque la clasificación existe primero.       |
| 17  | `lotes.material_codigo → materiales.codigo`      | N:1     | Sí          | Restringir | El material **confirmado por la persona**. Apunta al catálogo para que solo existan materiales válidos y para traducirlos con i18next.                     |
| 18  | `ubicaciones_lote.lote_id → lotes.id`            | **1:1** | Sí          | Cascada    | Separa la ubicación exacta en otra tabla para darle permisos distintos (ver §7.1). Es 1:1 porque `lote_id` es a la vez clave primaria.                     |

### 5.5 Reservas

| #   | Relación                               | Card. | Obligatoria | Al borrar  | Por qué existe                                                                                                                                                          |
| --- | -------------------------------------- | ----- | ----------- | ---------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 19  | `reservas.lote_id → lotes.id`          | N:1   | Sí          | Restringir | Un lote puede tener **varias reservas a lo largo del tiempo** (una expira, otro la toma), pero **solo una `CONFIRMED` a la vez**: un índice único parcial lo garantiza. |
| 20  | `reservas.reciclador_id → usuarios.id` | N:1   | Sí          | Restringir | Quién reservó. Es la llave que permite revelar la ubicación exacta **solo a esa persona** (§9) y listar sus lotes en `GET /api/lotes/mios`.                             |

### 5.6 Recogidas

| #   | Relación                                | Card.   | Obligatoria | Al borrar  | Por qué existe                                                                                                                                      |
| --- | --------------------------------------- | ------- | ----------- | ---------- | --------------------------------------------------------------------------------------------------------------------------------------------------- |
| 21  | `recogidas.reserva_id → reservas.id`    | **1:1** | Sí          | Restringir | Toda recogida nace de una reserva confirmada: nadie registra el retiro de un lote que no reservó. Una reserva termina en, como mucho, una recogida. |
| 22  | `recogidas.lote_id → lotes.id`          | N:1     | Sí          | Restringir | Redundante con la reserva, pero se guarda a propósito para consultar el impacto por lote sin unir tablas intermedias (ver §7.4).                    |
| 23  | `recogidas.reciclador_id → usuarios.id` | N:1     | Sí          | Restringir | Quién retiró físicamente el material. Redundante por la misma razón que la #22.                                                                     |

### 5.7 Entregas y recepción

| #   | Relación                                          | Card.   | Obligatoria | Al borrar  | Por qué existe                                                                                                                                                 |
| --- | ------------------------------------------------- | ------- | ----------- | ---------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 24  | `entregas.recogida_id → recogidas.id`             | **1:1** | Sí          | Restringir | Una entrega solo puede venir de una recogida registrada: cierra la cadena publicación → reserva → recogida → entrega.                                          |
| 25  | `entregas.lote_id → lotes.id`                     | **1:1** | Sí          | Restringir | Es `UNIQUE`: **un lote se entrega completo a un solo centro**. Evita contar dos veces los kg aceptados en el dashboard (§11).                                  |
| 26  | `entregas.centro_id → organizaciones.id`          | N:1     | Sí          | Restringir | El `centroId` que eligió el reciclador. Un trigger impide entregar a una organización que no sea `centro_acopio`. Alimenta `GET /api/centros/mio/entregas`.    |
| 27  | `entregas.reciclador_id → usuarios.id`            | N:1     | Sí          | Restringir | Quién entregó.                                                                                                                                                 |
| 28  | `entregas.recibido_por → usuarios.id`             | N:1     | No          | Restringir | La persona del centro que **pesó y confirmó**. Es `NULL` mientras el lote está `DELIVERED`. Es la evidencia de la verificación física (§9).                    |
| 29  | `entregas.precio_aplicado_id → precios_centro.id` | N:1     | No          | Restringir | El registro de precio vigente usado, si corresponde. El importe queda además en `precio_por_kg_aplicado`, porque el contrato permite que el centro lo escriba. |

### 5.8 Precios

| #   | Relación                                             | Card. | Obligatoria | Al borrar  | Por qué existe                                                                                                                 |
| --- | ---------------------------------------------------- | ----- | ----------- | ---------- | ------------------------------------------------------------------------------------------------------------------------------ |
| 30  | `precios_centro.centro_id → organizaciones.id`       | N:1   | Sí          | Restringir | Cada precio pertenece a un centro: el documento exige mostrar quién lo publica (§9). Un trigger exige que sea `centro_acopio`. |
| 31  | `precios_centro.material_codigo → materiales.codigo` | N:1   | Sí          | Restringir | El precio es por material. Un índice único parcial permite **un solo precio vigente** por centro y material.                   |
| 32  | `precios_centro.publicado_por → usuarios.id`         | N:1   | Sí          | Restringir | Quién publicó el precio. Como los precios **no los genera la IA** (§6), siempre hay una persona responsable.                   |

### 5.9 Incidencias

| #   | Relación                                  | Card. | Obligatoria | Al borrar  | Por qué existe                                                                                                        |
| --- | ----------------------------------------- | ----- | ----------- | ---------- | --------------------------------------------------------------------------------------------------------------------- |
| 33  | `incidencias.lote_id → lotes.id`          | N:1   | Sí          | Restringir | Toda incidencia trata sobre un lote concreto ("el material no estaba", "no coincidía", §5 paso 7).                    |
| 34  | `incidencias.reserva_id → reservas.id`    | N:1   | No          | Restringir | Vincula el reporte de la recogida con su reserva. Es opcional para incidencias sin reserva (por ejemplo, privacidad). |
| 35  | `incidencias.reportado_por → usuarios.id` | N:1   | Sí          | Restringir | Quién reportó. Sirve para detectar abusos.                                                                            |
| 36  | `incidencias.resuelta_por → usuarios.id`  | N:1   | No          | Restringir | Quién la resolvió. Sin interfaz de admin en el MVP, queda para más adelante.                                          |

### 5.10 Trazabilidad e idempotencia

| #   | Relación                                            | Card. | Obligatoria | Al borrar  | Por qué existe                                                                                                                 |
| --- | --------------------------------------------------- | ----- | ----------- | ---------- | ------------------------------------------------------------------------------------------------------------------------------ |
| 37  | `historial_estados_lote.lote_id → lotes.id`         | N:1   | Sí          | Cascada    | Cada lote tiene su bitácora de cambios. Solo se borra si se borra el lote, que solo se permite si nunca se operó.              |
| 38  | `historial_estados_lote.cambiado_por → usuarios.id` | N:1   | No          | Restringir | Quién causó el cambio. Es `NULL` cuando lo hizo el sistema, por ejemplo al vencer una reserva.                                 |
| 39  | `claves_idempotencia.usuario_id → usuarios.id`      | N:1   | Sí          | Restringir | Las claves son por usuario: dos usuarios no pueden chocar con la misma clave, y permite revisar qué reenvió cada celular (§8). |

### 5.11 Evaluación de la IA

| #   | Relación                                                      | Card. | Obligatoria | Al borrar  | Por qué existe                                                                                                            |
| --- | ------------------------------------------------------------- | ----- | ----------- | ---------- | ------------------------------------------------------------------------------------------------------------------------- |
| 40  | `casos_prueba_ia.material_real → materiales.codigo`           | N:1   | Sí          | Restringir | La etiqueta correcta puesta por la persona. Es la "verdad" contra la que se mide todo (§6).                               |
| 41  | `resultados_prueba_ia.caso_id → casos_prueba_ia.id`           | N:1   | Sí          | Restringir | Cada caso se prueba con los dos métodos y con varios participantes: "los mismos casos de prueba para ambos métodos" (§6). |
| 42  | `resultados_prueba_ia.material_resultado → materiales.codigo` | N:1   | No          | Restringir | Lo que respondió cada método. Compararlo con #40 da la precisión y las falsas aceptaciones.                               |

---

## 6. Qué pasa al borrar: la política de borrado

La regla general es **restringir**, porque este sistema mide impacto y tiene que poder demostrar cada kilogramo. Borrar un usuario o un centro no puede hacer desaparecer las operaciones en las que participó.

Solo se usa **cascada** en información que es una _parte_ de otra y no tiene sentido sola:

| Se borra en cascada                                        | Motivo                                   |
| ---------------------------------------------------------- | ---------------------------------------- |
| `ubicaciones_lote` (con el lote)                           | Es un atributo del lote guardado aparte. |
| `historial_estados_lote` (con el lote)                     | Bitácora del lote.                       |
| `miembros_organizacion` (con la organización o el usuario) | Es solo un vínculo.                      |

**Consecuencias importantes:**

- Un lote solo se puede borrar si **nunca se operó**. En cuanto tiene una reserva, una recogida, una entrega o una incidencia, esas tablas restringen el borrado. Para retirar un lote se usa el estado `CLOSED`, no un borrado.
- Una foto no se puede borrar mientras un lote la use. Si muestra información privada, se marca `oculta`.
- Los usuarios no se borran: se **suspenden** (`usuarios.estado = 'suspendido'`).

La única relación con `SET NULL` es `clasificaciones_ia.foto_id`: si se borra una foto que nunca llegó a un lote, la clasificación queda como registro histórico sin la imagen.

---

## 7. Decisiones de diseño que no son obvias

### 7.1 ¿Por qué la ubicación exacta está en otra tabla?

El contrato pide que los listados muestren solo una ubicación **aproximada** y que la exacta (`ubicacionExacta`) se vea **solo para el dueño o quien tiene la reserva `CONFIRMED`** (§9). Si las dos estuvieran en `lotes`, cualquier consulta descuidada (`SELECT * FROM lotes`) filtraría la dirección exacta.

Al separarla:

- `lotes` solo tiene `latitud_aprox` y `longitud_aprox`: el backend redondea a una cuadrícula de unos 200 m al crear el lote y la API siempre la devuelve con `radioMetros: 300`.
- `ubicaciones_lote` puede tener permisos distintos en la base de datos.
- La vía prevista para leerla es la vista `v_ubicacion_para_reserva`, más el caso del dueño.

### 7.2 ¿Por qué la foto y la clasificación existen antes que el lote?

Porque así es el flujo del contrato: el negocio toma la foto, la sube (`POST /api/lotes/fotos`), pide la clasificación (`POST /api/ia/clasificaciones`) y recién después confirma y publica (`POST /api/lotes` con `fotoId` y `clasificacionId`). Por eso la relación va **del lote hacia la foto y la clasificación**, y no al revés. Sin conexión, la foto y el lote esperan en la cola y se envían en orden: primero la foto, después el lote.

### 7.3 ¿Por qué hay dos columnas de material en la clasificación?

`material_propuesto` (lo que dijo la IA) y `material_confirmado` (lo que decidió la persona) están separados porque el documento pide **medir** la IA, no confiar en ella:

- Si son iguales → la IA acertó (`decision = 'aceptada'`).
- Si son distintos → la persona corrigió (`decision = 'corregida'`); una restricción impide marcar "corregida" con el mismo material.

`lotes.material_codigo` y `lotes.contaminacion` guardan lo que se publica. La IA **nunca** escribe directamente en el lote.

### 7.4 ¿Por qué `recogidas` y `entregas` repiten `lote_id` y `reciclador_id`?

Ese dato ya se podría deducir de la reserva. Se repite a propósito por dos razones:

1. **Consultas simples para el dashboard**: `v_impacto` une `lotes` con `recogidas` y `entregas` directamente, sin pasar por `reservas`.
2. **Unicidad**: `entregas.lote_id UNIQUE` garantiza en la propia base que un lote no se entregue dos veces.

El riesgo de duplicar datos es que se contradigan; ver la sección 10.

### 7.5 ¿Por qué los precios son un histórico si el contrato hace un `PUT`?

Si un centro paga hoy Bs 0,80 por kg de cartón y mañana cambia a Bs 0,90, las recepciones de hoy deben seguir valiendo Bs 0,80. Por eso el `PUT /api/centros/mio/precios/{material}` no modifica la fila: cierra el precio vigente (`vigente_hasta = now()`) e inserta uno nuevo. Para la API no cambia nada: `PrecioDto` muestra el vigente y su `actualizadoEn` es el `creado_en` de esa fila. Además, cada recepción guarda el importe aplicado (`precio_por_kg_aplicado`) y el valor referencial ya calculado. El valor se presenta siempre como **referencial**, no como pago garantizado (§6).

### 7.6 ¿Por qué `organizaciones` está separada de `usuarios`?

Porque el documento habla de **negocios** y **centros**, no de personas. Un negocio puede tener varios empleados, y si uno se va, los lotes y precios siguen siendo del negocio. Para no cambiar el contrato, el registro crea la organización por su cuenta y la API sigue hablando de `generadorId` y `centroId`.

### 7.7 ¿Por qué los estados "Borrador" y "Reserva pendiente" no existen en la base de datos?

El §5 lista 9 estados. Dos de ellos solo existen **en el celular** (IndexedDB), como fija el contrato:

- **Borrador:** el lote todavía no se envió. El servidor solo lo conoce al recibir `POST /api/lotes`, y nace en `PUBLISHED`.
- **Reserva pendiente:** la reserva está en la cola o esperando respuesta. En el servidor se confirma o se rechaza en una sola transacción, así que nunca hay un estado intermedio que guardar.

Esto cumple dos reglas del §8: _una reserva creada sin conexión no se considera confirmada_ y _las reservas se validan en el servidor_.

### 7.8 ¿Por qué los materiales se guardan como códigos y no como texto traducido?

Para cumplir el §7: _los datos de los materiales tendrán identificadores estandarizados para evitar duplicar registros_. La base solo conoce `CARDBOARD`; la interfaz muestra "Cartón" o "Cardboard" según el idioma.

### 7.9 ¿Por qué las fotos van dentro de la base?

Es una decisión por defecto del contrato: un JPEG de unos 300 KB en `bytea` no necesita otro servicio y no se pierde en Render, donde el disco se borra al reiniciar.

---

## 8. Reglas que la base de datos hace cumplir

Estas reglas se cumplen **aunque el backend tenga un error**, porque las impone PostgreSQL:

| Regla                                                 | Mecanismo                                                                                   | Ref.     |
| ----------------------------------------------------- | ------------------------------------------------------------------------------------------- | -------- |
| No hay lote sin material ni contaminación confirmados | `NOT NULL` en `lotes`                                                                       | §9       |
| No hay lote sin foto ni cantidad                      | `NOT NULL` en `lotes`                                                                       | Contrato |
| Solo un negocio publica lotes                         | Trigger `validar_tipo_organizacion`                                                         | §4       |
| Solo un centro de acopio publica precios              | Trigger `validar_tipo_organizacion`                                                         | §4       |
| Las entregas solo van a centros de acopio             | Trigger `validar_tipo_organizacion`                                                         | §4       |
| Máximo una reserva activa por lote                    | Índice único parcial `uq_reserva_activa_por_lote`                                           | §13      |
| Máximo un precio vigente por centro y material        | Índice único parcial `uq_precio_vigente`                                                    | §9       |
| Un lote se entrega una sola vez                       | `UNIQUE` en `entregas.lote_id`                                                              | §11      |
| Aceptado + rechazado = recibido                       | `CHECK` en `entregas`                                                                       | §5       |
| Todo rechazo tiene motivo                             | `CHECK` en `entregas`                                                                       | §9       |
| El estado de la entrega coincide con los pesos        | `CHECK` (`recibida` = 0 kg rechazados)                                                      | §5       |
| Una clasificación tiene foto o texto                  | `CHECK` en `clasificaciones_ia`                                                             | Contrato |
| Una foto pesa como mucho 2 MB                         | `CHECK` en `fotos.bytes`                                                                    | Contrato |
| Un reintento no repite la operación                   | PK (`clave`, `usuario_id`) en `claves_idempotencia` y UUID del cliente en `lotes` y `fotos` | §8       |
| Si el peso fue medido, hay peso                       | `CHECK` en `recogidas`                                                                      | §6       |
| Coordenadas válidas                                   | `CHECK` de rango de latitud y longitud                                                      | —        |

Algunas de estas reglas también tienen su error de la API, que el backend devuelve antes de llegar a la base: por ejemplo, un rechazo sin motivo responde `400 datos_invalidos` y una segunda reserva responde `409 lote_no_disponible`.

---

## 9. Funciones y vistas

Se crean con SQL dentro de las migraciones de EF Core.

### Funciones

| Función                                           | Qué hace                                                                                                                                                                                                                                                                                                                                                          |
| ------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `reservar_lote(lote_id, reciclador_id, duracion)` | Reserva de forma atómica: primero vence la reserva del lote si ya expiró, y después lo cambia de `PUBLISHED` a `RESERVED` solo si sigue publicado, comprobando `version`. Si dos personas reservan a la vez, una recibe `LOTE_NO_DISPONIBLE` (API: `409 lote_no_disponible`). Dura **30 minutos** por defecto. Los reintentos los resuelve `claves_idempotencia`. |
| `expirar_reservas(lote_id)`                       | Marca como `EXPIRED` las reservas `CONFIRMED` vencidas y devuelve el lote a `PUBLISHED`, dejando constancia en el historial. **No es una tarea programada**: el backend la llama al consultar o reservar un lote, como pide el contrato.                                                                                                                          |
| `tocar_actualizado_en()`                          | Trigger que actualiza `actualizado_en` en cada cambio, necesario para refrescar las copias guardadas en el celular.                                                                                                                                                                                                                                               |
| `validar_tipo_organizacion()`                     | Trigger que comprueba el tipo de organización en lotes (`negocio`), precios y entregas (`centro_acopio`). No exige que el centro esté verificado.                                                                                                                                                                                                                 |

### Vistas

| Vista                      | Para qué sirve                                                                                                                                                                         |
| -------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `v_lotes_publicos`         | Base de `LoteResumenDto`. **No** incluye ubicación exacta ni datos personales. Muestra un valor estimado **solo si hay kg declarados**, con el mejor precio vigente del material (§6). |
| `v_ubicacion_para_reserva` | La ubicación exacta, solo para reservas `CONFIRMED`. La API filtra por el usuario autenticado.                                                                                         |
| `v_precios_vigentes`       | Base de `PrecioDto`: precio, calidad, cantidad mínima, fuente y fecha, ordenado de mayor a menor precio.                                                                               |
| `v_impacto`                | Base de `ImpactoDto`: lotes publicados, reservados y recogidos, y kg publicados, recogidos, aceptados y rechazados, separando datos de prueba.                                         |
| `v_metricas_ia`            | Comparación con IA vs. sin IA: precisión, falsas aceptaciones, detección de contaminación, % corregidos y tiempo medio.                                                                |
| `v_precision_por_material` | Precisión desglosada por material.                                                                                                                                                     |

---

## 10. Limitaciones conocidas

Para que nadie las descubra por sorpresa:

1. **Datos repetidos sin validación cruzada.** `recogidas.lote_id` y `recogidas.reciclador_id` deberían coincidir con los de su reserva, y lo mismo pasa en `entregas`. Hoy lo debe garantizar el backend. Si se quiere que lo imponga la base, se puede añadir una clave foránea compuesta, por ejemplo `(reserva_id, lote_id, reciclador_id) → reservas(id, lote_id, reciclador_id)`.
2. **Las transiciones de estado del lote no se validan en la base.** Las controla el backend (`409 transicion_invalida`) y quedan registradas en `historial_estados_lote`.
3. **Sin PostGIS.** La distancia del filtro `radioKm` y el campo `distanciaKm` los calcula el backend con la fórmula de haversine sobre la ubicación aproximada. Alcanza para los pocos lotes del piloto.
4. **La privacidad depende de los permisos.** La separación de `ubicaciones_lote` solo protege si la API usa las vistas y el usuario de la base no tiene acceso directo a esa tabla.
5. **Organización creada en el registro.** El contrato no la pide; si un negocio quisiera varios empleados, haría falta un endpoint nuevo para sumar miembros.
6. **Decisiones fijadas por el contrato:** reservas de 30 minutos, una sola entrega por lote, 0 kg aceptados cuenta como `PARTIALLY_REJECTED`, `CLOSED` para lotes retirados o que no estaban, valor estimado con el mejor precio vigente y moneda `BOB`.

---

## 11. Resumen para una IA: invariantes del modelo

> Esta sección está escrita para que un asistente de IA la use como contexto antes de generar código, consultas SQL o migraciones. Cada línea es una regla que **no debe romperse**. Si algo choca con `docs/arquitectura/contrato.md`, manda el contrato.

**Motor y estructura**

- PostgreSQL 16, esquema `rebloom`, 18 tablas, 42 claves foráneas, 16 enums, 6 vistas, 4 funciones. EF Core con Npgsql; las funciones, vistas y triggers van en las migraciones como SQL.
- Identificadores: `lotes.id` y `fotos.id` los crea el celular; el resto de las tablas de la app usa UUID del servidor; las internas usan `serial`/`bigserial`; `materiales` usa `codigo TEXT` como clave primaria.

**Invariantes de datos**

1. Kg declarados (`lotes.peso_declarado_kg`), recogidos (`recogidas.peso_recogido_kg`) y aceptados (`entregas.peso_aceptado_kg`) son métricas distintas. **Nunca** sumar kg declarados como material recuperado. El indicador principal es la suma de `entregas.peso_aceptado_kg`.
2. La IA **nunca** escribe en `lotes.material_codigo` ni en `lotes.contaminacion`. Escribe en `clasificaciones_ia`. El material del lote lo fija una persona.
3. La foto y la clasificación se crean antes del lote; el lote apunta a ellas (`foto_id`, `clasificacion_id`). Solo su dueño puede usarlas.
4. `estado_lote` tiene los 7 valores del contrato. El lote nace en `PUBLISHED`. No existen `borrador` ni `cancelado` en el servidor.
5. Para reservar, usar **siempre** `reservar_lote()`. No insertar en `reservas` ni cambiar `lotes.estado` a `RESERVED` a mano.
6. Como mucho una fila de `reservas` con `estado = 'CONFIRMED'` por lote. Vence a los 30 minutos y el vencimiento se aplica al consultar o reservar, sin tareas programadas.
7. Toda `recogida` tiene una reserva (1:1). Toda `entrega` tiene una recogida (1:1). Cada lote tiene como mucho una entrega.
8. Reporte `NOT_AVAILABLE`: crea una incidencia `no_disponible`, no crea recogida, cancela la reserva y deja el lote `CLOSED`. Reporte `CONTENT_MISMATCH`: crea la recogida y una incidencia `contenido_no_coincide`, y el lote queda `COLLECTED`.
9. En `entregas` con estado distinto de `entregada`: `peso_aceptado_kg + peso_rechazado_kg = peso_recibido_kg`, y si hay rechazo, hay `motivo_rechazo`. `peso_rechazado_kg` lo calcula el backend.
10. Los precios no se actualizan con `UPDATE` del importe: se cierra el vigente (`vigente_hasta = now()`) y se inserta uno nuevo, con `fuente`. Solo hay un precio con `vigente_hasta IS NULL` por (centro, material). Publicar precios no exige centro verificado.
11. Los precios y valores económicos **nunca** los genera la IA.
12. Todo `POST` y `PUT` guarda su `Idempotency-Key` en `claves_idempotencia`. Ante un reintento con la misma clave, ruta y cuerpo, devolver la respuesta guardada; con otro cuerpo o ruta, `409 clave_en_uso`.
13. El registro crea la organización y la membresía responsable del usuario. Para un centro, `organizaciones.id` es el `centroId` de la API.

**Invariantes de privacidad**

14. Para listados usar `v_lotes_publicos`. No exponer `ubicaciones_lote`, `usuarios.telefono` ni `usuarios.email`.
15. La ubicación exacta solo se entrega al dueño del lote o, por `v_ubicacion_para_reserva`, al reciclador con la reserva `CONFIRMED`.
16. No agregar columnas de domicilio a `usuarios`.

**Borrado**

17. No borrar usuarios: suspenderlos. No borrar lotes operados: usar `CLOSED`. No borrar fotos usadas por un lote: marcarlas `oculta`. Las claves foráneas de operación son `RESTRICT` a propósito.

**Idioma**

18. La base guarda códigos (`PET`, `CARDBOARD`, `MIXED`, `CONTAMINATED`, `UNKNOWN`). Los textos visibles se traducen en el frontend con i18next (`materials.<codigo>`). Solo los textos que redacta la IA (`estado_visual`, `observaciones`, `recomendacion`) se guardan en el idioma pedido (`idioma_solicitud`). No crear columnas por idioma.

**Datos de prueba**

19. Filtrar o separar siempre por `es_dato_prueba` al calcular indicadores que se presenten como impacto real (`incluyeDatosDemo` en `ImpactoDto`).

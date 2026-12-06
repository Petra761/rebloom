# ReBloom — Explicación de la base de datos y de sus relaciones

> **Para quién es este documento:** para cualquier persona del equipo y también para un asistente de IA que necesite entender el modelo de datos antes de escribir código, consultas o migraciones.
>
> **Archivos que acompaña:** `rebloom_schema.sql` (esquema ejecutable, PostgreSQL 16) y `diagram.dbml` (diagrama para dbdiagram.io). Los tres describen exactamente el mismo modelo: 18 tablas, 40 relaciones y 16 enums.
>
> **Fuente de los requisitos:** documento *ReBloom — Problema y alcance* (05-12-2026). Las referencias del tipo **§5** apuntan a sus secciones.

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

- **Negocios generadores**: tiendas o comercios que tienen cartón o botellas PET y quieren que alguien se los lleve.
- **Personas recicladoras de base**: recogen ese material y lo venden.
- **Centros de acopio**: compran el material, lo pesan y publican sus precios.

Además existe un **administrador** que verifica organizaciones y revisa incidencias.

La base de datos tiene que responder, con datos verificables, a una pregunta central del §11:

> **¿Cuántos kilogramos de material reciclable recibieron y aceptaron los centros de acopio?**

Para poder responderla con honestidad, el modelo separa siempre tres cantidades que nunca se mezclan:

| Cantidad | Quién la informa | Dónde se guarda |
|---|---|---|
| Kg **declarados** al publicar | El negocio (aproximado) | `lotes.peso_declarado_kg` |
| Kg **recogidos** | El reciclador (balanza o estimación) | `recogidas.peso_recogido_kg` |
| Kg **aceptados** | El centro de acopio (balanza) | `entregas.peso_aceptado_kg` |

Solo la tercera cuenta como impacto real.

---

## 2. El recorrido de un lote en una frase

Un **negocio** publica un **lote** (con **fotos**). La **IA** propone qué material es y el negocio lo **confirma**. Un **reciclador** lo **reserva**, lo **recoge** y lo **entrega** a un **centro de acopio**, que registra el peso **recibido, aceptado y rechazado** usando su **precio** vigente.

Cada palabra en negrita es una tabla. Casi todas las relaciones del modelo existen para encadenar ese recorrido y poder reconstruirlo después.

```
organizaciones (negocio)
        │ publica
        ▼
      lotes ──── fotos_lote ──── clasificaciones_ia
        │  └── ubicaciones_lote (exacta, privada)
        │ se reserva
        ▼
     reservas ◄── usuarios (reciclador)
        │ 1 a 1
        ▼
     recogidas
        │ 1 a 1
        ▼
     entregas ──► organizaciones (centro de acopio)
        └──────► precios_centro (precio aplicado)
```

---

## 3. Convenciones del esquema

Estas reglas se aplican en todo el modelo. Conocerlas evita confusiones al leer cualquier tabla.

| Convención | Significado |
|---|---|
| Esquema `rebloom` | Todas las tablas viven en un solo esquema. No hay microservicios (§12). |
| Nombres en español y `snake_case` | `peso_aceptado_kg`, `organizacion_id`. Las columnas `*_id` siempre son claves foráneas o primarias. |
| `id UUID` | Las tablas que se crean desde la app usan UUID, para que el dispositivo pueda generar identificadores sin conexión. Las tablas internas o de catálogo usan enteros (`serial`). |
| `client_id UUID UNIQUE` | Identificador que **genera el celular** al crear algo sin conexión. Si la sincronización reenvía la misma acción, el `UNIQUE` impide duplicarla (§8). |
| `*_en TIMESTAMPTZ` | Fechas siempre con zona horaria: `creado_en`, `publicado_en`, `recibido_en`. |
| `*_en_cliente` / `recogido_en` | Hora que informó el dispositivo. Se guarda aparte de la hora del servidor porque los relojes de los celulares pueden estar mal. |
| `es_dato_prueba BOOLEAN` | Marca datos de demostración para no mezclarlos con datos reales (§9). |
| Enums de PostgreSQL | Los estados y tipos son listas cerradas (`estado_lote`, `rol_usuario`…). Un valor fuera de la lista se rechaza. |
| Códigos de material en inglés | `PET`, `CARDBOARD`, `MIXED`, `CONTAMINATED`, `UNKNOWN`. El texto visible lo traduce i18next con la clave `materials.<codigo>` (§7). |
| Pesos en `NUMERIC(10,2)` | Números exactos, sin errores de redondeo de coma flotante. |

---

## 4. Las tablas, una por una

Las 18 tablas se agrupan en seis módulos.

### 4.1 Geografía y actores

**`zonas`** — Barrios o áreas de trabajo (por ahora, la zona piloto de Santa Cruz). Existe para que el sistema pueda replicarse en otros departamentos sin cambiar el modelo (§10).

**`usuarios`** — Toda persona que inicia sesión. Su campo `rol` es uno de: `generador`, `reciclador`, `centro_acopio`, `admin`. **No tiene domicilio**: del reciclador solo se guarda la zona donde trabaja (§9). El teléfono es privado y nunca se publica.

**`organizaciones`** — Los negocios generadores y los centros de acopio. El campo `tipo` dice cuál es. Un centro de acopio tiene que estar **verificado** por un administrador antes de publicar precios.

**`miembros_organizacion`** — Tabla puente que dice qué usuarios actúan en nombre de qué organización.

### 4.2 Catálogo

**`materiales`** — Lista cerrada de materiales del MVP. `es_comerciable` indica si tiene precio de compra (PET y cartón sí; mezclado, contaminado y desconocido no).

### 4.3 Lotes e IA

**`lotes`** — El corazón del modelo. Un lote es un conjunto de material que un negocio ofrece. Guarda el estado, el material **confirmado por la persona**, la cantidad declarada y una **ubicación aproximada** pública.

**`ubicaciones_lote`** — La ubicación **exacta** del lote. Está separada para poder protegerla (ver §7.1).

**`fotos_lote`** — Las fotos del lote. No guarda la imagen, solo la ruta en el almacenamiento de objetos (`storage_key`).

**`clasificaciones_ia`** — Cada vez que la IA analiza una foto o un texto, queda un registro con su propuesta (material, confianza, contaminación visible) y, aparte, la decisión humana (aceptada, corregida o descartada).

### 4.4 Operación y precios

**`reservas`** — Un reciclador aparta un lote por un tiempo limitado (`expira_en`).

**`recogidas`** — El reciclador confirma que retiró el material, con el peso si lo midió.

**`entregas`** — El reciclador lleva el material a un centro de acopio. El centro completa la recepción: peso recibido, aceptado, rechazado y motivo del rechazo.

**`precios_centro`** — Precio por kg que publica cada centro para cada material, con calidad requerida, cantidad mínima y fecha. Es un **histórico**: los precios no se sobrescriben.

### 4.5 Soporte y trazabilidad

**`incidencias`** — Reportes de problemas: el material no estaba, no coincidía, estaba contaminado o la foto mostraba información privada.

**`historial_estados_lote`** — Bitácora de cada cambio de estado de un lote: de qué estado a cuál, quién lo hizo y desde dónde (app, sincronización offline, sistema o admin).

**`operaciones_sync`** — Registro de las operaciones que llegaron desde la cola offline del celular, con la respuesta que se dio, para responder igual si llegan repetidas.

### 4.6 Evaluación de la IA

**`casos_prueba_ia`** — Las 20 a 30 fotos reales etiquetadas por una persona experta (§6).

**`resultados_prueba_ia`** — El resultado de cada caso con el método **con IA** y **sin IA**, incluyendo el tiempo de publicación, para comparar ambos métodos con los mismos datos.

---

## 5. Las relaciones y por qué existen

El modelo tiene **40 relaciones** (claves foráneas). Para cada una se indica:

- **Cardinalidad**: `N:1` (muchos a uno) o `1:1` (uno a uno).
- **Obligatoria**: si la columna admite `NULL` o no.
- **Al borrar el padre**: `RESTRINGIR` (no se permite borrar el padre si tiene hijos), `CASCADA` (se borran los hijos) o `NULL` (el hijo queda sin referencia). La lógica general se explica en la sección 6.
- **Por qué existe**: la razón de negocio, con su referencia al documento.

### 5.1 Geografía

| # | Relación | Card. | Obligatoria | Al borrar | Por qué existe |
|---|---|---|---|---|---|
| 1 | `usuarios.zona_id → zonas.id` | N:1 | No | Restringir | Indica la zona donde trabaja un reciclador para mostrarle lotes cercanos. Es opcional porque un admin o un centro no necesitan zona, y reemplaza deliberadamente al domicilio, que no se guarda (§9). |
| 2 | `organizaciones.zona_id → zonas.id` | N:1 | No | Restringir | Ubica negocios y centros en una zona para filtrar y para las estadísticas agregadas por zona (§9, §11). |
| 3 | `lotes.zona_id → zonas.id` | N:1 | No | Restringir | Permite buscar "lotes disponibles en mi zona" con un índice, sin cálculos geográficos (§5 paso 5). Es opcional porque un borrador puede no tener ubicación todavía. |

### 5.2 Actores

| # | Relación | Card. | Obligatoria | Al borrar | Por qué existe |
|---|---|---|---|---|---|
| 4 | `miembros_organizacion.organizacion_id → organizaciones.id` | N:1 | Sí | Cascada | Junto con la #5 forma una relación **muchos a muchos**: un negocio puede tener varios empleados que publican, y una persona podría pertenecer a más de una organización. La membresía no tiene sentido sin la organización, por eso se borra con ella. |
| 5 | `miembros_organizacion.usuario_id → usuarios.id` | N:1 | Sí | Cascada | La otra mitad del muchos a muchos. Separa "persona que inicia sesión" de "organización que publica", porque el documento (§4) distingue al actor *negocio* de quien opera la app. |
| 6 | `organizaciones.verificada_por → usuarios.id` | N:1 | No | Restringir | Registra **qué administrador** verificó la organización. Es responsabilidad del admin (§4) y debe quedar auditada, porque un centro verificado puede publicar precios que ven todos. |

### 5.3 Lotes

| # | Relación | Card. | Obligatoria | Al borrar | Por qué existe |
|---|---|---|---|---|---|
| 7 | `lotes.organizacion_id → organizaciones.id` | N:1 | Sí | Restringir | El lote pertenece al **negocio**, no a la persona: si el empleado cambia, el lote sigue siendo del negocio. Un trigger impide que una organización de tipo `centro_acopio` publique lotes. |
| 8 | `lotes.creado_por → usuarios.id` | N:1 | Sí | Restringir | Registra **quién** dentro del negocio confirmó la publicación. Es la prueba de la supervisión humana: "ninguna publicación se realiza sin confirmación del generador" (§9). |
| 9 | `lotes.material_codigo → materiales.codigo` | N:1 | No* | Restringir | El material **confirmado por la persona**. Apunta al catálogo para que solo existan materiales válidos y para traducirlos con i18next. *Puede ser `NULL` solo en estado `borrador`: una restricción exige el material para publicar. |
| 10 | `ubicaciones_lote.lote_id → lotes.id` | **1:1** | Sí | Cascada | Separa la ubicación exacta en otra tabla para darle permisos distintos (ver §7.1). Es 1:1 porque `lote_id` es a la vez clave primaria. Si se borra el lote, su ubicación no tiene sentido y se borra. |
| 11 | `fotos_lote.lote_id → lotes.id` | N:1 | Sí | Cascada | Un lote puede tener varias fotos ordenadas (`orden`). Las fotos solo existen como parte del lote. |

### 5.4 Clasificación con IA

| # | Relación | Card. | Obligatoria | Al borrar | Por qué existe |
|---|---|---|---|---|---|
| 12 | `clasificaciones_ia.lote_id → lotes.id` | N:1 | Sí | Cascada | Un lote puede clasificarse **varias veces** (foto borrosa, segunda foto, texto). Guardar todos los intentos permite medir cuántas veces se corrigió a la IA (§6 Métricas). |
| 13 | `clasificaciones_ia.foto_id → fotos_lote.id` | N:1 | No | NULL | Indica qué foto se analizó. Es opcional porque la entrada puede ser texto o audio (§6). Si se borra la foto (por ejemplo, por privacidad), la clasificación se conserva como evidencia histórica, pero sin foto. |
| 14 | `clasificaciones_ia.material_propuesto → materiales.codigo` | N:1 | No | Restringir | Lo que **dijo la IA**. Es opcional porque la IA puede fallar o no reconocer el material. |
| 15 | `clasificaciones_ia.material_confirmado → materiales.codigo` | N:1 | No | Restringir | Lo que **decidió la persona**. Tener dos columnas separadas (#14 y #15) es lo que hace posible medir la precisión de la IA y cumplir que "la clasificación de IA es una recomendación" (§9). |
| 16 | `clasificaciones_ia.decidido_por → usuarios.id` | N:1 | No | Restringir | Quién aceptó o corrigió la propuesta. Es `NULL` mientras la decisión está pendiente. |

### 5.5 Reservas

| # | Relación | Card. | Obligatoria | Al borrar | Por qué existe |
|---|---|---|---|---|---|
| 17 | `reservas.lote_id → lotes.id` | N:1 | Sí | Restringir | Un lote puede tener **varias reservas a lo largo del tiempo** (una expira, otro la toma), pero **solo una activa a la vez**: un índice único parcial lo garantiza (§13). Restringir el borrado protege el historial de operaciones. |
| 18 | `reservas.reciclador_id → usuarios.id` | N:1 | Sí | Restringir | Quién reservó. Es la llave que permite revelar la ubicación exacta **solo a esa persona** (§9). La función `reservar_lote()` comprueba que el usuario sea reciclador y esté activo. |

### 5.6 Recogidas

| # | Relación | Card. | Obligatoria | Al borrar | Por qué existe |
|---|---|---|---|---|---|
| 19 | `recogidas.reserva_id → reservas.id` | **1:1** | Sí | Restringir | Toda recogida nace de una reserva confirmada: así nadie registra el retiro de un lote que no reservó. Es 1:1 porque `reserva_id` es `UNIQUE`: una reserva termina en, como mucho, una recogida. |
| 20 | `recogidas.lote_id → lotes.id` | N:1 | Sí | Restringir | Redundante con la reserva, pero se guarda a propósito para consultar el impacto por lote sin unir tablas intermedias (ver §7.4). |
| 21 | `recogidas.reciclador_id → usuarios.id` | N:1 | Sí | Restringir | Quién retiró físicamente el material. También es redundante con la reserva, por la misma razón que la #20. |

### 5.7 Entregas y recepción

| # | Relación | Card. | Obligatoria | Al borrar | Por qué existe |
|---|---|---|---|---|---|
| 22 | `entregas.recogida_id → recogidas.id` | **1:1** | Sí | Restringir | Una entrega solo puede venir de una recogida registrada: cierra la cadena publicación → reserva → recogida → entrega. |
| 23 | `entregas.lote_id → lotes.id` | **1:1** | Sí | Restringir | Es `UNIQUE`: en el MVP **un lote se entrega completo a un solo centro**. Esto evita contar dos veces los kg aceptados del mismo lote en el dashboard (§11). |
| 24 | `entregas.centro_id → organizaciones.id` | N:1 | Sí | Restringir | El centro de acopio que recibió. Un trigger impide registrar una entrega a una organización que no sea `centro_acopio`. |
| 25 | `entregas.reciclador_id → usuarios.id` | N:1 | Sí | Restringir | Quién entregó. Permite al reciclador consultar sus entregas y al centro saber con quién trató. |
| 26 | `entregas.recibido_por → usuarios.id` | N:1 | No | Restringir | El empleado del centro que **pesó y confirmó**. Es `NULL` mientras el material está entregado pero aún no recibido. Es la evidencia de la verificación física (§9). |
| 27 | `entregas.precio_aplicado_id → precios_centro.id` | N:1 | No | Restringir | El precio **exacto** usado para calcular el valor referencial. Como los precios cambian, apuntar al registro histórico permite auditar el cálculo meses después (ver §7.3). |

### 5.8 Precios

| # | Relación | Card. | Obligatoria | Al borrar | Por qué existe |
|---|---|---|---|---|---|
| 28 | `precios_centro.centro_id → organizaciones.id` | N:1 | Sí | Restringir | Cada precio pertenece a un centro: el documento exige mostrar "centro de acopio que los publica" (§9). Un trigger exige que sea un centro **verificado**. |
| 29 | `precios_centro.material_codigo → materiales.codigo` | N:1 | Sí | Restringir | El precio es por material. Un índice único parcial permite **un solo precio vigente** por centro y material. |
| 30 | `precios_centro.publicado_por → usuarios.id` | N:1 | Sí | Restringir | Quién publicó el precio. Como los precios **no los genera la IA** (§6), siempre debe haber una persona responsable. |

### 5.9 Incidencias

| # | Relación | Card. | Obligatoria | Al borrar | Por qué existe |
|---|---|---|---|---|---|
| 31 | `incidencias.lote_id → lotes.id` | N:1 | Sí | Restringir | Toda incidencia trata sobre un lote concreto ("el material no estaba", "no coincidía", §5 paso 7). |
| 32 | `incidencias.reserva_id → reservas.id` | N:1 | No | Restringir | Si el problema surgió durante una reserva, la vincula. Es opcional porque una incidencia de privacidad puede reportarse sobre un lote publicado, sin reserva. |
| 33 | `incidencias.reportado_por → usuarios.id` | N:1 | Sí | Restringir | Quién reportó. Sirve para detectar abusos y para contactar a quien reportó. |
| 34 | `incidencias.resuelta_por → usuarios.id` | N:1 | No | Restringir | El admin que la resolvió. Revisar incidencias es una de sus funciones (§4). |

### 5.10 Trazabilidad y sincronización

| # | Relación | Card. | Obligatoria | Al borrar | Por qué existe |
|---|---|---|---|---|---|
| 35 | `historial_estados_lote.lote_id → lotes.id` | N:1 | Sí | Cascada | Cada lote tiene su bitácora de cambios. Solo se borra si se borra el lote, cosa que la base solo permite para lotes que nunca se operaron (ver §6). |
| 36 | `historial_estados_lote.cambiado_por → usuarios.id` | N:1 | No | Restringir | Quién causó el cambio. Es `NULL` cuando lo hizo el sistema, por ejemplo al expirar una reserva. |
| 37 | `operaciones_sync.usuario_id → usuarios.id` | N:1 | Sí | Restringir | Las operaciones offline son de un usuario. Permite revisar qué envió cada dispositivo si hay un conflicto de sincronización (§8). |

### 5.11 Evaluación de la IA

| # | Relación | Card. | Obligatoria | Al borrar | Por qué existe |
|---|---|---|---|---|---|
| 38 | `casos_prueba_ia.material_real → materiales.codigo` | N:1 | Sí | Restringir | La etiqueta correcta puesta por la persona experta. Es la "verdad" contra la que se mide todo (§6). |
| 39 | `resultados_prueba_ia.caso_id → casos_prueba_ia.id` | N:1 | Sí | Restringir | Cada caso se prueba con los dos métodos (con IA y sin IA) y con varios participantes: "se utilizarán los mismos casos de prueba para ambos métodos" (§6). |
| 40 | `resultados_prueba_ia.material_resultado → materiales.codigo` | N:1 | No | Restringir | Lo que respondió cada método. Compararlo con #38 da la precisión y las falsas aceptaciones. Es opcional porque un método puede no dar respuesta. |

---

## 6. Qué pasa al borrar: la política de borrado

La regla general es **restringir**, porque este sistema mide impacto y tiene que poder demostrar cada kilogramo. Borrar un usuario o un centro no puede hacer desaparecer las operaciones en las que participó.

Solo se usa **cascada** en información que es una *parte* de otra y no tiene sentido sola:

| Se borra en cascada con el lote | Motivo |
|---|---|
| `ubicaciones_lote` | Es un atributo del lote guardado aparte. |
| `fotos_lote` | Fotos del lote. |
| `clasificaciones_ia` | Análisis de esas fotos. |
| `historial_estados_lote` | Bitácora del lote. |
| `miembros_organizacion` (con la organización o el usuario) | Es solo un vínculo. |

**Consecuencia importante:** un lote solo se puede borrar si **nunca se operó**. En cuanto tiene una reserva, una recogida, una entrega o una incidencia, esas tablas restringen el borrado. En la práctica, solo los borradores y los lotes publicados que nadie tocó son borrables. Para retirar un lote ya operado se usa el estado `cancelado` o `cerrado`, no un borrado.

Los usuarios tampoco se borran: se **suspenden** (`usuarios.estado = 'suspendido'`).

La única relación con `SET NULL` es `clasificaciones_ia.foto_id`: si un admin borra una foto por privacidad, la clasificación queda como registro histórico sin la imagen.

---

## 7. Decisiones de diseño que no son obvias

### 7.1 ¿Por qué la ubicación exacta está en otra tabla?

El documento exige que el mapa muestre ubicaciones **aproximadas** y que la exacta se revele **solo al reciclador con reserva confirmada** (§9). Si las dos estuvieran en `lotes`, cualquier consulta descuidada (`SELECT * FROM lotes`) filtraría la dirección exacta.

Al separarla:

- `lotes` solo tiene `latitud_aprox` y `longitud_aprox` (4 decimales, unos 11 m de precisión, que el backend debe redondear o desplazar).
- `ubicaciones_lote` puede tener permisos distintos en la base de datos.
- La única vía prevista para leerla es la vista `v_ubicacion_para_reserva`, que solo devuelve filas con reserva confirmada.

### 7.2 ¿Por qué hay dos columnas de material en la clasificación?

`material_propuesto` (lo que dijo la IA) y `material_confirmado` (lo que decidió la persona) están separados porque el documento pide **medir** la IA, no confiar en ella:

- Si son iguales → la IA acertó (`decision = 'aceptada'`).
- Si son distintos → la persona corrigió (`decision = 'corregida'`); una restricción impide marcar "corregida" con el mismo material.

Además, `lotes.material_codigo` guarda el resultado final que se publica. La IA **nunca** escribe directamente en el lote.

### 7.3 ¿Por qué los precios son un histórico y la entrega apunta a uno concreto?

Si un centro paga hoy Bs 0,80 por kg de cartón y mañana cambia a Bs 0,90, las entregas de hoy deben seguir valiendo Bs 0,80. Por eso:

- Un precio nunca se modifica: se cierra (`vigente_hasta`) y se crea otro.
- `entregas.precio_aplicado_id` apunta al precio exacto usado.
- `entregas.valor_referencial_bob` guarda el valor ya calculado.

El valor se presenta siempre como **referencial**, no como pago garantizado (§6).

### 7.4 ¿Por qué `recogidas` y `entregas` repiten `lote_id` y `reciclador_id`?

Ese dato ya se podría deducir de la reserva. Se repite a propósito por dos razones:

1. **Consultas simples para el dashboard**: `v_impacto` une `lotes` con `recogidas` y `entregas` directamente, sin pasar por `reservas`.
2. **Unicidad**: `entregas.lote_id UNIQUE` garantiza en la propia base que un lote no se entregue dos veces, algo imposible de expresar si el lote solo se conociera a través de la cadena de reservas.

El riesgo de duplicar datos es que se contradigan; ver la sección 10.

### 7.5 ¿Por qué el estado "Reserva pendiente" no existe en la base de datos?

El §5 lista el estado *Reserva pendiente: solicitud esperando validación del servidor*. Ese estado solo existe **en el celular** (IndexedDB) mientras espera respuesta. En el servidor, la reserva se confirma o se rechaza dentro de una sola transacción, así que nunca hay un estado intermedio que guardar.

Esto cumple dos reglas del §8: *una reserva creada sin conexión no se considera confirmada* y *las reservas se validan en el servidor*.

### 7.6 ¿Por qué `organizaciones` está separada de `usuarios`?

Porque el documento habla de **negocios** y **centros**, no de personas. Un negocio puede tener varios empleados, y si uno se va, los lotes y precios siguen siendo del negocio. Además, la verificación es de la organización, no de la persona.

### 7.7 ¿Por qué los materiales se guardan como códigos y no como texto traducido?

Para cumplir el §7: *los datos de los materiales tendrán identificadores estandarizados para evitar duplicar registros*. La base solo conoce `CARDBOARD`; la interfaz muestra "Cartón" o "Cardboard" según el idioma. Agregar un idioma no cambia la base de datos.

---

## 8. Reglas que la base de datos hace cumplir

Estas reglas se cumplen **aunque el backend tenga un error**, porque las impone PostgreSQL:

| Regla | Mecanismo | Ref. |
|---|---|---|
| No se publica un lote sin material confirmado | `CHECK` en `lotes` | §9 |
| Solo un negocio publica lotes | Trigger `validar_tipo_organizacion` | §4 |
| Solo un centro verificado publica precios | Trigger `validar_tipo_organizacion` | §4, §9 |
| Las entregas solo van a centros de acopio | Trigger `validar_tipo_organizacion` | §4 |
| Máximo una reserva activa por lote | Índice único parcial `uq_reserva_activa_por_lote` | §13 |
| Máximo un precio vigente por centro y material | Índice único parcial `uq_precio_vigente` | §9 |
| Un lote se entrega una sola vez | `UNIQUE` en `entregas.lote_id` | §11 |
| Aceptado + rechazado = recibido | `CHECK` en `entregas` | §5 |
| Todo rechazo tiene motivo | `CHECK` en `entregas` | §9 |
| El estado de la entrega coincide con los pesos | `CHECK` (recibida = 0 kg rechazados, rechazada_total = 0 kg aceptados, etc.) | §5 |
| Un reintento offline no duplica registros | `UNIQUE` en cada `client_id` | §8 |
| Si se declara cantidad, se declara la unidad | `CHECK` en `lotes` | §6 |
| Si el peso fue medido, hay peso | `CHECK` en `recogidas` | §6 |
| Coordenadas válidas | `CHECK` de rango de latitud y longitud | — |

---

## 9. Funciones y vistas

### Funciones

| Función | Qué hace |
|---|---|
| `reservar_lote(client_id, lote_id, reciclador_id, duracion)` | Reserva de forma atómica: cambia el lote de `publicado` a `reservado` solo si sigue publicado. Si dos personas reservan a la vez, una recibe el error `LOTE_NO_DISPONIBLE`. Si llega dos veces con el mismo `client_id`, devuelve la reserva ya creada. Por defecto dura 2 horas. |
| `expirar_reservas()` | Pensada para ejecutarse cada minuto. Marca como `expirada` toda reserva vencida y devuelve el lote a `publicado`, dejando constancia en el historial. |
| `tocar_actualizado_en()` | Trigger que actualiza `actualizado_en` en cada cambio, necesario para la sincronización incremental. |
| `validar_tipo_organizacion()` | Trigger que comprueba el tipo de organización en lotes, precios y entregas. |

### Vistas

| Vista | Para qué sirve |
|---|---|
| `v_lotes_publicos` | Lo que ve el reciclador en el mapa o el listado. **No** incluye ubicación exacta ni datos personales. Muestra un valor estimado **solo si hay peso declarado** (§6). |
| `v_ubicacion_para_reserva` | La ubicación exacta, solo para reservas confirmadas. La API filtra por el usuario autenticado. |
| `v_precios_vigentes` | El tablero de precios con todos los campos que exige §9, solo de centros verificados. |
| `v_impacto` | El dashboard: lotes y kg publicados, recogidos, aceptados y rechazados, por zona y material, separando datos de prueba. |
| `v_metricas_ia` | Comparación con IA vs. sin IA: precisión, falsas aceptaciones, detección de contaminación, % corregidos y tiempo medio. |
| `v_precision_por_material` | Precisión desglosada por material. |

---

## 10. Limitaciones conocidas

Para que nadie las descubra por sorpresa:

1. **Datos repetidos sin validación cruzada.** `recogidas.lote_id` y `recogidas.reciclador_id` deberían coincidir con los de su reserva, y lo mismo pasa en `entregas`. Hoy lo debe garantizar el backend. Si se quiere que lo imponga la base, se puede añadir una clave foránea compuesta, por ejemplo `(reserva_id, lote_id, reciclador_id) → reservas(id, lote_id, reciclador_id)`.
2. **Las transiciones de estado del lote no se validan en la base.** Nada impide, a nivel SQL, pasar un lote de `borrador` directamente a `recibido`. Las transiciones válidas las controla el backend y quedan registradas en `historial_estados_lote`.
3. **Sin PostGIS.** Las búsquedas son por zona. Para "lotes a menos de 1 km" haría falta PostGIS; para el piloto con una sola zona no es necesario.
4. **La privacidad depende de los permisos.** La separación de `ubicaciones_lote` solo protege si la API usa las vistas y el usuario de la base no tiene acceso directo a esa tabla.
5. **Decisiones tomadas por falta de definición en el documento** (conviene que el equipo las confirme): estado `rechazada_total` en entregas, estado `cancelado` en lotes, una sola entrega por lote, reservas de 2 horas, valor estimado con el mejor precio vigente y moneda `BOB` por defecto.

---

## 11. Resumen para una IA: invariantes del modelo

> Esta sección está escrita para que un asistente de IA la use como contexto antes de generar código, consultas SQL o migraciones. Cada línea es una regla que **no debe romperse**.

**Motor y estructura**
- PostgreSQL 16, esquema `rebloom`, 18 tablas, 40 claves foráneas, 16 enums, 6 vistas, 4 funciones.
- Identificadores: UUID en tablas de la app; `serial`/`bigserial` en tablas internas; `materiales` usa `codigo TEXT` como clave primaria.

**Invariantes de datos**
1. Kg declarados (`lotes.peso_declarado_kg`), recogidos (`recogidas.peso_recogido_kg`) y aceptados (`entregas.peso_aceptado_kg`) son métricas distintas. **Nunca** sumar kg declarados como material recuperado. El indicador principal es la suma de `entregas.peso_aceptado_kg`.
2. La IA **nunca** escribe en `lotes.material_codigo`. Escribe en `clasificaciones_ia.material_propuesto`. El material del lote lo fija una persona.
3. Un lote con `estado <> 'borrador'` y `<> 'cancelado'` siempre tiene `material_codigo` no nulo.
4. Para reservar, usar **siempre** `reservar_lote()`. No insertar en `reservas` ni cambiar `lotes.estado` a `reservado` a mano.
5. Como mucho una fila de `reservas` con `estado = 'confirmada'` por lote.
6. Toda `recogida` tiene una reserva (1:1). Toda `entrega` tiene una recogida (1:1). Cada lote tiene como mucho una entrega.
7. En `entregas` con estado distinto de `entregada`: `peso_aceptado_kg + peso_rechazado_kg = peso_recibido_kg`, y si hay rechazo, hay `motivo_rechazo`.
8. Los precios no se actualizan con `UPDATE` del importe: se cierra el vigente (`vigente_hasta = now()`) y se inserta uno nuevo. Solo hay un precio con `vigente_hasta IS NULL` por (centro, material).
9. Los precios y valores económicos **nunca** los genera la IA.
10. Toda entidad creada offline lleva `client_id` generado en el dispositivo. Ante un reintento, devolver el registro existente, no crear otro.
11. El estado "reserva pendiente" es solo del cliente; no existe en el enum `estado_lote`.

**Invariantes de privacidad**
12. Para listados públicos usar `v_lotes_publicos`. No exponer `ubicaciones_lote`, `usuarios.telefono` ni `usuarios.email`.
13. La ubicación exacta solo se entrega por `v_ubicacion_para_reserva`, filtrando por `reciclador_id` = usuario autenticado.
14. No agregar columnas de domicilio a `usuarios`.

**Borrado**
15. No borrar usuarios: suspenderlos. No borrar lotes operados: usar los estados `cancelado` o `cerrado`. Las claves foráneas de operación son `RESTRICT` a propósito.

**Idioma**
16. La base guarda códigos (`PET`, `CARDBOARD`, `MIXED`, `CONTAMINATED`, `UNKNOWN`). Los textos visibles se traducen en el frontend con i18next (`materials.<codigo>`). No crear columnas por idioma.

**Datos de prueba**
17. Filtrar o separar siempre por `es_dato_prueba` al calcular indicadores que se presenten como impacto real.

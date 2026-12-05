# ReBloom — Problema y alcance

**Fecha:** 05-12-2026  
**Hackathon:** Hackathon Nacional 2026  
**Reto:** De la basura al recurso: gestionar mejor los residuos de Bolivia.  
**Estado:** Propuesta definida para el MVP.

---

## Índice

- [1. Nuestro caso en una línea](#1-nuestro-caso-en-una-línea)
- [2. Problema](#2-problema)
- [3. Nuestra solución](#3-nuestra-solución)
- [4. Actores](#4-actores)
- [5. Flujo operativo](#5-flujo-operativo)
- [6. Dónde utilizamos IA y dónde no](#6-dónde-utilizamos-ia-y-dónde-no)
- [7. Español e inglés](#7-español-e-inglés)
- [8. Funcionamiento offline](#8-funcionamiento-offline)
- [9. Uso responsable de datos e IA](#9-uso-responsable-de-datos-e-ia)
- [10. Alcance del MVP](#10-alcance-del-mvp)
- [11. Impacto y validación](#11-impacto-y-validación)
- [12. Viabilidad y sostenibilidad](#12-viabilidad-y-sostenibilidad)
- [13. Riesgos y mitigaciones](#13-riesgos-y-mitigaciones)
- [14. Demostración del prototipo](#14-demostración-del-prototipo)
- [15. Respuestas para el pitch](#15-respuestas-para-el-pitch)

---

## 1. Nuestro caso en una línea

> Ayudamos a **las personas recicladoras de base de Santa Cruz de la Sierra** a **identificar qué materiales reciclables recoger, dónde encontrarlos y qué centros de acopio ofrecen mejores condiciones de compra**, mediante publicaciones simplificadas de comercios, clasificación asistida por IA y consulta de oportunidades incluso con conectividad limitada.

Lo comprobamos mediante pruebas de clasificación de materiales, comparación del tiempo de publicación con y sin IA y kilogramos efectivamente recibidos y aceptados por centros de acopio participantes.

**Usuario principal:** persona recicladora de base.

**Usuario secundario:** negocio generador de materiales reciclables.

**Caso inicial:** recuperación de PET y cartón limpio y separado en una zona urbana de Santa Cruz de la Sierra.

---

## 2. Problema

### Contexto nacional

Cifras citadas por la organización del reto:

| Dato                                                                                                               | Fuente                                                                        |
| ------------------------------------------------------------------------------------------------------------------ | ----------------------------------------------------------------------------- |
| 300 de los 343 municipios depositan sus residuos en botaderos ilegales; solo 43 tienen relleno sanitario           | Correo del Sur, 26/07/2026 y eju.tv, 28/07/2026                               |
| Cerca del 48 % de los residuos corresponde a material seco, como plástico, papel, vidrio, textiles y metales       | Diagnóstico Nacional de la Gestión Integral de Residuos Sólidos (2025), MMAyA |
| El 1 de mayo de 2026 se detuvo la recolección de basura en Cochabamba debido al cierre del botadero de K'ara K'ara | Los Tiempos, 05/05/2026                                                       |

### Problema específico

En los barrios urbanos existen negocios y comercios que generan diariamente cartón, botellas PET y otros materiales reciclables.

Muchos terminan mezclados con los residuos convencionales porque:

- Los negocios no saben fácilmente dónde entregar los materiales.
- No tienen tiempo para trasladarlos personalmente.
- No conocen qué recicladores trabajan en su zona.
- No siempre encuentran un comprador cercano.
- Los materiales se acumulan hasta que terminan siendo retirados junto con la basura común.

Por otro lado, las personas recicladoras de base recorren las calles buscando materiales sin saber exactamente dónde hay cantidades disponibles.

Esto puede ocasionar:

- Recorridos improductivos.
- Pérdida de tiempo y recursos.
- Exposición a residuos mezclados o contaminados.
- Dificultad para conocer los precios ofrecidos por diferentes centros de acopio.

### Cuello de botella identificado

**La falta de información y conexión entre los generadores de materiales reciclables y las personas que pueden recuperarlos antes de que sean mezclados con los residuos convencionales.**

Nuestro objetivo es mejorar esa conexión y facilitar la recuperación de materiales en origen.

---

## 3. Nuestra solución

**ReBloom** es una plataforma web progresiva (PWA) que conecta negocios generadores de materiales reciclables con personas recicladoras de base y centros de acopio.

Utiliza inteligencia artificial para facilitar la identificación y clasificación preliminar de materiales mediante fotografías, mientras que un sistema de geolocalización permite encontrar oportunidades de recuperación cercanas.

Los generadores pueden publicar sus materiales sin necesidad de transportarlos.

Las personas recicladoras pueden consultar los lotes disponibles, reservarlos, recogerlos y conocer las condiciones de compra de diferentes centros de acopio.

### Propuesta de valor

- **Generadores:** liberar espacio y facilitar el retiro de sus materiales reciclables sin tener que trasladarlos.
- **Recicladores:** encontrar materiales disponibles cerca de su zona y comparar las condiciones de compra.
- **Centros de acopio:** recibir materiales recuperados y previamente identificados, registrar precios y confirmar cantidades aceptadas.

### Diferenciación

ReBloom no pretende ser otro directorio de puntos de reciclaje.

Su enfoque es conectar oportunidades de recuperación que todavía no han sido aprovechadas, facilitando la búsqueda de pequeños lotes disponibles en los barrios.

El valor del sistema está en combinar:

1. Publicación simplificada de materiales.
2. Identificación asistida por IA.
3. Ubicación aproximada de oportunidades.
4. Reservas y seguimiento de recolección.
5. Comparación de precios de centros de acopio.
6. Confirmación del material efectivamente recuperado.

---

## 4. Actores

El MVP contempla cuatro actores principales.

| Actor                           | Responsabilidades                             | Funcionalidades                                                                                  |
| ------------------------------- | --------------------------------------------- | ------------------------------------------------------------------------------------------------ |
| **Negocio generador**           | Ofrecer materiales reciclables disponibles    | Publicar mediante fotografía o texto, confirmar clasificación y consultar el estado de retiro    |
| **Persona recicladora de base** | Encontrar, reservar y recoger materiales      | Consultar lotes cercanos, filtrar por material, reservar, confirmar recogida y consultar precios |
| **Centro de acopio**            | Comprar y recibir materiales reciclables      | Publicar precios, requisitos de calidad y cantidades mínimas; confirmar peso y recepción         |
| **Administrador**               | Supervisar el funcionamiento de la plataforma | Administrar usuarios, verificar organizaciones, revisar incidencias y consultar indicadores      |

### Consideraciones sobre los actores

- El negocio no tiene que vender ni negociar el material dentro de la plataforma. Puede ofrecerlo gratuitamente para facilitar su retiro.
- La persona recicladora es quien recupera y posteriormente comercializa el material.
- El centro de acopio publica las condiciones reales de compra.
- El administrador no interviene en cada operación comercial.
- No se necesita una cuenta independiente para transportistas durante el MVP.

---

## 5. Flujo operativo

### Flujo general

**1. Publicación del material**

El negocio abre ReBloom y toma una fotografía de sus materiales reciclables. También puede describirlos mediante texto.

**2. Interpretación con IA**

La IA propone una clasificación preliminar:

- Tipo de material.
- Posible contaminación visible.
- Estado visual aparente.
- Recomendación de preparación.

El sistema no obtiene un peso exacto mediante fotografía.

**3. Confirmación del generador**

El negocio revisa la clasificación y confirma la publicación.

Puede indicar cantidades aproximadas mediante unidades como cajas, bolsas o sacos, o dejar el peso pendiente.

**4. Publicación geográfica**

El lote aparece en el mapa o listado de oportunidades disponibles, con ubicación aproximada, fotografía, material y cantidad declarada.

**5. Búsqueda por parte del reciclador**

La persona recicladora consulta los materiales disponibles y puede filtrar por tipo, ubicación y condiciones.

También puede consultar los precios y requisitos publicados por los centros de acopio.

**6. Reserva del lote**

La persona recicladora solicita reservar un lote.

El servidor confirma la reserva si el material sigue disponible. Se utiliza un tiempo de expiración para evitar reservas abandonadas.

**7. Recolección**

El reciclador recoge el material y confirma la operación.

Si existe algún problema, puede reportar que el material no estaba disponible o que su contenido no coincidía con la publicación.

**8. Recepción en el centro de acopio**

El material se pesa y verifica físicamente.

El centro de acopio registra el peso real recibido y la cantidad aceptada o rechazada.

**9. Actualización del impacto**

El sistema actualiza los indicadores con los kilogramos efectivamente recibidos y aceptados.

### Estados de un lote

| Estado                 | Descripción                                   |
| ---------------------- | --------------------------------------------- |
| Borrador               | Registro todavía no publicado                 |
| Publicado              | Material disponible para recuperación         |
| Reserva pendiente      | Solicitud esperando validación del servidor   |
| Reservado              | Reserva confirmada                            |
| Recogido               | El reciclador confirmó que retiró el material |
| Entregado              | Material presentado en el centro de acopio    |
| Recibido               | El centro confirmó el peso y la recepción     |
| Rechazado parcialmente | Parte del material no cumplió las condiciones |
| Cerrado                | Operación finalizada                          |

Los kilogramos publicados, recogidos y aceptados se contabilizan por separado.

---

## 6. Dónde utilizamos IA y dónde no

La IA debe mejorar la experiencia de publicación y clasificación. No debe controlar operaciones que pueden resolverse mediante reglas convencionales.

| Módulo                                            | IA           | Justificación                                                                 |
| ------------------------------------------------- | ------------ | ----------------------------------------------------------------------------- |
| Identificación de materiales mediante fotografías | Sí           | Permite identificar materiales sin exigir conocimientos técnicos al generador |
| Detección de contaminación visible                | Sí           | Ayuda a reconocer posibles mezclas y residuos no aprovechables                |
| Interpretación de descripciones                   | Sí           | Convierte texto o instrucciones en registros estructurados                    |
| Transcripción de audio                            | Sí, opcional | Facilita publicar sin escribir                                                |
| Cálculo de precios                                | No           | Se realiza mediante datos vigentes de los centros de acopio                   |
| Cálculo de valores estimados                      | No           | Se obtiene mediante fórmulas y cantidades declaradas o pesadas                |
| Geolocalización                                   | No           | Se utilizan coordenadas y servicios geográficos                               |
| Reservas y estados                                | No           | Se implementan mediante lógica del backend                                    |
| Sincronización offline                            | No           | Se implementa mediante almacenamiento local y reglas de sincronización        |

### Clasificación mediante IA

Para el MVP se trabajará inicialmente con:

- PET.
- Cartón.
- Material mezclado o contaminado.
- Material desconocido o no identificado.

La IA devuelve una clasificación preliminar con un nivel de confianza y posibles observaciones.

Cuando no reconoce correctamente el material, debe solicitar confirmación o clasificación manual.

### Peso y valor económico

No se estima un peso exacto a partir de una fotografía.

El generador puede declarar una cantidad aproximada o indicar cuántas cajas, bolsas o sacos tiene disponibles.

El peso real se confirma mediante una balanza durante la recolección o en el centro de acopio.

El sistema calcula el valor referencial utilizando:

**Valor estimado = cantidad declarada en kg × precio vigente por kg.**

Este cálculo solo se muestra cuando existe una cantidad declarada. Se identifica como estimación, no como pago garantizado.

### Comparación entre IA y alternativa sin IA

Se utilizarán los mismos casos de prueba para ambos métodos.

**Método con IA:**

- Fotografía o descripción.
- Clasificación automática.
- Detección preliminar de contaminación.
- Confirmación del usuario.

**Método sin IA:**

- Formulario convencional.
- Selección manual de material.
- Selección manual del estado.
- Publicación del lote.

### Métricas

- Precisión de clasificación por material.
- Porcentaje de falsas aceptaciones.
- Detección de materiales mezclados.
- Porcentaje de registros corregidos por los usuarios.
- Tiempo medio de publicación.
- Tiempo medio para completar cada caso.

Se utilizarán inicialmente entre 20 y 30 fotografías reales, clasificadas previamente por una persona con conocimiento de los materiales.

No se afirmará una mejora de la IA hasta obtener resultados medidos.

---

## 7. Español e inglés

ReBloom tendrá una interfaz bilingüe desde el MVP.

**Idiomas:**

- Español: idioma predeterminado.
- Inglés: idioma alternativo.

El usuario podrá cambiar el idioma desde la interfaz.

Se traducirán:

- Navegación.
- Formularios.
- Botones.
- Mensajes de error y confirmación.
- Estados de las operaciones.
- Asistente de IA.
- Comprobantes.
- Indicadores.

### Implementación técnica

Se utilizará `i18next` y `react-i18next`.

Los datos de los materiales tendrán identificadores estandarizados para evitar duplicar registros.

Ejemplo:

| Identificador | Español           | Inglés         |
| ------------- | ----------------- | -------------- |
| PET           | Botellas PET      | PET bottles    |
| CARDBOARD     | Cartón            | Cardboard      |
| MIXED         | Material mezclado | Mixed material |
| CONTAMINATED  | Contaminado       | Contaminated   |

El idioma seleccionado también se enviará al asistente de IA para que responda correctamente.

La internacionalización no requiere un segundo backend ni una segunda base de datos.

---

## 8. Funcionamiento offline

ReBloom será una PWA diseñada para ofrecer funciones esenciales cuando no exista conexión a internet.

El funcionamiento offline será limitado y transparente.

### Sin conexión: generador

- Puede abrir la aplicación si ya fue cargada anteriormente.
- Puede guardar publicaciones como borradores.
- Puede capturar fotografías y almacenarlas localmente.
- Puede completar manualmente la información.
- La clasificación mediante IA queda pendiente hasta recuperar internet.

### Sin conexión: reciclador

- Puede consultar los últimos lotes sincronizados.
- Puede consultar precios almacenados previamente.
- Puede visualizar la fecha de la última actualización.
- Puede consultar operaciones que ya tenía asignadas.
- Puede registrar una recogida previamente confirmada y dejarla pendiente de sincronización.

### Cuando vuelve la conexión

- Se sincronizan los borradores.
- Se envían las fotografías pendientes.
- Se actualizan los estados.
- Se validan las operaciones pendientes.
- Se actualizan precios y disponibilidad.

### Restricciones importantes

- Una reserva creada sin conexión no se considera confirmada.
- No se debe mostrar una operación pendiente como finalizada.
- Las reservas se validan en el servidor para evitar duplicidades.
- Las acciones pendientes deben utilizar identificadores únicos e idempotencia.
- La IA basada en API necesita conexión.
- Los precios offline siempre muestran su fecha de actualización.
- El mapa offline completo queda fuera del MVP. Se utilizará una lista local de oportunidades sincronizadas.

### Tecnologías propuestas

| Tecnología                           | Uso                                         |
| ------------------------------------ | ------------------------------------------- |
| PWA                                  | Aplicación web instalable                   |
| Service Worker                       | Almacenamiento de recursos de la aplicación |
| IndexedDB                            | Datos locales y operaciones pendientes      |
| Dexie.js                             | Administración de IndexedDB                 |
| Sincronización al recuperar conexión | Envío de operaciones pendientes             |

El funcionamiento offline no reemplaza al servidor: permite continuar determinadas tareas y sincronizarlas posteriormente.

---

## 9. Uso responsable de datos e IA

### Supervisión humana

- Ninguna publicación se realiza sin confirmación del generador.
- La clasificación de IA es una recomendación.
- La persona recicladora puede reportar diferencias entre lo publicado y lo recogido.
- El centro de acopio verifica físicamente el material y su peso.
- El sistema no garantiza la aceptación de un material únicamente por su fotografía.

### Manejo de errores

- Si la IA no reconoce un material, permite clasificación manual.
- Si la imagen está cerrada, es insuficiente o es ambigua, solicita otra fotografía.
- La contaminación visual se presenta como una advertencia preliminar.
- La cantidad estimada nunca se trata como peso confirmado.
- Los datos comerciales no se generan mediante IA.

### Privacidad y geolocalización

- No se publican nombres ni teléfonos personales de los generadores.
- El mapa muestra ubicaciones aproximadas.
- La ubicación exacta se revela únicamente al reciclador cuya reserva haya sido confirmada.
- No se almacena la ubicación del domicilio particular del reciclador.
- Las fotografías deben evitar mostrar personas, documentos, placas o información privada.
- Las estadísticas públicas son agregadas y anonimizadas.

### Transparencia

Los precios deben incluir:

- Centro de acopio que los publica.
- Material.
- Precio por kilogramo.
- Calidad requerida.
- Cantidad mínima de compra.
- Fecha de actualización.

Los datos de prueba deben diferenciarse claramente de los datos reales.

---

## 10. Alcance del MVP

El producto se diseñará para poder replicarse en diferentes departamentos de Bolivia, pero la demostración inicial se realizará en una zona urbana de Santa Cruz de la Sierra.

La zona piloto se seleccionará según la disponibilidad de negocios, recicladores y centros de acopio que acepten participar.

### Funcionalidades esenciales

| Funcionalidad                           | Prioridad |
| --------------------------------------- | --------- |
| Registro de los tres tipos de usuario   | Esencial  |
| Publicación con fotografía y texto      | Esencial  |
| Clasificación mediante IA               | Esencial  |
| Confirmación humana                     | Esencial  |
| Mapa y listado de oportunidades         | Esencial  |
| Reservas con validación del servidor    | Esencial  |
| Confirmación de recolección             | Esencial  |
| Tablero de precios de centros de acopio | Esencial  |
| Confirmación de peso y recepción        | Esencial  |
| Dashboard de impacto                    | Esencial  |
| Español e inglés                        | Esencial  |
| Consulta offline de datos guardados     | Esencial  |
| Borradores y sincronización             | Esencial  |

### Funcionalidades secundarias

Se desarrollarán únicamente si el flujo principal ya funciona:

- Publicación mediante audio.
- Transcripción de voz.
- Filtros adicionales.
- Notificaciones.
- Historial ampliado.

### Fuera del MVP

- Pagos electrónicos.
- Negociación comercial dentro de la plataforma.
- Optimización avanzada de rutas.
- Predicción de generación de residuos.
- Aplicación móvil nativa.
- Entrenamiento de un modelo propio de visión artificial.
- Modelo local de IA para uso completamente offline.
- Gestión de residuos orgánicos y especiales.
- Panel municipal avanzado.
- Despliegue simultáneo en varios departamentos.

---

## 11. Impacto y validación

El impacto se medirá utilizando operaciones verificables.

### Indicadores principales

| Indicador                   | Qué mide                                        |
| --------------------------- | ----------------------------------------------- |
| Lotes publicados            | Material ofrecido por los generadores           |
| Lotes reservados            | Oportunidades tomadas por recicladores          |
| Lotes recogidos             | Material retirado de su origen                  |
| Kg recogidos                | Peso declarado o pesado durante la recogida     |
| Kg aceptados                | Peso confirmado por los centros de acopio       |
| Kg rechazados               | Material que no cumple los requisitos           |
| Valor comercial referencial | Valor calculado según peso y precios publicados |

El indicador principal será:

**Kilogramos de material reciclable recibidos y aceptados por centros de acopio participantes.**

No se contabilizarán los kilogramos publicados como material recuperado.

Tampoco se afirmará que todo el material aceptado fue transformado en nuevos productos sin evidencia adicional de su aprovechamiento.

### Supuestos por validar

| Supuesto                                                                                            | Método de validación                   |
| --------------------------------------------------------------------------------------------------- | -------------------------------------- |
| Los negocios tienen materiales reciclables que ofrecerían gratuitamente si el retiro fuera sencillo | Entrevistas a negocios                 |
| Las personas recicladoras utilizan smartphones                                                      | Entrevistas o pruebas con recicladores |
| Las recicladoras consideran útil consultar oportunidades cercanas                                   | Prueba con usuarios                    |
| Los centros de acopio publicarán precios y requisitos                                               | Entrevista y cotización                |
| La IA facilita la clasificación                                                                     | Pruebas comparativas                   |
| El modo offline es útil                                                                             | Simulación de pérdida de conexión      |
| Las publicaciones permiten reducir recorridos improductivos                                         | Seguimiento de operaciones piloto      |

### Validación inicial

Antes de la presentación se buscará:

- Al menos dos centros de acopio que proporcionen precios reales.
- Al menos un negocio dispuesto a publicar material.
- Al menos una persona recicladora que pruebe el flujo.
- Entre 20 y 30 imágenes para evaluar la clasificación de IA.
- Una operación de recolección y recepción verificable, si las condiciones del evento lo permiten.

Si no conseguimos completar una operación real, se presentará como demostración controlada y no como impacto ya conseguido.

---

## 12. Viabilidad y sostenibilidad

### Infraestructura

Se propone utilizar una arquitectura sencilla:

- Aplicación web React + Vite.
- Backend centralizado.
- PostgreSQL.
- Almacenamiento de fotografías.
- API multimodal para clasificación.
- Servicio de mapas OpenStreetMap mediante un proveedor compatible con sus políticas de uso.

La aplicación se organizará como un sistema modular, evitando microservicios innecesarios para el MVP.

### Costos

Los principales costos previstos son:

- Consumo de API de inteligencia artificial.
- Almacenamiento de fotografías.
- Hosting de backend y base de datos.
- Servicios de mapas, si superan los límites gratuitos.
- Mantenimiento y soporte.

Durante el piloto se priorizarán servicios gratuitos o de bajo costo, respetando sus límites de uso.

### Modelo de sostenibilidad

Posibles fuentes de ingresos posteriores:

1. Suscripciones para comercios que requieran gestión recurrente de materiales y reportes.
2. Servicios de conexión y consolidación comercial para centros de acopio.
3. Alianzas con empresas y organizaciones que financien iniciativas de recuperación.
4. Herramientas de analítica agregada para organizaciones e instituciones.

Estas fuentes son hipótesis de negocio y necesitan validación.

No se condicionará el acceso básico de los recicladores a una suscripción de pago durante el piloto.

---

## 13. Riesgos y mitigaciones

| Riesgo                                           | Mitigación                                                            |
| ------------------------------------------------ | --------------------------------------------------------------------- |
| La IA clasifica incorrectamente                  | Confirmación humana y clasificación manual                            |
| La fotografía no permite determinar el peso      | Cantidad declarada y pesaje físico                                    |
| Los negocios no quieren utilizar aplicaciones    | Publicación simplificada y posibilidad de ayuda por el reciclador     |
| Los recicladores no encuentran suficientes lotes | Piloto en una zona reducida y con generadores previamente contactados |
| Los precios están desactualizados                | Mostrar fecha de actualización y vigencia                             |
| Dos recicladores reservan el mismo lote          | Validación atómica de la reserva en el servidor                       |
| Se pierde la conexión                            | Datos locales y sincronización posterior                              |
| Una reserva offline entra en conflicto           | Marcarla como pendiente hasta su validación en servidor               |
| Se publica información privada                   | Ubicación aproximada y acceso controlado                              |
| El material está contaminado                     | Inspección física al recoger                                          |
| No existe una acopiadora interesada              | Validar compradores antes de presentar el modelo de operación         |

---

## 14. Demostración del prototipo

### Escenario

Un comercio tiene cajas de cartón disponibles y desea que alguien las retire.

**Paso 1. Publicación**

El negocio abre ReBloom, fotografía el cartón y añade una descripción.

**Paso 2. Clasificación**

La IA devuelve:

- Material: cartón.
- Estado visual: aparentemente limpio.
- Contaminación: no se observa contaminación evidente.
- Cantidad: pendiente de confirmar.
- Confianza: valor devuelto por el modelo, si está disponible.

**Paso 3. Confirmación**

El negocio revisa la ficha y publica el lote.

**Paso 4. Búsqueda**

La persona recicladora consulta los materiales disponibles en su zona.

**Paso 5. Reserva**

Reserva el lote y recibe la confirmación del servidor.

**Paso 6. Recolección**

Retira el material y registra la operación.

**Paso 7. Recepción**

El centro de acopio confirma el peso real y la cantidad aceptada.

**Paso 8. Dashboard**

Se actualizan los kilogramos efectivamente recuperados.

### Demostración de idiomas y offline

Durante la demo también se mostrará:

- Cambio de idioma entre español e inglés.
- Consulta de precios previamente sincronizados.
- Pérdida de conexión.
- Registro de una acción pendiente.
- Recuperación de la conexión.
- Sincronización y confirmación del servidor.

---

## Decisión final de alcance

ReBloom no pretende reemplazar los sistemas municipales de recolección ni solucionar toda la gestión de residuos de Bolivia.

Su primera versión busca resolver una parte concreta del problema: **facilitar que los materiales reciclables de los negocios sean encontrados y recuperados por personas recicladoras antes de mezclarse con los residuos convencionales.**

La plataforma se probará en una zona piloto de Santa Cruz de la Sierra, con PET y cartón como materiales iniciales.

La solución se construirá para poder replicarse en otros barrios y municipios, manteniendo una interfaz en español e inglés y capacidades esenciales de funcionamiento offline.

**Prioridad del equipo: completar una operación funcional desde la publicación de un lote hasta su recepción y pesaje en un centro de acopio, con evidencia de IA y sincronización.**

Es preferible demostrar ese flujo correctamente antes que presentar muchos módulos incompletos.

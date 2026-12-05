# Reglas de la hackaton

Fecha de redacción: 05-12-2026

Resumen de las reglas de la **Hackathon Nacional 2026**, tomado del texto oficial de la organización. Lo marcado como **por confirmar** no figura en ese texto y hay que preguntarlo a la organización antes del evento.

## Índice

- [Verificación de código y trabajo](#verificación-de-código-y-trabajo)
- [Formato del pitch](#formato-del-pitch)
- [Proceso de evaluación](#proceso-de-evaluación)
- [Desempate](#desempate)
- [Por confirmar con la organización](#por-confirmar-con-la-organización)

## Cronograma oficial

Fuente: cronograma resumido de American Spaces Bolivia, **National Tech Hackathon 2026**. Final nacional con cuatro sedes: Santa Cruz, Cochabamba, Tarija y Sucre.

| Hora                       | Actividad                                     |
| -------------------------- | --------------------------------------------- |
| **Sábado 5 de diciembre**  |                                               |
| 08:30 - 09:00              | Acreditación y bienvenida                     |
| 09:00 - 09:30              | Ceremonia de apertura e instrucciones         |
| 09:30 - 12:30              | Desarrollo de la mañana                       |
| 12:30 - 13:30              | Almuerzo                                      |
| 13:30 - 15:00              | Construcción y desarrollo                     |
| 15:00 - 17:00              | Ronda de mentorías especializadas             |
| 17:00 - 19:00              | Avance de construcción y prototipado          |
| 19:00 - 20:00              | Cena                                          |
| 20:00 - 21:00              | Actividad de observación del cielo            |
| 21:30 - 00:00+             | Bloque nocturno (trabajo continuo o descanso) |
| **Domingo 6 de diciembre** |                                               |
| 07:30 - 08:45              | Pulido final y respaldos                      |
| **08:45 - 09:00**          | **Code freeze y entrega de proyectos**        |
| 09:00 - 10:00              | Demo Day: ronda de pitches                    |
| 10:00 - 10:30              | Deliberación del jurado y coffee break        |
| 10:30 - 11:00              | Premiación y clausura                         |

Lo que se deduce:

- **El code freeze es a las 08:45 del domingo**, 15 minutos antes del primer pitch, lo que coincide con la regla del texto oficial. Los commits posteriores no cuentan.
- La entrega de proyectos es entre 08:45 y 09:00. Falta confirmar qué se entrega y dónde.
- Desarrollo programado: unas 12 horas (3 + 5,5 + 2,5 + 1,25 entre el sábado 09:30 y el domingo 08:45, sin comidas, observación del cielo ni descanso). Es probable que la regla de "12 horas" se refiera a esto; el historial de commits debe cubrir todos esos bloques, incluido el nocturno si se trabaja.
- Las mentorías (15:00 - 17:00) son el momento para validar el caso con alguien del sector.
- La ventana de pitches es de una hora, con 6 minutos por equipo (3 + 1 + 2).

## Verificación de código y trabajo

Existen para garantizar la equidad y comprobar que el desarrollo ocurre durante las horas oficiales.

| Regla                           | Qué exige                                                                                                                                                                  | Cómo lo cumplimos                                                                                                       |
| ------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------- |
| Declaración transparente de IA  | Declarar qué herramientas de IA generativa se usaron para programar (por ejemplo Claude, Codex, Cursor, v0, Bolt, Copilot) y qué componentes y decisiones diseñó el equipo | Sección en el `README.md` (ver `AGENTS.md`, "Reglas de la hackaton")                                                    |
| Repositorio oficial e historial | No se aceptan repositorios con un único commit masivo ni código compilado previamente. El historial debe ser **continuo durante las 12 horas**                             | Cada integrante hace sus commits a mano, pequeños y frecuentes (ver [Trabajo en equipo](../guias/trabajo-en-equipo.md)) |
| Librerías y plantillas          | Se permiten librerías, frameworks y plantillas open source estándar                                                                                                        | Declarar en el `README.md` lo que se use                                                                                |
| Code freeze                     | Todo desarrollo se detiene **15 minutos antes de los pitches**. Los commits posteriores no cuentan                                                                         | Último commit de cada integrante y versión final en `master` antes de esa hora                                          |

## Formato del pitch

| Parte                | Duración | Quién                                                                |
| -------------------- | -------- | -------------------------------------------------------------------- |
| Pitch                | 3 min    | Por repartir                                                         |
| Demostración en vivo | 1 min    | Por repartir                                                         |
| Preguntas del jurado | 2 min    | Abiertas a **cualquier integrante**: todos deben saber explicar todo |

Total: 6 minutos. La demo dura un solo minuto, así que el flujo completo debe ser corto, ensayado y con datos de demo listos.

Además de la rúbrica, el pitch debe responder tres preguntas del reto: ¿para quién?, ¿qué decisión mejora?, ¿cómo se sabe que funciona? Ver [Reto nacional](reto-nacional.md).

## Proceso de evaluación

- **Jurado por sede:** perfiles técnicos (desarrolladores y arquitectos de software) y expertos sectoriales de la región.
- **Calibración previa:** antes de evaluar, los jurados dedican 10 minutos a alinear la escala. Puntúan por su cuenta un mismo demo breve preparado por la organización, comparan y discuten solo los criterios con diferencias grandes.
- **Rúbrica:** 100 puntos más hasta 5 de bonus. Ver [Rúbrica](rubrica.md).

## Desempate

Si dos o más equipos empatan en el puntaje final, se usan los puntajes ya otorgados (el jurado no vuelve a evaluar), en este orden:

1. Mayor puntaje en **B, IA** (el texto lo llama "Evidencia de funcionamiento"; no aclara si es el total de B o solo su sub-criterio de evidencia, ver [Rúbrica](rubrica.md#inconsistencias-del-texto-oficial)).
2. Mayor puntaje en **A, Demo funcional de flujo completo**.
3. Voto individual y sin deliberar de cada jurado del panel. Gana el equipo con más votos. Si hay dos jurados o queda igualado, decide el voto del jurado técnico de mayor experiencia designado por la organización antes del evento.

No se desempata por sorteo ni por la calidad de la presentación.

**Consecuencia para el equipo:** la evidencia de IA y la demo de flujo completo no son solo puntos: deciden los empates.

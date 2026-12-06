# Rúbrica de evaluación

Fecha de redacción: 05-12-2026

Rúbrica oficial de la **Hackathon Nacional 2026**: 100 puntos más 5 de bonus. La evaluación se centra en ingeniería real, comprensión técnica, impacto fundamentado e integración de IA.

## Índice

- [Resumen](#resumen)
- [Detalle por criterio](#detalle-por-criterio)
- [Bonus](#bonus)
- [Dónde lo cubrimos](#dónde-lo-cubrimos)
- [Inconsistencias del texto oficial](#inconsistencias-del-texto-oficial)

## Resumen

| Criterio                                       | Pts     | Qué se evalúa                                                                                          |
| ---------------------------------------------- | ------- | ------------------------------------------------------------------------------------------------------ |
| A. Prototipo funcional e ingeniería            | 25      | Demo en vivo de flujo completo (no maqueta), calidad del código, arquitectura y estado del repositorio |
| B. IA: pertinencia, implementación y evidencia | 25      | Comparación con alternativa sin IA, implementación técnica, evaluación con métricas o casos de prueba  |
| C. Problema, impacto y validación              | 20      | Comprensión del reto, alineación con el reto nacional, impacto con supuestos explícitos                |
| D. Demo en vivo y defensa técnica              | 10      | Fluidez de la demostración y ronda de preguntas                                                        |
| E. Uso responsable de datos e IA               | 10      | Privacidad, sesgos, manejo de errores del modelo y supervisión humana                                  |
| F. Viabilidad y sostenibilidad                 | 10      | Escalabilidad técnica, costos, usuarios y mantenimiento                                                |
| **Total base**                                 | **100** |                                                                                                        |
| Bonus                                          | +5      | Offline o baja conectividad, inglés o técnica avanzada con mejora medida                               |

## Detalle por criterio

### A. Prototipo funcional e ingeniería (25)

| Sub-criterio                           | Pts | Detalle                                                                                                               |
| -------------------------------------- | --- | --------------------------------------------------------------------------------------------------------------------- |
| Demo en vivo de flujo completo         | 15  | Ejecución en vivo (web, móvil, backend) procesando **datos reales** y completando un flujo de usuario de inicio a fin |
| Arquitectura y calidad del repositorio | 10  | Organización del código, buenas prácticas, modularidad e historial de commits consistente durante el evento           |

### B. IA: pertinencia, implementación y evidencia (25)

| Sub-criterio                       | Pts | Detalle                                                                                                                                             |
| ---------------------------------- | --- | --------------------------------------------------------------------------------------------------------------------------------------------------- |
| Comparación con alternativa sin IA | 8   | Comparar con un enfoque tradicional usando **los mismos casos de prueba**, e indicar qué módulos usan IA y cuáles no, con la razón de cada decisión |
| Implementación técnica de IA       | 12  | Integración efectiva de modelos (APIs, modelos locales, RAG, agentes, etc.) dentro del flujo de la solución                                         |
| Evaluación y evidencia             | 5   | Casos de prueba o métricas que demuestren que la IA funciona correctamente                                                                          |

### C. Problema, impacto y validación (20)

El texto oficial lo desglosa de dos maneras distintas; ver [Inconsistencias](#inconsistencias-del-texto-oficial).

| Sub-criterio                     | Pts (tabla) | Pts (detalle)             | Detalle                                                                                                     |
| -------------------------------- | ----------- | ------------------------- | ----------------------------------------------------------------------------------------------------------- |
| Comprensión del reto             | 5           | 10 (junto con alineación) | Definición precisa del problema y su contexto específico                                                    |
| Alineación con el reto nacional  | 5           |                           |                                                                                                             |
| Impacto con supuestos explícitos | 10          | 10                        | Beneficio realista (tiempo o costo ahorrado, usuarios beneficiados) con supuestos explícitos y comprobables |

### D. Demo en vivo y defensa técnica (10)

| Sub-criterio                | Pts | Detalle                                                          |
| --------------------------- | --- | ---------------------------------------------------------------- |
| Pitch y demostración fluida | 5   | Presentación clara, enfocada en la solución técnica desarrollada |
| Preguntas del jurado        | 5   | 2 minutos, abiertos a cualquier integrante                       |

### E. Uso responsable de datos e IA (10)

Se evalúa con una lista de verificación ética:

- **Datos:** fuentes transparentes y autorizadas.
- **Privacidad:** protección y anonimización de datos sensibles.
- **Sesgos y alucinaciones:** mitigación de errores o respuestas imprecisas del modelo.
- **Supervisión humana:** una persona en el bucle (human-in-the-loop) valida las decisiones críticas de la IA.

### F. Viabilidad y sostenibilidad (10)

| Sub-criterio             | Pts | Detalle                                                                                       |
| ------------------------ | --- | --------------------------------------------------------------------------------------------- |
| Escalabilidad y costos   | 5   | Estimación razonable de infraestructura, consumo de tokens y APIs, y modelo de sostenibilidad |
| Adopción y mantenimiento | 5   | Quién usará la herramienta y cómo se mantendrá funcionando después del evento                 |

## Bonus

Hasta **+5 puntos** si la solución incluye:

- Funcionamiento offline o con baja conectividad (Edge AI o modelos locales).
- Soporte e integración en idioma inglés.
- Una técnica avanzada de IA (fine-tuning o RAG avanzado) con **mejora medida**.

## Dónde lo cubrimos

Los documentos marcados _(por crear)_ están previstos en [Visión general](../arquitectura/vision-general.md) y se escriben cuando se elija el caso.

| Criterio                           | Documento                                                                                                          | Skill                             |
| ---------------------------------- | ------------------------------------------------------------------------------------------------------------------ | --------------------------------- |
| A. Flujo completo con datos reales | `docs/demo/demostracion.md` _(por crear)_                                                                          | `crear-feature`, `crear-endpoint` |
| A. Arquitectura y repositorio      | [Visión general](../arquitectura/vision-general.md), historial de commits                                          | `revisar-entrega`                 |
| B. Con IA vs sin IA, evidencia     | `docs/ia/evidencia.md` _(por crear)_                                                                               | `evidencia-ia`                    |
| B. Implementación de IA            | [IA en el producto](../guias/ia-en-el-producto.md)                                                                 | `ia-producto`                     |
| C. Problema, alcance e impacto     | [Reto nacional](reto-nacional.md), `docs/producto/problema-y-alcance.md` y `impacto-y-viabilidad.md` _(por crear)_ |                                   |
| D. Pitch y defensa                 | [Reglas](reglas.md) (formato 3+1+2)                                                                                | `simulacro-jurado`                |
| E. Uso responsable                 | `docs/ia/uso-responsable.md` _(por crear)_                                                                         | `ia-producto`                     |
| F. Viabilidad                      | `docs/producto/impacto-y-viabilidad.md` _(por crear)_                                                              |                                   |
| Bonus: sin conexión                | [Sin conexión](../guias/sin-conexion.md)                                                                           | `sin-conexion`                    |
| Bonus: inglés                      | [Idiomas](../guias/idiomas.md)                                                                                     | `idiomas`                         |
| Bonus: técnica avanzada medida     | `docs/ia/evidencia.md` _(por crear)_                                                                               | `evidencia-ia`                    |

## Inconsistencias del texto oficial

Se documentan tal cual, sin resolverlas por nuestra cuenta. Preguntar a la organización.

1. **Título duplicado:** el texto abre con "Regional 2026" y "Nacional 2026". Tomamos la Nacional como vigente.
2. **Criterio C:** la tabla lo desglosa en comprensión (5), alineación (5) e impacto (10); el detalle, en comprensión y alineación con la sede (10) e impacto (10). El total es 20 en ambos, pero el reparto interno difiere. El detalle habla de "la sede" y "el sector regional", lo que puede tener sentido porque la final reúne cuatro sedes (Santa Cruz, Cochabamba, Tarija y Sucre); en ese caso conviene que el caso elegido se ancle a una ciudad concreta.
3. **Criterio D:** se describe como "pitch y demostración" (5) más "preguntas" (5), pero el tiempo es 3 min de pitch, 1 min de demo y 2 min de preguntas. Un solo minuto para demostrar un flujo completo es muy ajustado.
4. **Ventana de commits:** la regla pide historial continuo "durante las 12 horas", pero entre la apertura (09:30) y el code freeze (08:45 del domingo) pasan unas 23 horas. Las horas de desarrollo programadas suman cerca de 12; ver [Reglas](reglas.md#cronograma-oficial).
5. **Desempate:** llama "Evidencia de funcionamiento" al criterio B, aunque el criterio se titula "IA: pertinencia, implementación y evidencia". Puede referirse al total de B (25) o al sub-criterio "Evaluación y evidencia" (5). Sin aclaración, hay que maximizar las dos cosas.

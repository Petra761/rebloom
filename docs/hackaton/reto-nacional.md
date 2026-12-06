# Reto nacional: de la basura al recurso

Fecha de redacción: 05-12-2026

Reto de la **Hackathon Nacional 2026**: gestionar mejor los residuos de Bolivia. ReBloom es el nombre clave de nuestro proyecto; el caso concreto todavía no está elegido.

## Índice

- [Pregunta del reto](#pregunta-del-reto)
- [Contexto](#contexto)
- [Dónde puede doler](#dónde-puede-doler)
- [Quién lo sufre](#quién-lo-sufre)
- [Cómo elegir el enfoque](#cómo-elegir-el-enfoque)
- [Qué debe mostrar el prototipo](#qué-debe-mostrar-el-prototipo)
- [Fuera de alcance](#fuera-de-alcance)
- [Reglas de datos](#reglas-de-datos)
- [Nuestro caso](#nuestro-caso)

## Pregunta del reto

¿Cómo logramos que menos residuos terminen en botaderos y que se aproveche más de lo que hoy se tira, con las condiciones que tienen hoy las ciudades, los barrios y los municipios de Bolivia?

Un residuo que se aprovecha es un residuo que no llega al botadero; el reto es encontrar dónde y cómo.

## Contexto

Cifras y hechos citados por la organización. No los ampliamos ni agregamos otros sin fuente.

| Dato                                                                                                                                                                                                                 | Fuente                                                                                                                                   |
| -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------- |
| 300 de los 343 municipios depositan sus residuos en botaderos ilegales; solo 43 tienen relleno sanitario                                                                                                             | Correo del Sur, 26/07/2026, y eju.tv, 28/07/2026                                                                                         |
| Cerca del 52 % de los residuos es orgánico y el 48 % es material seco (plásticos, papel, vidrio, textiles, metales)                                                                                                  | Diagnóstico Nacional de la Gestión Integral de Residuos Sólidos (2025), Ministerio de Medio Ambiente y Agua, citado por las mismas notas |
| El 1 de mayo de 2026 se detuvo la recolección en la ciudad de Cochabamba por el cierre del botadero de K'ara K'ara; al 4 de mayo algunos barrios llevaban unos cuatro días sin recojo y los contenedores desbordaban | Los Tiempos, 05/05/2026                                                                                                                  |

Enlaces:

- Correo del Sur: <https://correodelsur.com/ecos/20260726/300-municipios-arrojan-sus-residuos-en-botaderos-ilegales.html>
- Los Tiempos: <https://www.lostiempos.com/actualidad/seguridad/20260505/basura-se-acumula-casas-vias-pese-plan-usar-cotapachi>

Para toneladas por municipio, la organización remite al Diagnóstico Nacional y al Inventario Nacional de Botaderos del Ministerio de Medio Ambiente y Agua.

## Dónde puede doler

Situaciones donde se pierde material, tiempo o salud. No es una lista cerrada ni trae soluciones: hay que verificarlas con datos o con alguien que conozca el sector, o encontrar otra.

- Residuos orgánicos, más de la mitad del total, que se mezclan con lo seco y se pierden como recurso.
- Material reciclable que se tira porque nadie sabe dónde entregarlo ni cuánto vale.
- Rutas de recolección que no cubren todo el barrio o que fallan cuando cambia el lugar de depósito.
- Vecinos que no saben cuándo pasa el camión ni cómo separar sus residuos.
- Botaderos que crecen sin que nadie los ubique ni los mida con precisión.
- Personas que viven de recoger y vender material, con poca información sobre precios y compradores.
- Residuos especiales (pilas, aparatos electrónicos, aceite usado) sin un lugar claro de entrega.

## Quién lo sufre

- **Vecinos y familias:** conviven con la basura acumulada y no saben cómo separarla.
- **Recolectores y recicladores**, formales o informales: dependen de vender el material.
- **Municipios y empresas de aseo:** deben recoger y depositar con recursos limitados.
- **Mercados, restaurantes y comercios:** generan grandes volúmenes y no siempre saben qué hacer con ellos.

## Cómo elegir el enfoque

No hay que resolver todo el reto. Se elige **un solo problema concreto**: un usuario, un caso (un tipo de residuo, un barrio, una ciudad, un material) y una decisión que se quiere mejorar. Un prototipo que resuelve una cosa y la prueba con datos reales vale más que una plataforma que promete cubrirlo todo.

Antes de empezar se escribe en una línea:

> Ayudamos a **[quién]** a **[decidir qué]** en **[este caso]**, y lo comprobamos con **[este dato o prueba]**.

## Qué debe mostrar el prototipo

Además de la [rúbrica](rubrica.md), el pitch responde tres preguntas:

1. **¿Para quién?** Un usuario concreto y un caso concreto.
2. **¿Qué decisión mejora?** Qué hace distinto esa persona gracias al prototipo.
3. **¿Cómo se sabe que funciona?** Un número, una prueba con datos reales o un caso real, y qué tan seguro está el resultado.

## Fuera de alcance

- El cumplimiento de la ley sobre botaderos, los plazos y las responsabilidades de autoridades o municipios concretos.
- Tarifas, impuestos y cobros por el servicio de aseo.
- Conflictos por botaderos o rellenos específicos, y sanciones o fiscalización.
- Hardware que no se pueda construir y mostrar funcionando durante la hackaton. Un sensor simple sí entra.

## Reglas de datos

- Usar datos públicos o de fuentes autorizadas.
- No recoger datos personales de vecinos sin anonimizarlos.
- Esto alimenta el criterio E de la rúbrica (uso responsable de datos e IA).

## Nuestro caso

Propuesta elegida, con la ciudad y los precios reales pendientes. Detalle en [Problema y alcance](../producto/problema-y-alcance.md).

> Ayudamos a **recicladores independientes de [ciudad de la sede]** a **decidir a qué centro de acopio vender un lote de cartón, PET o latas** para obtener el mejor ingreso neto, y lo comprobamos con **el acierto de la IA al clasificar material y calidad frente a etiquetas humanas en un set de fotos reales, comparado con la autodeclaración del usuario (sin IA), y con la diferencia entre lo estimado y lo confirmado por el centro**.

Criterios para elegirlo, derivados de la rúbrica:

- Tiene un uso real de IA que se pueda comparar con una alternativa sin IA usando los mismos casos de prueba (B).
- Se puede demostrar un flujo completo en 1 minuto con datos reales (A, D).
- Tiene un dato público o un caso real con el que medir el resultado (B, C).
- Queda dentro del alcance permitido y sin datos personales sin anonimizar (E).

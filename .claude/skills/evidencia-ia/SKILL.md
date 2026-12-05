---
name: evidencia-ia
description: Úsala para comparar la solución con IA y sin IA, preparar casos de prueba, calcular métricas o actualizar docs/ia/evidencia.md.
---

# Evidencia de la IA

La rúbrica pide comparación sin IA (8 pts), implementación (12 pts) y evaluación con casos o métricas (5 pts).

## Reglas

- **No inventes ni estimes resultados.** Solo se anota lo que se ejecutó o midió. Lo pendiente se marca `sin medir`.
- Con y sin IA usan **los mismos casos** y la misma forma de puntuar.
- No cambies un caso ni su respuesta esperada para que un enfoque salga mejor.
- Si los casos se usaron para ajustar el prompt, dilo. Reserva algunos que no se usen para ajustar.
- Propón los casos y espera aprobación; una persona valida las respuestas esperadas.
- No uses datos personales reales sin permiso y sin anonimizar.
- Los tiempos que dependen de una persona los mide el equipo. Pide el dato.

## Qué preparar

1. Casos normales y difíciles: datos faltantes, ambiguos, contradictorios o fuera de alcance.
2. Una alternativa sin IA razonable, no una hecha para perder.
3. Métricas definidas antes de ejecutar: exactitud por campo, casos completos correctos, tiempo y costo.
4. Tabla de módulos: cuáles usan IA, cuáles no y por qué.

## Registro en `docs/ia/evidencia.md`

Fecha, commit, modelo, número de casos, comando usado, tabla con y sin IA, y los fallos observados. Si la IA no gana en algo, se anota igual.

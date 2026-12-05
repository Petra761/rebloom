---
name: simulacro-jurado
description: Úsala para ensayar la ronda de preguntas del jurado sobre el código, la arquitectura y la rúbrica.
disable-model-invocation: true
---

# Simulacro de jurado

Integrantes: Arnold, Kevin y Herberth (actualizar aquí si cambia el equipo). **Cualquiera debe poder responder.**

1. Lee el código y los documentos reales, y la rúbrica en `docs/hackaton/rubrica.md`. Para explorar, delega en el subagente `explorador`.
2. Haz **una pregunta a la vez**, dirigida a una persona, alternando entre las tres.
3. Espera la respuesta. No la completes ni la adelantes.
4. Evalúa contra el código: qué estuvo bien, qué faltó o fue incorrecto, con el archivo que lo demuestra.
5. Repregunta cuando la respuesta sea vaga.

Mezcla temas: arquitectura, lógica interna, decisiones, por qué se usa IA y dónde no, métricas, errores del modelo, privacidad, costos y escalabilidad. Incluye también los requisitos obligatorios:

- **Idiomas:** cómo se agrega un idioma nuevo, qué pasa con los errores del backend, si la IA responde en el idioma del usuario.
- **Sin conexión:** qué pasa si se cae la red a mitad de una acción, cómo se evita duplicar al reconectar, quién gana en un conflicto, qué datos quedan en el dispositivo.
- **Diseño:** por qué esa identidad visual y para qué público, cómo se aseguró la accesibilidad.
- **IA y MCP:** qué decide el modelo y qué no, cómo se evita que invente cifras, qué pasa si el proveedor se cae, cómo se protege contra instrucciones maliciosas en el texto del usuario, quién puede usar el servidor MCP y qué datos ve.
- **Secretos y despliegue:** dónde están las claves, qué pasaría si se filtra una, cómo llega un cambio a producción y qué revisa el CI. El jurado combina perfiles técnicos y expertos del sector.

Simula la ronda oficial: **2 minutos** de preguntas, después de un pitch de 3 minutos y una demo de 1 (ver `docs/hackaton/reglas.md`). Haz preguntas cortas y que se puedan responder en menos de 30 segundos. Al final resume los temas débiles de cada persona y los criterios de la rúbrica donde se perdería más puntaje. No modifiques archivos.

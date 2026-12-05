---
name: revisar-entrega
description: Úsala antes de entregar o del code freeze, para comprobar que todo lo que pide la hackaton está listo.
disable-model-invocation: true
---

# Revisar la entrega

Solo informa. No corrijas nada sin permiso.

Para cada punto responde `listo`, `falta` o `sin comprobar`, con la prueba que lo respalda. No marques `listo` sin haberlo comprobado.

## Repositorio y código

- [ ] Repositorio: link, y historial con commits continuos (`git log`)
- [ ] Sin claves ni `.env` en el repositorio ni en su historial (`gitleaks detect`)
- [ ] Cada aplicación tiene su `.env.example` completo, y ninguna variable pública (`VITE_`) es secreta
- [ ] Proyecto compila, el formato pasa (Prettier y CSharpier) y las pruebas rápidas están en verde
- [ ] CI en verde en la última versión de `develop` y `master`
- [ ] URL desplegada que responde, con el flujo completo, desplegada por la integración del servicio

## Requisitos obligatorios

- [ ] **Idiomas:** `pnpm i18n:check` pasa y el flujo completo se ve bien en español y en inglés, sin textos mezclados ni cortados
- [ ] **Idiomas:** un error del backend se muestra traducido en los dos idiomas
- [ ] **Sin conexión:** con la red desactivada la app abre, muestra datos y guarda acciones; al reconectar se envían una sola vez
- [ ] **Sin conexión:** lo que no funciona sin red se indica y se deshabilita
- [ ] **Diseño:** dirección visual, recursos y prototipos aprobados en `docs/diseno/`, y las vistas los respetan
- [ ] **Diseño:** se ve bien en celular y escritorio, con foco visible y "reducir movimiento"
- [ ] **IA en el producto:** funciona en la URL desplegada; los números salen de consultas, no del modelo; la app sigue funcionando si la IA falla
- [ ] **IA en el producto:** si hay servidor MCP, se conecta desde un cliente real y está documentado en `docs/ia/mcp.md`

## Documentos y presentación

- [ ] README: descripción, cómo ejecutar y diagrama Mermaid
- [ ] README: declaración de IA usada para programar y de lo que diseñó el equipo
- [ ] README: trabajo previo, incluidas esta plantilla y las skills de terceros
- [ ] Evidencia de IA con casos en los dos idiomas, métricas y comparación sin IA
- [ ] Lista ética: datos, privacidad, errores del modelo y supervisión humana
- [ ] Impacto con supuestos, costos, usuarios y mantenimiento
- [ ] Video de respaldo (lo confirma una persona)
- [ ] Diapositivas (lo confirma una persona)
- [ ] Dos ensayos cronometrados con el tiempo que fija la organización (lo confirma una persona)

## Rúbrica y bonus

Recorre `docs/hackaton/rubrica.md` criterio por criterio (A a F) y marca dónde hay evidencia en el repositorio.

- [ ] **Bonus:** funcionamiento sin conexión demostrable, soporte en inglés o técnica avanzada con mejora medida
- [ ] **Desempate:** evidencia de IA (criterio B) y flujo completo en vivo (criterio A) listos, porque deciden los empates

## Plazos

Lee los plazos de `docs/hackaton/reglas.md` (code freeze, entrega y pitches). Si no están, pídeselos al usuario; no los supongas.

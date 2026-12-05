---
name: direccion-visual
description: Úsala antes de crear cualquier pantalla, vista, landing o componente visual nuevo, o cuando haya que definir identidad, logo, paleta, tipografía, íconos o prototipos. Impone las etapas dirección visual, recursos, prototipos y vistas, con aprobación del usuario en cada una.
---

# Dirección visual

El frontend no puede verse genérico. Las vistas reales se generan **al final**, después de tres etapas aprobadas. La guía está en `docs/guias/diseno-visual.md`.

**No se pasa de etapa sin un sí explícito del usuario.** Si pide cambios, se ajusta y se vuelve a mostrar.

Antes de empezar, revisa `docs/diseno/`: si una etapa ya está aprobada, continúa desde la siguiente.

## Etapa 1: dirección visual

Lee `docs/producto/` para entender el problema y el público. Si falta, pregunta: quién usa la app, dónde (campo, oficina, celular viejo, sol directo), qué debe sentir y qué marcas o estilos no quiere.

Propón **dos o tres direcciones distintas** entre sí. Cada una con:

- concepto en una frase y por qué encaja con el problema y el público;
- paleta (5 a 8 colores con hex y uso), contraste comprobado para texto;
- tipografías (títulos y texto, gratuitas y con licencia clara);
- estilo de íconos, ilustraciones o fotos, formas, radios y sombras;
- tono de los textos en español e inglés;
- qué se evita y por qué.

Muestra cada una con una lámina visual (HTML estático o artefacto), no solo con texto. Recomienda una. Al aprobarse, se guarda en `docs/diseno/direccion-visual.md`.

## Etapa 2: recursos

- **Logo** en SVG: versión completa, solo ícono y monocromo. Legible a 16 px.
- Favicon, íconos de PWA (192 y 512 px, *maskable*) e íconos de app móvil si existe.
- Íconos propios o una librería coherente con la dirección (anotar licencia).
- Ilustraciones o patrones si la dirección los usa.
- **Design tokens** en `tokens.css` (variables CSS): colores con modo claro y oscuro si aplica, tipografías y escala, espaciados, radios, sombras, duraciones de animación.

Se guardan en `docs/diseno/recursos/` y las licencias en `docs/diseno/recursos/LICENCIAS.md`. Muestra todo junto en una página de muestra.

## Etapa 3: prototipos

Pantallas clave del flujo principal en HTML estático que usa los tokens:

- celular primero y escritorio;
- español e inglés;
- estados de carga, vacío, error y sin conexión;
- foco visible, tamaños táctiles cómodos y respeto por `prefers-reduced-motion`.

Se guardan en `docs/diseno/prototipos/`. El usuario los aprueba pantalla por pantalla o en conjunto.

## Etapa 4: vistas reales

Recién aquí se escribe código en el frontend, con las skills `crear-feature` y `frontend-design`:

- fieles al prototipo aprobado; si algo debe cambiar, se pregunta;
- solo valores de los tokens, nada de colores o tamaños sueltos;
- componentes reutilizables en `src/components/`.

## Cierre de cada etapa

Resume qué se aprobó y dónde quedó guardado. En la etapa 4, compara capturas de la vista real con el prototipo.

Al aprobarse cada etapa, recomienda el commit al usuario con los archivos y el mensaje sugerido (ver "Commits" en `AGENTS.md`). No lo hagas tú.

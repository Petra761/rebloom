# Diseño visual

Fecha de redacción: 05-12-2026

El frontend tiene una identidad propia y cuidada, no el aspecto genérico de una plantilla. Para lograrlo, las vistas se generan al final de un proceso por etapas, y cada etapa necesita el visto bueno del usuario.

## Etapas

```mermaid
flowchart LR
    A[1. Dirección visual] -->|aprobada| B[2. Recursos]
    B -->|aprobados| C[3. Prototipos]
    C -->|aprobados| D[4. Vistas reales]
```

| Etapa               | Qué se produce                                                                                                                                         | Dónde queda                                              |
| ------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------ | -------------------------------------------------------- |
| 1. Dirección visual | Concepto, público, tono, referencias, paleta, tipografías, estilo de íconos e ilustraciones, y qué evitar. Dos o tres propuestas distintas para elegir | `docs/diseno/direccion-visual.md`                        |
| 2. Recursos         | Logo en SVG (versión completa, ícono y monocromo), favicon e íconos de app, íconos propios e ilustraciones, y los _design tokens_                      | `docs/diseno/recursos/` y `src/shared/styles/tokens.css` |
| 3. Prototipos       | Las pantallas clave en HTML estático con los tokens, en celular y escritorio, en los dos idiomas y con estados de carga, vacío, error y sin conexión   | `docs/diseno/prototipos/`                                |
| 4. Vistas reales    | Componentes y páginas en el frontend, fieles al prototipo aprobado                                                                                     | `frontend/src/`                                          |

## Reglas

- **No se crean vistas reales sin prototipo aprobado.** Si una pantalla nueva aparece después, pasa por su prototipo primero.
- **La identidad sale del problema y del público**, no de una moda. Se explica por qué cada decisión encaja.
- **Nada de valores sueltos:** colores, tipografías, espaciados, radios y sombras salen de los tokens.
- **Accesibilidad desde la etapa 1:** contraste suficiente, tamaños táctiles cómodos, foco visible y respeto por "reducir movimiento".
- **Pensado para los dos idiomas:** los textos en inglés y español tienen largos distintos; los prototipos se revisan en ambos.
- **Recursos propios o con licencia clara.** Las fuentes y los íconos de terceros se anotan con su licencia en `docs/diseno/recursos/LICENCIAS.md`.
- Las skills `direccion-visual` (proceso) y `frontend-design` (ejecución) guían el trabajo.

## Qué cuenta como aprobado

Un sí explícito del usuario sobre una propuesta concreta. Si pide cambios, se ajusta y se vuelve a mostrar; no se avanza de etapa con cambios pendientes.

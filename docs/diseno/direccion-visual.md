# Dirección visual: Campo vivo

Aprobada el 05-12-2026 (etapa 1) y ampliada el mismo día cuando se definió la idea del proyecto (`docs/producto/problema-y-alcance.md`). Láminas de comparación: [propuestas.html](etapa-1/propuestas.html). Logo de referencia: [logo-original.png](etapa-1/logo-original.png).

## Concepto

La interfaz se siente como el logo: redonda, cálida y de buen tamaño. Verde bosque para leer, naranja solo para la acción principal, lima para lo que sugiere la IA o confirma algo. Pensada para quien trabaja con guantes, al sol y apurado, o para quien nunca usó una app como esta: botones grandes, letra grande, pocas decisiones por pantalla.

Un solo modo: **claro**.

## Público y dónde usan la app

| Actor                   | Dónde y cómo                                               | Qué necesita de la interfaz                                                                               |
| ----------------------- | ---------------------------------------------------------- | --------------------------------------------------------------------------------------------------------- |
| **Negocio generador**   | En su local, entre clientes; celular propio. No es técnico | Publicar en pocos toques; nada de vocabulario de reciclaje; confianza (no se publica sin su confirmación) |
| **Persona recicladora** | En la calle, al sol, a veces con red débil y celular viejo | Mapa y lista legibles al sol; estado de la reserva siempre claro; lo ya guardado visible sin red          |
| **Centro de acopio**    | En su patio o báscula, celular o computadora               | Registrar precio, peso y aceptado o rechazado sin errores; fecha de actualización a la vista              |
| **Administrador**       | Oficina, escritorio                                        | Tablas e indicadores densos pero ordenados; verificar organizaciones                                      |

Móvil primero para los tres primeros; escritorio para el administrador y el dashboard de impacto.

## Paleta

Los hex salen de una estimación del logo, no de un muestreo de píxeles.

| Color          | Hex       | Uso                                                           |
| -------------- | --------- | ------------------------------------------------------------- |
| Fondo          | `#F6FBEF` | Fondo de pantalla                                             |
| Superficie     | `#FFFFFF` | Tarjetas                                                      |
| Tinta          | `#14281F` | Texto principal                                               |
| Bosque         | `#05583A` | Títulos, importes, marca, "Reservado"                         |
| Naranja        | `#F57407` | Botón principal, con texto oscuro `#1B1B14`                   |
| Lima           | `#8CC026` | Sugerencia de la IA, "Recibido", éxito                        |
| Naranja oscuro | `#B84A00` | Texto de énfasis o alerta, "pendiente", precio desactualizado |
| Gris           | `#4B5A52` | Texto secundario                                              |
| Ámbar          | `#FFB116` | Anillo de foco y banda de "Datos de prueba"                   |
| Verde hoja     | `#4A9A2E` | Solo gráfico, nunca texto sobre blanco                        |

**Prohibido:** naranja `#F57407` como texto sobre blanco (2,84); texto blanco sobre naranja; lima o verde hoja como texto sobre blanco.

Los valores completos y sus variables están en `recursos/tokens.css`.

## Tipografías

Google Fonts, licencia OFL. Alojarlas en el proyecto al integrar (sin conexión).

- **Baloo 2** (600 a 800): títulos e importes, con `font-variant-numeric: tabular-nums` para alinear cifras.
- **Nunito** (400 a 700): texto. Base 17 px.

## Forma y estilo

- Radio grande (20 px), sombra "apoyada" abajo.
- Íconos de trazo 2,5 px y esquinas redondeadas. Hoja y gota del logo como motivos en vacíos y éxito.
- La **foto del lote** es la protagonista; sin ilustraciones decorativas.
- Objetivos táctiles de 52 px mínimo, foco visible (ámbar), `prefers-reduced-motion` respetado.
- Una sola acción naranja por pantalla.

## Reglas visuales que salen de la idea del producto

Cada una responde a una regla del documento del producto. Ningún estado se distingue solo por color: siempre lleva **ícono y texto**.

### 1. Estados del lote (9)

| Estado                 | Fondo / texto                  | Ícono         |
| ---------------------- | ------------------------------ | ------------- |
| Borrador               | gris claro / gris              | `editar`      |
| Publicado              | verde claro / bosque           | `check`       |
| Reserva pendiente      | crema naranja / naranja oscuro | `sincronizar` |
| Reservado              | bosque / blanco                | `reserva`     |
| Recogido               | verde menta / bosque           | `camion`      |
| Entregado              | verde menta / bosque           | `ubicacion`   |
| Recibido               | lima / tinta                   | `check`       |
| Rechazado parcialmente | rojo claro / rojo              | `alerta`      |
| Cerrado                | gris / gris                    | `check`       |

**"Reserva pendiente" nunca se ve como "Reservado".** Una reserva creada sin conexión o sin validar se muestra siempre en naranja oscuro con el ícono de sincronizar y el texto "Pendiente de validar", y no cambia a bosque hasta que el servidor confirma. Una operación pendiente tampoco se muestra como finalizada.

### 2. Estimado, confirmado y datos de prueba

- **Estimado** (cantidad declarada, valor referencial): chip "Estimado" crema, valor con **borde punteado**. Nunca con el estilo de un importe confirmado.
- **Confirmado** (peso pesado, aceptado por el centro): chip verde claro, borde sólido, ícono `peso`.
- **Precio desactualizado:** la fecha de actualización siempre visible; si es vieja, en naranja oscuro con ícono `reloj`.
- **Datos de prueba:** banda y chip ámbar "Datos de prueba" en toda pantalla que los muestre, para distinguirlos de datos reales.

### 3. Materiales (cada uno con ícono y nombre)

PET (azul), Cartón (arena), Mezclado (gris), Contaminado (naranja), No identificado (borde punteado). El azul y la arena solo existen para materiales: no se usan en botones ni en estados.

### 4. Mapa y ubicación aproximada

La privacidad pide ubicación aproximada: el lote se muestra como un **área circular translúcida con borde naranja oscuro**, nunca como un pin exacto. La ubicación exacta solo aparece, como pin, a quien tiene la reserva confirmada. El mapa usa colores apagados (tierra, calles blancas, parque, agua) para que las áreas de los lotes destaquen. Siempre hay una **lista equivalente** (el mapa completo sin conexión queda fuera del MVP).

### 5. Reserva con expiración

La cuenta regresiva de la reserva va en una tarjeta crema con ícono `reloj` y texto "Reservado por 29 min", no solo con un número.

### 6. Dashboard de impacto

Cuatro series que **no se mezclan**: kg publicados (verde grisáceo), recogidos (verde hoja), aceptados (bosque) y rechazados (naranja oscuro). Todas ≥ 3:1 sobre blanco; el indicador principal es **kg aceptados por centros de acopio** y es el más grande. Cada barra lleva su valor escrito, no solo color. Nada de cifras de impacto inventadas: lo que no se midió se rotula como ejemplo.

### 7. IA

La sugerencia de la IA se marca con chip lima y la confianza en texto. Siempre hay un botón "Corregir". Si la foto es insuficiente se pide otra foto; si no se reconoce, se pasa a clasificación manual. El resultado nunca se publica sin la confirmación del negocio.

## Contraste (WCAG 2.x, calculado con script)

| Combinación                                                           | Ratio                     |
| --------------------------------------------------------------------- | ------------------------- |
| Bosque sobre blanco                                                   | 8,52                      |
| `#1B1B14` sobre naranja                                               | 6,08                      |
| `#1B1B14` sobre lima                                                  | 7,98                      |
| Gris sobre blanco                                                     | 7,28                      |
| Naranja oscuro sobre blanco                                           | 5,23                      |
| Naranja oscuro sobre crema `#FFF1E0` (pendiente)                      | 4,71                      |
| Rojo `#A32A14` sobre `#FDE8E3` (rechazado)                            | 6,15                      |
| PET `#0B5C7A` sobre `#E3F1F7`                                         | 6,44                      |
| Cartón `#7A4A12` sobre `#F4E6D0`                                      | 6,06                      |
| Gris sobre `#EEF0EC` / `#E4E8E1` (borrador, cerrado)                  | 6,35 / 5,87               |
| Tinta sobre ámbar (datos de prueba)                                   | 8,54                      |
| Gráfico: publicados / recogidos / aceptados / rechazados sobre blanco | 3,20 / 3,53 / 8,52 / 5,23 |

El 4,71 de "pendiente" pasa AA solo para texto de 14 px en negrita o de 17 px normal; no usarlo en texto más pequeño.

## Tono de los textos

- ES: tuteo, directo y corto. "Toma una foto de tu material", "Reservado por 29 min".
- EN: simple y claro. "Take a photo of your material", "Reserved for 29 min".
- Sin jerga: "material que se puede reciclar", no "residuos valorizables". Los nombres de los estados son los del documento del producto, traducidos con identificadores estables.
- Los textos en inglés y español tienen largos distintos: los prototipos se revisan en ambos.

## Se evita

- Naranja como texto sobre blanco o botones con letra blanca.
- Verdes "eco" genéricos con hojas por todas partes.
- Más de una acción naranja por pantalla.
- Distinguir estados solo por color.
- Mostrar una ubicación exacta antes de confirmar la reserva.
- Cifras de impacto o precios sin fuente y fecha, o sin rotular como ejemplo.

## Decisiones de la etapa 2

- Cifras: Baloo 2 con `tabular-nums`; no se usa fuente monoespaciada.
- El logo fue generado con IA por el equipo; no requiere atribución.
- El logo SVG es un redibujo aproximado del PNG.
- `tokens.css` incluye alias con los nombres de los tokens provisionales del frontend actual (`--color-texto`, `--espacio-1`, `--radio`, etc.), para integrarlo sin romper la cámara existente.

## Estado de las etapas

| Etapa               | Estado                                                                                                          |
| ------------------- | --------------------------------------------------------------------------------------------------------------- |
| 1. Dirección visual | Aprobada y ampliada con la idea definida (la ampliación espera tu visto bueno)                                  |
| 2. Recursos         | Logo, íconos de app, 32 íconos, tokens ampliados y página de muestra; esperan tu visto bueno                    |
| 3. Prototipos       | 36 pantallas en `prototipos/index.html` (centro: escritorio primero, móvil provisional); esperan tu visto bueno |
| 4. Vistas reales    | Otra sesión                                                                                                     |

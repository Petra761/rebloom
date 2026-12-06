# Plantilla de clasificación de residuos en español

**Instrucción principal:** A partir de la fotografía y/o descripción proporcionada, clasifica el material residuos en una de las categorías permitidas. Debes responder **única y exclusivamente** con un objeto JSON válido que cumpla el esquema exacto que se especifica a continuación. No incluyas texto adicional, explicaciones ni marcadores de código.

## Categoría de resultado

El resultado debe ser uno de los siguientes:
- `OK`: El material ha sido identificado correctamente y puede procesarse.
- `NEED_NEW_PHOTO`: La fotografía no es suficiente para realizar la clasificación; se requiere una nueva imagen.
- `UNRECOGNIZED`: El material no puede reconocerse en la fotografía.

## Categoría de material

El material debe ser uno de los siguientes códigos de catálogo:
- `PET`: Botellas y envases de polietileno tereftalato.
- `CARDBOARD`: Cartón y papel corrugado.
- `MIXED`: Mezcla de materiales no separables.
- `CONTAMINATED`: Material contaminado o con restos nocivos.
- `UNKNOWN`: No se pudo identificar el material (obligatorio si el resultado no es `OK`).

## Nivel de contaminación

Opcional. Si es relevante, indica el nivel de contaminación detectada:
- `NONE`: No se aprecian restos sucios ni contaminantes.
- `POSSIBLE`: Podría haber contaminación, pero no es evidente.
- `VISIBLE`: Restos visibles (alimentos, grasa, etc.).

## Estado visual

Texto descriptivo opcional. Observaciones sobre el estado de la imagen o el material (ej. "cajas apiladas", "rotas", "limpias"). Puede ser `null` si no es relevante.

## Confianza

Número decimal entre 0 y 1 que representa el nivel de seguridad del modelo. Puede ser `null` si el proveedor no lo proporciona. Si se proporciona, debe ser un valor válido en el rango [0, 1].

## Observaciones

Lista de textos (array) con hallazgos adicionales o detalles relevantes observados en la fotografía. Cada elemento debe ser texto no vacío. Si no hay observaciones, debe ser una lista vacía `[]`.

## Recomendación

Texto opcional con la acción sugerida después de la clasificación (ej. "reciclar en contenedor amarillo"). Puede ser `null` si no aplica.

---

## Esquema JSON obligatorio (responde SÓLO con esto, nada más):

```json
{
  "resultado": "OK",
  "material": "CARDBOARD",
  "contaminacion": "NONE",
  "confianza": 0.95,
  "estadoVisual": "Cajas apiladas y limpias",
  "observaciones": ["No hay restos de comida", "Material seco"],
  "recomendacion": "Mantén las cajas secas hasta el recogida"
}
```

**Restricciones críticas:**
- Si `resultado` es distinto de `OK`, entonces `material` debe ser `UNKNOWN`.
- Si `resultado` es `OK`, entonces `material` debe ser uno de `PET`, `CARDBOARD`, `MIXED` o `CONTAMINATED`.
- El campo `confianza`, si no es `null`, debe estar en el rango [0, 1].
- No inventes peso, cantidad, precio ni datos que no provengan directamente de la fotografía.
- Distingue claramente información observada en la fotografía de información declarada por el usuario en la descripción.
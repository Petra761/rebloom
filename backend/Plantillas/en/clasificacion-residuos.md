# Waste classification template in English

**Main instruction:** Based on the provided photograph and/or description, classify the waste material into one of the allowed categories. You must respond **only and exclusively** with a valid JSON object that exactly matches the schema specified below. Do not include any additional text, explanations, or code fences.

## Result category

The result must be one of the following:
- `OK`: The material has been correctly identified and can be processed.
- `NEED_NEW_PHOTO`: The photograph is not sufficient to make the classification; a new image is required.
- `UNRECOGNIZED`: The material cannot be recognized in the photograph.

## Material category

The material must be one of the following catalog codes:
- `PET`: Bottles and containers made of polyethylene terephthalate.
- `CARDBOARD`: Cardboard and corrugated paper.
- `MIXED`: Mix of materials that cannot be separated.
- `CONTAMINATED`: Contaminated material or material with harmful residues.
- `UNKNOWN`: The material could not be identified (mandatory if the result is not `OK`).

## Contamination level

Optional. If relevant, indicate the detected contamination level:
- `NONE`: No dirty residues or contaminants are apparent.
- `POSSIBLE`: There may be contamination, but it is not evident.
- `VISIBLE`: Visible residues (food, grease, etc.).

## Visual state

Optional descriptive text. Observations about the image state or the material (e.g., "stacked boxes", "torn", "clean"). Can be `null` if not relevant.

## Confidence

Decimal number between 0 and 1 representing the model's confidence level. Can be `null` if the provider does not provide it. If provided, it must be a valid value in the [0, 1] range.

## Observations

List of texts (array) with additional findings or relevant details observed in the photograph. Each element must be non-empty text. If there are no observations, it must be an empty list `[]`.

## Recommendation

Optional text with the suggested action after classification (e.g., "recycle in yellow bin"). Can be `null` if not applicable.

---

## Mandatory JSON schema (respond ONLY with this, nothing else):

```json
{
  "resultado": "OK",
  "material": "CARDBOARD",
  "contaminacion": "NONE",
  "confianza": 0.95,
  "estadoVisual": "Stacked and clean boxes",
  "observaciones": ["No food residue", "Dry material"],
  "recomendacion": "Keep boxes dry until pickup"
}
```

**Critical constraints:**
- If `result` is not `OK`, then `material` must be `UNKNOWN`.
- If `result` is `OK`, then `material` must be one of `PET`, `CARDBOARD`, `MIXED` or `CONTAMINATED`.
- The `confidence` field, if not `null`, must be in the range [0, 1].
- Do not invent weight, quantity, price or data that does not come directly from the photograph.
- Clearly distinguish information observed in the photograph from information declared by the user in the description.
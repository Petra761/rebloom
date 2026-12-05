# Idiomas

Fecha de redacción: 05-12-2026

La aplicación funciona completa en español y en inglés. Es un requisito, no un extra.

## Qué se traduce

Todo lo que ve el usuario final:

- textos de la interfaz, mensajes de error, correos, notificaciones y mensajes de bots;
- fechas, horas, números y monedas (con el formato de cada idioma);
- textos alternativos de imágenes y etiquetas de accesibilidad;
- respuestas de la IA dentro del producto.

No se traducen: nombres de variables, registros técnicos (logs) ni datos que escribió el propio usuario.

## Frontend, landing y móvil

- Librería: `i18next` con `react-i18next` (en móvil, la misma).
- Idioma inicial: el del navegador o dispositivo; si no es español ni inglés, español. El usuario lo puede cambiar y la elección se guarda.
- Archivos por feature, para que cada dueño edite solo los suyos:

```text
src/
├── shared/i18n/
│   ├── config.ts
│   └── common/{es,en}.json      textos usados en toda la app (compartido)
└── features/<feature>/i18n/
    ├── es.json
    └── en.json
```

- **Ningún texto escrito directo** en los componentes. Siempre `t('clave')`.
- Claves descriptivas y agrupadas: `reservas.formulario.boton_guardar`, no `texto1`.
- Fechas y números con `Intl` y el idioma activo, nunca con formatos armados a mano.
- El atributo `lang` del documento cambia con el idioma.

## Backend

- La API no devuelve frases para mostrar: devuelve **códigos** y datos. El frontend los traduce.

```json
{
  "type": "...",
  "status": 409,
  "codigo": "cupo_agotado",
  "detalle": { "disponibles": 0 }
}
```

- Los textos que el backend envía directamente (correos, mensajes de bots, PDF) salen de plantillas por idioma (`Plantillas/es/`, `Plantillas/en/`) o de archivos de recursos.
- El idioma del usuario se guarda en su perfil y se lee del encabezado `Accept-Language` cuando no hay perfil.

## IA dentro del producto

- Las instrucciones del modelo piden responder en el idioma del usuario, o en el que se indique.
- Los casos de evaluación existen en los dos idiomas y se mide cada uno por separado.

## Comprobación

- El CI falla si una clave existe en un idioma y no en el otro.
- Antes de entregar, se recorre la app completa en inglés buscando textos sin traducir.
- La skill `idiomas` guía cómo agregar textos y revisar que no falte nada.

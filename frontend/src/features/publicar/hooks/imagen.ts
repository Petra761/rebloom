const LADO_MAXIMO = 1280
const CALIDAD_JPEG = 0.8

/** Dibuja la imagen reducida (lado mayor ≤ 1280 px) y la devuelve como JPEG. */
export function aJpeg(fuente: CanvasImageSource, ancho: number, alto: number): Promise<Blob> {
  const escala = Math.min(1, LADO_MAXIMO / Math.max(ancho, alto))
  const canvas = document.createElement('canvas')
  canvas.width = Math.round(ancho * escala)
  canvas.height = Math.round(alto * escala)
  const contexto = canvas.getContext('2d')
  if (!contexto) return Promise.reject(new Error('Canvas 2D no disponible'))
  contexto.drawImage(fuente, 0, 0, canvas.width, canvas.height)
  return new Promise((resolver, rechazar) =>
    canvas.toBlob(
      (blob) => (blob ? resolver(blob) : rechazar(new Error('No se pudo crear el JPEG'))),
      'image/jpeg',
      CALIDAD_JPEG,
    ),
  )
}

/** Convierte un archivo elegido (respaldo sin cámara en vivo) al mismo formato. */
export async function archivoAJpeg(archivo: File): Promise<Blob> {
  const imagen = await createImageBitmap(archivo)
  try {
    return await aJpeg(imagen, imagen.width, imagen.height)
  } finally {
    imagen.close()
  }
}

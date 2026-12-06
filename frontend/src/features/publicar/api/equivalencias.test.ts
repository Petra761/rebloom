import { describe, expect, it } from 'vitest'
import type { BorradorLote, Clasificacion } from '../types'
import { crearLoteDto, limpiezaDe, materialDe, unidadPorDefecto } from './equivalencias'

const clasificacion = {
  id: 'c1',
  fotoId: 'f1',
  resultado: 'OK',
  material: 'CARDBOARD',
  contaminacion: 'POSSIBLE',
  estadoVisual: 'Cajas secas',
  confianza: 0.86,
  observaciones: [],
  recomendacion: '',
  modelo: 'simulado/sin-ia',
} as Clasificacion

const base: BorradorLote & { fotoId: string } = {
  id: 'b1',
  fotoEstado: 'enviada',
  fotoId: 'f1',
  cantidad: { valor: 2, unidad: 'BOX' },
}

describe('equivalencias del formulario con el contrato', () => {
  it('sin corrección publica lo que sugirió la IA', () => {
    expect(materialDe({ ...base, clasificacion })).toBe('CARDBOARD')
  })

  it('la corrección del negocio manda sobre la IA, pero se conserva clasificacionId', () => {
    const dto = crearLoteDto(
      { ...base, clasificacion, material: 'PET', contaminacion: 'NONE' },
      { lat: 1, lng: 2 },
      '  2 cajas  ',
    )
    expect(dto).toMatchObject({
      material: 'PET',
      contaminacion: 'NONE',
      clasificacionId: 'c1',
      descripcion: '2 cajas',
      ubicacion: { lat: 1, lng: 2 },
    })
  })

  it('si la IA no reconoció el material, queda como UNKNOWN', () => {
    expect(
      materialDe({ ...base, clasificacion: { ...clasificacion, resultado: 'UNRECOGNIZED' } }),
    ).toBe('UNKNOWN')
  })

  it('manda siempre la foto y, sin IA, clasificacionId null', () => {
    const dto = crearLoteDto(base, { lat: 0, lng: 0 }, 'x')
    expect(dto.fotoId).toBe('f1')
    expect(dto.clasificacionId).toBeNull()
  })

  it('traduce limpieza y unidad por defecto', () => {
    expect(limpiezaDe('VISIBLE')).toBe('sucio')
    expect(limpiezaDe(undefined)).toBeUndefined()
    expect(unidadPorDefecto('CARDBOARD')).toBe('BOX')
    expect(unidadPorDefecto('PET')).toBe('BAG')
  })
})

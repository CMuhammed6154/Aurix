/** Standart API zarfını çözer: { basarili, veri } → veri; aksi halde ham JSON. */

export type ApiHataGovde = {
  basarili?: boolean
  kod?: string
  mesaj?: string
  Mesaj?: string
  hatalar?: string[]
  istekId?: string
  hataId?: string
}

export type ApiBasariGovde<T> = {
  basarili: boolean
  mesaj?: string
  veri: T
  tarih?: string
  istekId?: string
}

export function apiZarfCoz<T>(json: unknown): T {
  if (
    json &&
    typeof json === 'object' &&
    'basarili' in json &&
    (json as ApiBasariGovde<T>).basarili === true &&
    'veri' in json
  ) {
    return (json as ApiBasariGovde<T>).veri
  }
  return json as T
}

export async function apiGovdeOku<T>(yanit: Response): Promise<T> {
  const metin = await yanit.text()
  if (!metin.trim()) {
    return undefined as T
  }
  try {
    return apiZarfCoz<T>(JSON.parse(metin))
  } catch {
    return metin as T
  }
}

export async function apiHataOku(yanit: Response, varsayilan: string): Promise<string> {
  try {
    const metin = await yanit.text()
    if (!metin.trim()) {
      return varsayilan
    }
    try {
      const json = JSON.parse(metin) as ApiHataGovde
      if (json.hatalar?.length) {
        return json.hatalar.join(' ')
      }
      return json.mesaj || json.Mesaj || metin
    } catch {
      return metin
    }
  } catch {
    return varsayilan
  }
}

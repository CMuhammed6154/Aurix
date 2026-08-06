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
      if (yanit.status === 404) {
        return 'Endpoint bulunamadı. API yeniden başlatılmış mı kontrol edin.'
      }
      return varsayilan
    }
    try {
      const json = JSON.parse(metin) as ApiHataGovde & {
        title?: string
        detail?: string
      }
      if (typeof json === 'string') {
        return json
      }
      if (json.hatalar?.length) {
        return json.hatalar.join(' ')
      }
      const genis = json as ApiHataGovde & {
        title?: string
        detail?: string
        hataMesaji?: string
        HataMesaji?: string
        veri?: { hataMesaji?: string; HataMesaji?: string; mesaj?: string }
      }
      return (
        genis.hataMesaji ||
        genis.HataMesaji ||
        genis.veri?.hataMesaji ||
        genis.veri?.HataMesaji ||
        genis.veri?.mesaj ||
        json.mesaj ||
        json.Mesaj ||
        json.detail ||
        json.title ||
        metin
      )
    } catch {
      return metin
    }
  } catch {
    return varsayilan
  }
}

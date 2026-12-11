import { useEffect, useState } from 'react'
import { apiIstek } from '../services/apiIstemci'
import { apiGovdeOku } from '../services/apiGovde'

export type FirmaMarka = {
  FirmaAdi: string
  /** Ayarlarda logo tanımlıysa yetkiden bağımsız çekilmiş blob adresi. */
  LogoBlobUrl: string | null
}

let onbellek: FirmaMarka | null = null
let bekleyen: Promise<FirmaMarka | null> | null = null
const dinleyiciler = new Set<(m: FirmaMarka | null) => void>()

async function markaCek(): Promise<FirmaMarka | null> {
  try {
    const yanit = await apiIstek('/api/firma-ayarlari/marka')
    if (!yanit.ok) return null
    const govde = await apiGovdeOku<{ firmaAdi: string; logoVarMi: boolean }>(yanit)

    let logoBlobUrl: string | null = null
    if (govde.logoVarMi) {
      const logo = await apiIstek('/api/firma-ayarlari/marka/logo')
      if (logo.ok) logoBlobUrl = URL.createObjectURL(await logo.blob())
    }
    return { FirmaAdi: govde.firmaAdi ?? '', LogoBlobUrl: logoBlobUrl }
  } catch {
    return null
  }
}

/** Ayarlarda firma adı/logo değişince çağrılır; açık tüm ekranlar yenilenir. */
export async function firmaMarkaYenile() {
  if (onbellek?.LogoBlobUrl) URL.revokeObjectURL(onbellek.LogoBlobUrl)
  bekleyen = markaCek()
  onbellek = await bekleyen
  bekleyen = null
  dinleyiciler.forEach((d) => d(onbellek))
}

/** Firma adı ve (varsa) logo; oturum başına bir kez çekilir, ortak paylaşılır. */
export function useFirmaMarka(): FirmaMarka | null {
  const [marka, setMarka] = useState<FirmaMarka | null>(onbellek)

  useEffect(() => {
    dinleyiciler.add(setMarka)
    let iptal = false
    if (!onbellek) {
      bekleyen ??= markaCek()
      void bekleyen.then((m) => {
        if (iptal) return
        onbellek = m
        bekleyen = null
        setMarka(m)
      })
    }
    return () => {
      iptal = true
      dinleyiciler.delete(setMarka)
    }
  }, [])

  return marka
}

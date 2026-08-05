import { useCallback, useEffect, useState } from 'react'
import type { Firma } from '../models/Firma'
import type { HataLog, HataLogFiltre } from '../models/HataLog'
import { firmalariGetir } from '../services/FirmaServisi'
import {
  hataLogDetayGetir,
  hataLogDurumGuncelle,
  hataLoglariGetir,
} from '../services/hataLogApi'
import { bosHataLogFiltre } from '../components/hataLog/hataLogYardimci'

export function useHataLoglari() {
  const [filtre, setFiltre] = useState<HataLogFiltre>(bosHataLogFiltre)
  const [kayitlar, setKayitlar] = useState<HataLog[]>([])
  const [firmalar, setFirmalar] = useState<Firma[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [secili, setSecili] = useState<HataLog | null>(null)
  const [detayYukleniyor, setDetayYukleniyor] = useState(false)

  const yukle = useCallback(async (aktif: HataLogFiltre) => {
    try {
      setYukleniyor(true)
      setHata('')
      setKayitlar(await hataLoglariGetir(aktif, 300))
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Hata logları yüklenemedi.')
      setKayitlar([])
    } finally {
      setYukleniyor(false)
    }
  }, [])

  useEffect(() => {
    let iptal = false
    async function baslat() {
      try {
        const firmaListe = await firmalariGetir()
        if (!iptal) setFirmalar(firmaListe)
      } catch {
        /* filtre firmasız da çalışır */
      }
      if (!iptal) await yukle(bosHataLogFiltre)
    }
    void baslat()
    return () => {
      iptal = true
    }
  }, [yukle])

  async function detayAc(id: string) {
    try {
      setDetayYukleniyor(true)
      setSecili(null)
      setHata('')
      setSecili(await hataLogDetayGetir(id))
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Detay alınamadı.')
      setSecili(null)
    } finally {
      setDetayYukleniyor(false)
    }
  }

  async function durumDegistir(id: string, durum: string) {
    try {
      setHata('')
      setBasari('')
      const guncel = await hataLogDurumGuncelle(id, durum)
      setKayitlar((onceki) =>
        onceki.map((k) => (k.Id === id ? { ...k, Durum: guncel.Durum } : k)),
      )
      if (secili?.Id === id) setSecili(guncel)
      setBasari('Durum güncellendi.')
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Durum güncellenemedi.')
    }
  }

  function detayKapat() {
    setSecili(null)
    setDetayYukleniyor(false)
  }

  function filtreTemizle() {
    setFiltre(bosHataLogFiltre)
    void yukle(bosHataLogFiltre)
  }

  const aktifKriterSayisi = [
    filtre.BaslangicTarihi,
    filtre.BitisTarihi,
    filtre.FirmaId,
    filtre.Durum,
    filtre.HataKodu,
  ].filter((v) => v != null && String(v).trim() !== '').length

  return {
    filtre,
    setFiltre,
    kayitlar,
    firmalar,
    yukleniyor,
    hata,
    basari,
    secili,
    detayYukleniyor,
    aktifKriterSayisi,
    yukle,
    detayAc,
    durumDegistir,
    detayKapat,
    filtreTemizle,
  }
}

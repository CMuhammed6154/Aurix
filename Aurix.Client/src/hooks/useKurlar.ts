import { useCallback, useEffect, useState } from 'react'
import type { KurListe } from '../models/Kur'
import {
  kurGecmisListele,
  kurGuncelListele,
  kurOlustur,
  kurPasifeAl,
  kurRevizyon,
} from '../services/KurService'
import type { KurOlusturIstek, KurRevizyonIstek } from '../models/Kur'

export function useGuncelKurlar(kurTuru?: string) {
  const [liste, setListe] = useState<KurListe[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')

  const yenile = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      setListe(await kurGuncelListele(kurTuru))
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Kurlar yüklenemedi.')
    } finally {
      setYukleniyor(false)
    }
  }, [kurTuru])

  useEffect(() => {
    void yenile()
  }, [yenile])

  return { liste, yukleniyor, hata, yenile }
}

export function useKurGecmisi() {
  const [liste, setListe] = useState<KurListe[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [kurTuru, setKurTuru] = useState('')
  const [kod, setKod] = useState('')
  const [baslangicTarihi, setBaslangicTarihi] = useState('')
  const [bitisTarihi, setBitisTarihi] = useState('')
  const [sayfa, setSayfa] = useState(1)
  const [toplamSayfa, setToplamSayfa] = useState(0)
  const [toplamKayit, setToplamKayit] = useState(0)

  const yenile = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      const r = await kurGecmisListele({
        kurTuru: kurTuru || undefined,
        kod: kod || undefined,
        baslangicTarihi: baslangicTarihi || undefined,
        bitisTarihi: bitisTarihi || undefined,
        sayfa,
        sayfaBoyutu: 20,
      })
      setListe(r.veriler)
      setToplamKayit(r.toplamKayit)
      setToplamSayfa(r.toplamSayfa)
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Kur geçmişi yüklenemedi.')
    } finally {
      setYukleniyor(false)
    }
  }, [kurTuru, kod, baslangicTarihi, bitisTarihi, sayfa])

  useEffect(() => {
    void yenile()
  }, [yenile])

  function temizle() {
    setKurTuru('')
    setKod('')
    setBaslangicTarihi('')
    setBitisTarihi('')
    setSayfa(1)
  }

  return {
    liste,
    yukleniyor,
    hata,
    kurTuru,
    setKurTuru,
    kod,
    setKod,
    baslangicTarihi,
    setBaslangicTarihi,
    bitisTarihi,
    setBitisTarihi,
    sayfa,
    setSayfa,
    toplamSayfa,
    toplamKayit,
    yenile,
    temizle,
  }
}

export async function kurKaydet(dto: KurOlusturIstek) {
  return kurOlustur(dto)
}

export async function kurRevizeEt(id: number, dto: KurRevizyonIstek) {
  return kurRevizyon(id, dto)
}

export async function kurSil(id: number) {
  return kurPasifeAl(id)
}

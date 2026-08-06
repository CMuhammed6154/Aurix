import { useCallback, useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import type { CariAdres, CariBakiye, CariDetay, CariHareket, CariHareketOlustur, CariYetkili } from '../models/Cari'
import {
  cariAdresEkle,
  cariAdresGuncelle,
  cariAdresSil,
  cariGetir,
  cariHareketEkle,
  cariHareketleriGetir,
  cariPasifYap,
  cariSil,
  cariYetkiliEkle,
  cariYetkiliGuncelle,
  cariYetkiliSil,
} from '../services/CariService'

const BAKIYE_BOS: CariBakiye = { ToplamBorc: 0, ToplamAlacak: 0, NetBakiye: 0 }

export type CariDetaySekme = 'genel' | 'adresler' | 'yetkililer' | 'hareketler'

export const CARI_DETAY_SEKMELER: { id: CariDetaySekme; etiket: string }[] = [
  { id: 'genel', etiket: 'Genel' },
  { id: 'adresler', etiket: 'Adresler' },
  { id: 'yetkililer', etiket: 'Yetkililer' },
  { id: 'hareketler', etiket: 'Hareketler' },
]

function sekmeAyikla(q: string | null): CariDetaySekme {
  return q === 'adresler' || q === 'yetkililer' || q === 'hareketler' || q === 'genel'
    ? q
    : 'genel'
}

export function useCariDetay(cariId: number) {
  const { aktifSube } = useAuth()
  const [searchParams, setSearchParams] = useSearchParams()
  const sekme = sekmeAyikla(searchParams.get('sekme'))
  const [detay, setDetay] = useState<CariDetay | null>(null)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [islemde, setIslemde] = useState(false)
  const [pasifOnay, setPasifOnay] = useState(false)
  const [silOnay, setSilOnay] = useState(false)

  const [hareketler, setHareketler] = useState<CariHareket[]>([])
  const [hareketYukleniyor, setHareketYukleniyor] = useState(false)
  const [hareketSayfa, setHareketSayfa] = useState(1)
  const [hareketToplam, setHareketToplam] = useState(0)
  const [baslangicTarihi, setBaslangicTarihi] = useState('')
  const [bitisTarihi, setBitisTarihi] = useState('')
  const [hareketTipi, setHareketTipi] = useState('')
  const [bakiye, setBakiye] = useState<CariBakiye>(BAKIYE_BOS)
  const [hareketEkleAcik, setHareketEkleAcik] = useState(false)
  const [hareketKaydediliyor, setHareketKaydediliyor] = useState(false)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      setDetay(await cariGetir(cariId))
    } catch (e) {
      setDetay(null)
      setHata(e instanceof Error ? e.message : 'Cari yüklenemedi.')
    } finally {
      setYukleniyor(false)
    }
  }, [cariId])

  useEffect(() => {
    void yukle()
  }, [yukle])

  const hareketYukle = useCallback(async () => {
    setHareketYukleniyor(true)
    try {
      const sonuc = await cariHareketleriGetir(cariId, {
        baslangicTarihi: baslangicTarihi || undefined,
        bitisTarihi: bitisTarihi || undefined,
        hareketTipi: hareketTipi || undefined,
        sayfa: hareketSayfa,
        sayfaBoyutu: 20,
      })
      setHareketler(sonuc.veriler)
      setHareketToplam(sonuc.toplamKayit)
      setBakiye(sonuc.bakiye)
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Hareketler yüklenemedi.')
      setHareketler([])
      setBakiye(BAKIYE_BOS)
    } finally {
      setHareketYukleniyor(false)
    }
  }, [
    cariId,
    baslangicTarihi,
    bitisTarihi,
    hareketTipi,
    hareketSayfa,
    aktifSube?.SubeId,
  ])

  useEffect(() => {
    if (sekme === 'hareketler') {
      void hareketYukle()
    }
  }, [sekme, hareketYukle])

  async function hareketEkle(istek: CariHareketOlustur) {
    setHareketKaydediliyor(true)
    try {
      await cariHareketEkle(cariId, istek)
      setBasari('Hareket eklendi.')
      setHareketEkleAcik(false)
      setHareketSayfa(1)
      await Promise.all([hareketYukle(), yukle()])
    } finally {
      setHareketKaydediliyor(false)
    }
  }

  function sekmeDegistir(s: CariDetaySekme) {
    setSearchParams(s === 'genel' ? {} : { sekme: s }, { replace: true })
  }

  async function pasifYap() {
    setIslemde(true)
    setHata('')
    try {
      await cariPasifYap(cariId)
      setBasari('Cari pasife alındı.')
      setPasifOnay(false)
      await yukle()
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'İşlem başarısız.')
    } finally {
      setIslemde(false)
    }
  }

  async function sil() {
    setIslemde(true)
    setHata('')
    try {
      await cariSil(cariId)
      setSilOnay(false)
      return true
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Silme başarısız.')
      setSilOnay(false)
      return false
    } finally {
      setIslemde(false)
    }
  }

  async function adresKaydet(
    istek: { AdresTipi: string; Adres: string; Il: string; Ilce: string; VarsayilanMi: boolean },
    adresId?: number,
  ) {
    setIslemde(true)
    setHata('')
    try {
      if (adresId) {
        await cariAdresGuncelle(cariId, adresId, istek)
        setBasari('Adres güncellendi.')
      } else {
        await cariAdresEkle(cariId, istek)
        setBasari('Adres eklendi.')
      }
      await yukle()
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Adres kaydı başarısız.')
      throw e
    } finally {
      setIslemde(false)
    }
  }

  async function adresSil(adres: CariAdres) {
    setIslemde(true)
    setHata('')
    try {
      await cariAdresSil(cariId, adres.Id)
      setBasari('Adres silindi.')
      await yukle()
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Adres silinemedi.')
    } finally {
      setIslemde(false)
    }
  }

  async function yetkiliKaydet(
    istek: { AdSoyad: string; Telefon: string; Email: string; Aciklama: string },
    yetkiliId?: number,
  ) {
    setIslemde(true)
    setHata('')
    try {
      if (yetkiliId) {
        await cariYetkiliGuncelle(cariId, yetkiliId, istek)
        setBasari('Yetkili güncellendi.')
      } else {
        await cariYetkiliEkle(cariId, istek)
        setBasari('Yetkili eklendi.')
      }
      await yukle()
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Yetkili kaydı başarısız.')
      throw e
    } finally {
      setIslemde(false)
    }
  }

  async function yetkiliSil(yetkili: CariYetkili) {
    setIslemde(true)
    setHata('')
    try {
      await cariYetkiliSil(cariId, yetkili.Id)
      setBasari('Yetkili silindi.')
      await yukle()
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Yetkili silinemedi.')
    } finally {
      setIslemde(false)
    }
  }

  return {
    detay,
    yukleniyor,
    hata,
    basari,
    setBasari,
    islemde,
    sekme,
    sekmeDegistir,
    pasifOnay,
    setPasifOnay,
    pasifYap,
    silOnay,
    setSilOnay,
    sil,
    adresKaydet,
    adresSil,
    yetkiliKaydet,
    yetkiliSil,
    hareketler,
    hareketYukleniyor,
    hareketSayfa,
    setHareketSayfa,
    hareketToplam,
    baslangicTarihi,
    setBaslangicTarihi,
    bitisTarihi,
    setBitisTarihi,
    hareketTipi,
    setHareketTipi,
    hareketYukle,
    bakiye,
    hareketEkleAcik,
    setHareketEkleAcik,
    hareketKaydediliyor,
    hareketEkle,
    yenile: yukle,
  }
}

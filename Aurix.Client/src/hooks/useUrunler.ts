import { useCallback, useEffect, useState } from 'react'
import { useToast } from '../components/ui'
import type { Ayar, Maden, UrunGrubu, UrunListe } from '../models/Urun'
import {
  ayarlariGetir,
  madenleriGetir,
  urunGruplariniGetir,
  urunleriGetir,
  urunPasifYap,
} from '../services/UrunService'

export type UrunDurumFiltresi = 'aktif' | 'pasif' | 'tumu'

export function useUrunler() {
  const toast = useToast()
  const [liste, setListe] = useState<UrunListe[]>([])
  const [toplamKayit, setToplamKayit] = useState(0)
  const [sayfa, setSayfa] = useState(1)
  const [sayfaBoyutu] = useState(20)
  const [toplamSayfa, setToplamSayfa] = useState(0)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [arama, setArama] = useState('')
  const [aramaUygulanan, setAramaUygulanan] = useState('')
  const [tipFiltresi, setTipFiltresi] = useState('')
  const [grupFiltresi, setGrupFiltresi] = useState<number | ''>('')
  const [kategoriFiltresi, setKategoriFiltresi] = useState<number | ''>('')
  const [madenFiltresi, setMadenFiltresi] = useState<number | ''>('')
  const [ayarFiltresi, setAyarFiltresi] = useState<number | ''>('')
  const [durumFiltresi, setDurumFiltresi] = useState<UrunDurumFiltresi>('aktif')
  const [pasifId, setPasifId] = useState<number | null>(null)
  const [islemde, setIslemde] = useState(false)
  const [gruplar, setGruplar] = useState<UrunGrubu[]>([])
  const [madenler, setMadenler] = useState<Maden[]>([])
  const [ayarlar, setAyarlar] = useState<Ayar[]>([])

  useEffect(() => {
    void (async () => {
      try {
        const [g, m] = await Promise.all([urunGruplariniGetir(true), madenleriGetir(true)])
        setGruplar(g)
        setMadenler(m)
      } catch {
        /* filtreler opsiyonel */
      }
    })()
  }, [])

  useEffect(() => {
    void (async () => {
      try {
        const a = await ayarlariGetir(madenFiltresi === '' ? null : madenFiltresi, true)
        setAyarlar(a)
      } catch {
        setAyarlar([])
      }
    })()
  }, [madenFiltresi])

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      const aktifMi =
        durumFiltresi === 'aktif' ? true : durumFiltresi === 'pasif' ? false : null
      const sonuc = await urunleriGetir({
        arama: aramaUygulanan || undefined,
        urunTipi: tipFiltresi || undefined,
        urunGrubuId: grupFiltresi === '' ? undefined : grupFiltresi,
        kategoriId: kategoriFiltresi === '' ? undefined : kategoriFiltresi,
        madenId: madenFiltresi === '' ? undefined : madenFiltresi,
        ayarId: ayarFiltresi === '' ? undefined : ayarFiltresi,
        aktifMi,
        sayfa,
        sayfaBoyutu,
      })
      setListe(sonuc.veriler)
      setToplamKayit(sonuc.toplamKayit)
      setToplamSayfa(sonuc.toplamSayfa)
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Ürünler yüklenemedi.')
      setListe([])
    } finally {
      setYukleniyor(false)
    }
  }, [
    aramaUygulanan,
    tipFiltresi,
    grupFiltresi,
    kategoriFiltresi,
    madenFiltresi,
    ayarFiltresi,
    durumFiltresi,
    sayfa,
    sayfaBoyutu,
  ])

  useEffect(() => {
    void yukle()
  }, [yukle])

  useEffect(() => {
    const t = window.setTimeout(() => {
      setAramaUygulanan(arama.trim())
      setSayfa(1)
    }, 300)
    return () => window.clearTimeout(t)
  }, [arama])

  async function pasifYapOnayla() {
    if (pasifId == null || islemde) return
    setIslemde(true)
    setHata('')
    try {
      await urunPasifYap(pasifId)
      toast.basari('Ürün pasife alındı.')
      setPasifId(null)
      await yukle()
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'İşlem başarısız.')
    } finally {
      setIslemde(false)
    }
  }

  return {
    liste,
    toplamKayit,
    sayfa,
    setSayfa,
    toplamSayfa,
    sayfaBoyutu,
    yukleniyor,
    hata,
    arama,
    setArama,
    tipFiltresi,
    setTipFiltresi: (v: string) => {
      setTipFiltresi(v)
      setSayfa(1)
    },
    grupFiltresi,
    setGrupFiltresi: (v: number | '') => {
      setGrupFiltresi(v)
      setSayfa(1)
    },
    kategoriFiltresi,
    setKategoriFiltresi: (v: number | '') => {
      setKategoriFiltresi(v)
      setSayfa(1)
    },
    madenFiltresi,
    setMadenFiltresi: (v: number | '') => {
      setMadenFiltresi(v)
      setAyarFiltresi('')
      setSayfa(1)
    },
    ayarFiltresi,
    setAyarFiltresi: (v: number | '') => {
      setAyarFiltresi(v)
      setSayfa(1)
    },
    durumFiltresi,
    setDurumFiltresi: (v: UrunDurumFiltresi) => {
      setDurumFiltresi(v)
      setSayfa(1)
    },
    pasifId,
    setPasifId,
    islemde,
    pasifYapOnayla,
    yenile: yukle,
    gruplar,
    madenler,
    ayarlar,
  }
}

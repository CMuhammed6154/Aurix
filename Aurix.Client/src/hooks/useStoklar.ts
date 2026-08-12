import { useCallback, useEffect, useState } from 'react'
import { useToast } from '../components/ui'
import type { StokHareketListe, StokListe } from '../models/Stok'
import { stokHareketleriGetir, stoklariGetir } from '../services/StokService'

export type StokSekme = 'bakiye' | 'hareket'

export function useStoklar() {
  const toast = useToast()
  const [sekme, setSekme] = useState<StokSekme>('bakiye')
  const [liste, setListe] = useState<StokListe[]>([])
  const [hareketler, setHareketler] = useState<StokHareketListe[]>([])
  const [toplamKayit, setToplamKayit] = useState(0)
  const [sayfa, setSayfa] = useState(1)
  const [sayfaBoyutu] = useState(20)
  const [toplamSayfa, setToplamSayfa] = useState(0)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [arama, setArama] = useState('')
  const [aramaUygulanan, setAramaUygulanan] = useState('')
  const [subeFiltresi, setSubeFiltresi] = useState<number | ''>('')
  const [urunFiltresi, setUrunFiltresi] = useState<number | ''>('')
  const [hareketTipiFiltresi, setHareketTipiFiltresi] = useState('')
  const [baslangicTarihi, setBaslangicTarihi] = useState('')
  const [bitisTarihi, setBitisTarihi] = useState('')

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      if (sekme === 'bakiye') {
        const sonuc = await stoklariGetir({
          arama: aramaUygulanan || undefined,
          subeId: subeFiltresi === '' ? null : subeFiltresi,
          urunId: urunFiltresi === '' ? null : urunFiltresi,
          sayfa,
          sayfaBoyutu,
        })
        setListe(sonuc.veriler)
        setHareketler([])
        setToplamKayit(sonuc.toplamKayit)
        setToplamSayfa(sonuc.toplamSayfa)
      } else {
        const sonuc = await stokHareketleriGetir({
          subeId: subeFiltresi === '' ? null : subeFiltresi,
          urunId: urunFiltresi === '' ? null : urunFiltresi,
          hareketTipi: hareketTipiFiltresi || undefined,
          baslangicTarihi: baslangicTarihi || undefined,
          bitisTarihi: bitisTarihi || undefined,
          sayfa,
          sayfaBoyutu,
        })
        setHareketler(sonuc.veriler)
        setListe([])
        setToplamKayit(sonuc.toplamKayit)
        setToplamSayfa(sonuc.toplamSayfa)
      }
    } catch (e) {
      const mesaj = e instanceof Error ? e.message : 'Stok verisi yüklenemedi.'
      setHata(mesaj)
      setListe([])
      setHareketler([])
      setToplamKayit(0)
      setToplamSayfa(0)
      toast.error(mesaj)
    } finally {
      setYukleniyor(false)
    }
  }, [
    sekme,
    aramaUygulanan,
    subeFiltresi,
    urunFiltresi,
    hareketTipiFiltresi,
    baslangicTarihi,
    bitisTarihi,
    sayfa,
    sayfaBoyutu,
    toast,
  ])

  useEffect(() => {
    void yukle()
  }, [yukle])

  useEffect(() => {
    const t = window.setTimeout(() => {
      setAramaUygulanan(arama.trim())
      setSayfa(1)
    }, 350)
    return () => window.clearTimeout(t)
  }, [arama])

  const resetSayfa = <T,>(setter: (v: T) => void) => (v: T) => {
    setter(v)
    setSayfa(1)
  }

  return {
    sekme,
    setSekme: (v: StokSekme) => {
      setSekme(v)
      setSayfa(1)
    },
    liste,
    hareketler,
    toplamKayit,
    sayfa,
    setSayfa,
    toplamSayfa,
    yukleniyor,
    hata,
    arama,
    setArama,
    subeFiltresi,
    setSubeFiltresi: resetSayfa(setSubeFiltresi),
    urunFiltresi,
    setUrunFiltresi: resetSayfa(setUrunFiltresi),
    hareketTipiFiltresi,
    setHareketTipiFiltresi: resetSayfa(setHareketTipiFiltresi),
    baslangicTarihi,
    setBaslangicTarihi: resetSayfa(setBaslangicTarihi),
    bitisTarihi,
    setBitisTarihi: resetSayfa(setBitisTarihi),
    yenile: yukle,
  }
}

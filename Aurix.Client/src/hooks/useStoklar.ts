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
  const [hareketTipiFiltresi, setHareketTipiFiltresi] = useState('')

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      if (sekme === 'bakiye') {
        const sonuc = await stoklariGetir({
          arama: aramaUygulanan || undefined,
          subeId: subeFiltresi === '' ? null : subeFiltresi,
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
          hareketTipi: hareketTipiFiltresi || undefined,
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
  }, [sekme, aramaUygulanan, subeFiltresi, hareketTipiFiltresi, sayfa, sayfaBoyutu, toast])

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

  const setSube = (v: number | '') => {
    setSubeFiltresi(v)
    setSayfa(1)
  }

  const setHareketTipi = (v: string) => {
    setHareketTipiFiltresi(v)
    setSayfa(1)
  }

  const setSekmeVeSayfa = (v: StokSekme) => {
    setSekme(v)
    setSayfa(1)
  }

  return {
    sekme,
    setSekme: setSekmeVeSayfa,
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
    setSubeFiltresi: setSube,
    hareketTipiFiltresi,
    setHareketTipiFiltresi: setHareketTipi,
    yenile: yukle,
  }
}

import { useCallback, useEffect, useState } from 'react'
import type { TamirListe } from '../models/Tamir'
import { tamirleriGetir } from '../services/TamirService'

export function useTamirler() {
  const [liste, setListe] = useState<TamirListe[]>([])
  const [toplamKayit, setToplamKayit] = useState(0)
  const [sayfa, setSayfa] = useState(1)
  const [sayfaBoyutu] = useState(20)
  const [toplamSayfa, setToplamSayfa] = useState(0)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [arama, setArama] = useState('')
  const [aramaUygulanan, setAramaUygulanan] = useState('')
  const [durumFiltresi, setDurumFiltresi] = useState('')
  const [subeFiltresi, setSubeFiltresi] = useState<number | ''>('')
  const [kabulBaslangic, setKabulBaslangic] = useState('')
  const [kabulBitis, setKabulBitis] = useState('')

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      const sonuc = await tamirleriGetir({
        arama: aramaUygulanan || undefined,
        durum: durumFiltresi || undefined,
        subeId: subeFiltresi === '' ? undefined : subeFiltresi,
        kabulBaslangic: kabulBaslangic || undefined,
        kabulBitis: kabulBitis || undefined,
        sayfa,
        sayfaBoyutu,
      })
      setListe(sonuc.veriler)
      setToplamKayit(sonuc.toplamKayit)
      setToplamSayfa(sonuc.toplamSayfa)
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Tamir kayıtları yüklenemedi.')
      setListe([])
    } finally {
      setYukleniyor(false)
    }
  }, [
    aramaUygulanan,
    durumFiltresi,
    subeFiltresi,
    kabulBaslangic,
    kabulBitis,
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

  function filtreTemizle() {
    setArama('')
    setAramaUygulanan('')
    setDurumFiltresi('')
    setSubeFiltresi('')
    setKabulBaslangic('')
    setKabulBitis('')
    setSayfa(1)
  }

  const aktifFiltreSayisi =
    (aramaUygulanan ? 1 : 0) +
    (durumFiltresi ? 1 : 0) +
    (subeFiltresi !== '' ? 1 : 0) +
    (kabulBaslangic ? 1 : 0) +
    (kabulBitis ? 1 : 0)

  return {
    liste,
    toplamKayit,
    sayfa,
    setSayfa,
    toplamSayfa,
    yukleniyor,
    hata,
    arama,
    setArama,
    durumFiltresi,
    setDurumFiltresi: (v: string) => {
      setDurumFiltresi(v)
      setSayfa(1)
    },
    subeFiltresi,
    setSubeFiltresi: (v: number | '') => {
      setSubeFiltresi(v)
      setSayfa(1)
    },
    kabulBaslangic,
    setKabulBaslangic: (v: string) => {
      setKabulBaslangic(v)
      setSayfa(1)
    },
    kabulBitis,
    setKabulBitis: (v: string) => {
      setKabulBitis(v)
      setSayfa(1)
    },
    filtreTemizle,
    aktifFiltreSayisi,
    yenile: yukle,
  }
}

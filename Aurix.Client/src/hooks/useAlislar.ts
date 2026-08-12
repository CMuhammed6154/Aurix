import { useCallback, useEffect, useState } from 'react'
import type { CariListe } from '../models/Cari'
import type { AlisListe } from '../models/Alis'
import { carileriGetir } from '../services/CariService'
import { alislariGetir } from '../services/AlisService'

export function useAlislar() {
  const [liste, setListe] = useState<AlisListe[]>([])
  const [toplamKayit, setToplamKayit] = useState(0)
  const [sayfa, setSayfa] = useState(1)
  const [sayfaBoyutu] = useState(20)
  const [toplamSayfa, setToplamSayfa] = useState(0)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [arama, setArama] = useState('')
  const [aramaUygulanan, setAramaUygulanan] = useState('')
  const [alisNo, setAlisNo] = useState('')
  const [alisNoUygulanan, setAlisNoUygulanan] = useState('')
  const [cariFiltresi, setCariFiltresi] = useState<number | ''>('')
  const [subeFiltresi, setSubeFiltresi] = useState<number | ''>('')
  const [durumFiltresi, setDurumFiltresi] = useState('')
  const [baslangicTarihi, setBaslangicTarihi] = useState('')
  const [bitisTarihi, setBitisTarihi] = useState('')
  const [cariler, setCariler] = useState<CariListe[]>([])

  useEffect(() => {
    void (async () => {
      try {
        const c = await carileriGetir({
          aktifMi: true,
          tedarikciMi: true,
          sayfa: 1,
          sayfaBoyutu: 200,
        })
        setCariler(c.veriler)
      } catch {
        /* filtre listesi opsiyonel */
      }
    })()
  }, [])

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      const sonuc = await alislariGetir({
        arama: aramaUygulanan || undefined,
        alisNo: alisNoUygulanan || undefined,
        cariId: cariFiltresi === '' ? undefined : cariFiltresi,
        subeId: subeFiltresi === '' ? undefined : subeFiltresi,
        durum: durumFiltresi || undefined,
        baslangicTarihi: baslangicTarihi || undefined,
        bitisTarihi: bitisTarihi || undefined,
        sayfa,
        sayfaBoyutu,
      })
      setListe(sonuc.veriler)
      setToplamKayit(sonuc.toplamKayit)
      setToplamSayfa(sonuc.toplamSayfa)
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Alış kayıtları yüklenemedi.')
      setListe([])
    } finally {
      setYukleniyor(false)
    }
  }, [
    aramaUygulanan,
    alisNoUygulanan,
    cariFiltresi,
    subeFiltresi,
    durumFiltresi,
    baslangicTarihi,
    bitisTarihi,
    sayfa,
    sayfaBoyutu,
  ])

  useEffect(() => {
    void yukle()
  }, [yukle])

  useEffect(() => {
    const t = window.setTimeout(() => {
      setAramaUygulanan(arama.trim())
      setAlisNoUygulanan(alisNo.trim())
      setSayfa(1)
    }, 300)
    return () => window.clearTimeout(t)
  }, [arama, alisNo])

  function filtreTemizle() {
    setArama('')
    setAramaUygulanan('')
    setAlisNo('')
    setAlisNoUygulanan('')
    setCariFiltresi('')
    setSubeFiltresi('')
    setDurumFiltresi('')
    setBaslangicTarihi('')
    setBitisTarihi('')
    setSayfa(1)
  }

  const aktifFiltreSayisi =
    (aramaUygulanan ? 1 : 0) +
    (alisNoUygulanan ? 1 : 0) +
    (cariFiltresi !== '' ? 1 : 0) +
    (subeFiltresi !== '' ? 1 : 0) +
    (durumFiltresi ? 1 : 0) +
    (baslangicTarihi ? 1 : 0) +
    (bitisTarihi ? 1 : 0)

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
    alisNo,
    setAlisNo,
    cariFiltresi,
    setCariFiltresi: (v: number | '') => {
      setCariFiltresi(v)
      setSayfa(1)
    },
    subeFiltresi,
    setSubeFiltresi: (v: number | '') => {
      setSubeFiltresi(v)
      setSayfa(1)
    },
    durumFiltresi,
    setDurumFiltresi: (v: string) => {
      setDurumFiltresi(v)
      setSayfa(1)
    },
    baslangicTarihi,
    setBaslangicTarihi: (v: string) => {
      setBaslangicTarihi(v)
      setSayfa(1)
    },
    bitisTarihi,
    setBitisTarihi: (v: string) => {
      setBitisTarihi(v)
      setSayfa(1)
    },
    cariler,
    filtreTemizle,
    aktifFiltreSayisi,
    yenile: yukle,
  }
}

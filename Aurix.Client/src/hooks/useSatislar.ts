import { useCallback, useEffect, useState } from 'react'
import type { CariListe } from '../models/Cari'
import type { SatisListe } from '../models/Satis'
import { carileriGetir } from '../services/CariService'
import { satislariGetir } from '../services/SatisService'

export function useSatislar() {
  const [liste, setListe] = useState<SatisListe[]>([])
  const [toplamKayit, setToplamKayit] = useState(0)
  const [sayfa, setSayfa] = useState(1)
  const [sayfaBoyutu] = useState(20)
  const [toplamSayfa, setToplamSayfa] = useState(0)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [arama, setArama] = useState('')
  const [aramaUygulanan, setAramaUygulanan] = useState('')
  const [satisNo, setSatisNo] = useState('')
  const [satisNoUygulanan, setSatisNoUygulanan] = useState('')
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
          musteriMi: true,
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
      const sonuc = await satislariGetir({
        arama: aramaUygulanan || undefined,
        satisNo: satisNoUygulanan || undefined,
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
      setHata(e instanceof Error ? e.message : 'Satış kayıtları yüklenemedi.')
      setListe([])
    } finally {
      setYukleniyor(false)
    }
  }, [
    aramaUygulanan,
    satisNoUygulanan,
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
      setSatisNoUygulanan(satisNo.trim())
      setSayfa(1)
    }, 300)
    return () => window.clearTimeout(t)
  }, [arama, satisNo])

  function filtreTemizle() {
    setArama('')
    setAramaUygulanan('')
    setSatisNo('')
    setSatisNoUygulanan('')
    setCariFiltresi('')
    setSubeFiltresi('')
    setDurumFiltresi('')
    setBaslangicTarihi('')
    setBitisTarihi('')
    setSayfa(1)
  }

  const aktifFiltreSayisi =
    (aramaUygulanan ? 1 : 0) +
    (satisNoUygulanan ? 1 : 0) +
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
    satisNo,
    setSatisNo,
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

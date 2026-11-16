import { useCallback, useEffect, useState } from 'react'
import { useToast } from '../components/ui'
import type { BankaHareketListe, BankaHesapListe } from '../models/Banka'
import { bankaHareketleriGetir, bankaHesaplariGetir } from '../services/BankaService'

export type BankaSekme = 'hesaplar' | 'hareket'

export function useBankaHesaplari() {
  const toast = useToast()
  const [sekme, setSekme] = useState<BankaSekme>('hesaplar')
  const [liste, setListe] = useState<BankaHesapListe[]>([])
  const [hareketler, setHareketler] = useState<BankaHareketListe[]>([])
  const [toplamKayit, setToplamKayit] = useState(0)
  const [sayfa, setSayfa] = useState(1)
  const [sayfaBoyutu] = useState(20)
  const [toplamSayfa, setToplamSayfa] = useState(0)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [arama, setArama] = useState('')
  const [aramaUygulanan, setAramaUygulanan] = useState('')
  const [subeFiltresi, setSubeFiltresi] = useState<number | ''>('')
  const [hesapFiltresi, setHesapFiltresi] = useState<number | ''>('')
  const [paraBirimiFiltresi, setParaBirimiFiltresi] = useState('')
  const [hareketTipiFiltresi, setHareketTipiFiltresi] = useState('')
  const [baslangicTarihi, setBaslangicTarihi] = useState('')
  const [bitisTarihi, setBitisTarihi] = useState('')
  const [aktifMiFiltresi, setAktifMiFiltresi] = useState<boolean | ''>('')

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      if (sekme === 'hesaplar') {
        const sonuc = await bankaHesaplariGetir({
          arama: aramaUygulanan || undefined,
          subeId: subeFiltresi === '' ? null : subeFiltresi,
          paraBirimi: paraBirimiFiltresi || undefined,
          aktifMi: aktifMiFiltresi === '' ? null : aktifMiFiltresi,
          sayfa,
          sayfaBoyutu,
        })
        setListe(sonuc.veriler)
        setHareketler([])
        setToplamKayit(sonuc.toplamKayit)
        setToplamSayfa(sonuc.toplamSayfa)
      } else {
        const sonuc = await bankaHareketleriGetir({
          bankaHesapId: hesapFiltresi === '' ? null : hesapFiltresi,
          subeId: subeFiltresi === '' ? null : subeFiltresi,
          hareketTipi: hareketTipiFiltresi || undefined,
          paraBirimi: paraBirimiFiltresi || undefined,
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
      const mesaj = e instanceof Error ? e.message : 'Banka verisi yüklenemedi.'
      setHata(mesaj)
      setListe([])
      setHareketler([])
      setToplamKayit(0)
      setToplamSayfa(0)
      toast.hata(mesaj)
    } finally {
      setYukleniyor(false)
    }
  }, [
    sekme,
    aramaUygulanan,
    subeFiltresi,
    hesapFiltresi,
    paraBirimiFiltresi,
    hareketTipiFiltresi,
    baslangicTarihi,
    bitisTarihi,
    aktifMiFiltresi,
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
    setSekme: (v: BankaSekme) => {
      setSekme(v)
      setSayfa(1)
    },
    liste,
    hareketler,
    toplamKayit,
    sayfa,
    setSayfa,
    sayfaBoyutu,
    toplamSayfa,
    yukleniyor,
    hata,
    arama,
    setArama,
    subeFiltresi,
    setSubeFiltresi: resetSayfa(setSubeFiltresi),
    hesapFiltresi,
    setHesapFiltresi: resetSayfa(setHesapFiltresi),
    paraBirimiFiltresi,
    setParaBirimiFiltresi: resetSayfa(setParaBirimiFiltresi),
    hareketTipiFiltresi,
    setHareketTipiFiltresi: resetSayfa(setHareketTipiFiltresi),
    baslangicTarihi,
    setBaslangicTarihi: resetSayfa(setBaslangicTarihi),
    bitisTarihi,
    setBitisTarihi: resetSayfa(setBitisTarihi),
    aktifMiFiltresi,
    setAktifMiFiltresi: resetSayfa(setAktifMiFiltresi),
    yenile: yukle,
  }
}

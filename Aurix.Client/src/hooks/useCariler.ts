import { useCallback, useEffect, useState } from 'react'
import type { CariListe } from '../models/Cari'
import { carileriGetir, cariPasifYap, cariSil } from '../services/CariService'

export type CariDurumFiltresi = 'aktif' | 'pasif' | 'tumu'
export type CariTipFiltresi = '' | 'Kisi' | 'Firma'

export function useCariler() {
  const [liste, setListe] = useState<CariListe[]>([])
  const [toplamKayit, setToplamKayit] = useState(0)
  const [sayfa, setSayfa] = useState(1)
  const [sayfaBoyutu] = useState(20)
  const [toplamSayfa, setToplamSayfa] = useState(0)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [arama, setArama] = useState('')
  const [aramaUygulanan, setAramaUygulanan] = useState('')
  const [tipFiltresi, setTipFiltresi] = useState<CariTipFiltresi>('')
  const [durumFiltresi, setDurumFiltresi] = useState<CariDurumFiltresi>('aktif')
  const [pasifId, setPasifId] = useState<number | null>(null)
  const [silId, setSilId] = useState<number | null>(null)
  const [islemde, setIslemde] = useState(false)

  const yukle = useCallback(async () => {
    setYukleniyor(true)
    setHata('')
    try {
      const aktifMi =
        durumFiltresi === 'aktif' ? true : durumFiltresi === 'pasif' ? false : null
      const sonuc = await carileriGetir({
        arama: aramaUygulanan || undefined,
        cariTipi: tipFiltresi || undefined,
        aktifMi,
        sayfa,
        sayfaBoyutu,
      })
      setListe(sonuc.veriler)
      setToplamKayit(sonuc.toplamKayit)
      setToplamSayfa(sonuc.toplamSayfa)
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Cariler yüklenemedi.')
      setListe([])
    } finally {
      setYukleniyor(false)
    }
  }, [aramaUygulanan, tipFiltresi, durumFiltresi, sayfa, sayfaBoyutu])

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

  function tipDegistir(v: CariTipFiltresi) {
    setTipFiltresi(v)
    setSayfa(1)
  }

  function durumDegistir(v: CariDurumFiltresi) {
    setDurumFiltresi(v)
    setSayfa(1)
  }

  async function pasifYapOnayla() {
    if (pasifId == null) return
    setIslemde(true)
    setHata('')
    setBasari('')
    try {
      await cariPasifYap(pasifId)
      setBasari('Cari pasife alındı.')
      setPasifId(null)
      await yukle()
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'İşlem başarısız.')
    } finally {
      setIslemde(false)
    }
  }

  async function silOnayla() {
    if (silId == null) return
    setIslemde(true)
    setHata('')
    setBasari('')
    try {
      await cariSil(silId)
      setBasari('Cari silindi.')
      setSilId(null)
      await yukle()
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Silme başarısız.')
      setSilId(null)
    } finally {
      setIslemde(false)
    }
  }

  return {
    liste,
    toplamKayit,
    sayfa,
    setSayfa,
    sayfaBoyutu,
    toplamSayfa,
    yukleniyor,
    hata,
    basari,
    arama,
    setArama,
    tipFiltresi,
    tipDegistir,
    durumFiltresi,
    durumDegistir,
    pasifId,
    setPasifId,
    silId,
    setSilId,
    islemde,
    pasifYapOnayla,
    silOnayla,
    yenile: yukle,
  }
}

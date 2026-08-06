import { useCallback, useEffect, useState } from 'react'
import { useNavigate, useParams, useSearchParams } from 'react-router-dom'
import type { FirmaDetay as FirmaDetayVeri } from '../models/FirmaDetay'
import type { SistemLog } from '../models/SistemLog'
import { firmaAktifYap, firmaDetayGetir, firmaPasifYap, firmaSil } from '../services/FirmaServisi'
import { lisansPasifYap } from '../services/LisansServisi'
import { firmaLoglariGetir } from '../services/LogService'

export type FirmaDetaySekme = 'genel' | 'lisans' | 'subeler' | 'gecmis'

export const FIRMA_DETAY_SEKMELER: { id: FirmaDetaySekme; etiket: string }[] = [
  { id: 'genel', etiket: 'Genel Bilgi' },
  { id: 'lisans', etiket: 'Lisans' },
  { id: 'subeler', etiket: 'Şubeler' },
  { id: 'gecmis', etiket: 'İşlem Geçmişi' },
]

function sekmeGecerliMi(deger: string | null): deger is FirmaDetaySekme {
  return (
    deger === 'genel' ||
    deger === 'lisans' ||
    deger === 'subeler' ||
    deger === 'gecmis'
  )
}

export function useFirmaDetay() {
  const navigate = useNavigate()
  const { id } = useParams()
  const [searchParams, setSearchParams] = useSearchParams()
  const firmaId = id ? Number(id) : NaN

  const sekmeParam = searchParams.get('sekme')
  const baslangicSekme: FirmaDetaySekme = sekmeGecerliMi(sekmeParam) ? sekmeParam : 'genel'

  const [sekme, setSekme] = useState<FirmaDetaySekme>(baslangicSekme)
  const [firma, setFirma] = useState<FirmaDetayVeri | null>(null)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [islemde, setIslemde] = useState(false)
  const [silOnay, setSilOnay] = useState(false)

  const [loglar, setLoglar] = useState<SistemLog[]>([])
  const [logYukleniyor, setLogYukleniyor] = useState(false)
  const [seciliLog, setSeciliLog] = useState<SistemLog | null>(null)

  const loglariYukle = useCallback(async () => {
    if (Number.isNaN(firmaId)) return
    try {
      setLogYukleniyor(true)
      setLoglar(await firmaLoglariGetir(firmaId, 200))
    } catch {
      setLoglar([])
    } finally {
      setLogYukleniyor(false)
    }
  }, [firmaId])

  useEffect(() => {
    if (Number.isNaN(firmaId)) {
      setHata('Geçersiz firma.')
      setYukleniyor(false)
      return
    }

    let iptal = false

    async function yukle() {
      try {
        setYukleniyor(true)
        setHata('')
        const veri = await firmaDetayGetir(firmaId)
        if (!iptal) setFirma(veri)
      } catch {
        if (!iptal) {
          setHata('Firma detayı yüklenemedi.')
          setFirma(null)
        }
      } finally {
        if (!iptal) setYukleniyor(false)
      }
    }

    void yukle()
    return () => {
      iptal = true
    }
  }, [firmaId])

  useEffect(() => {
    if (sekme === 'gecmis') void loglariYukle()
  }, [sekme, loglariYukle])

  useEffect(() => {
    if (sekmeGecerliMi(sekmeParam)) setSekme(sekmeParam)
  }, [sekmeParam])

  function sekmeDegistir(yeni: FirmaDetaySekme) {
    setSekme(yeni)
    setSearchParams(yeni === 'genel' ? {} : { sekme: yeni })
  }

  async function detayiYenile() {
    const yenilenen = await firmaDetayGetir(firmaId)
    setFirma(yenilenen)
  }

  async function lisansPasifEt(lisansId: number) {
    try {
      setHata('')
      setBasari('')
      setIslemde(true)
      await lisansPasifYap(lisansId)
      await detayiYenile()
      setBasari('Lisans pasif yapıldı.')
    } catch {
      setHata('Lisans pasif yapılamadı.')
    } finally {
      setIslemde(false)
    }
  }

  async function pasifYap() {
    if (!firma) return
    try {
      setIslemde(true)
      setHata('')
      setBasari('')
      await firmaPasifYap(firma.Id)
      await detayiYenile()
      setBasari('Firma pasif yapıldı.')
    } catch {
      setHata('Firma pasif yapılamadı.')
    } finally {
      setIslemde(false)
    }
  }

  async function aktifYap() {
    if (!firma) return
    try {
      setIslemde(true)
      setHata('')
      setBasari('')
      await firmaAktifYap(firma.Id)
      await detayiYenile()
      setBasari('Firma aktif yapıldı.')
    } catch {
      setHata('Firma aktif yapılamadı.')
    } finally {
      setIslemde(false)
    }
  }

  async function silOnayla() {
    if (!firma) return
    try {
      setIslemde(true)
      setHata('')
      setBasari('')
      const sonuc = await firmaSil(firma.Id)
      setSilOnay(false)
      navigate('/yonetim/firmalar', {
        replace: true,
        state: {
          basari: sonuc.veritabaniAdi
            ? `${sonuc.mesaj} DB: ${sonuc.veritabaniAdi}`
            : sonuc.mesaj,
        },
      })
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Firma silinemedi.')
      setSilOnay(false)
    } finally {
      setIslemde(false)
    }
  }

  function duzenle() {
    if (!firma) return
    navigate(`/yonetim/firmalar/duzenle/${firma.Id}`)
  }

  function lisansEkle() {
    if (!firma) return
    navigate(`/yonetim/lisanslar/yeni?firmaId=${firma.Id}`)
  }

  function lisansDuzenle(lisansId: number) {
    if (!firma) return
    navigate(`/yonetim/lisanslar/duzenle/${lisansId}?donusFirma=${firma.Id}`)
  }

  const aktifLisans = firma
    ? (firma.Lisanslar.find((l) => l.AktifMi) ?? firma.Lisanslar[0])
    : undefined

  return {
    firma,
    yukleniyor,
    hata,
    basari,
    islemde,
    sekme,
    sekmeDegistir,
    loglar,
    logYukleniyor,
    seciliLog,
    setSeciliLog,
    aktifLisans,
    duzenle,
    lisansEkle,
    lisansDuzenle,
    lisansPasifEt,
    pasifYap,
    aktifYap,
    silOnay,
    setSilOnay,
    silOnayla,
  }
}

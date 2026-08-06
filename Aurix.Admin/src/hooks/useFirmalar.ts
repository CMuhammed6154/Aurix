import { useCallback, useEffect, useState } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { firmaGirisAdresi, type DurumFiltresi, SAYFA_BOYUTU } from '../components/firma/firmaYardimci'
import type { Firma } from '../models/Firma'
import { firmaAktifYap, firmaPasifYap, firmaSil, firmalariSayfaliGetir } from '../services/FirmaServisi'

export function useFirmalar() {
  const navigate = useNavigate()
  const [searchParams] = useSearchParams()
  const [firmalar, setFirmalar] = useState<Firma[]>([])
  const [toplamKayit, setToplamKayit] = useState(0)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [arama, setArama] = useState(searchParams.get('q') ?? '')
  const [aramaGecikmeli, setAramaGecikmeli] = useState(arama)
  const [durumFiltresi, setDurumFiltresi] = useState<DurumFiltresi>('tumu')
  const [sayfa, setSayfa] = useState(1)
  const [silId, setSilId] = useState<number | null>(null)
  const [silIslemde, setSilIslemde] = useState(false)

  useEffect(() => {
    const t = window.setTimeout(() => setAramaGecikmeli(arama), 300)
    return () => window.clearTimeout(t)
  }, [arama])

  useEffect(() => {
    const q = searchParams.get('q')
    if (q !== null) setArama(q)
  }, [searchParams])

  useEffect(() => {
    setSayfa(1)
  }, [aramaGecikmeli, durumFiltresi])

  const listeyiYukle = useCallback(async () => {
    try {
      setYukleniyor(true)
      setHata('')
      const aktifMi =
        durumFiltresi === 'aktif' ? true : durumFiltresi === 'pasif' ? false : undefined
      const sonuc = await firmalariSayfaliGetir({
        sayfa,
        sayfaBoyutu: SAYFA_BOYUTU,
        arama: aramaGecikmeli.trim() || undefined,
        aktifMi,
      })
      setFirmalar(sonuc.veriler)
      setToplamKayit(sonuc.toplamKayit)
    } catch {
      setHata('Firmalar yüklenemedi. API çalışıyor mu kontrol edin.')
    } finally {
      setYukleniyor(false)
    }
  }, [sayfa, aramaGecikmeli, durumFiltresi])

  useEffect(() => {
    let iptal = false
    void (async () => {
      try {
        setYukleniyor(true)
        setHata('')
        const aktifMi =
          durumFiltresi === 'aktif' ? true : durumFiltresi === 'pasif' ? false : undefined
        const sonuc = await firmalariSayfaliGetir({
          sayfa,
          sayfaBoyutu: SAYFA_BOYUTU,
          arama: aramaGecikmeli.trim() || undefined,
          aktifMi,
        })
        if (!iptal) {
          setFirmalar(sonuc.veriler)
          setToplamKayit(sonuc.toplamKayit)
        }
      } catch {
        if (!iptal) {
          setHata('Firmalar yüklenemedi. API çalışıyor mu kontrol edin.')
        }
      } finally {
        if (!iptal) {
          setYukleniyor(false)
        }
      }
    })()
    return () => {
      iptal = true
    }
  }, [sayfa, aramaGecikmeli, durumFiltresi])

  async function pasifYap(id: number) {
    try {
      setHata('')
      setBasari('')
      await firmaPasifYap(id)
      setBasari('Firma pasif yapıldı.')
      await listeyiYukle()
    } catch {
      setHata('Firma pasif yapılamadı.')
    }
  }

  async function aktifYap(id: number) {
    try {
      setHata('')
      setBasari('')
      await firmaAktifYap(id)
      setBasari('Firma aktif yapıldı.')
      await listeyiYukle()
    } catch {
      setHata('Firma aktif yapılamadı.')
    }
  }

  async function silOnayla() {
    if (silId == null) return
    try {
      setSilIslemde(true)
      setHata('')
      setBasari('')
      const sonuc = await firmaSil(silId)
      setSilId(null)
      setBasari(
        sonuc.veritabaniAdi
          ? `${sonuc.mesaj} DB: ${sonuc.veritabaniAdi}`
          : sonuc.mesaj,
      )
      await listeyiYukle()
    } catch (e) {
      setHata(e instanceof Error ? e.message : 'Firma silinemedi.')
      setSilId(null)
    } finally {
      setSilIslemde(false)
    }
  }

  function firmaGirisi(altAlanAdi: string) {
    window.open(firmaGirisAdresi(altAlanAdi), '_blank', 'noopener,noreferrer')
  }

  function detayaGit(id: number) {
    navigate(`/yonetim/firmalar/detay/${id}`)
  }

  function duzenlemeyeGit(id: number) {
    navigate(`/yonetim/firmalar/duzenle/${id}`)
  }

  const silinecekFirma = silId != null ? firmalar.find((f) => f.Id === silId) : undefined

  return {
    firmalar,
    toplamKayit,
    yukleniyor,
    hata,
    basari,
    arama,
    setArama,
    durumFiltresi,
    setDurumFiltresi,
    sayfa,
    setSayfa,
    pasifYap,
    aktifYap,
    silId,
    setSilId,
    silIslemde,
    silOnayla,
    silinecekFirma,
    firmaGirisi,
    detayaGit,
    duzenlemeyeGit,
  }
}

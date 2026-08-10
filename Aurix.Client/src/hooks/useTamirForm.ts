import { useCallback, useEffect, useState, type FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import { useToast } from '../components/ui'
import { useAuth } from '../auth/AuthContext'
import type { CariListe } from '../models/Cari'
import type { UrunListe } from '../models/Urun'
import type { Tamir, TamirGuncelle, TamirOlustur } from '../models/Tamir'
import { tamirKapaliMi } from '../models/Tamir'
import { carileriGetir } from '../services/CariService'
import { urunleriGetir } from '../services/UrunService'
import {
  tamirGetir,
  tamirGuncelle,
  tamirOlustur,
  tamirTarihGun,
} from '../services/TamirService'

export type TamirFormState = {
  CariId: number | ''
  UrunId: number | ''
  SubeId: number | ''
  KabulTarihi: string
  TeslimAlmaAciklamasi: string
  YapilacakIslem: string
  TahminiTeslimTarihi: string
  Maliyet: string
  MusteriFiyati: string
  Aciklama: string
}

function bugun(): string {
  return new Date().toISOString().slice(0, 10)
}

function bosForm(subeId?: number): TamirFormState {
  return {
    CariId: '',
    UrunId: '',
    SubeId: subeId && subeId > 0 ? subeId : '',
    KabulTarihi: bugun(),
    TeslimAlmaAciklamasi: '',
    YapilacakIslem: '',
    TahminiTeslimTarihi: '',
    Maliyet: '',
    MusteriFiyati: '',
    Aciklama: '',
  }
}

function kayittanForm(t: Tamir): TamirFormState {
  return {
    CariId: t.CariId,
    UrunId: t.UrunId,
    SubeId: t.SubeId,
    KabulTarihi: tamirTarihGun(t.KabulTarihi) || bugun(),
    TeslimAlmaAciklamasi: t.TeslimAlmaAciklamasi,
    YapilacakIslem: t.YapilacakIslem,
    TahminiTeslimTarihi: tamirTarihGun(t.TahminiTeslimTarihi),
    Maliyet: t.Maliyet != null ? String(t.Maliyet) : '',
    MusteriFiyati: t.MusteriFiyati != null ? String(t.MusteriFiyati) : '',
    Aciklama: t.Aciklama,
  }
}

function sayiOku(v: string): number | null {
  if (!v.trim()) return null
  const n = Number(v.replace(',', '.'))
  return Number.isFinite(n) ? n : null
}

export function useTamirForm(tamirId?: number) {
  const navigate = useNavigate()
  const toast = useToast()
  const { oturum, aktifSube } = useAuth()
  const duzenlemeMi = tamirId != null && tamirId > 0

  const [form, setForm] = useState<TamirFormState>(() => bosForm(aktifSube?.SubeId))
  const [tamirNo, setTamirNo] = useState('')
  const [durum, setDurum] = useState('Beklemede')
  const [yukleniyor, setYukleniyor] = useState(duzenlemeMi)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState('')
  const [alanHatalari, setAlanHatalari] = useState<Record<string, string>>({})
  const [cariler, setCariler] = useState<CariListe[]>([])
  const [urunler, setUrunler] = useState<UrunListe[]>([])

  const subeler = oturum?.Subeler ?? []

  useEffect(() => {
    void (async () => {
      try {
        const [c, u] = await Promise.all([
          carileriGetir({ aktifMi: true, musteriMi: true, sayfa: 1, sayfaBoyutu: 100 }),
          urunleriGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 100 }),
        ])
        setCariler(c.veriler)
        setUrunler(u.veriler)
      } catch {
        /* seçim listeleri opsiyonel */
      }
    })()
  }, [])

  useEffect(() => {
    if (!duzenlemeMi || !tamirId) return
    void (async () => {
      setYukleniyor(true)
      setHata('')
      try {
        const t = await tamirGetir(tamirId)
        if (tamirKapaliMi(t.Durum)) {
          navigate(`/firma/tamir/${tamirId}`, { replace: true })
          return
        }
        setForm(kayittanForm(t))
        setTamirNo(t.TamirNo)
        setDurum(t.Durum)
      } catch (e) {
        setHata(e instanceof Error ? e.message : 'Tamir yüklenemedi.')
      } finally {
        setYukleniyor(false)
      }
    })()
  }, [duzenlemeMi, tamirId, navigate])

  const alanGuncelle = useCallback(<K extends keyof TamirFormState>(alan: K, deger: TamirFormState[K]) => {
    setForm((onceki) => ({ ...onceki, [alan]: deger }))
    setAlanHatalari((onceki) => {
      if (!onceki[alan]) return onceki
      const sonraki = { ...onceki }
      delete sonraki[alan]
      return sonraki
    })
  }, [])

  function dogrula(): boolean {
    const hatalar: Record<string, string> = {}
    if (!duzenlemeMi) {
      if (!form.CariId) hatalar.CariId = 'Müşteri zorunludur.'
      if (!form.UrunId) hatalar.UrunId = 'Ürün zorunludur.'
      if (!form.SubeId) hatalar.SubeId = 'Şube zorunludur.'
    }
    if (!form.KabulTarihi) hatalar.KabulTarihi = 'Kabul tarihi zorunludur.'
    if (
      form.TahminiTeslimTarihi &&
      form.KabulTarihi &&
      form.TahminiTeslimTarihi < form.KabulTarihi
    ) {
      hatalar.TahminiTeslimTarihi = 'Tahmini teslim tarihi kabul tarihinden önce olamaz.'
    }
    const maliyet = sayiOku(form.Maliyet)
    if (form.Maliyet && maliyet == null) hatalar.Maliyet = 'Geçersiz tutar.'
    if (maliyet != null && maliyet < 0) hatalar.Maliyet = 'Maliyet negatif olamaz.'
    const musteri = sayiOku(form.MusteriFiyati)
    if (form.MusteriFiyati && musteri == null) hatalar.MusteriFiyati = 'Geçersiz tutar.'
    if (musteri != null && musteri < 0) hatalar.MusteriFiyati = 'Müşteri fiyatı negatif olamaz.'
    setAlanHatalari(hatalar)
    return Object.keys(hatalar).length === 0
  }

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    if (kaydediliyor || !dogrula()) return
    setKaydediliyor(true)
    setHata('')
    try {
      if (duzenlemeMi && tamirId) {
        const dto: TamirGuncelle = {
          KabulTarihi: form.KabulTarihi,
          TeslimAlmaAciklamasi: form.TeslimAlmaAciklamasi,
          YapilacakIslem: form.YapilacakIslem,
          TahminiTeslimTarihi: form.TahminiTeslimTarihi || null,
          Maliyet: sayiOku(form.Maliyet),
          MusteriFiyati: sayiOku(form.MusteriFiyati),
          Aciklama: form.Aciklama,
        }
        const kayit = await tamirGuncelle(tamirId, dto)
        toast.basari('Tamir kaydı güncellendi.')
        navigate(`/firma/tamir/${kayit.Id}`)
      } else {
        const dto: TamirOlustur = {
          CariId: Number(form.CariId),
          UrunId: Number(form.UrunId),
          SubeId: Number(form.SubeId),
          KabulTarihi: form.KabulTarihi,
          TeslimAlmaAciklamasi: form.TeslimAlmaAciklamasi,
          YapilacakIslem: form.YapilacakIslem,
          TahminiTeslimTarihi: form.TahminiTeslimTarihi || null,
          Maliyet: sayiOku(form.Maliyet),
          MusteriFiyati: sayiOku(form.MusteriFiyati),
          Aciklama: form.Aciklama,
        }
        const kayit = await tamirOlustur(dto)
        toast.basari('Tamir kaydı oluşturuldu.')
        navigate(`/firma/tamir/${kayit.Id}`)
      }
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kayıt başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  function iptal() {
    if (duzenlemeMi && tamirId) navigate(`/firma/tamir/${tamirId}`)
    else navigate('/firma/tamir')
  }

  return {
    form,
    tamirNo,
    durum,
    duzenlemeMi,
    yukleniyor,
    kaydediliyor,
    hata,
    alanHatalari,
    cariler,
    urunler,
    subeler,
    alanGuncelle,
    kaydet,
    iptal,
  }
}

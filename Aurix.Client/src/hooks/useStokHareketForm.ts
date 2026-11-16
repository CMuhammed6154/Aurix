import { useCallback, useEffect, useState } from 'react'
import { useToast } from '../components/ui'
import type { StokHareketManuel, StokHareketModu, StokTransfer } from '../models/Stok'
import { stokBakiyeGetir, stokCikisYap, stokGirisYap, stokTransferYap } from '../services/StokService'

export type StokHareketFormState = {
  SubeId: number | ''
  HedefSubeId: number | ''
  UrunId: number | ''
  Miktar: string
  Gram: string
  HasGram: string
  HareketTarihi: string
  Aciklama: string
  /** Yalnızca giriş modunda kullanılır (C-18); boşsa ağırlıklı ortalama maliyet değişmez. */
  BirimMaliyet: string
}

function bugun(): string {
  return new Date().toISOString().slice(0, 10)
}

export function bosStokHareketForm(varsayilanSubeId?: number | null): StokHareketFormState {
  return {
    SubeId: varsayilanSubeId && varsayilanSubeId > 0 ? varsayilanSubeId : '',
    HedefSubeId: '',
    UrunId: '',
    Miktar: '',
    Gram: '',
    HasGram: '',
    HareketTarihi: bugun(),
    Aciklama: '',
    BirimMaliyet: '',
  }
}

function sayiOku(v: string): number | null {
  const t = v.trim().replace(',', '.')
  if (!t) return null
  const n = Number(t)
  return Number.isFinite(n) ? n : NaN
}

export function useStokHareketForm(
  modu: StokHareketModu | null,
  varsayilanSubeId?: number | null,
  onYukleme?: { subeId?: number; urunId?: number },
  acilisAnahtari = 0,
) {
  const toast = useToast()
  const [form, setForm] = useState<StokHareketFormState>(() => bosStokHareketForm(varsayilanSubeId))
  const [mevcutMiktar, setMevcutMiktar] = useState<number | null>(null)
  const [mevcutGram, setMevcutGram] = useState<number | null>(null)
  const [mevcutHasGram, setMevcutHasGram] = useState<number | null>(null)
  const [bakiyeYukleniyor, setBakiyeYukleniyor] = useState(false)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState('')
  const [alanHatalari, setAlanHatalari] = useState<Record<string, string>>({})

  const sifirla = useCallback(
    (yukle?: { subeId?: number; urunId?: number }) => {
      const temel = bosStokHareketForm(varsayilanSubeId)
      if (yukle?.subeId) temel.SubeId = yukle.subeId
      if (yukle?.urunId) temel.UrunId = yukle.urunId
      setForm(temel)
      setMevcutMiktar(null)
      setMevcutGram(null)
      setMevcutHasGram(null)
      setHata('')
      setAlanHatalari({})
    },
    [varsayilanSubeId],
  )

  useEffect(() => {
    if (!modu) return
    sifirla(onYukleme)
  }, [modu, acilisAnahtari, sifirla, onYukleme])

  useEffect(() => {
    if (!modu || (modu !== 'cikis' && modu !== 'transfer')) {
      setMevcutMiktar(null)
      setMevcutGram(null)
      setMevcutHasGram(null)
      return
    }
    if (form.SubeId === '' || form.UrunId === '') {
      setMevcutMiktar(null)
      setMevcutGram(null)
      setMevcutHasGram(null)
      return
    }

    let iptal = false
    setBakiyeYukleniyor(true)
    void (async () => {
      try {
        const b = await stokBakiyeGetir(form.SubeId as number, form.UrunId as number)
        if (iptal) return
        setMevcutMiktar(b.Miktar)
        setMevcutGram(b.Gram ?? null)
        setMevcutHasGram(b.HasGram ?? null)
      } catch {
        if (iptal) return
        setMevcutMiktar(null)
        setMevcutGram(null)
        setMevcutHasGram(null)
      } finally {
        if (!iptal) setBakiyeYukleniyor(false)
      }
    })()

    return () => {
      iptal = true
    }
  }, [modu, form.SubeId, form.UrunId])

  const alanAyarla = <K extends keyof StokHareketFormState>(alan: K, deger: StokHareketFormState[K]) => {
    setForm((onceki) => ({ ...onceki, [alan]: deger }))
    setAlanHatalari((onceki) => {
      if (!onceki[alan]) return onceki
      const kopya = { ...onceki }
      delete kopya[alan]
      return kopya
    })
  }

  const ortakDogrula = () => {
    const hatalar: Record<string, string> = {}
    if (form.SubeId === '') hatalar.SubeId = modu === 'transfer' ? 'Kaynak şube seçiniz.' : 'Şube seçiniz.'
    if (modu === 'transfer') {
      if (form.HedefSubeId === '') hatalar.HedefSubeId = 'Hedef şube seçiniz.'
      else if (form.HedefSubeId === form.SubeId) hatalar.HedefSubeId = 'Kaynak ve hedef şube aynı olamaz.'
    }
    if (form.UrunId === '') hatalar.UrunId = 'Ürün seçiniz.'

    const miktar = sayiOku(form.Miktar)
    if (miktar === null || Number.isNaN(miktar) || miktar <= 0) {
      hatalar.Miktar = 'Miktar sıfırdan büyük olmalıdır.'
    }

    const gram = sayiOku(form.Gram)
    if (form.Gram.trim() && (gram === null || Number.isNaN(gram) || gram < 0)) {
      hatalar.Gram = 'Gram negatif olamaz.'
    }

    const hasGram = sayiOku(form.HasGram)
    if (form.HasGram.trim() && (hasGram === null || Number.isNaN(hasGram) || hasGram < 0)) {
      hatalar.HasGram = 'Has gram negatif olamaz.'
    }

    if (
      form.HasGram.trim() &&
      hasGram != null &&
      !Number.isNaN(hasGram) &&
      (!form.Gram.trim() || gram === null)
    ) {
      hatalar.Gram = 'Has gram girildiğinde gram zorunludur.'
    }

    if (
      gram != null &&
      !Number.isNaN(gram) &&
      hasGram != null &&
      !Number.isNaN(hasGram) &&
      hasGram > gram
    ) {
      hatalar.HasGram = 'Has gram, gram değerinden büyük olamaz.'
    }

    if (!form.HareketTarihi) {
      hatalar.HareketTarihi = 'İşlem tarihi zorunludur.'
    }

    const birimMaliyet = sayiOku(form.BirimMaliyet)
    if (form.BirimMaliyet.trim() && (birimMaliyet === null || Number.isNaN(birimMaliyet) || birimMaliyet < 0)) {
      hatalar.BirimMaliyet = 'Birim maliyet negatif olamaz.'
    }

    setAlanHatalari(hatalar)
    if (Object.keys(hatalar).length > 0) return null

    return {
      miktar: miktar as number,
      gram: form.Gram.trim() ? (gram as number) : null,
      hasGram: form.HasGram.trim() ? (hasGram as number) : null,
      birimMaliyet: form.BirimMaliyet.trim() ? (birimMaliyet as number) : null,
    }
  }

  const kaydet = async (): Promise<boolean> => {
    if (!modu) return false
    const ortak = ortakDogrula()
    if (!ortak) return false

    setKaydediliyor(true)
    setHata('')
    try {
      if (modu === 'transfer') {
        const dto: StokTransfer = {
          KaynakSubeId: form.SubeId as number,
          HedefSubeId: form.HedefSubeId as number,
          UrunId: form.UrunId as number,
          Miktar: ortak.miktar,
          Gram: ortak.gram,
          HasGram: ortak.hasGram,
          HareketTarihi: form.HareketTarihi,
          Aciklama: form.Aciklama,
        }
        await stokTransferYap(dto)
        toast.basari('Şube transferi kaydedildi.')
      } else {
        const dto: StokHareketManuel = {
          SubeId: form.SubeId as number,
          UrunId: form.UrunId as number,
          Miktar: ortak.miktar,
          Gram: ortak.gram,
          HasGram: ortak.hasGram,
          HareketTarihi: form.HareketTarihi,
          Aciklama: form.Aciklama,
          BirimMaliyet: modu === 'giris' ? ortak.birimMaliyet : null,
        }
        if (modu === 'giris') {
          await stokGirisYap(dto)
          toast.basari('Stok girişi kaydedildi.')
        } else {
          await stokCikisYap(dto)
          toast.basari('Stok çıkışı kaydedildi.')
        }
      }
      return true
    } catch (e) {
      const mesaj = e instanceof Error ? e.message : 'İşlem kaydedilemedi.'
      setHata(mesaj)
      toast.hata(mesaj)
      return false
    } finally {
      setKaydediliyor(false)
    }
  }

  return {
    form,
    alanAyarla,
    mevcutMiktar,
    mevcutGram,
    mevcutHasGram,
    bakiyeYukleniyor,
    kaydediliyor,
    hata,
    alanHatalari,
    sifirla,
    kaydet,
  }
}

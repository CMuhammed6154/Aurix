import { useCallback, useEffect, useMemo, useState, type FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import { useToast } from '../components/ui'
import { useAuth } from '../auth/AuthContext'
import type { CariListe } from '../models/Cari'
import type { KasaListe } from '../models/Kasa'
import type { Satis, SatisGuncelle, SatisKalemOlustur, SatisOdemeOlustur, SatisOlustur } from '../models/Satis'
import { satisKalemSatirToplami, satisTaslakMi } from '../models/Satis'
import type { Ayar, UrunListe } from '../models/Urun'
import { carileriGetir } from '../services/CariService'
import { kasalariGetir } from '../services/KasaService'
import {
  satisGetir,
  satisGuncelle,
  satisOlustur,
  satisTamamla,
  satisTarihGun,
} from '../services/SatisService'
import { ayarlariGetir, urunleriGetir } from '../services/UrunService'
import { fiyatiBelirle } from '../services/FiyatListesiService'

export type SatisKalemFormSatir = {
  UrunId: number | ''
  Miktar: string
  Gram: string
  HasGram: string
  BirimFiyat: string
  IndirimTutari: string
  KdvOrani: string
  IscilikTutari: string
  TasMaliyeti: string
  DigerMaliyet: string
}

export type SatisOdemeFormSatir = {
  OdemeTipi: string
  KasaId: number | ''
  Tutar: string
  Aciklama: string
}

export type SatisFormState = {
  CariId: number | ''
  SatisTarihi: string
  ParaBirimi: string
  IndirimTutari: string
  Aciklama: string
  Kalemler: SatisKalemFormSatir[]
  Odemeler: SatisOdemeFormSatir[]
}

function bugun(): string {
  return new Date().toISOString().slice(0, 10)
}

function bosKalem(): SatisKalemFormSatir {
  return {
    UrunId: '',
    Miktar: '1',
    Gram: '',
    HasGram: '',
    BirimFiyat: '',
    IndirimTutari: '0',
    KdvOrani: '',
    IscilikTutari: '',
    TasMaliyeti: '',
    DigerMaliyet: '',
  }
}

function bosOdeme(): SatisOdemeFormSatir {
  return { OdemeTipi: 'Nakit', KasaId: '', Tutar: '', Aciklama: '' }
}

function bosForm(): SatisFormState {
  return {
    CariId: '',
    SatisTarihi: bugun(),
    ParaBirimi: 'TRY',
    IndirimTutari: '0',
    Aciklama: '',
    Kalemler: [bosKalem()],
    Odemeler: [bosOdeme()],
  }
}

function sayiOku(v: string): number | null {
  if (!v.trim()) return null
  const n = Number(v.replace(',', '.'))
  return Number.isFinite(n) ? n : null
}

function sayiZorunlu(v: string, varsayilan = 0): number {
  const n = sayiOku(v)
  return n == null ? varsayilan : n
}

function kayittanForm(s: Satis): SatisFormState {
  return {
    CariId: s.CariId ?? '',
    SatisTarihi: satisTarihGun(s.SatisTarihi) || bugun(),
    ParaBirimi: s.ParaBirimi || 'TRY',
    IndirimTutari: String(s.IndirimTutari ?? 0),
    Aciklama: s.Aciklama ?? '',
    Kalemler:
      s.Kalemler.length > 0
        ? s.Kalemler.map((k) => ({
            UrunId: k.UrunId,
            Miktar: String(k.Miktar),
            Gram: k.Gram != null ? String(k.Gram) : '',
            HasGram: k.HasGram != null ? String(k.HasGram) : '',
            BirimFiyat: String(k.BirimFiyat),
            IndirimTutari: String(k.IndirimTutari ?? 0),
            KdvOrani: k.KdvOrani != null ? String(k.KdvOrani) : '',
            IscilikTutari: String(k.IscilikTutari ?? 0),
            TasMaliyeti: String(k.TasMaliyeti ?? 0),
            DigerMaliyet: String(k.DigerMaliyet ?? 0),
          }))
        : [bosKalem()],
    Odemeler:
      s.Odemeler.length > 0
        ? s.Odemeler.map((o) => ({
            OdemeTipi: o.OdemeTipi || 'Nakit',
            KasaId: o.KasaId,
            Tutar: String(o.Tutar),
            Aciklama: o.Aciklama ?? '',
          }))
        : [bosOdeme()],
  }
}

function kalemDto(k: SatisKalemFormSatir): SatisKalemOlustur {
  return {
    UrunId: Number(k.UrunId),
    Miktar: sayiZorunlu(k.Miktar, 0),
    Gram: sayiOku(k.Gram),
    HasGram: sayiOku(k.HasGram),
    BirimFiyat: sayiZorunlu(k.BirimFiyat, 0),
    IndirimTutari: sayiZorunlu(k.IndirimTutari, 0),
    KdvOrani: sayiOku(k.KdvOrani),
    IscilikTutari: sayiOku(k.IscilikTutari),
    TasMaliyeti: sayiZorunlu(k.TasMaliyeti, 0),
    DigerMaliyet: sayiZorunlu(k.DigerMaliyet, 0),
  }
}

function odemeDto(o: SatisOdemeFormSatir): SatisOdemeOlustur {
  return {
    OdemeTipi: o.OdemeTipi || 'Nakit',
    KasaId: Number(o.KasaId),
    Tutar: sayiZorunlu(o.Tutar, 0),
    Aciklama: o.Aciklama || null,
  }
}

export function useSatisForm(satisId?: number) {
  const navigate = useNavigate()
  const toast = useToast()
  const { oturum } = useAuth()
  const duzenlemeMi = satisId != null && satisId > 0

  const [form, setForm] = useState<SatisFormState>(bosForm)
  const [satisNo, setSatisNo] = useState('')
  const [durum, setDurum] = useState('Taslak')
  const [yukleniyor, setYukleniyor] = useState(duzenlemeMi)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState('')
  const [alanHatalari, setAlanHatalari] = useState<Record<string, string>>({})
  const [cariler, setCariler] = useState<CariListe[]>([])
  const [urunler, setUrunler] = useState<UrunListe[]>([])
  const [kasalar, setKasalar] = useState<KasaListe[]>([])
  const [ayarlar, setAyarlar] = useState<Ayar[]>([])
  const [fiyatKaynaklari, setFiyatKaynaklari] = useState<Record<number, string>>({})

  useEffect(() => {
    void (async () => {
      try {
        const [c, u, k, a] = await Promise.all([
          carileriGetir({ aktifMi: true, musteriMi: true, sayfa: 1, sayfaBoyutu: 200 }),
          urunleriGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 200 }),
          kasalariGetir({ aktifMi: true, sayfa: 1, sayfaBoyutu: 200 }),
          ayarlariGetir(null, true),
        ])
        setCariler(c.veriler)
        setUrunler(u.veriler)
        setKasalar(k.veriler)
        setAyarlar(a)
      } catch {
        /* seçim listeleri opsiyonel */
      }
    })()
  }, [])

  useEffect(() => {
    if (!duzenlemeMi || !satisId) return
    void (async () => {
      setYukleniyor(true)
      setHata('')
      try {
        const s = await satisGetir(satisId)
        if (!satisTaslakMi(s.Durum)) {
          navigate(`/firma/satis/${satisId}`, { replace: true })
          return
        }
        setForm(kayittanForm(s))
        setSatisNo(s.SatisNo)
        setDurum(s.Durum)
      } catch (e) {
        setHata(e instanceof Error ? e.message : 'Satış yüklenemedi.')
      } finally {
        setYukleniyor(false)
      }
    })()
  }, [duzenlemeMi, satisId, navigate])

  const araToplam = useMemo(
    () =>
      form.Kalemler.reduce((acc, k) => {
        const miktar = sayiZorunlu(k.Miktar, 0)
        const birim = sayiZorunlu(k.BirimFiyat, 0)
        const indirim = sayiZorunlu(k.IndirimTutari, 0)
        const iscilik = sayiZorunlu(k.IscilikTutari, 0)
        const tas = sayiZorunlu(k.TasMaliyeti, 0)
        const diger = sayiZorunlu(k.DigerMaliyet, 0)
        return acc + satisKalemSatirToplami(miktar, birim, indirim, iscilik, tas, diger)
      }, 0),
    [form.Kalemler],
  )

  const belgeIndirim = sayiZorunlu(form.IndirimTutari, 0)
  const genelToplam = Math.max(0, araToplam - belgeIndirim)

  const odemeToplam = useMemo(
    () => form.Odemeler.reduce((acc, o) => acc + sayiZorunlu(o.Tutar, 0), 0),
    [form.Odemeler],
  )

  const alanGuncelle = useCallback(<K extends keyof SatisFormState>(alan: K, deger: SatisFormState[K]) => {
    setForm((onceki) => ({ ...onceki, [alan]: deger }))
    setAlanHatalari((onceki) => {
      if (!onceki[alan as string]) return onceki
      const sonraki = { ...onceki }
      delete sonraki[alan as string]
      return sonraki
    })
  }, [])

  function kalemGuncelle(index: number, alan: keyof SatisKalemFormSatir, deger: string | number) {
    setForm((onceki) => {
      const kalemler = onceki.Kalemler.map((k, i) =>
        i === index ? { ...k, [alan]: deger } : k,
      )
      return { ...onceki, Kalemler: kalemler }
    })
  }

  /**
   * Ürün seçildiğinde: işçilik varsayılanını doldurur ve C7 merkezi fiyat belirleme servisinden
   * (müşteri fiyat listesi / özel fiyat / firma varsayılanı / standart öncelik sırası) geçerli
   * fiyatı getirir. Satır boşsa (kullanıcı henüz elle fiyat girmediyse) Birim Fiyatı otomatik
   * doldurur ve kaynağını (hangi kurala göre oluştuğunu) kaynakEtiketleri'ne yazar.
   */
  async function kalemUrunSecildi(index: number, urunId: number) {
    kalemGuncelle(index, 'UrunId', urunId)
    setFiyatKaynaklari((onceki) => {
      const sonraki = { ...onceki }
      delete sonraki[index]
      return sonraki
    })

    const urun = urunler.find((u) => u.Id === urunId)
    if (urun?.IscilikTutari != null && !form.Kalemler[index]?.IscilikTutari) {
      kalemGuncelle(index, 'IscilikTutari', String(urun.IscilikTutari))
    }

    try {
      const sonuc = await fiyatiBelirle({
        UrunId: urunId,
        CariId: form.CariId === '' ? null : Number(form.CariId),
      })
      setForm((onceki) => {
        const kalem = onceki.Kalemler[index]
        if (!kalem || kalem.UrunId !== urunId) return onceki
        const kalemler = onceki.Kalemler.map((k, i) =>
          i === index && !k.BirimFiyat ? { ...k, BirimFiyat: String(sonuc.Fiyat) } : k,
        )
        return { ...onceki, Kalemler: kalemler }
      })
      setFiyatKaynaklari((onceki) => ({ ...onceki, [index]: sonuc.KaynakEtiketi }))
    } catch {
      /* fiyat önerisi opsiyonel — alınamazsa kullanıcı elle girer */
    }
  }

  function kalemEkle() {
    setForm((onceki) => ({ ...onceki, Kalemler: [...onceki.Kalemler, bosKalem()] }))
  }

  function kalemSil(index: number) {
    setForm((onceki) => {
      if (onceki.Kalemler.length <= 1) return onceki
      return { ...onceki, Kalemler: onceki.Kalemler.filter((_, i) => i !== index) }
    })
  }

  function odemeGuncelle(index: number, alan: keyof SatisOdemeFormSatir, deger: string | number) {
    setForm((onceki) => {
      const odemeler = onceki.Odemeler.map((o, i) =>
        i === index ? { ...o, [alan]: deger } : o,
      )
      return { ...onceki, Odemeler: odemeler }
    })
  }

  function odemeEkle() {
    setForm((onceki) => ({ ...onceki, Odemeler: [...onceki.Odemeler, bosOdeme()] }))
  }

  function odemeSil(index: number) {
    setForm((onceki) => {
      if (onceki.Odemeler.length <= 1) return onceki
      return { ...onceki, Odemeler: onceki.Odemeler.filter((_, i) => i !== index) }
    })
  }

  function dogrula(tamamla: boolean): boolean {
    const hatalar: Record<string, string> = {}
    if (!form.SatisTarihi) hatalar.SatisTarihi = 'Satış tarihi zorunludur.'
    if (!duzenlemeMi && !form.ParaBirimi) hatalar.ParaBirimi = 'Para birimi zorunludur.'

    const aktifKalemler = form.Kalemler.filter((k) => k.UrunId !== '')
    if (aktifKalemler.length === 0) hatalar.Kalemler = 'En az bir kalem ekleyin.'

    form.Kalemler.forEach((k, i) => {
      if (k.UrunId === '' && !k.BirimFiyat && !k.Miktar) return
      if (!k.UrunId) hatalar[`Kalem_${i}_UrunId`] = 'Ürün seçin.'
      const miktar = sayiOku(k.Miktar)
      if (miktar == null || miktar <= 0) hatalar[`Kalem_${i}_Miktar`] = 'Miktar > 0 olmalı.'
      const birim = sayiOku(k.BirimFiyat)
      if (birim == null || birim < 0) hatalar[`Kalem_${i}_BirimFiyat`] = 'Birim fiyat geçersiz.'
      const indirim = sayiOku(k.IndirimTutari)
      if (k.IndirimTutari && (indirim == null || indirim < 0)) {
        hatalar[`Kalem_${i}_IndirimTutari`] = 'İndirim geçersiz.'
      }
      const gram = sayiOku(k.Gram)
      const hasGram = sayiOku(k.HasGram)
      if (k.Gram && (gram == null || gram < 0)) hatalar[`Kalem_${i}_Gram`] = 'Gram geçersiz.'
      if (k.HasGram && (hasGram == null || hasGram < 0)) {
        hatalar[`Kalem_${i}_HasGram`] = 'Has gram geçersiz.'
      }
      if (k.HasGram && !k.Gram) {
        hatalar[`Kalem_${i}_Gram`] = 'Has gram girildiğinde gram zorunludur.'
      }
      if (gram != null && hasGram != null && hasGram > gram) {
        hatalar[`Kalem_${i}_HasGram`] = 'Has gram, gram değerinden büyük olamaz.'
      }
      const iscilik = sayiOku(k.IscilikTutari)
      if (k.IscilikTutari && (iscilik == null || iscilik < 0)) {
        hatalar[`Kalem_${i}_IscilikTutari`] = 'İşçilik tutarı geçersiz.'
      }
      const tasMaliyeti = sayiOku(k.TasMaliyeti)
      if (k.TasMaliyeti && (tasMaliyeti == null || tasMaliyeti < 0)) {
        hatalar[`Kalem_${i}_TasMaliyeti`] = 'Taş maliyeti geçersiz.'
      }
      const digerMaliyet = sayiOku(k.DigerMaliyet)
      if (k.DigerMaliyet && (digerMaliyet == null || digerMaliyet < 0)) {
        hatalar[`Kalem_${i}_DigerMaliyet`] = 'Diğer maliyet geçersiz.'
      }
    })

    const aktifOdemeler = form.Odemeler.filter((o) => o.KasaId !== '' || o.Tutar.trim())
    const cariVar = form.CariId !== '' && Number(form.CariId) > 0
    if (tamamla && aktifOdemeler.length === 0 && !cariVar) {
      hatalar.Odemeler = 'Tamamlama için en az bir ödeme girin (veya cari seçerek veresiye bırakın).'
    }
    if (tamamla && cariVar && odemeToplam > genelToplam + 0.0001) {
      hatalar.Odemeler = 'Ödeme toplamı genel toplamı aşamaz.'
    }
    if (tamamla && !cariVar && aktifOdemeler.length > 0 && Math.abs(odemeToplam - genelToplam) > 0.009) {
      hatalar.Odemeler = 'Cari seçilmeden ödeme toplamı genel toplam ile eşit olmalıdır.'
    }

    form.Odemeler.forEach((o, i) => {
      if (o.KasaId === '' && !o.Tutar.trim()) return
      if (!o.KasaId) hatalar[`Odeme_${i}_KasaId`] = 'Kasa seçin.'
      const tutar = sayiOku(o.Tutar)
      if (tutar == null || tutar <= 0) hatalar[`Odeme_${i}_Tutar`] = 'Tutar > 0 olmalı.'
    })

    const belgeInd = sayiOku(form.IndirimTutari)
    if (form.IndirimTutari && (belgeInd == null || belgeInd < 0)) {
      hatalar.IndirimTutari = 'Belge indirimi geçersiz.'
    }

    if (!duzenlemeMi) {
      const subeId = oturum?.AktifSubeId
      if (!subeId || subeId <= 0) hatalar.SubeId = 'Aktif şube seçili değil.'
    }

    setAlanHatalari(hatalar)
    return Object.keys(hatalar).length === 0
  }

  function dtoKalemler(): SatisKalemOlustur[] {
    return form.Kalemler.filter((k) => k.UrunId !== '').map(kalemDto)
  }

  function dtoOdemeler(): SatisOdemeOlustur[] {
    return form.Odemeler.filter((o) => o.KasaId !== '' && o.Tutar.trim()).map(odemeDto)
  }

  async function kaydet(tamamla: boolean, e?: FormEvent) {
    e?.preventDefault()
    if (kaydediliyor || !dogrula(tamamla)) return
    setKaydediliyor(true)
    setHata('')
    try {
      if (duzenlemeMi && satisId) {
        const dto: SatisGuncelle = {
          CariId: form.CariId === '' ? null : Number(form.CariId),
          SatisTarihi: form.SatisTarihi,
          IndirimTutari: sayiZorunlu(form.IndirimTutari, 0),
          Aciklama: form.Aciklama,
          Kalemler: dtoKalemler(),
          Odemeler: dtoOdemeler(),
        }
        const kayit = await satisGuncelle(satisId, dto)
        if (tamamla) {
          const tamam = await satisTamamla(kayit.Id)
          toast.basari('Satış kaydedildi ve tamamlandı.')
          navigate(`/firma/satis/${tamam.Id}`)
        } else {
          toast.basari('Satış taslak olarak kaydedildi.')
          navigate(`/firma/satis/${kayit.Id}`)
        }
      } else {
        const subeId = oturum?.AktifSubeId
        if (!subeId || subeId <= 0) {
          setHata('Aktif şube seçili değil.')
          return
        }
        const dto: SatisOlustur = {
          SubeId: subeId,
          CariId: form.CariId === '' ? null : Number(form.CariId),
          SatisTarihi: form.SatisTarihi,
          ParaBirimi: form.ParaBirimi,
          IndirimTutari: sayiZorunlu(form.IndirimTutari, 0),
          Aciklama: form.Aciklama,
          Tamamla: tamamla,
          Kalemler: dtoKalemler(),
          Odemeler: dtoOdemeler(),
        }
        const kayit = await satisOlustur(dto)
        toast.basari(tamamla ? 'Satış oluşturuldu ve tamamlandı.' : 'Satış taslak olarak kaydedildi.')
        navigate(`/firma/satis/${kayit.Id}`)
      }
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kayıt başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  function iptal() {
    if (duzenlemeMi && satisId) navigate(`/firma/satis/${satisId}`)
    else navigate('/firma/satis')
  }

  return {
    form,
    satisNo,
    durum,
    duzenlemeMi,
    yukleniyor,
    kaydediliyor,
    hata,
    alanHatalari,
    cariler,
    urunler,
    kasalar,
    ayarlar,
    fiyatKaynaklari,
    araToplam,
    genelToplam,
    odemeToplam,
    alanGuncelle,
    kalemGuncelle,
    kalemUrunSecildi,
    kalemEkle,
    kalemSil,
    odemeGuncelle,
    odemeEkle,
    odemeSil,
    kaydet,
    iptal,
  }
}

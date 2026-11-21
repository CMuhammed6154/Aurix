import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { useToast } from '../components/ui'
import type {
  Ayar,
  Birim,
  Maden,
  Marka,
  TasTanim,
  UrunBarkodOlustur,
  UrunBilesenOlustur,
  UrunFormSekme,
  UrunGrubu,
  UrunListe,
  UrunMaliyetFiyat,
  UrunOlustur,
  UrunTasOlustur,
  UrunSertifikaOlustur,
} from '../models/Urun'
import { urunTasBilgisiUygunMu } from '../models/Urun'
import {
  ayarlariGetir,
  birimleriGetir,
  madenleriGetir,
  markalariGetir,
  tasTurleriniGetir,
  urunFiyatHesapla,
  urunGetir,
  urunGruplariniGetir,
  urunGuncelle,
  urunOlustur,
} from '../services/UrunService'

const bosForm: UrunOlustur = {
  UrunAdi: '',
  UrunTipi: 'Taki',
  UrunGrubuId: null,
  KategoriId: null,
  MarkaId: null,
  BirimId: null,
  MadenId: null,
  AyarId: null,
  Gram: null,
  IscilikTuru: '',
  IscilikTutari: null,
  BrutGram: null,
  DigerBilesenGram: 0,
  FireHesapTipi: 'Yok',
  FireDegeri: null,
  FireAsamasi: 'Yok',
  TasMaliyeti: 0,
  DigerMaliyet: 0,
  SatisFiyatiTipi: 'Sabit',
  SatisFiyatiDegeri: null,
  Aciklama: '',
  Model: '',
  Koleksiyon: '',
  Uretici: '',
  GorselDosyaId: null,
  GorselAdi: null,
  AnaUrunId: null,
  VaryantEtiketi: '',
  Barkodlar: [],
  Taslar: [],
  Bilesenler: [],
  Sertifikalar: [],
}

export type UrunFormAlanHatalari = Partial<Record<'UrunAdi' | 'UrunTipi', string>>

function dogrula(form: UrunOlustur): UrunFormAlanHatalari {
  const hatalar: UrunFormAlanHatalari = {}
  if (!form.UrunAdi.trim()) {
    hatalar.UrunAdi = 'Ürün adı zorunludur.'
  }
  if (!form.UrunTipi.trim()) {
    hatalar.UrunTipi = 'Ürün tipi seçiniz.'
  }
  return hatalar
}

export function useUrunForm(urunId?: number) {
  const navigate = useNavigate()
  const toast = useToast()
  const [searchParams] = useSearchParams()
  const duzenlemeMi = urunId != null && urunId > 0
  const [form, setForm] = useState<UrunOlustur>(bosForm)
  const [urunNo, setUrunNo] = useState('')
  const [sekme, setSekme] = useState<UrunFormSekme>('genel')
  const [yukleniyor, setYukleniyor] = useState(duzenlemeMi)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState('')
  const [alanHatalari, setAlanHatalari] = useState<UrunFormAlanHatalari>({})
  const [gruplar, setGruplar] = useState<UrunGrubu[]>([])
  const [madenler, setMadenler] = useState<Maden[]>([])
  const [ayarlar, setAyarlar] = useState<Ayar[]>([])
  const [birimler, setBirimler] = useState<Birim[]>([])
  const [markalar, setMarkalar] = useState<Marka[]>([])
  const [tasTurleri, setTasTurleri] = useState<TasTanim[]>([])
  const [fiyatOnizleme, setFiyatOnizleme] = useState<UrunMaliyetFiyat | null>(null)
  const [fiyatHesaplaniyor, setFiyatHesaplaniyor] = useState(false)
  const [fiyatHata, setFiyatHata] = useState('')
  const [anaUrunAdi, setAnaUrunAdi] = useState<string | null>(null)
  const [anaUrunNo, setAnaUrunNo] = useState<string | null>(null)
  const [varyantlar, setVaryantlar] = useState<UrunListe[]>([])

  useEffect(() => {
    void (async () => {
      try {
        const [g, m, b, mk, t] = await Promise.all([
          urunGruplariniGetir(null),
          madenleriGetir(true),
          birimleriGetir(true),
          markalariGetir(null),
          tasTurleriniGetir(true),
        ])
        setGruplar(g)
        setMadenler(m)
        setBirimler(b)
        setMarkalar(mk)
        setTasTurleri(t)
      } catch {
        /* tanım listeleri boş kalabilir */
      }
    })()
  }, [])

  useEffect(() => {
    void (async () => {
      try {
        const a = await ayarlariGetir(form.MadenId ?? null, true)
        setAyarlar(a)
      } catch {
        setAyarlar([])
      }
    })()
  }, [form.MadenId])

  useEffect(() => {
    if (!duzenlemeMi) {
      const anaUrunIdParam = Number(searchParams.get('anaUrunId') ?? '')
      const varyantMi = Number.isFinite(anaUrunIdParam) && anaUrunIdParam > 0
      setForm({
        ...bosForm,
        AnaUrunId: varyantMi ? anaUrunIdParam : null,
      })
      setAnaUrunAdi(varyantMi ? searchParams.get('anaUrunAdi') : null)
      setAnaUrunNo(varyantMi ? searchParams.get('anaUrunNo') : null)
      setVaryantlar([])
      setUrunNo('')
      setSekme('genel')
      setAlanHatalari({})
      setYukleniyor(false)
      return
    }

    let iptal = false
    ;(async () => {
      setYukleniyor(true)
      setHata('')
      try {
        const detay = await urunGetir(urunId!)
        if (iptal) return
        const u = detay.Urun
        setUrunNo(u.UrunNo)
        setAnaUrunAdi(u.AnaUrunAdi ?? null)
        setAnaUrunNo(u.AnaUrunNo ?? null)
        setForm({
          UrunAdi: u.UrunAdi,
          UrunTipi: u.UrunTipi,
          UrunGrubuId: u.UrunGrubuId,
          KategoriId: u.KategoriId,
          MarkaId: u.MarkaId,
          BirimId: u.BirimId,
          MadenId: u.MadenId,
          AyarId: u.AyarId,
          Gram: u.Gram,
          IscilikTuru: u.IscilikTuru,
          IscilikTutari: u.IscilikTutari,
          BrutGram: u.BrutGram,
          DigerBilesenGram: u.DigerBilesenGram ?? 0,
          FireHesapTipi: u.FireHesapTipi,
          FireDegeri: u.FireDegeri,
          FireAsamasi: u.FireAsamasi,
          TasMaliyeti: u.TasMaliyeti,
          DigerMaliyet: u.DigerMaliyet,
          SatisFiyatiTipi: u.SatisFiyatiTipi,
          SatisFiyatiDegeri: u.SatisFiyatiDegeri,
          Aciklama: u.Aciklama,
          Model: u.Model,
          Koleksiyon: u.Koleksiyon,
          Uretici: u.Uretici,
          GorselDosyaId: u.GorselDosyaId,
          GorselAdi: u.GorselAdi,
          AnaUrunId: u.AnaUrunId,
          VaryantEtiketi: u.VaryantEtiketi,
          Barkodlar: detay.Barkodlar.map((b) => ({
            Barkod: b.Barkod,
            BarkodTipi: b.BarkodTipi,
            AktifMi: b.AktifMi,
          })),
          Taslar: detay.Taslar.map((t) => ({
            TasId: t.TasId,
            Adet: t.Adet,
            Karat: t.Karat,
            Renk: t.Renk,
            Berraklik: t.Berraklik,
            Kesim: t.Kesim,
            Aciklama: t.Aciklama,
          })),
          Bilesenler: (detay.Bilesenler ?? []).map((b) => ({
            BilesenTuru: b.BilesenTuru,
            Aciklama: b.Aciklama,
            Agirlik: b.Agirlik,
            Adet: b.Adet,
            BirimId: b.BirimId,
            BirimMaliyet: b.BirimMaliyet,
          })),
          Sertifikalar: (detay.Sertifikalar ?? []).map((s) => ({
            SertifikaNo: s.SertifikaNo,
            SertifikaTuru: s.SertifikaTuru,
            SertifikaKurumu: s.SertifikaKurumu,
            SertifikaTarihi: s.SertifikaTarihi
              ? String(s.SertifikaTarihi).slice(0, 10)
              : null,
            Aciklama: s.Aciklama,
            DosyaId: s.DosyaId,
            BelgeAdi: s.BelgeAdi,
            AktifMi: s.AktifMi,
          })),
        })
        setVaryantlar(u.AnaUrunId ? [] : detay.Varyantlar ?? [])
      } catch (e) {
        if (!iptal) setHata(e instanceof Error ? e.message : 'Ürün yüklenemedi.')
      } finally {
        if (!iptal) setYukleniyor(false)
      }
    })()

    return () => {
      iptal = true
    }
  }, [duzenlemeMi, urunId, searchParams])

  function alanGuncelle<K extends keyof UrunOlustur>(alan: K, deger: UrunOlustur[K]) {
    setForm((onceki) => {
      const sonraki = { ...onceki, [alan]: deger }
      if (alan === 'MadenId') {
        sonraki.AyarId = null
      }
      if (alan === 'UrunTipi' && !urunTasBilgisiUygunMu(String(deger ?? ''))) {
        sonraki.Taslar = []
      }
      return sonraki
    })
    if (alan === 'UrunAdi' || alan === 'UrunTipi') {
      const hataAlani: keyof UrunFormAlanHatalari = alan
      setAlanHatalari((o) => {
        if (!o[hataAlani]) return o
        const kopya = { ...o }
        delete kopya[hataAlani]
        return kopya
      })
    }
  }

  function barkodlariAyarla(barkodlar: UrunBarkodOlustur[]) {
    setForm((o) => ({ ...o, Barkodlar: barkodlar }))
  }

  function taslariAyarla(taslar: UrunTasOlustur[]) {
    setForm((o) => ({ ...o, Taslar: taslar }))
  }

  function bilesenleriAyarla(bilesenler: UrunBilesenOlustur[]) {
    setForm((o) => ({ ...o, Bilesenler: bilesenler }))
  }

  function sertifikalariAyarla(sertifikalar: UrunSertifikaOlustur[]) {
    setForm((o) => ({ ...o, Sertifikalar: sertifikalar }))
  }

  function yeniVaryantEkle() {
    if (!duzenlemeMi) return
    const q = new URLSearchParams({
      anaUrunId: String(urunId),
      anaUrunAdi: form.UrunAdi,
      anaUrunNo: urunNo,
    })
    navigate(`/firma/urunler/yeni?${q}`)
  }

  function varyantGoster(id: number) {
    navigate(`/firma/urunler/${id}`)
  }

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    if (kaydediliyor) return

    const hatalar = dogrula(form)
    setAlanHatalari(hatalar)
    if (Object.keys(hatalar).length > 0) {
      setSekme('genel')
      setHata('Lütfen zorunlu alanları kontrol edin.')
      return
    }

    setKaydediliyor(true)
    setHata('')
    try {
      if (duzenlemeMi) {
        await urunGuncelle(urunId!, form)
        toast.basari('Ürün güncellendi.')
        navigate(`/firma/urunler/${urunId}`)
      } else {
        const kayit = await urunOlustur(form)
        toast.basari('Ürün oluşturuldu.')
        navigate(`/firma/urunler/${kayit.Id}`)
      }
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kayıt başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  function iptal() {
    if (duzenlemeMi) navigate(`/firma/urunler/${urunId}`)
    else navigate('/firma/urunler')
  }

  async function fiyatiOnizle() {
    if (!duzenlemeMi) return
    setFiyatHesaplaniyor(true)
    setFiyatHata('')
    try {
      const sonuc = await urunFiyatHesapla(urunId!)
      setFiyatOnizleme(sonuc)
    } catch (e) {
      setFiyatHata(e instanceof Error ? e.message : 'Fiyat hesaplanamadı.')
      setFiyatOnizleme(null)
    } finally {
      setFiyatHesaplaniyor(false)
    }
  }

  return {
    form,
    urunNo,
    sekme,
    setSekme,
    alanGuncelle,
    barkodlariAyarla,
    taslariAyarla,
    bilesenleriAyarla,
    sertifikalariAyarla,
    yukleniyor,
    kaydediliyor,
    hata,
    alanHatalari,
    duzenlemeMi,
    kaydet,
    iptal,
    gruplar,
    madenler,
    ayarlar,
    birimler,
    markalar,
    tasTurleri,
    anaUrunAdi,
    anaUrunNo,
    varyantlar,
    yeniVaryantEkle,
    varyantGoster,
    fiyatOnizleme,
    fiyatHesaplaniyor,
    fiyatHata,
    fiyatiOnizle,
  }
}

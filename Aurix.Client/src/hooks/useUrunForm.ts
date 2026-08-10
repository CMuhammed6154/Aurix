import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import { useToast } from '../components/ui'
import type {
  Ayar,
  Birim,
  Maden,
  Marka,
  TasTanim,
  UrunBarkodOlustur,
  UrunFormSekme,
  UrunGrubu,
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
  urunGetir,
  urunGruplariniGetir,
  urunGuncelle,
  urunOlustur,
} from '../services/UrunService'

const bosForm: UrunOlustur = {
  UrunAdi: '',
  UrunTipi: 'Taki',
  UrunGrubuId: null,
  MarkaId: null,
  BirimId: null,
  MadenId: null,
  AyarId: null,
  Gram: null,
  HasGram: null,
  IscilikTuru: '',
  IscilikTutari: null,
  Aciklama: '',
  MuhasebeKodu: '',
  DisSistemId: '',
  EntegrasyonDurumu: 'Eslesmedi',
  Barkodlar: [],
  Taslar: [],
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

  useEffect(() => {
    void (async () => {
      try {
        const [g, m, b, mk, t] = await Promise.all([
          urunGruplariniGetir(true),
          madenleriGetir(true),
          birimleriGetir(true),
          markalariGetir(true),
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
      setForm(bosForm)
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
        setForm({
          UrunAdi: u.UrunAdi,
          UrunTipi: u.UrunTipi,
          UrunGrubuId: u.UrunGrubuId,
          MarkaId: u.MarkaId,
          BirimId: u.BirimId,
          MadenId: u.MadenId,
          AyarId: u.AyarId,
          Gram: u.Gram,
          HasGram: u.HasGram,
          IscilikTuru: u.IscilikTuru,
          IscilikTutari: u.IscilikTutari,
          Aciklama: u.Aciklama,
          MuhasebeKodu: u.MuhasebeKodu,
          DisSistemId: u.DisSistemId,
          EntegrasyonDurumu: u.EntegrasyonDurumu || 'Eslesmedi',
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
      } catch (e) {
        if (!iptal) setHata(e instanceof Error ? e.message : 'Ürün yüklenemedi.')
      } finally {
        if (!iptal) setYukleniyor(false)
      }
    })()

    return () => {
      iptal = true
    }
  }, [duzenlemeMi, urunId])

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

  function sertifikalariAyarla(sertifikalar: UrunSertifikaOlustur[]) {
    setForm((o) => ({ ...o, Sertifikalar: sertifikalar }))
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

  return {
    form,
    urunNo,
    sekme,
    setSekme,
    alanGuncelle,
    barkodlariAyarla,
    taslariAyarla,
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
  }
}

import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import type { CariFormSekme, CariOlustur } from '../models/Cari'
import { cariGetir, cariGuncelle, cariOlustur } from '../services/CariService'

const bosForm: CariOlustur = {
  CariTipi: 'Kisi',
  MusteriMi: true,
  TedarikciMi: false,
  AdSoyad: '',
  FirmaAdi: '',
  Unvan: '',
  KisaAdi: '',
  VergiDairesi: '',
  VergiNumarasi: '',
  TcKimlikNo: '',
  Telefon: '',
  Telefon2: '',
  Email: '',
  WebSitesi: '',
  MuhasebeKodu: '',
  DisSistemId: '',
  EntegrasyonDurumu: 'Eslesmedi',
  CariGrubu: '',
  OzelKod1: '',
  OzelKod2: '',
  RiskLimiti: null,
  VadeGun: null,
  Aciklama: '',
}

export function useCariForm(cariId?: number) {
  const navigate = useNavigate()
  const duzenlemeMi = cariId != null && cariId > 0
  const [form, setForm] = useState<CariOlustur>(bosForm)
  const [cariNo, setCariNo] = useState('')
  const [sekme, setSekme] = useState<CariFormSekme>('genel')
  const [yukleniyor, setYukleniyor] = useState(duzenlemeMi)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState('')

  useEffect(() => {
    if (!duzenlemeMi) {
      setForm(bosForm)
      setCariNo('')
      setSekme('genel')
      setYukleniyor(false)
      return
    }

    let iptal = false
    ;(async () => {
      setYukleniyor(true)
      setHata('')
      try {
        const detay = await cariGetir(cariId!)
        if (iptal) return
        const c = detay.Cari
        setCariNo(c.CariNo)
        setForm({
          CariTipi: c.CariTipi,
          MusteriMi: c.MusteriMi,
          TedarikciMi: c.TedarikciMi,
          AdSoyad: c.AdSoyad,
          FirmaAdi: c.FirmaAdi,
          Unvan: c.Unvan,
          KisaAdi: c.KisaAdi,
          VergiDairesi: c.VergiDairesi,
          VergiNumarasi: c.VergiNumarasi,
          TcKimlikNo: c.TcKimlikNo,
          Telefon: c.Telefon,
          Telefon2: c.Telefon2,
          Email: c.Email,
          WebSitesi: c.WebSitesi,
          MuhasebeKodu: c.MuhasebeKodu,
          DisSistemId: c.DisSistemId,
          EntegrasyonDurumu: c.EntegrasyonDurumu || 'Eslesmedi',
          CariGrubu: c.CariGrubu,
          OzelKod1: c.OzelKod1,
          OzelKod2: c.OzelKod2,
          RiskLimiti: c.RiskLimiti ?? null,
          VadeGun: c.VadeGun ?? null,
          Aciklama: c.Aciklama,
        })
      } catch (e) {
        if (!iptal) {
          setHata(e instanceof Error ? e.message : 'Cari yüklenemedi.')
        }
      } finally {
        if (!iptal) setYukleniyor(false)
      }
    })()

    return () => {
      iptal = true
    }
  }, [cariId, duzenlemeMi])

  function alanGuncelle<K extends keyof CariOlustur>(alan: K, deger: CariOlustur[K]) {
    setForm((onceki) => {
      if (alan === 'CariTipi') {
        const tip = String(deger)
        return {
          ...onceki,
          CariTipi: tip,
          ...(tip === 'Kisi'
            ? { FirmaAdi: '', Unvan: '', VergiNumarasi: '' }
            : { AdSoyad: '', TcKimlikNo: '' }),
        }
      }
      return { ...onceki, [alan]: deger }
    })
  }

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    setKaydediliyor(true)
    setHata('')
    try {
      if (!form.CariTipi) {
        setHata('Cari tipi zorunludur.')
        setSekme('genel')
        return
      }
      if (form.CariTipi === 'Kisi' && !form.AdSoyad?.trim()) {
        setHata('Şahıs tipi için ad soyad zorunludur.')
        setSekme('genel')
        return
      }
      if (form.CariTipi === 'Firma' && !form.FirmaAdi?.trim()) {
        setHata('Firma tipi için firma adı zorunludur.')
        setSekme('genel')
        return
      }
      if (duzenlemeMi) {
        await cariGuncelle(cariId!, form)
        navigate(`/firma/cari/${cariId}`)
      } else {
        const kayit = await cariOlustur(form)
        navigate(`/firma/cari/${kayit.Id}`)
      }
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kayıt başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  function iptal() {
    if (duzenlemeMi) {
      navigate(`/firma/cari/${cariId}`)
    } else {
      navigate('/firma/cari')
    }
  }

  return {
    form,
    cariNo,
    sekme,
    setSekme,
    alanGuncelle,
    yukleniyor,
    kaydediliyor,
    hata,
    duzenlemeMi,
    kaydet,
    iptal,
  }
}

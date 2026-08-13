import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import type { CariFormSekme, CariGrubu, CariOlustur } from '../models/Cari'
import {
  cariGetir,
  cariGruplariGetir,
  cariGuncelle,
  cariOlustur,
} from '../services/CariService'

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
  CariGrubuId: null,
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
  const [gruplar, setGruplar] = useState<CariGrubu[]>([])

  useEffect(() => {
    let iptal = false
    ;(async () => {
      try {
        const liste = await cariGruplariGetir(null)
        if (!iptal) setGruplar(liste)
      } catch {
        if (!iptal) setGruplar([])
      }
    })()
    return () => {
      iptal = true
    }
  }, [])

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
          CariGrubuId: c.CariGrubuId ?? null,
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
    setForm((onceki) => ({ ...onceki, [alan]: deger }))
  }

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    try {
      setKaydediliyor(true)
      setHata('')
      if (duzenlemeMi) {
        await cariGuncelle(cariId!, form)
        navigate(`/cari/${cariId}`)
      } else {
        const kayit = await cariOlustur(form)
        navigate(`/cari/${kayit.Id}`)
      }
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kayıt başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  return {
    form,
    cariNo,
    sekme,
    setSekme,
    yukleniyor,
    kaydediliyor,
    hata,
    gruplar,
    duzenlemeMi,
    alanGuncelle,
    kaydet,
    iptal: () => navigate(duzenlemeMi ? `/cari/${cariId}` : '/cari'),
  }
}

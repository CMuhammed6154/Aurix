import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import type { CariOlustur } from '../models/Cari'
import { cariGetir, cariGuncelle, cariOlustur } from '../services/CariService'

const bosForm: CariOlustur = {
  CariKodu: '',
  Unvan: '',
  CariTipi: 'Musteri',
  VergiDairesi: '',
  VergiNumarasi: '',
  Telefon: '',
  Email: '',
  Aciklama: '',
}

export function useCariForm(cariId?: number) {
  const navigate = useNavigate()
  const duzenlemeMi = cariId != null && cariId > 0
  const [form, setForm] = useState<CariOlustur>(bosForm)
  const [yukleniyor, setYukleniyor] = useState(duzenlemeMi)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState('')

  useEffect(() => {
    if (!duzenlemeMi) {
      setForm(bosForm)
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
        setForm({
          CariKodu: c.CariKodu,
          Unvan: c.Unvan,
          CariTipi: c.CariTipi,
          VergiDairesi: c.VergiDairesi,
          VergiNumarasi: c.VergiNumarasi,
          Telefon: c.Telefon,
          Email: c.Email,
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
    setKaydediliyor(true)
    setHata('')
    try {
      if (!form.CariKodu.trim() || !form.Unvan.trim()) {
        setHata('Cari kodu ve ünvan zorunludur.')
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
    alanGuncelle,
    yukleniyor,
    kaydediliyor,
    hata,
    duzenlemeMi,
    kaydet,
    iptal,
  }
}

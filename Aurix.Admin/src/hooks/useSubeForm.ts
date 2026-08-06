import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { bosSubeFormu } from '../models/FirmaSube'
import {
  firmaSubeGetir,
  firmaSubeGuncelle,
  firmaSubeOlustur,
} from '../services/FirmaSubeServisi'

export function useSubeForm() {
  const navigate = useNavigate()
  const { id, subeId } = useParams()
  const firmaId = id ? Number(id) : NaN
  const kayitId = subeId ? Number(subeId) : NaN
  const duzenlemeMi = !Number.isNaN(kayitId)

  const [form, setForm] = useState(bosSubeFormu(Number.isNaN(firmaId) ? 0 : firmaId))
  const [yukleniyor, setYukleniyor] = useState(duzenlemeMi)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState('')
  const [alanHatalari, setAlanHatalari] = useState<Record<string, string>>({})

  const geriYol = `/yonetim/firmalar/detay/${firmaId}?sekme=subeler`

  useEffect(() => {
    if (!duzenlemeMi) {
      setForm(bosSubeFormu(Number.isNaN(firmaId) ? 0 : firmaId))
      setYukleniyor(false)
      return
    }

    let iptal = false

    async function yukle() {
      try {
        setYukleniyor(true)
        setHata('')
        const sube = await firmaSubeGetir(kayitId)
        if (!iptal) {
          if (!Number.isNaN(firmaId) && sube.FirmaId !== firmaId) {
            setHata('Şube bu firmaya ait değil.')
            return
          }

          setForm({
            FirmaId: sube.FirmaId,
            SubeAdi: sube.SubeAdi,
            SubeKodu: sube.SubeKodu,
            YetkiliKisi: sube.YetkiliKisi,
            Telefon: sube.Telefon,
            Email: sube.Email,
            Adres: sube.Adres,
            Il: sube.Il,
            Ilce: sube.Ilce,
            PostaKodu: sube.PostaKodu,
            VergiDairesi: sube.VergiDairesi,
            VergiNo: sube.VergiNo,
            AktifMi: sube.AktifMi,
          })
        }
      } catch {
        if (!iptal) setHata('Şube bilgileri yüklenemedi.')
      } finally {
        if (!iptal) setYukleniyor(false)
      }
    }

    void yukle()
    return () => {
      iptal = true
    }
  }, [duzenlemeMi, firmaId, kayitId])

  function alanGuncelle<K extends keyof typeof form>(alan: K, deger: (typeof form)[K]) {
    setForm((onceki) => ({ ...onceki, [alan]: deger }))
  }

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    if (Number.isNaN(firmaId)) {
      setHata('Geçersiz firma.')
      return
    }

    const hatalar: Record<string, string> = {}
    if (!form.SubeAdi.trim()) hatalar.SubeAdi = 'Şube adı zorunludur.'
    if (!form.SubeKodu.trim()) hatalar.SubeKodu = 'Şube kodu zorunludur.'
    setAlanHatalari(hatalar)
    if (Object.keys(hatalar).length > 0) {
      setHata(Object.values(hatalar)[0])
      return
    }

    try {
      setKaydediliyor(true)
      setHata('')

      if (duzenlemeMi) {
        await firmaSubeGuncelle(kayitId, {
          SubeAdi: form.SubeAdi.trim(),
          SubeKodu: form.SubeKodu.trim(),
          YetkiliKisi: form.YetkiliKisi.trim(),
          Telefon: form.Telefon.trim(),
          Email: form.Email.trim(),
          Adres: form.Adres.trim(),
          Il: form.Il.trim(),
          Ilce: form.Ilce.trim(),
          PostaKodu: form.PostaKodu.trim(),
          VergiDairesi: form.VergiDairesi.trim(),
          VergiNo: form.VergiNo.trim(),
        })
        navigate(`/yonetim/firmalar/detay/${firmaId}/subeler/${kayitId}`)
      } else {
        const olusan = await firmaSubeOlustur({
          ...form,
          FirmaId: firmaId,
          SubeAdi: form.SubeAdi.trim(),
          SubeKodu: form.SubeKodu.trim(),
          YetkiliKisi: form.YetkiliKisi.trim(),
          Telefon: form.Telefon.trim(),
          Email: form.Email.trim(),
          Adres: form.Adres.trim(),
          Il: form.Il.trim(),
          Ilce: form.Ilce.trim(),
          PostaKodu: form.PostaKodu.trim(),
          VergiDairesi: form.VergiDairesi.trim(),
          VergiNo: form.VergiNo.trim(),
        })
        navigate(`/yonetim/firmalar/detay/${firmaId}/subeler/${olusan.Id}`)
      }
    } catch (err) {
      const mesaj = err instanceof Error ? err.message : ''
      setHata(mesaj && !mesaj.startsWith('{') ? mesaj : 'Şube kaydedilemedi.')
    } finally {
      setKaydediliyor(false)
    }
  }

  return {
    form,
    yukleniyor,
    kaydediliyor,
    hata,
    alanHatalari,
    duzenlemeMi,
    geriYol,
    alanGuncelle,
    kaydet,
  }
}

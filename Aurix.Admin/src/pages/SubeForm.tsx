import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import Bildirim from '../components/Bildirim'
import {
  Button,
  FormField,
  Input,
  Loading,
  Select,
  Textarea,
} from '../components/ui'
import { bosSubeFormu } from '../models/FirmaSube'
import {
  firmaSubeGetir,
  firmaSubeGuncelle,
  firmaSubeOlustur,
} from '../services/FirmaSubeServisi'

function SubeForm() {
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

  if (yukleniyor) {
    return (
      <div className="ax-page">
        <Loading blokMu metin="Şube bilgileri yükleniyor…" />
      </div>
    )
  }

  return (
    <div className="ax-page">
      <Bildirim tip="hata" mesaj={hata} />

      <form className="ax-form-card" onSubmit={(e) => void kaydet(e)} noValidate>
        <div className="ax-page__header" style={{ marginBottom: 0 }}>
          <div>
            <h2 className="ax-form-card__title">
              {duzenlemeMi ? 'Şube Düzenle' : 'Yeni Şube'}
            </h2>
            <p className="ax-text-muted">Şube iletişim ve vergi bilgilerini yönetin.</p>
          </div>
          <Link to={geriYol} className="ax-btn ax-btn--secondary ax-btn--sm">
            Geri
          </Link>
        </div>

        <div className="ax-form-section" style={{ borderTop: 0, paddingTop: 0 }}>
          <h3 className="ax-form-section__title">Temel Bilgiler</h3>
          <div className="ax-form-grid">
            <FormField label="Şube Adı" htmlFor="subeAdi" zorunluMu hata={alanHatalari.SubeAdi}>
              <Input
                id="subeAdi"
                value={form.SubeAdi}
                onChange={(e) => alanGuncelle('SubeAdi', e.target.value)}
                hataMi={!!alanHatalari.SubeAdi}
              />
            </FormField>
            <FormField label="Şube Kodu" htmlFor="subeKodu" zorunluMu hata={alanHatalari.SubeKodu}>
              <Input
                id="subeKodu"
                value={form.SubeKodu}
                onChange={(e) => alanGuncelle('SubeKodu', e.target.value)}
                hataMi={!!alanHatalari.SubeKodu}
              />
            </FormField>
            <FormField label="Yetkili Kişi" htmlFor="yetkiliKisi">
              <Input
                id="yetkiliKisi"
                value={form.YetkiliKisi}
                onChange={(e) => alanGuncelle('YetkiliKisi', e.target.value)}
              />
            </FormField>
            {!duzenlemeMi && (
              <FormField label="Durum" htmlFor="aktifMi">
                <Select
                  id="aktifMi"
                  value={form.AktifMi ? 'aktif' : 'pasif'}
                  onChange={(e) => alanGuncelle('AktifMi', e.target.value === 'aktif')}
                  options={[
                    { value: 'aktif', label: 'Aktif' },
                    { value: 'pasif', label: 'Pasif' },
                  ]}
                />
              </FormField>
            )}
          </div>
        </div>

        <div className="ax-form-section">
          <h3 className="ax-form-section__title">İletişim</h3>
          <div className="ax-form-grid">
            <FormField label="Telefon" htmlFor="telefon">
              <Input
                id="telefon"
                value={form.Telefon}
                onChange={(e) => alanGuncelle('Telefon', e.target.value)}
              />
            </FormField>
            <FormField label="E-posta" htmlFor="email">
              <Input
                id="email"
                type="email"
                value={form.Email}
                onChange={(e) => alanGuncelle('Email', e.target.value)}
              />
            </FormField>
            <FormField label="Adres" htmlFor="adres" className="ax-field--full">
              <Textarea
                id="adres"
                rows={3}
                value={form.Adres}
                onChange={(e) => alanGuncelle('Adres', e.target.value)}
              />
            </FormField>
            <FormField label="İl" htmlFor="il">
              <Input id="il" value={form.Il} onChange={(e) => alanGuncelle('Il', e.target.value)} />
            </FormField>
            <FormField label="İlçe" htmlFor="ilce">
              <Input
                id="ilce"
                value={form.Ilce}
                onChange={(e) => alanGuncelle('Ilce', e.target.value)}
              />
            </FormField>
            <FormField label="Posta Kodu" htmlFor="postaKodu">
              <Input
                id="postaKodu"
                value={form.PostaKodu}
                onChange={(e) => alanGuncelle('PostaKodu', e.target.value)}
              />
            </FormField>
          </div>
        </div>

        <div className="ax-form-section">
          <h3 className="ax-form-section__title">Vergi</h3>
          <div className="ax-form-grid">
            <FormField label="Vergi Dairesi" htmlFor="vergiDairesi">
              <Input
                id="vergiDairesi"
                value={form.VergiDairesi}
                onChange={(e) => alanGuncelle('VergiDairesi', e.target.value)}
              />
            </FormField>
            <FormField label="Vergi No" htmlFor="vergiNo">
              <Input
                id="vergiNo"
                value={form.VergiNo}
                onChange={(e) => alanGuncelle('VergiNo', e.target.value)}
              />
            </FormField>
          </div>
        </div>

        <div className="ax-form-actions">
          <Button type="submit" variant="primary" loading={kaydediliyor}>
            Kaydet
          </Button>
          <Link to={geriYol} className="ax-btn ax-btn--secondary">
            İptal
          </Link>
        </div>
      </form>
    </div>
  )
}

export default SubeForm

import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { Button, FormField, Input, Select } from '../components/ui'
import {
  sistemYoneticisiGetir,
  sistemYoneticisiGuncelle,
  sistemYoneticisiOlustur,
} from '../services/SistemYoneticisiServisi'

function YeniSistemYoneticisi() {
  const navigate = useNavigate()
  const { id } = useParams()
  const duzenlemeId = id ? Number(id) : null
  const duzenlemeModu = duzenlemeId !== null && !Number.isNaN(duzenlemeId)

  const [adSoyad, setAdSoyad] = useState('')
  const [email, setEmail] = useState('')
  const [sifre, setSifre] = useState('')
  const [aktifMi, setAktifMi] = useState(true)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState('')
  const [alanHatalari, setAlanHatalari] = useState<Record<string, string>>({})

  useEffect(() => {
    if (duzenlemeId === null || Number.isNaN(duzenlemeId)) return

    const yoneticiId = duzenlemeId
    let iptal = false

    async function yukle() {
      try {
        setHata('')
        const yonetici = await sistemYoneticisiGetir(yoneticiId)
        if (!iptal) {
          setAdSoyad(yonetici.AdSoyad)
          setEmail(yonetici.Email)
          setAktifMi(yonetici.AktifMi)
          setSifre('')
        }
      } catch {
        if (!iptal) setHata('Yönetici bilgileri yüklenemedi.')
      }
    }

    void yukle()
    return () => {
      iptal = true
    }
  }, [duzenlemeId])

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    setKaydediliyor(true)
    setHata('')

    const hatalar: Record<string, string> = {}
    if (!adSoyad.trim()) hatalar.adSoyad = 'Ad soyad zorunludur.'
    if (!email.trim()) hatalar.email = 'E-posta zorunludur.'
    if (!duzenlemeModu && !sifre.trim()) hatalar.sifre = 'Şifre zorunludur.'
    if (sifre.trim()) {
      if (sifre.length < 8) hatalar.sifre = 'Şifre en az 8 karakter olmalıdır.'
      else if (!/[A-ZÇĞİÖŞÜ]/.test(sifre) || !/[a-zçğıöşü]/.test(sifre) || !/\d/.test(sifre)) {
        hatalar.sifre = 'Şifre en az bir büyük harf, bir küçük harf ve bir rakam içermelidir.'
      }
    }
    setAlanHatalari(hatalar)
    if (Object.keys(hatalar).length > 0) {
      setHata(Object.values(hatalar)[0])
      setKaydediliyor(false)
      return
    }

    try {
      if (duzenlemeModu && duzenlemeId !== null) {
        await sistemYoneticisiGuncelle(duzenlemeId, {
          AdSoyad: adSoyad,
          Email: email,
          Sifre: sifre.trim() || undefined,
          AktifMi: aktifMi,
        })
      } else {
        await sistemYoneticisiOlustur({
          AdSoyad: adSoyad,
          Email: email,
          Sifre: sifre,
          AktifMi: aktifMi,
        })
        setAdSoyad('')
        setEmail('')
        setSifre('')
        setAktifMi(true)
      }

      navigate('/yonetim/sistem-yoneticileri')
    } catch (err) {
      const mesaj = err instanceof Error ? err.message : ''
      setHata(
        mesaj && !mesaj.startsWith('{')
          ? mesaj
          : duzenlemeModu
            ? 'Yönetici güncellenemedi.'
            : 'Yönetici oluşturulamadı.',
      )
    } finally {
      setKaydediliyor(false)
    }
  }

  return (
    <div className="ax-page">
      <form className="ax-form-card" onSubmit={kaydet} noValidate>
        <h2 className="ax-form-card__title">
          {duzenlemeModu ? 'Yönetici Düzenle' : 'Yeni Sistem Yöneticisi'}
        </h2>
        <p className="ax-text-muted">
          Aurix yönetim paneline erişecek kullanıcı hesabını tanımlayın.
        </p>

        <div className="ax-form-grid">
          <FormField
            label="Ad Soyad"
            htmlFor="adSoyad"
            zorunluMu
            hata={alanHatalari.adSoyad}
          >
            <Input
              id="adSoyad"
              value={adSoyad}
              onChange={(e) => setAdSoyad(e.target.value)}
              hataMi={!!alanHatalari.adSoyad}
            />
          </FormField>

          <FormField label="E-posta" htmlFor="email" zorunluMu hata={alanHatalari.email}>
            <Input
              id="email"
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              hataMi={!!alanHatalari.email}
            />
          </FormField>

          <FormField
            label="Şifre"
            htmlFor="sifre"
            zorunluMu={!duzenlemeModu}
            hata={alanHatalari.sifre}
            aciklama={
              duzenlemeModu
                ? 'Boş bırakılırsa mevcut şifre korunur. Yeni şifre: en az 8 karakter, büyük/küçük harf ve rakam.'
                : 'En az 8 karakter; büyük harf, küçük harf ve rakam.'
            }
          >
            <Input
              id="sifre"
              type="password"
              value={sifre}
              onChange={(e) => setSifre(e.target.value)}
              autoComplete="new-password"
              hataMi={!!alanHatalari.sifre}
            />
          </FormField>

          <FormField label="Durum" htmlFor="aktifMi">
            <Select
              id="aktifMi"
              value={aktifMi ? 'aktif' : 'pasif'}
              onChange={(e) => setAktifMi(e.target.value === 'aktif')}
              options={[
                { value: 'aktif', label: 'Aktif' },
                { value: 'pasif', label: 'Pasif' },
              ]}
            />
          </FormField>
        </div>

        {hata && <div className="hata">{hata}</div>}

        <div className="ax-form-actions">
          <Button type="submit" variant="primary" loading={kaydediliyor}>
            Kaydet
          </Button>
          <Link to="/yonetim/sistem-yoneticileri" className="ax-btn ax-btn--secondary">
            İptal
          </Link>
        </div>
      </form>
    </div>
  )
}

export default YeniSistemYoneticisi

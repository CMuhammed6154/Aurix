import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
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

  useEffect(() => {
    if (duzenlemeId === null || Number.isNaN(duzenlemeId)) {
      return
    }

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
        if (!iptal) {
          setHata('Yönetici bilgileri yüklenemedi.')
        }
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

    try {
      if (duzenlemeModu && duzenlemeId !== null) {
        await sistemYoneticisiGuncelle(duzenlemeId, {
          AdSoyad: adSoyad,
          Email: email,
          Sifre: sifre.trim() || undefined,
          AktifMi: aktifMi,
        })
      } else {
        if (!sifre.trim()) {
          setHata('Şifre zorunludur.')
          setKaydediliyor(false)
          return
        }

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
    <div className="sayfa">
      <form className="form-kutu" onSubmit={kaydet}>
        <label htmlFor="adSoyad">Ad Soyad</label>
        <input
          id="adSoyad"
          type="text"
          value={adSoyad}
          onChange={(e) => setAdSoyad(e.target.value)}
          required
        />

        <label htmlFor="email">Email</label>
        <input
          id="email"
          type="email"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          required
        />

        <label htmlFor="sifre">Şifre{duzenlemeModu ? ' (boş bırakılırsa değişmez)' : ''}</label>
        <input
          id="sifre"
          type="password"
          value={sifre}
          onChange={(e) => setSifre(e.target.value)}
          required={!duzenlemeModu}
          autoComplete="new-password"
        />

        <label htmlFor="aktifMi" className="checkbox-satir">
          <input
            id="aktifMi"
            type="checkbox"
            checked={aktifMi}
            onChange={(e) => setAktifMi(e.target.checked)}
          />
          Aktif Mi
        </label>

        {hata && <div className="hata">{hata}</div>}

        <div className="form-aksiyonlar">
          <button className="birincil-dugme" type="submit" disabled={kaydediliyor}>
            Kaydet
          </button>
          <Link className="ikincil-dugme" to="/yonetim/sistem-yoneticileri">
            İptal
          </Link>
        </div>
      </form>
    </div>
  )
}

export default YeniSistemYoneticisi

import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import Bildirim from '../components/Bildirim'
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
        if (!iptal) {
          setHata('Şube bilgileri yüklenemedi.')
        }
      } finally {
        if (!iptal) {
          setYukleniyor(false)
        }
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

    if (!form.SubeAdi.trim() || !form.SubeKodu.trim()) {
      setHata('Şube adı ve şube kodu zorunludur.')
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
      <div className="sayfa">
        <p className="bolum-aciklama">Yükleniyor...</p>
      </div>
    )
  }

  return (
    <div className="sayfa">
      <Bildirim tip="hata" mesaj={hata} />

      <div className="ust-araclar">
        <Link className="ikincil-dugme" to={`/yonetim/firmalar/detay/${firmaId}?sekme=subeler`}>
          Geri
        </Link>
      </div>

      <form className="form-kutu genis" onSubmit={(e) => void kaydet(e)} noValidate>
        <h2>{duzenlemeMi ? 'Şube Düzenle' : 'Yeni Şube'}</h2>

        <label htmlFor="subeAdi">Şube Adı</label>
        <input
          id="subeAdi"
          value={form.SubeAdi}
          onChange={(e) => alanGuncelle('SubeAdi', e.target.value)}
          required
        />

        <label htmlFor="subeKodu">Şube Kodu</label>
        <input
          id="subeKodu"
          value={form.SubeKodu}
          onChange={(e) => alanGuncelle('SubeKodu', e.target.value)}
          required
        />

        <label htmlFor="yetkiliKisi">Yetkili Kişi</label>
        <input
          id="yetkiliKisi"
          value={form.YetkiliKisi}
          onChange={(e) => alanGuncelle('YetkiliKisi', e.target.value)}
        />

        <label htmlFor="telefon">Telefon</label>
        <input
          id="telefon"
          value={form.Telefon}
          onChange={(e) => alanGuncelle('Telefon', e.target.value)}
        />

        <label htmlFor="email">E-posta</label>
        <input
          id="email"
          type="email"
          value={form.Email}
          onChange={(e) => alanGuncelle('Email', e.target.value)}
        />

        <label htmlFor="adres">Adres</label>
        <input
          id="adres"
          value={form.Adres}
          onChange={(e) => alanGuncelle('Adres', e.target.value)}
        />

        <label htmlFor="il">İl</label>
        <input id="il" value={form.Il} onChange={(e) => alanGuncelle('Il', e.target.value)} />

        <label htmlFor="ilce">İlçe</label>
        <input
          id="ilce"
          value={form.Ilce}
          onChange={(e) => alanGuncelle('Ilce', e.target.value)}
        />

        <label htmlFor="postaKodu">Posta Kodu</label>
        <input
          id="postaKodu"
          value={form.PostaKodu}
          onChange={(e) => alanGuncelle('PostaKodu', e.target.value)}
        />

        <label htmlFor="vergiDairesi">Vergi Dairesi</label>
        <input
          id="vergiDairesi"
          value={form.VergiDairesi}
          onChange={(e) => alanGuncelle('VergiDairesi', e.target.value)}
        />

        <label htmlFor="vergiNo">Vergi No</label>
        <input
          id="vergiNo"
          value={form.VergiNo}
          onChange={(e) => alanGuncelle('VergiNo', e.target.value)}
        />

        {!duzenlemeMi && (
          <>
            <label htmlFor="aktifMi">Aktif Mi</label>
            <select
              id="aktifMi"
              value={form.AktifMi ? 'aktif' : 'pasif'}
              onChange={(e) => alanGuncelle('AktifMi', e.target.value === 'aktif')}
            >
              <option value="aktif">Aktif</option>
              <option value="pasif">Pasif</option>
            </select>
          </>
        )}

        <div className="form-aksiyonlar">
          <button className="birincil-dugme" type="submit" disabled={kaydediliyor}>
            {kaydediliyor ? 'Kaydediliyor...' : 'Kaydet'}
          </button>
          <Link className="ikincil-dugme" to={`/yonetim/firmalar/detay/${firmaId}?sekme=subeler`}>
            İptal
          </Link>
        </div>
      </form>
    </div>
  )
}

export default SubeForm

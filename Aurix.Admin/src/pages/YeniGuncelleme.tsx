import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import Bildirim from '../components/Bildirim'
import {
  guncellemeGetir,
  guncellemeGuncelle,
  guncellemeOlustur,
} from '../services/GuncellemeServisi'

function YeniGuncelleme() {
  const navigate = useNavigate()
  const { id } = useParams()
  const duzenlemeId = id ? Number(id) : null
  const duzenlemeModu = duzenlemeId !== null && !Number.isNaN(duzenlemeId)

  const [versiyon, setVersiyon] = useState('')
  const [yayinTarihi, setYayinTarihi] = useState(new Date().toISOString().slice(0, 10))
  const [aciklama, setAciklama] = useState('')
  const [aktifMi, setAktifMi] = useState(true)
  const [yukleniyor, setYukleniyor] = useState(duzenlemeModu)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState('')

  useEffect(() => {
    if (duzenlemeId === null || Number.isNaN(duzenlemeId)) {
      return
    }

    const hedefId = duzenlemeId
    let iptal = false

    async function yukle() {
      try {
        setYukleniyor(true)
        const kayit = await guncellemeGetir(hedefId)
        if (!iptal) {
          setVersiyon(kayit.Versiyon)
          setYayinTarihi(kayit.YayinTarihi.slice(0, 10))
          setAciklama(kayit.Aciklama)
          setAktifMi(kayit.AktifMi)
        }
      } catch {
        if (!iptal) {
          setHata('Güncelleme yüklenemedi.')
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
  }, [duzenlemeId])

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    if (!versiyon.trim()) {
      setHata('Versiyon zorunludur.')
      return
    }
    if (!yayinTarihi) {
      setHata('Yayın tarihi zorunludur.')
      return
    }

    setKaydediliyor(true)
    setHata('')

    const istek = {
      Versiyon: versiyon.trim(),
      YayinTarihi: yayinTarihi,
      Aciklama: aciklama.trim(),
      AktifMi: aktifMi,
    }

    try {
      if (duzenlemeModu && duzenlemeId !== null) {
        await guncellemeGuncelle(duzenlemeId, istek)
      } else {
        await guncellemeOlustur(istek)
      }
      navigate('/yonetim/guncellemeler')
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kayıt başarısız.')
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
      <form className="form-kutu" onSubmit={kaydet} noValidate>
        <label htmlFor="versiyon">Versiyon</label>
        <input
          id="versiyon"
          type="text"
          value={versiyon}
          onChange={(e) => setVersiyon(e.target.value)}
          placeholder="1.0.0"
          required
        />

        <label htmlFor="yayinTarihi">Yayın Tarihi</label>
        <input
          id="yayinTarihi"
          type="date"
          value={yayinTarihi}
          onChange={(e) => setYayinTarihi(e.target.value)}
          required
        />

        <label htmlFor="aciklama">Açıklama</label>
        <textarea
          id="aciklama"
          value={aciklama}
          onChange={(e) => setAciklama(e.target.value)}
          rows={4}
        />

        <label htmlFor="aktifMi">Durum</label>
        <select
          id="aktifMi"
          value={aktifMi ? 'aktif' : 'pasif'}
          onChange={(e) => setAktifMi(e.target.value === 'aktif')}
        >
          <option value="aktif">Aktif</option>
          <option value="pasif">Pasif</option>
        </select>

        <Bildirim tip="hata" mesaj={hata} />

        <div className="form-aksiyonlar">
          <button className="birincil-dugme" type="submit" disabled={kaydediliyor}>
            {kaydediliyor ? 'Kaydediliyor...' : 'Kaydet'}
          </button>
          <Link className="ikincil-dugme" to="/yonetim/guncellemeler">
            İptal
          </Link>
        </div>
      </form>
    </div>
  )
}

export default YeniGuncelleme

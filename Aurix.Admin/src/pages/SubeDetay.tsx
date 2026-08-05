import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import Bildirim from '../components/Bildirim'
import SubeBilgileriKart from '../components/SubeBilgileriKart'
import SubeIletisimKart from '../components/SubeIletisimKart'
import SubeVergiKart from '../components/SubeVergiKart'
import type { FirmaSube } from '../models/FirmaSube'
import {
  firmaSubeAktifYap,
  firmaSubeGetir,
  firmaSubePasifYap,
} from '../services/FirmaSubeServisi'

function SubeDetay() {
  const navigate = useNavigate()
  const { id, subeId } = useParams()
  const firmaId = id ? Number(id) : NaN
  const kayitId = subeId ? Number(subeId) : NaN

  const [sube, setSube] = useState<FirmaSube | null>(null)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [islemde, setIslemde] = useState(false)

  useEffect(() => {
    if (Number.isNaN(kayitId)) {
      setHata('Geçersiz şube.')
      setYukleniyor(false)
      return
    }

    let iptal = false

    async function yukle() {
      try {
        setYukleniyor(true)
        setHata('')
        const veri = await firmaSubeGetir(kayitId)
        if (!iptal) {
          if (!Number.isNaN(firmaId) && veri.FirmaId !== firmaId) {
            setHata('Şube bu firmaya ait değil.')
            setSube(null)
          } else {
            setSube(veri)
          }
        }
      } catch {
        if (!iptal) {
          setHata('Şube detayı yüklenemedi.')
          setSube(null)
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
  }, [firmaId, kayitId])

  async function durumDegistir() {
    if (!sube) {
      return
    }

    try {
      setIslemde(true)
      setHata('')
      setBasari('')
      const guncel = sube.AktifMi
        ? await firmaSubePasifYap(sube.Id)
        : await firmaSubeAktifYap(sube.Id)
      setSube(guncel)
      setBasari(guncel.AktifMi ? 'Şube aktif yapıldı.' : 'Şube pasif yapıldı.')
    } catch (err) {
      const mesaj = err instanceof Error ? err.message : ''
      setHata(mesaj && !mesaj.startsWith('{') ? mesaj : 'Şube durumu güncellenemedi.')
    } finally {
      setIslemde(false)
    }
  }

  if (yukleniyor) {
    return (
      <div className="sayfa">
        <p className="bolum-aciklama">Yükleniyor...</p>
      </div>
    )
  }

  if (!sube) {
    return (
      <div className="sayfa">
        <Bildirim tip="hata" mesaj={hata || 'Şube bulunamadı.'} />
        <Link className="ikincil-dugme" to={`/yonetim/firmalar/detay/${firmaId}`}>
          Firmaya Dön
        </Link>
      </div>
    )
  }

  return (
    <div className="sayfa">
      <Bildirim tip="hata" mesaj={hata} />
      <Bildirim tip="basari" mesaj={basari} />

      <div className="ust-araclar">
        <Link className="ikincil-dugme" to={`/yonetim/firmalar/detay/${sube.FirmaId}?sekme=subeler`}>
          Geri
        </Link>
        <button
          type="button"
          className="ikincil-dugme"
          onClick={() =>
            navigate(`/yonetim/firmalar/detay/${sube.FirmaId}/subeler/${sube.Id}/duzenle`)
          }
        >
          Düzenle
        </button>
        <button
          type="button"
          className="birincil-dugme"
          onClick={() => void durumDegistir()}
          disabled={islemde}
        >
          {sube.AktifMi ? 'Pasif Yap' : 'Aktif Yap'}
        </button>
      </div>

      <h1>{sube.SubeAdi}</h1>
      <p className="bolum-aciklama">Şube detay bilgileri.</p>

      <SubeBilgileriKart sube={sube} />
      <SubeIletisimKart sube={sube} />
      <SubeVergiKart sube={sube} />
    </div>
  )
}

export default SubeDetay

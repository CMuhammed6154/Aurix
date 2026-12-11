import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import YetkiSecimPaneli from '../../../components/YetkiSecimPaneli'
import type { FirmaRol, FirmaRolSayfaYetki } from '../../../models/FirmaAyarlar'
import {
  rolSayfaYetkileriniGetir,
  rolSayfaYetkileriniKaydet,
  rolleriGetir,
} from '../../../services/RolService'

function RolYetkileriSayfasi() {
  const { id } = useParams()
  const rolId = id ? Number(id) : NaN
  const [rol, setRol] = useState<FirmaRol | null>(null)
  const [sayfaYetkileri, setSayfaYetkileri] = useState<FirmaRolSayfaYetki[]>([])
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [yukleniyor, setYukleniyor] = useState(true)
  const [kaydediliyor, setKaydediliyor] = useState(false)

  useEffect(() => {
    if (Number.isNaN(rolId)) {
      setHata('Geçersiz rol.')
      setYukleniyor(false)
      return
    }

    let iptal = false
    async function yukle() {
      try {
        setYukleniyor(true)
        const [roller, yetkiler] = await Promise.all([
          rolleriGetir(),
          rolSayfaYetkileriniGetir(rolId),
        ])
        if (iptal) {
          return
        }
        setRol(roller.find((r) => r.Id === rolId) ?? null)
        setSayfaYetkileri(yetkiler)
      } catch (err) {
        if (!iptal) {
          setHata(err instanceof Error ? err.message : 'Yetkiler yüklenemedi.')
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
  }, [rolId])

  function degistir(sayfaId: number, degisim: Partial<FirmaRolSayfaYetki>) {
    setSayfaYetkileri((onceki) =>
      onceki.map((s) => {
        if (s.SayfaId !== sayfaId) {
          return s
        }
        const yeni = { ...s, ...degisim }
        yeni.DegistirebilirMi = yeni.EkleyebilirMi || yeni.GuncelleyebilirMi || yeni.SilebilirMi
        return yeni
      }),
    )
  }

  async function kaydet() {
    try {
      setKaydediliyor(true)
      setHata('')
      const kayit = await rolSayfaYetkileriniKaydet(
        rolId,
        sayfaYetkileri.map((s) => ({
          SayfaId: s.SayfaId,
          GorebilirMi: s.GorebilirMi,
          DegistirebilirMi: s.DegistirebilirMi,
          EkleyebilirMi: s.EkleyebilirMi,
          GuncelleyebilirMi: s.GuncelleyebilirMi,
          SilebilirMi: s.SilebilirMi,
        })),
      )
      setSayfaYetkileri(kayit)
      setBasari('Yetkiler kaydedildi.')
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kayıt başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  if (yukleniyor) {
    return <p className="bolum-aciklama">Yükleniyor...</p>
  }

  if (!rol) {
    return (
      <div>
        <div className="hata">{hata || 'Rol bulunamadı.'}</div>
        <Link className="ikincil-dugme" to="/firma/ayarlar/roller">
          Geri
        </Link>
      </div>
    )
  }

  return (
    <div className="firma-ayarlar-sayfa">
      <div className="ust-araclar">
        <h1>{rol.RolAdi} Yetkileri</h1>
        <Link className="ikincil-dugme" to="/firma/ayarlar/roller">
          Geri
        </Link>
      </div>

      {hata && <div className="hata">{hata}</div>}
      {basari && <div className="basari">{basari}</div>}

      <YetkiSecimPaneli
        baslik={`${rol.RolAdi} — Sayfa Yetkileri`}
        sayfaYetkileri={sayfaYetkileri}
        kaydediliyor={kaydediliyor}
        onDegistir={degistir}
        onKaydet={() => void kaydet()}
        onIptal={() => window.history.back()}
      />
    </div>
  )
}

export default RolYetkileriSayfasi

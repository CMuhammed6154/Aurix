import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import RolForm from '../../../components/RolForm'
import type { FirmaRol } from '../../../models/FirmaAyarlar'
import { rolGuncelle, rolOlustur, rolSil, rolleriGetir } from '../../../services/RolService'

function RollerSayfasi() {
  const navigate = useNavigate()
  const [liste, setListe] = useState<FirmaRol[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [formAcik, setFormAcik] = useState(false)
  const [duzenlenen, setDuzenlenen] = useState<FirmaRol | null>(null)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [rolAdi, setRolAdi] = useState('')
  const [aciklama, setAciklama] = useState('')
  const [aktifMi, setAktifMi] = useState(true)

  async function yukle() {
    setYukleniyor(true)
    setHata('')
    try {
      setListe(await rolleriGetir())
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Roller yüklenemedi.')
    } finally {
      setYukleniyor(false)
    }
  }

  useEffect(() => {
    void yukle()
  }, [])

  function formuSifirla() {
    setFormAcik(false)
    setDuzenlenen(null)
    setRolAdi('')
    setAciklama('')
    setAktifMi(true)
  }

  function duzenleAc(rol: FirmaRol) {
    setDuzenlenen(rol)
    setFormAcik(true)
    setRolAdi(rol.RolAdi)
    setAciklama(rol.Aciklama)
    setAktifMi(rol.AktifMi)
    setHata('')
    setBasari('')
  }

  async function sil(rol: FirmaRol) {
    if (
      !window.confirm(
        `"${rol.RolAdi}" rolünü silmek istediğinize emin misiniz?`,
      )
    ) {
      return
    }
    setHata('')
    setBasari('')
    try {
      await rolSil(rol.Id)
      if (duzenlenen?.Id === rol.Id) {
        formuSifirla()
      }
      setBasari('Rol silindi.')
      await yukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Rol silinemedi.')
    }
  }

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    if (!rolAdi.trim()) {
      setHata('Rol adı giriniz.')
      return
    }
    setKaydediliyor(true)
    setHata('')
    try {
      if (duzenlenen) {
        await rolGuncelle(duzenlenen.Id, {
          RolAdi: rolAdi.trim(),
          Aciklama: aciklama,
          AktifMi: aktifMi,
        })
        setBasari('Rol güncellendi.')
      } else {
        await rolOlustur({
          RolAdi: rolAdi.trim(),
          Aciklama: aciklama,
          AktifMi: aktifMi,
        })
        setBasari('Rol oluşturuldu.')
      }
      formuSifirla()
      await yukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kayıt başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  return (
    <div className="firma-ayarlar-sayfa">
      <div className="ust-araclar">
        <h1>Roller</h1>
        <button
          type="button"
          className="birincil-dugme"
          onClick={() => {
            formuSifirla()
            setFormAcik(true)
            setBasari('')
            setHata('')
          }}
        >
          Yeni Rol
        </button>
      </div>

      {hata && <div className="hata">{hata}</div>}
      {basari && <div className="basari">{basari}</div>}

      {formAcik && (
        <RolForm
          baslik={duzenlenen ? 'Rol Düzenle' : 'Yeni Rol'}
          rolAdi={rolAdi}
          aciklama={aciklama}
          aktifMi={aktifMi}
          kaydediliyor={kaydediliyor}
          onRolAdi={setRolAdi}
          onAciklama={setAciklama}
          onAktifMi={setAktifMi}
          onSubmit={(e) => void kaydet(e)}
          onIptal={formuSifirla}
        />
      )}

      <div className="tablo-sarici">
        <table>
          <thead>
            <tr>
              <th>Rol Adı</th>
              <th>Açıklama</th>
              <th>Kullanıcı Sayısı</th>
              <th>Durum</th>
              <th>İşlemler</th>
            </tr>
          </thead>
          <tbody>
            {yukleniyor ? (
              <tr>
                <td colSpan={5} className="bos-satir">
                  Yükleniyor...
                </td>
              </tr>
            ) : (
              liste.map((rol) => (
                <tr key={rol.Id}>
                  <td>{rol.RolAdi}</td>
                  <td>{rol.Aciklama || '—'}</td>
                  <td>{rol.KullaniciSayisi}</td>
                  <td>{rol.AktifMi ? 'Aktif' : 'Pasif'}</td>
                  <td>
                    <div className="islem-grup">
                      <button type="button" onClick={() => duzenleAc(rol)}>
                        Düzenle
                      </button>
                      <button
                        type="button"
                        onClick={() => navigate(`/firma/ayarlar/roller/${rol.Id}/yetkiler`)}
                      >
                        Yetkileri Yönet
                      </button>
                      <button type="button" onClick={() => void sil(rol)}>
                        Sil
                      </button>
                    </div>
                  </td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>
    </div>
  )
}

export default RollerSayfasi

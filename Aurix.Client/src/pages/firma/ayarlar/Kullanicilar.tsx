import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import KullaniciForm from '../../../components/KullaniciForm'
import type {
  FirmaKullanici,
  FirmaOturumSube,
  FirmaRol,
} from '../../../models/FirmaAyarlar'
import {
  firmaSubeleriniGetir,
  kullaniciGuncelle,
  kullaniciOlustur,
  kullaniciPasifYap,
  kullaniciSifreDegistir,
  kullanicilariGetir,
} from '../../../services/KullaniciService'
import { rolleriGetir } from '../../../services/RolService'

function KullanicilarSayfasi() {
  const [liste, setListe] = useState<FirmaKullanici[]>([])
  const [roller, setRoller] = useState<FirmaRol[]>([])
  const [subeler, setSubeler] = useState<FirmaOturumSube[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [formAcik, setFormAcik] = useState(false)
  const [duzenlenen, setDuzenlenen] = useState<FirmaKullanici | null>(null)
  const [sifreKullanici, setSifreKullanici] = useState<FirmaKullanici | null>(null)
  const [yeniSifre, setYeniSifre] = useState('')
  const [kaydediliyor, setKaydediliyor] = useState(false)

  const [adSoyad, setAdSoyad] = useState('')
  const [email, setEmail] = useState('')
  const [sifre, setSifre] = useState('')
  const [aktifMi, setAktifMi] = useState(true)
  const [rolIdleri, setRolIdleri] = useState<number[]>([])
  const [subeIdleri, setSubeIdleri] = useState<number[]>([])

  async function yukle() {
    setYukleniyor(true)
    setHata('')
    try {
      const [kullanicilar, rolListesi, subeListesi] = await Promise.all([
        kullanicilariGetir(),
        rolleriGetir(),
        firmaSubeleriniGetir(),
      ])
      setListe(kullanicilar)
      setRoller(rolListesi)
      setSubeler(subeListesi)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Veriler yüklenemedi.')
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
    setAdSoyad('')
    setEmail('')
    setSifre('')
    setAktifMi(true)
    setRolIdleri([])
    setSubeIdleri([])
  }

  function yeniAc() {
    formuSifirla()
    setFormAcik(true)
    setBasari('')
    setHata('')
  }

  function duzenleAc(k: FirmaKullanici) {
    setDuzenlenen(k)
    setFormAcik(true)
    setAdSoyad(k.AdSoyad)
    setEmail(k.Email)
    setSifre('')
    setAktifMi(k.AktifMi)
    setRolIdleri([...k.RolIdleri])
    setSubeIdleri(k.Subeler.map((s) => s.SubeId))
    setBasari('')
    setHata('')
  }

  function toggleId(listeId: number[], id: number, setFn: (v: number[]) => void) {
    setFn(listeId.includes(id) ? listeId.filter((x) => x !== id) : [...listeId, id])
  }

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    setKaydediliyor(true)
    setHata('')
    setBasari('')
    try {
      if (duzenlenen) {
        await kullaniciGuncelle(duzenlenen.Id, {
          AdSoyad: adSoyad,
          Email: email,
          RolIdleri: rolIdleri,
          SubeIdleri: subeIdleri,
          AktifMi: aktifMi,
        })
        setBasari('Kullanıcı güncellendi.')
      } else {
        await kullaniciOlustur({
          AdSoyad: adSoyad,
          Email: email,
          Sifre: sifre,
          RolIdleri: rolIdleri,
          SubeIdleri: subeIdleri,
          AktifMi: aktifMi,
        })
        setBasari('Kullanıcı oluşturuldu.')
      }
      formuSifirla()
      await yukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kayıt başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  async function pasifYap(id: number) {
    try {
      setHata('')
      await kullaniciPasifYap(id)
      setBasari('Kullanıcı pasif yapıldı.')
      await yukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Pasif yapılamadı.')
    }
  }

  async function sifreKaydet(e: FormEvent) {
    e.preventDefault()
    if (!sifreKullanici) {
      return
    }
    try {
      setKaydediliyor(true)
      setHata('')
      await kullaniciSifreDegistir(sifreKullanici.Id, yeniSifre)
      setBasari('Şifre güncellendi.')
      setSifreKullanici(null)
      setYeniSifre('')
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Şifre değiştirilemedi.')
    } finally {
      setKaydediliyor(false)
    }
  }

  return (
    <div className="firma-ayarlar-sayfa">
      <div className="ust-araclar">
        <h1>Kullanıcı Yönetimi</h1>
        <button type="button" className="birincil-dugme" onClick={yeniAc}>
          Yeni Kullanıcı
        </button>
      </div>

      {hata && <div className="hata">{hata}</div>}
      {basari && <div className="basari">{basari}</div>}

      {formAcik && (
        <KullaniciForm
          baslik={duzenlenen ? 'Kullanıcı Düzenle' : 'Yeni Kullanıcı'}
          adSoyad={adSoyad}
          email={email}
          sifre={sifre}
          sifreGoster={!duzenlenen}
          aktifMi={aktifMi}
          rolIdleri={rolIdleri}
          subeIdleri={subeIdleri}
          roller={roller}
          subeler={subeler}
          kaydediliyor={kaydediliyor}
          onAdSoyad={setAdSoyad}
          onEmail={setEmail}
          onSifre={setSifre}
          onAktifMi={setAktifMi}
          onRolToggle={(id) => toggleId(rolIdleri, id, setRolIdleri)}
          onSubeToggle={(id) => toggleId(subeIdleri, id, setSubeIdleri)}
          onSubmit={(e) => void kaydet(e)}
          onIptal={formuSifirla}
        />
      )}

      {sifreKullanici && (
        <form className="form-kutu firma-form" onSubmit={(e) => void sifreKaydet(e)}>
          <h3>Şifre Değiştir — {sifreKullanici.AdSoyad}</h3>
          <label htmlFor="yeniSifre">Yeni Şifre</label>
          <input
            id="yeniSifre"
            type="password"
            value={yeniSifre}
            onChange={(e) => setYeniSifre(e.target.value)}
            required
            minLength={3}
          />
          <div className="form-aksiyonlar">
            <button className="birincil-dugme" type="submit" disabled={kaydediliyor}>
              Kaydet
            </button>
            <button
              type="button"
              className="ikincil-dugme"
              onClick={() => {
                setSifreKullanici(null)
                setYeniSifre('')
              }}
            >
              İptal
            </button>
          </div>
        </form>
      )}

      <div className="tablo-sarici">
        <table>
          <thead>
            <tr>
              <th>Ad Soyad</th>
              <th>Email</th>
              <th>Rol</th>
              <th>Şubeler</th>
              <th>Durum</th>
              <th>İşlemler</th>
            </tr>
          </thead>
          <tbody>
            {yukleniyor ? (
              <tr>
                <td colSpan={6} className="bos-satir">
                  Yükleniyor...
                </td>
              </tr>
            ) : liste.length === 0 ? (
              <tr>
                <td colSpan={6} className="bos-satir">
                  Kayıt yok.
                </td>
              </tr>
            ) : (
              liste.map((k) => (
                <tr key={k.Id}>
                  <td>{k.AdSoyad}</td>
                  <td>{k.Email}</td>
                  <td>{k.Roller.join(', ') || '—'}</td>
                  <td>{k.Subeler.map((s) => s.SubeAdi).join(', ') || '—'}</td>
                  <td>{k.AktifMi ? 'Aktif' : 'Pasif'}</td>
                  <td>
                    <div className="islem-grup">
                      <button type="button" onClick={() => duzenleAc(k)}>
                        Düzenle
                      </button>
                      <button
                        type="button"
                        onClick={() => {
                          setSifreKullanici(k)
                          setYeniSifre('')
                          setHata('')
                        }}
                      >
                        Şifre Değiştir
                      </button>
                      <button
                        type="button"
                        disabled={!k.AktifMi}
                        onClick={() => void pasifYap(k.Id)}
                      >
                        Pasif Yap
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

export default KullanicilarSayfasi

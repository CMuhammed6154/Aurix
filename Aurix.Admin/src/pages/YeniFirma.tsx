import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import Bildirim from '../components/Bildirim'
import type { LisansPaketi } from '../models/LisansPaketi'
import { firmaGetir, firmaGuncelle, firmaOlustur } from '../services/FirmaServisi'
import { lisansPaketleriniGetir } from '../services/LisansPaketiService'

function YeniFirma() {
  const navigate = useNavigate()
  const { id } = useParams()
  const duzenlemeId = id ? Number(id) : null
  const duzenlemeModu = duzenlemeId !== null && !Number.isNaN(duzenlemeId)

  const [firmaAdi, setFirmaAdi] = useState('')
  const [altAlanAdi, setAltAlanAdi] = useState('')
  const [veritabaniAdi, setVeritabaniAdi] = useState('')
  const [paketler, setPaketler] = useState<LisansPaketi[]>([])
  const [lisansPaketiId, setLisansPaketiId] = useState('')
  const [ilkSubeAdi, setIlkSubeAdi] = useState('Merkez')
  const [yoneticiAdSoyad, setYoneticiAdSoyad] = useState('')
  const [yoneticiEmail, setYoneticiEmail] = useState('')
  const [yoneticiSifre, setYoneticiSifre] = useState('')
  const [aktifMi, setAktifMi] = useState(true)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [yukleniyor, setYukleniyor] = useState(duzenlemeModu)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')

  const secilenPaket = paketler.find((p) => p.Id === lisansPaketiId) ?? null

  useEffect(() => {
    if (duzenlemeModu) {
      return
    }

    let iptal = false
    async function paketleriYukle() {
      try {
        const veri = await lisansPaketleriniGetir(true)
        if (iptal) {
          return
        }
        setPaketler(veri)
        const standart = veri.find((p) => p.PaketAdi === 'Standart')
        setLisansPaketiId(standart?.Id ?? veri[0]?.Id ?? '')
      } catch {
        if (!iptal) {
          setHata('Lisans paketleri yüklenemedi.')
        }
      }
    }
    void paketleriYukle()
    return () => {
      iptal = true
    }
  }, [duzenlemeModu])

  useEffect(() => {
    if (duzenlemeId === null || Number.isNaN(duzenlemeId)) {
      return
    }

    const hedefId = duzenlemeId
    let iptal = false

    async function yukle() {
      try {
        setYukleniyor(true)
        setHata('')
        const firma = await firmaGetir(hedefId)
        if (!iptal) {
          setFirmaAdi(firma.FirmaAdi)
          setAltAlanAdi(firma.AltAlanAdi)
          setVeritabaniAdi(firma.VeritabaniAdi)
          setAktifMi(firma.AktifMi)
        }
      } catch {
        if (!iptal) {
          setHata('Firma bilgileri yüklenemedi.')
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

  function dogrula(): string | null {
    if (!firmaAdi.trim()) {
      return 'Firma adı zorunludur.'
    }
    if (!altAlanAdi.trim()) {
      return 'Alt alan adı zorunludur.'
    }
    if (!/^[a-z][a-z0-9_]*$/.test(altAlanAdi)) {
      return 'Alt alan adı küçük harfle başlamalı; yalnızca a-z, 0-9 ve _ kullanılabilir.'
    }
    if (!duzenlemeModu) {
      if (!lisansPaketiId) {
        return 'Lisans paketi seçimi zorunludur.'
      }
      if (!ilkSubeAdi.trim()) {
        return 'İlk şube adı zorunludur.'
      }
      if (!yoneticiAdSoyad.trim()) {
        return 'Yönetici ad soyad zorunludur.'
      }
      if (!yoneticiEmail.trim()) {
        return 'Yönetici e-posta zorunludur.'
      }
      if (yoneticiSifre.trim().length < 3) {
        return 'Yönetici şifresi en az 3 karakter olmalıdır.'
      }
    }
    return null
  }

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    setBasari('')
    const dogrulamaHatasi = dogrula()
    if (dogrulamaHatasi) {
      setHata(dogrulamaHatasi)
      return
    }

    setKaydediliyor(true)
    setHata('')

    try {
      if (duzenlemeModu && duzenlemeId !== null) {
        await firmaGuncelle(duzenlemeId, {
          FirmaAdi: firmaAdi.trim(),
          AltAlanAdi: altAlanAdi.trim(),
          VeritabaniAdi: veritabaniAdi,
          AktifMi: aktifMi,
        })
        setBasari('Firma güncellendi.')
        navigate(`/yonetim/firmalar/detay/${duzenlemeId}`)
      } else {
        const olusan = await firmaOlustur({
          FirmaAdi: firmaAdi.trim(),
          AltAlanAdi: altAlanAdi.trim(),
          LisansPaketiId: lisansPaketiId,
          IlkSubeAdi: ilkSubeAdi.trim(),
          YoneticiAdSoyad: yoneticiAdSoyad.trim(),
          YoneticiEmail: yoneticiEmail.trim(),
          YoneticiSifre: yoneticiSifre,
        })
        setBasari('Firma oluşturuldu.')
        navigate(`/yonetim/firmalar/detay/${olusan.Id}`)
      }
    } catch (err) {
      const mesaj = err instanceof Error ? err.message : ''
      setHata(
        mesaj && !mesaj.startsWith('{')
          ? mesaj
          : duzenlemeModu
            ? 'Firma güncellenemedi.'
            : 'Firma oluşturulamadı.',
      )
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
        <label htmlFor="firmaAdi">Firma Adı</label>
        <input
          id="firmaAdi"
          type="text"
          value={firmaAdi}
          onChange={(e) => setFirmaAdi(e.target.value)}
          required
        />

        <label htmlFor="altAlanAdi">Alt Alan Adı</label>
        <input
          id="altAlanAdi"
          type="text"
          value={altAlanAdi}
          onChange={(e) => setAltAlanAdi(e.target.value.toLowerCase())}
          pattern="[a-z][a-z0-9_]*"
          title="Küçük harf ile başlamalı; yalnızca a-z, 0-9 ve _"
          required
          disabled={duzenlemeModu}
        />

        {duzenlemeModu && (
          <>
            <label htmlFor="veritabaniAdi">Veritabanı Adı</label>
            <input id="veritabaniAdi" type="text" value={veritabaniAdi} readOnly />

            <label htmlFor="aktifMi">Durum</label>
            <select
              id="aktifMi"
              value={aktifMi ? 'aktif' : 'pasif'}
              onChange={(e) => setAktifMi(e.target.value === 'aktif')}
            >
              <option value="aktif">Aktif</option>
              <option value="pasif">Pasif</option>
            </select>
          </>
        )}

        {!duzenlemeModu && (
          <>
            <label htmlFor="lisansPaketiId">Lisans Paketi</label>
            <select
              id="lisansPaketiId"
              value={lisansPaketiId}
              onChange={(e) => setLisansPaketiId(e.target.value)}
              required
            >
              <option value="">Paket seçin</option>
              {paketler.map((paket) => (
                <option key={paket.Id} value={paket.Id}>
                  {paket.PaketAdi} (Kullanıcı: {paket.MaksimumKullaniciSayisi}, Şube:{' '}
                  {paket.MaksimumSubeSayisi})
                </option>
              ))}
            </select>
            {secilenPaket && (
              <p className="bolum-aciklama">
                Max kullanıcı: {secilenPaket.MaksimumKullaniciSayisi} · Max şube:{' '}
                {secilenPaket.MaksimumSubeSayisi}
                {secilenPaket.ModulListesi.length > 0
                  ? ` · Modüller: ${secilenPaket.ModulListesi.join(', ')}`
                  : ''}
              </p>
            )}

            <label htmlFor="ilkSubeAdi">İlk Şube Adı</label>
            <input
              id="ilkSubeAdi"
              type="text"
              value={ilkSubeAdi}
              onChange={(e) => setIlkSubeAdi(e.target.value)}
              required
            />

            <p className="bolum-aciklama">
              Veritabanı otomatik oluşturulur: aurix_{'{'}altalanadi{'}'}
            </p>

            <label htmlFor="yoneticiAdSoyad">Yönetici Ad Soyad</label>
            <input
              id="yoneticiAdSoyad"
              type="text"
              value={yoneticiAdSoyad}
              onChange={(e) => setYoneticiAdSoyad(e.target.value)}
              required
            />

            <label htmlFor="yoneticiEmail">Yönetici Email</label>
            <input
              id="yoneticiEmail"
              type="email"
              value={yoneticiEmail}
              onChange={(e) => setYoneticiEmail(e.target.value)}
              required
            />

            <label htmlFor="yoneticiSifre">Yönetici Şifre</label>
            <input
              id="yoneticiSifre"
              type="password"
              value={yoneticiSifre}
              onChange={(e) => setYoneticiSifre(e.target.value)}
              required
              autoComplete="new-password"
              minLength={3}
            />
          </>
        )}

        <Bildirim tip="hata" mesaj={hata} />
        <Bildirim tip="basari" mesaj={basari} />

        <div className="form-aksiyonlar">
          <button className="birincil-dugme" type="submit" disabled={kaydediliyor}>
            {kaydediliyor ? 'Kaydediliyor...' : 'Kaydet'}
          </button>
          <Link className="ikincil-dugme" to="/yonetim/firmalar">
            İptal
          </Link>
        </div>
      </form>
    </div>
  )
}

export default YeniFirma

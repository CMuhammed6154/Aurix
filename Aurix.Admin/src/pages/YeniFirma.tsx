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
} from '../components/ui'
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
  const [alanHatalari, setAlanHatalari] = useState<Record<string, string>>({})

  const secilenPaket = paketler.find((p) => p.Id === lisansPaketiId) ?? null

  useEffect(() => {
    if (duzenlemeModu) return

    let iptal = false
    async function paketleriYukle() {
      try {
        const veri = await lisansPaketleriniGetir(true)
        if (iptal) return
        setPaketler(veri)
        const standart = veri.find((p) => p.PaketAdi === 'Standart')
        setLisansPaketiId(standart?.Id ?? veri[0]?.Id ?? '')
      } catch {
        if (!iptal) setHata('Lisans paketleri yüklenemedi.')
      }
    }
    void paketleriYukle()
    return () => {
      iptal = true
    }
  }, [duzenlemeModu])

  useEffect(() => {
    if (duzenlemeId === null || Number.isNaN(duzenlemeId)) return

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
        if (!iptal) setHata('Firma bilgileri yüklenemedi.')
      } finally {
        if (!iptal) setYukleniyor(false)
      }
    }

    void yukle()
    return () => {
      iptal = true
    }
  }, [duzenlemeId])

  function dogrula(): string | null {
    const hatalar: Record<string, string> = {}
    if (!firmaAdi.trim()) hatalar.firmaAdi = 'Firma adı zorunludur.'
    if (!altAlanAdi.trim()) hatalar.altAlanAdi = 'Alt alan adı zorunludur.'
    else if (!/^[a-z][a-z0-9_]*$/.test(altAlanAdi)) {
      hatalar.altAlanAdi =
        'Küçük harfle başlamalı; yalnızca a-z, 0-9 ve _ kullanılabilir.'
    }
    if (!duzenlemeModu) {
      if (!lisansPaketiId) hatalar.lisansPaketiId = 'Lisans paketi seçimi zorunludur.'
      if (!ilkSubeAdi.trim()) hatalar.ilkSubeAdi = 'İlk şube adı zorunludur.'
      if (!yoneticiAdSoyad.trim()) hatalar.yoneticiAdSoyad = 'Yönetici ad soyad zorunludur.'
      if (!yoneticiEmail.trim()) hatalar.yoneticiEmail = 'Yönetici e-posta zorunludur.'
      if (yoneticiSifre.trim().length < 8) {
        hatalar.yoneticiSifre = 'Şifre en az 8 karakter olmalıdır.'
      } else if (!/[A-ZÇĞİÖŞÜ]/.test(yoneticiSifre) || !/[a-zçğıöşü]/.test(yoneticiSifre) || !/\d/.test(yoneticiSifre)) {
        hatalar.yoneticiSifre = 'Şifre en az bir büyük harf, bir küçük harf ve bir rakam içermelidir.'
      }
    }
    setAlanHatalari(hatalar)
    const ilk = Object.values(hatalar)[0]
    return ilk ?? null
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
      <div className="ax-page">
        <Loading blokMu metin="Firma bilgileri yükleniyor…" />
      </div>
    )
  }

  return (
    <div className="ax-page">
      <form className="ax-form-card" onSubmit={kaydet} noValidate>
        <h2 className="ax-form-card__title">
          {duzenlemeModu ? 'Firma Düzenle' : 'Yeni Firma'}
        </h2>
        <p className="ax-text-muted">
          {duzenlemeModu
            ? 'Firma kimlik ve durum bilgilerini güncelleyin.'
            : 'Yeni firma kaydı, ilk şube ve yönetici hesabı oluşturur.'}
        </p>

        <div className="ax-form-grid">
          <FormField
            label="Firma Adı"
            htmlFor="firmaAdi"
            zorunluMu
            hata={alanHatalari.firmaAdi}
          >
            <Input
              id="firmaAdi"
              value={firmaAdi}
              onChange={(e) => setFirmaAdi(e.target.value)}
              hataMi={!!alanHatalari.firmaAdi}
            />
          </FormField>

          <FormField
            label="Alt Alan Adı"
            htmlFor="altAlanAdi"
            zorunluMu
            hata={alanHatalari.altAlanAdi}
            aciklama="Örn: kuyumcu_a — veritabanı adı buna göre üretilir."
          >
            <Input
              id="altAlanAdi"
              value={altAlanAdi}
              onChange={(e) => setAltAlanAdi(e.target.value.toLowerCase())}
              disabled={duzenlemeModu}
              hataMi={!!alanHatalari.altAlanAdi}
            />
          </FormField>

          {duzenlemeModu && (
            <>
              <FormField label="Veritabanı Adı" htmlFor="veritabaniAdi" aciklama="Salt okunur.">
                <Input id="veritabaniAdi" value={veritabaniAdi} readOnly />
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
            </>
          )}
        </div>

        {!duzenlemeModu && (
          <>
            <div className="ax-form-section">
              <h3 className="ax-form-section__title">Lisans ve Şube</h3>
              <div className="ax-form-grid">
                <FormField
                  label="Lisans Paketi"
                  htmlFor="lisansPaketiId"
                  zorunluMu
                  hata={alanHatalari.lisansPaketiId}
                  className="ax-field--full"
                >
                  <Select
                    id="lisansPaketiId"
                    value={lisansPaketiId}
                    onChange={(e) => setLisansPaketiId(e.target.value)}
                    hataMi={!!alanHatalari.lisansPaketiId}
                    placeholder="Paket seçin"
                    options={paketler.map((p) => ({
                      value: p.Id,
                      label: `${p.PaketAdi} (Kullanıcı: ${p.MaksimumKullaniciSayisi}, Şube: ${p.MaksimumSubeSayisi})`,
                    }))}
                  />
                </FormField>

                {secilenPaket && (
                  <p className="ax-text-muted ax-field--full">
                    Max kullanıcı: {secilenPaket.MaksimumKullaniciSayisi} · Max şube:{' '}
                    {secilenPaket.MaksimumSubeSayisi}
                    {secilenPaket.ModulListesi.length > 0
                      ? ` · Modüller: ${secilenPaket.ModulListesi.join(', ')}`
                      : ''}
                  </p>
                )}

                <FormField
                  label="İlk Şube Adı"
                  htmlFor="ilkSubeAdi"
                  zorunluMu
                  hata={alanHatalari.ilkSubeAdi}
                  aciklama="Varsayılan: Merkez"
                >
                  <Input
                    id="ilkSubeAdi"
                    value={ilkSubeAdi}
                    onChange={(e) => setIlkSubeAdi(e.target.value)}
                    hataMi={!!alanHatalari.ilkSubeAdi}
                  />
                </FormField>

                <FormField
                  label="Veritabanı"
                  htmlFor="dbBilgi"
                  aciklama="Otomatik oluşturulur."
                >
                  <Input
                    id="dbBilgi"
                    value={altAlanAdi ? `aurix_${altAlanAdi}` : 'aurix_{altalanadi}'}
                    readOnly
                  />
                </FormField>
              </div>
            </div>

            <div className="ax-form-section">
              <h3 className="ax-form-section__title">Firma Yöneticisi</h3>
              <div className="ax-form-grid">
                <FormField
                  label="Ad Soyad"
                  htmlFor="yoneticiAdSoyad"
                  zorunluMu
                  hata={alanHatalari.yoneticiAdSoyad}
                >
                  <Input
                    id="yoneticiAdSoyad"
                    value={yoneticiAdSoyad}
                    onChange={(e) => setYoneticiAdSoyad(e.target.value)}
                    hataMi={!!alanHatalari.yoneticiAdSoyad}
                  />
                </FormField>

                <FormField
                  label="E-posta"
                  htmlFor="yoneticiEmail"
                  zorunluMu
                  hata={alanHatalari.yoneticiEmail}
                >
                  <Input
                    id="yoneticiEmail"
                    type="email"
                    value={yoneticiEmail}
                    onChange={(e) => setYoneticiEmail(e.target.value)}
                    hataMi={!!alanHatalari.yoneticiEmail}
                  />
                </FormField>

                <FormField
                  label="Şifre"
                  htmlFor="yoneticiSifre"
                  zorunluMu
                  hata={alanHatalari.yoneticiSifre}
                  aciklama="En az 8 karakter; büyük harf, küçük harf ve rakam."
                  className="ax-field--full"
                >
                  <Input
                    id="yoneticiSifre"
                    type="password"
                    value={yoneticiSifre}
                    onChange={(e) => setYoneticiSifre(e.target.value)}
                    autoComplete="new-password"
                    hataMi={!!alanHatalari.yoneticiSifre}
                  />
                </FormField>
              </div>
            </div>
          </>
        )}

        <Bildirim tip="hata" mesaj={hata} />
        <Bildirim tip="basari" mesaj={basari} />

        <div className="ax-form-actions">
          <Button type="submit" variant="primary" loading={kaydediliyor}>
            Kaydet
          </Button>
          <Link to="/yonetim/firmalar" className="ax-btn ax-btn--secondary">
            İptal
          </Link>
        </div>
      </form>
    </div>
  )
}

export default YeniFirma

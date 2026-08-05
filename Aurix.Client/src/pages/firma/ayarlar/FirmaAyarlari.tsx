import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { useSearchParams } from 'react-router-dom'
import AdresForm from '../../../components/AdresForm'
import FirmaBilgiForm from '../../../components/FirmaBilgiForm'
import SistemAyarForm from '../../../components/SistemAyarForm'
import {
  Badge,
  Button,
  EmptyState,
  FormField,
  Input,
  Loading,
} from '../../../components/ui'
import type { FirmaOturumSube } from '../../../models/FirmaAyarlar'
import { firmaAyarGetir, firmaAyarGuncelle } from '../../../services/FirmaAyarService'
import { firmaSubeleriniGetir } from '../../../services/KullaniciService'
import { sinifBirlestir } from '../../../utils/sinifBirlestir'

type Sekme = 'firma' | 'iletisim' | 'logo' | 'sistem' | 'subeler'

const SEKMELER: { id: Sekme; etiket: string }[] = [
  { id: 'firma', etiket: 'Firma Bilgisi' },
  { id: 'iletisim', etiket: 'İletişim' },
  { id: 'logo', etiket: 'Logo' },
  { id: 'sistem', etiket: 'Sistem Ayarları' },
  { id: 'subeler', etiket: 'Şubeler' },
]

function FirmaAyarlari() {
  const [searchParams, setSearchParams] = useSearchParams()
  const [yukleniyor, setYukleniyor] = useState(true)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState('')
  const [basari, setBasari] = useState('')
  const [sekme, setSekme] = useState<Sekme>(() => {
    const q = searchParams.get('sekme')
    return q === 'subeler' ||
      q === 'iletisim' ||
      q === 'logo' ||
      q === 'sistem' ||
      q === 'firma'
      ? q
      : 'firma'
  })
  const [subeler, setSubeler] = useState<FirmaOturumSube[]>([])

  const [firmaAdi, setFirmaAdi] = useState('')
  const [kisaAd, setKisaAd] = useState('')
  const [logoUrl, setLogoUrl] = useState('')
  const [vergiDairesi, setVergiDairesi] = useState('')
  const [vergiNo, setVergiNo] = useState('')
  const [telefon, setTelefon] = useState('')
  const [email, setEmail] = useState('')
  const [webSitesi, setWebSitesi] = useState('')
  const [adres, setAdres] = useState('')
  const [il, setIl] = useState('')
  const [ilce, setIlce] = useState('')
  const [postaKodu, setPostaKodu] = useState('')
  const [varsayilanSubeId, setVarsayilanSubeId] = useState<number | null>(null)
  const [paraBirimi, setParaBirimi] = useState('TRY')
  const [tarihFormati, setTarihFormati] = useState('dd.MM.yyyy')

  useEffect(() => {
    let iptal = false

    async function yukle() {
      try {
        setYukleniyor(true)
        setHata('')
        const [ayar, subeListesi] = await Promise.all([
          firmaAyarGetir(),
          firmaSubeleriniGetir(),
        ])
        if (iptal) return

        setFirmaAdi(ayar.FirmaAdi)
        setKisaAd(ayar.KisaAd)
        setLogoUrl(ayar.LogoUrl)
        setVergiDairesi(ayar.VergiDairesi)
        setVergiNo(ayar.VergiNo)
        setTelefon(ayar.Telefon)
        setEmail(ayar.Email)
        setWebSitesi(ayar.WebSitesi)
        setAdres(ayar.Adres)
        setIl(ayar.Il)
        setIlce(ayar.Ilce)
        setPostaKodu(ayar.PostaKodu)
        setVarsayilanSubeId(ayar.VarsayilanSubeId)
        setParaBirimi(ayar.ParaBirimi || 'TRY')
        setTarihFormati(ayar.TarihFormati || 'dd.MM.yyyy')
        setSubeler(subeListesi)
      } catch (err) {
        if (!iptal) {
          setHata(err instanceof Error ? err.message : 'Firma ayarları yüklenemedi.')
        }
      } finally {
        if (!iptal) setYukleniyor(false)
      }
    }

    void yukle()
    return () => {
      iptal = true
    }
  }, [])

  function firmaBilgiDegistir(alan: string, deger: string) {
    switch (alan) {
      case 'firmaAdi':
        setFirmaAdi(deger)
        break
      case 'kisaAd':
        setKisaAd(deger)
        break
      case 'logoUrl':
        setLogoUrl(deger)
        break
      case 'vergiDairesi':
        setVergiDairesi(deger)
        break
      case 'vergiNo':
        setVergiNo(deger)
        break
      case 'telefon':
        setTelefon(deger)
        break
      case 'email':
        setEmail(deger)
        break
      case 'webSitesi':
        setWebSitesi(deger)
        break
      default:
        break
    }
  }

  function adresDegistir(alan: string, deger: string) {
    switch (alan) {
      case 'adres':
        setAdres(deger)
        break
      case 'il':
        setIl(deger)
        break
      case 'ilce':
        setIlce(deger)
        break
      case 'postaKodu':
        setPostaKodu(deger)
        break
      default:
        break
    }
  }

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    if (sekme === 'subeler') return

    if (!firmaAdi.trim()) {
      setHata('Firma adı zorunludur.')
      setSekme('firma')
      return
    }

    try {
      setKaydediliyor(true)
      setHata('')
      setBasari('')
      const guncel = await firmaAyarGuncelle({
        FirmaAdi: firmaAdi.trim(),
        KisaAd: kisaAd.trim(),
        LogoUrl: logoUrl.trim(),
        VergiDairesi: vergiDairesi.trim(),
        VergiNo: vergiNo.trim(),
        Telefon: telefon.trim(),
        Email: email.trim(),
        WebSitesi: webSitesi.trim(),
        Adres: adres.trim(),
        Il: il.trim(),
        Ilce: ilce.trim(),
        PostaKodu: postaKodu.trim(),
        VarsayilanSubeId: varsayilanSubeId,
        ParaBirimi: paraBirimi,
        TarihFormati: tarihFormati,
      })
      setFirmaAdi(guncel.FirmaAdi)
      setBasari('Firma bilgileri güncellendi.')
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kayıt başarısız.')
    } finally {
      setKaydediliyor(false)
    }
  }

  if (yukleniyor) {
    return (
      <div className="ax-page">
        <Loading blokMu metin="Firma ayarları yükleniyor…" />
      </div>
    )
  }

  return (
    <div className="ax-page">
      <div className="ax-page__header">
        <div>
          <h1>Firma Bilgisi</h1>
          <p>Firmanızın genel, iletişim, logo, sistem ve şube bilgilerini yönetin.</p>
        </div>
      </div>

      {hata && <div className="hata">{hata}</div>}
      {basari && <div className="basari">{basari}</div>}

      <div className="ax-tabs" role="tablist">
        {SEKMELER.map((s) => (
          <button
            key={s.id}
            type="button"
            role="tab"
            aria-selected={sekme === s.id}
            className={sinifBirlestir(
              'ax-tabs__btn',
              sekme === s.id && 'ax-tabs__btn--active',
            )}
            onClick={() => {
              setSekme(s.id)
              if (s.id === 'firma') {
                setSearchParams({})
              } else {
                setSearchParams({ sekme: s.id })
              }
            }}
          >
            {s.etiket}
          </button>
        ))}
      </div>

      {sekme === 'subeler' ? (
        <div className="ax-form-card">
          <p className="ax-text-muted" style={{ margin: 0 }}>
            Şubeler bilgi amaçlı listelenir.
          </p>

          {subeler.length === 0 ? (
            <EmptyState
              baslik="Şube bulunamadı"
              aciklama="Bu firmaya henüz şube tanımlanmamış."
            />
          ) : (
            <section className="ax-sube-grid">
              {subeler.map((sube) => {
                const varsayilanMi = varsayilanSubeId === sube.SubeId
                return (
                  <article key={sube.SubeId} className="ax-sube-kart">
                    <div className="ax-page__header" style={{ marginBottom: 0 }}>
                      <h2 className="ax-sube-kart__baslik">{sube.SubeAdi}</h2>
                      <Badge variant={sube.AktifMi ? 'success' : 'neutral'}>
                        {sube.AktifMi ? 'Aktif' : 'Pasif'}
                      </Badge>
                    </div>
                    <div className="ax-sube-kart__meta">
                      <div>
                        Durum: <strong>{sube.AktifMi ? 'Kullanılabilir' : 'Pasif'}</strong>
                      </div>
                      <div>
                        Varsayılan şube:{' '}
                        <strong>{varsayilanMi ? 'Evet' : 'Hayır'}</strong>
                      </div>
                    </div>
                  </article>
                )
              })}
            </section>
          )}
        </div>
      ) : (
        <form className="ax-form-card" onSubmit={(e) => void kaydet(e)} noValidate>
          {sekme === 'firma' && (
            <FirmaBilgiForm
              firmaAdi={firmaAdi}
              kisaAd={kisaAd}
              logoUrl={logoUrl}
              vergiDairesi={vergiDairesi}
              vergiNo={vergiNo}
              telefon={telefon}
              email={email}
              webSitesi={webSitesi}
              onChange={firmaBilgiDegistir}
              sadeceFirma
            />
          )}

          {sekme === 'iletisim' && (
            <>
              <FirmaBilgiForm
                firmaAdi={firmaAdi}
                kisaAd={kisaAd}
                logoUrl={logoUrl}
                vergiDairesi={vergiDairesi}
                vergiNo={vergiNo}
                telefon={telefon}
                email={email}
                webSitesi={webSitesi}
                onChange={firmaBilgiDegistir}
                sadeceIletisim
              />
              <AdresForm
                adres={adres}
                il={il}
                ilce={ilce}
                postaKodu={postaKodu}
                onChange={adresDegistir}
              />
            </>
          )}

          {sekme === 'logo' && (
            <div className="ax-form-grid">
              <FormField
                label="Logo URL"
                htmlFor="logoUrl"
                aciklama="Firmanızın logo adresini girin."
                className="ax-field--full"
              >
                <Input
                  id="logoUrl"
                  value={logoUrl}
                  onChange={(e) => firmaBilgiDegistir('logoUrl', e.target.value)}
                  placeholder="https://..."
                />
              </FormField>
              {logoUrl && (
                <div className="ax-field--full">
                  <p className="ax-text-muted">Önizleme</p>
                  <img
                    src={logoUrl}
                    alt="Firma logosu"
                    style={{
                      maxHeight: 72,
                      maxWidth: 220,
                      objectFit: 'contain',
                      marginTop: 8,
                      border: '1px solid var(--ax-color-border)',
                      borderRadius: 6,
                      padding: 8,
                      background: '#fff',
                    }}
                    onError={(e) => {
                      ;(e.target as HTMLImageElement).style.display = 'none'
                    }}
                  />
                </div>
              )}
            </div>
          )}

          {sekme === 'sistem' && (
            <SistemAyarForm
              varsayilanSubeId={varsayilanSubeId}
              paraBirimi={paraBirimi}
              tarihFormati={tarihFormati}
              subeler={subeler}
              onVarsayilanSubeId={setVarsayilanSubeId}
              onParaBirimi={setParaBirimi}
              onTarihFormati={setTarihFormati}
            />
          )}

          <div className="ax-form-actions">
            <Button type="submit" variant="primary" loading={kaydediliyor}>
              Kaydet
            </Button>
          </div>
        </form>
      )}
    </div>
  )
}

export default FirmaAyarlari

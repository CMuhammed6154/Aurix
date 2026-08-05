import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { useSearchParams } from 'react-router-dom'
import AdresForm from '../../../components/AdresForm'
import DosyaYukleme from '../../../components/DosyaYukleme'
import FirmaBilgiForm from '../../../components/FirmaBilgiForm'
import SistemAyarForm from '../../../components/SistemAyarForm'
import {
  Badge,
  Button,
  EmptyState,
  Loading,
} from '../../../components/ui'
import type { FirmaOturumSube } from '../../../models/FirmaAyarlar'
import { dosyaOnizlemeBlobUrlAl } from '../../../services/DosyaService'
import { firmaAyarGetir, firmaAyarGuncelle } from '../../../services/FirmaAyarService'
import {
  firmaSubeIletisimGuncelle,
  firmaTumSubeleriGetir,
} from '../../../services/KullaniciService'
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
  const [duzenlenenSubeId, setDuzenlenenSubeId] = useState<number | null>(null)
  const [subeForm, setSubeForm] = useState({
    YetkiliKisi: '',
    Telefon: '',
    Email: '',
    Adres: '',
    Il: '',
    Ilce: '',
    PostaKodu: '',
    VergiDairesi: '',
    VergiNo: '',
  })

  const [firmaAdi, setFirmaAdi] = useState('')
  const [kisaAd, setKisaAd] = useState('')
  const [logoUrl, setLogoUrl] = useState('')
  const [logoOnizlemeUrl, setLogoOnizlemeUrl] = useState('')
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
    let olusturulanBlob: string | null = null

    async function onizlemeYukle() {
      if (!logoUrl.trim()) {
        setLogoOnizlemeUrl('')
        return
      }

      const blobUrl = await dosyaOnizlemeBlobUrlAl(logoUrl.trim())
      if (iptal) {
        if (blobUrl?.startsWith('blob:')) URL.revokeObjectURL(blobUrl)
        return
      }

      if (blobUrl?.startsWith('blob:')) {
        olusturulanBlob = blobUrl
      }

      setLogoOnizlemeUrl(blobUrl ?? '')
    }

    void onizlemeYukle()
    return () => {
      iptal = true
      if (olusturulanBlob) URL.revokeObjectURL(olusturulanBlob)
    }
  }, [logoUrl])

  useEffect(() => {
    let iptal = false

    async function yukle() {
      try {
        setYukleniyor(true)
        setHata('')
        const [ayar, subeListesi] = await Promise.all([
          firmaAyarGetir(),
          firmaTumSubeleriGetir(),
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
            Yeni şube yalnızca Aurix Admin panelinden oluşturulur. Buradan şube iletişim
            bilgilerini güncelleyebilirsiniz; aktif/pasif ve lisans limiti Admin yönetir.
          </p>

          {subeler.length === 0 ? (
            <EmptyState
              baslik="Şube bulunamadı"
              aciklama="Bu firmaya henüz şube tanımlanmamış. Aurix Admin ile iletişime geçin."
            />
          ) : (
            <section className="ax-sube-grid">
              {subeler.map((sube) => {
                const varsayilanMi = varsayilanSubeId === sube.SubeId
                const duzenleniyor = duzenlenenSubeId === sube.SubeId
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
                        Kod: <strong>{sube.SubeKodu || '—'}</strong>
                      </div>
                      <div>
                        Varsayılan: <strong>{varsayilanMi ? 'Evet' : 'Hayır'}</strong>
                      </div>
                      {!duzenleniyor && (
                        <>
                          <div>Yetkili: {sube.YetkiliKisi || '—'}</div>
                          <div>Telefon: {sube.Telefon || '—'}</div>
                          <div>E-posta: {sube.Email || '—'}</div>
                        </>
                      )}
                    </div>

                    {duzenleniyor ? (
                      <form
                        className="ax-form-grid"
                        style={{ marginTop: 12 }}
                        onSubmit={(e) => {
                          e.preventDefault()
                          void (async () => {
                            try {
                              setKaydediliyor(true)
                              setHata('')
                              await firmaSubeIletisimGuncelle(sube.SubeId, subeForm)
                              setBasari('Şube bilgileri güncellendi.')
                              setDuzenlenenSubeId(null)
                              setSubeler(await firmaTumSubeleriGetir())
                            } catch (err) {
                              setHata(
                                err instanceof Error ? err.message : 'Şube güncellenemedi.',
                              )
                            } finally {
                              setKaydediliyor(false)
                            }
                          })()
                        }}
                      >
                        {(
                          [
                            ['YetkiliKisi', 'Yetkili kişi'],
                            ['Telefon', 'Telefon'],
                            ['Email', 'E-posta'],
                            ['Adres', 'Adres'],
                            ['Il', 'İl'],
                            ['Ilce', 'İlçe'],
                            ['PostaKodu', 'Posta kodu'],
                            ['VergiDairesi', 'Vergi dairesi'],
                            ['VergiNo', 'Vergi no'],
                          ] as const
                        ).map(([alan, etiket]) => (
                          <label key={alan} className="ax-field">
                            <span className="ax-field__label">{etiket}</span>
                            <input
                              className="ax-input"
                              value={subeForm[alan]}
                              onChange={(e) =>
                                setSubeForm((onceki) => ({ ...onceki, [alan]: e.target.value }))
                              }
                            />
                          </label>
                        ))}
                        <div className="ax-form-actions ax-field--full">
                          <Button type="submit" variant="primary" loading={kaydediliyor}>
                            Kaydet
                          </Button>
                          <Button
                            type="button"
                            variant="secondary"
                            onClick={() => setDuzenlenenSubeId(null)}
                          >
                            İptal
                          </Button>
                        </div>
                      </form>
                    ) : (
                      <div className="ax-form-actions" style={{ marginTop: 12 }}>
                        <Button
                          type="button"
                          variant="secondary"
                          size="sm"
                          onClick={() => {
                            setDuzenlenenSubeId(sube.SubeId)
                            setSubeForm({
                              YetkiliKisi: sube.YetkiliKisi ?? '',
                              Telefon: sube.Telefon ?? '',
                              Email: sube.Email ?? '',
                              Adres: sube.Adres ?? '',
                              Il: sube.Il ?? '',
                              Ilce: sube.Ilce ?? '',
                              PostaKodu: sube.PostaKodu ?? '',
                              VergiDairesi: sube.VergiDairesi ?? '',
                              VergiNo: sube.VergiNo ?? '',
                            })
                            setBasari('')
                            setHata('')
                          }}
                        >
                          Düzenle
                        </Button>
                      </div>
                    )}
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
              <div className="ax-field--full">
                <DosyaYukleme
                  dosyaTuru="logo"
                  kabulEdilen="image/png,image/jpeg,image/webp,.png,.jpg,.jpeg,.webp"
                  etiket="Logo yükle"
                  aciklama="Logo en fazla 5 MB; jpg, jpeg, png veya webp. Erişim yalnızca yetkili API ile."
                  onYuklendi={(dosya) => {
                    setLogoUrl(dosya.ErisimUrl)
                    setBasari('Logo yüklendi. Kaydet ile ayarlara uygulayın.')
                    setHata('')
                  }}
                />
              </div>
              {logoUrl && (
                <div className="ax-field--full">
                  <p className="ax-text-muted">Önizleme</p>
                  {logoOnizlemeUrl ? (
                    <img
                      src={logoOnizlemeUrl}
                      alt="Firma logosu"
                      className="ax-logo-onizleme"
                      onError={(e) => {
                        ;(e.target as HTMLImageElement).style.display = 'none'
                      }}
                    />
                  ) : (
                    <p className="ax-field__hint">
                      Önizleme yok (eski /uploads adresi veya yetkisiz erişim). Logoyu yeniden yükleyin.
                    </p>
                  )}
                  <p className="ax-field__hint" style={{ marginTop: 8 }}>
                    {logoUrl}
                  </p>
                </div>
              )}
            </div>
          )}

          {sekme === 'sistem' && (
            <SistemAyarForm
              varsayilanSubeId={varsayilanSubeId}
              paraBirimi={paraBirimi}
              tarihFormati={tarihFormati}
              subeler={subeler.filter((s) => s.AktifMi)}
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

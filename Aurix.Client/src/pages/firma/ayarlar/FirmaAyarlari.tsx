import AdresForm from '../../../components/AdresForm'
import DosyaYukleme from '../../../components/DosyaYukleme'
import FirmaBilgiForm from '../../../components/FirmaBilgiForm'
import SistemAyarForm from '../../../components/SistemAyarForm'
import FirmaAyarSekmeler from '../../../components/firmaAyar/FirmaAyarSekmeler'
import FirmaAyarSubePaneli from '../../../components/firmaAyar/FirmaAyarSubePaneli'
import FirmaAyarTanimlamalarPaneli from '../../../components/firmaAyar/FirmaAyarTanimlamalarPaneli'
import FirmaAyarTemaPaneli from '../../../components/firmaAyar/FirmaAyarTemaPaneli'
import { Button, Loading } from '../../../components/ui'
import { useFirmaAyarlari } from '../../../hooks/useFirmaAyarlari'

function FirmaAyarlari() {
  const a = useFirmaAyarlari()

  if (a.yukleniyor) {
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
          <h1>Firma Tanımları</h1>
          <p>
            Firmanızın genel, iletişim, logo, sistem, şube ve tanım bilgilerini yönetin.
          </p>
        </div>
      </div>

      {a.hata && <div className="hata">{a.hata}</div>}
      {a.basari && <div className="basari">{a.basari}</div>}

      <FirmaAyarSekmeler sekme={a.sekme} onSekme={a.sekmeDegistir} />

      {a.sekme === 'subeler' ? (
        <FirmaAyarSubePaneli
          subeler={a.subeler}
          varsayilanSubeId={a.varsayilanSubeId}
          duzenlenenSubeId={a.duzenlenenSubeId}
          subeForm={a.subeForm}
          kaydediliyor={a.kaydediliyor}
          onSubeForm={a.setSubeForm}
          onDuzenleAc={a.subeDuzenleAc}
          onDuzenleIptal={() => a.setDuzenlenenSubeId(null)}
          onKaydet={(id) => void a.subeKaydet(id)}
        />
      ) : a.sekme === 'tanimlamalar' ? (
        <FirmaAyarTanimlamalarPaneli />
      ) : a.sekme === 'tema' ? (
        <FirmaAyarTemaPaneli />
      ) : (
        <form className="ax-form-card" onSubmit={(e) => void a.kaydet(e)} noValidate>
          {a.sekme === 'firma' && (
            <FirmaBilgiForm
              firmaAdi={a.firmaAdi}
              kisaAd={a.kisaAd}
              logoUrl={a.logoUrl}
              vergiDairesi={a.vergiDairesi}
              vergiNo={a.vergiNo}
              telefon={a.telefon}
              email={a.email}
              webSitesi={a.webSitesi}
              onChange={a.firmaBilgiDegistir}
              sadeceFirma
            />
          )}

          {a.sekme === 'iletisim' && (
            <>
              <FirmaBilgiForm
                firmaAdi={a.firmaAdi}
                kisaAd={a.kisaAd}
                logoUrl={a.logoUrl}
                vergiDairesi={a.vergiDairesi}
                vergiNo={a.vergiNo}
                telefon={a.telefon}
                email={a.email}
                webSitesi={a.webSitesi}
                onChange={a.firmaBilgiDegistir}
                sadeceIletisim
              />
              <AdresForm
                adres={a.adres}
                il={a.il}
                ilce={a.ilce}
                postaKodu={a.postaKodu}
                onChange={a.adresDegistir}
              />
            </>
          )}

          {a.sekme === 'logo' && (
            <div className="ax-form-grid">
              <div className="ax-field--full">
                <DosyaYukleme
                  dosyaTuru="logo"
                  kabulEdilen="image/png,image/jpeg,image/webp,.png,.jpg,.jpeg,.webp"
                  etiket="Logo yükle"
                  aciklama="Logo en fazla 5 MB; jpg, jpeg, png veya webp. Erişim yalnızca yetkili API ile."
                  onYuklendi={(dosya) => a.logoYuklendi(dosya.ErisimUrl)}
                />
              </div>
              {a.logoUrl && (
                <div className="ax-field--full">
                  <p className="ax-text-muted">Önizleme</p>
                  {a.logoOnizlemeUrl ? (
                    <img
                      src={a.logoOnizlemeUrl}
                      alt="Firma logosu"
                      className="ax-logo-onizleme"
                      onError={(e) => {
                        ;(e.target as HTMLImageElement).style.display = 'none'
                      }}
                    />
                  ) : (
                    <p className="ax-field__hint">
                      Önizleme yok (eski /uploads adresi veya yetkisiz erişim). Logoyu yeniden
                      yükleyin.
                    </p>
                  )}
                  <p className="ax-field__hint" style={{ marginTop: 8 }}>
                    {a.logoUrl}
                  </p>
                </div>
              )}
            </div>
          )}

          {a.sekme === 'sistem' && (
            <SistemAyarForm
              varsayilanSubeId={a.varsayilanSubeId}
              paraBirimi={a.paraBirimi}
              tarihFormati={a.tarihFormati}
              subeler={a.subeler.filter((s) => s.AktifMi)}
              onVarsayilanSubeId={a.setVarsayilanSubeId}
              onParaBirimi={a.setParaBirimi}
              onTarihFormati={a.setTarihFormati}
            />
          )}

          <div className="ax-form-actions">
            <Button type="submit" variant="primary" loading={a.kaydediliyor}>
              Kaydet
            </Button>
          </div>
        </form>
      )}
    </div>
  )
}

export default FirmaAyarlari

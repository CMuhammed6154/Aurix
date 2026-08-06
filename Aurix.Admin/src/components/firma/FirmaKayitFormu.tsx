import type { FormEvent } from 'react'
import { Link } from 'react-router-dom'
import Bildirim from '../Bildirim'
import { Button, FormField, Input, Select } from '../ui'
import type { LisansPaketi } from '../../models/LisansPaketi'

type Props = {
  duzenlemeModu: boolean
  firmaAdi: string
  onFirmaAdi: (deger: string) => void
  altAlanAdi: string
  onAltAlanAdi: (deger: string) => void
  veritabaniAdi: string
  paketler: LisansPaketi[]
  lisansPaketiId: string
  onLisansPaketiId: (deger: string) => void
  ilkSubeAdi: string
  onIlkSubeAdi: (deger: string) => void
  yoneticiAdSoyad: string
  onYoneticiAdSoyad: (deger: string) => void
  yoneticiEmail: string
  onYoneticiEmail: (deger: string) => void
  yoneticiSifre: string
  onYoneticiSifre: (deger: string) => void
  aktifMi: boolean
  onAktifMi: (deger: boolean) => void
  kaydediliyor: boolean
  hata: string
  basari: string
  alanHatalari: Record<string, string>
  secilenPaket: LisansPaketi | null
  onKaydet: (e: FormEvent) => void
}

function FirmaKayitFormu({
  duzenlemeModu,
  firmaAdi,
  onFirmaAdi,
  altAlanAdi,
  onAltAlanAdi,
  veritabaniAdi,
  paketler,
  lisansPaketiId,
  onLisansPaketiId,
  ilkSubeAdi,
  onIlkSubeAdi,
  yoneticiAdSoyad,
  onYoneticiAdSoyad,
  yoneticiEmail,
  onYoneticiEmail,
  yoneticiSifre,
  onYoneticiSifre,
  aktifMi,
  onAktifMi,
  kaydediliyor,
  hata,
  basari,
  alanHatalari,
  secilenPaket,
  onKaydet,
}: Props) {
  return (
    <form className="ax-form-card" onSubmit={onKaydet} noValidate>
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
            onChange={(e) => onFirmaAdi(e.target.value)}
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
            onChange={(e) => onAltAlanAdi(e.target.value.toLowerCase())}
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
                onChange={(e) => onAktifMi(e.target.value === 'aktif')}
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
                  onChange={(e) => onLisansPaketiId(e.target.value)}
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
                  onChange={(e) => onIlkSubeAdi(e.target.value)}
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
                  onChange={(e) => onYoneticiAdSoyad(e.target.value)}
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
                  onChange={(e) => onYoneticiEmail(e.target.value)}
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
                  onChange={(e) => onYoneticiSifre(e.target.value)}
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
  )
}

export default FirmaKayitFormu

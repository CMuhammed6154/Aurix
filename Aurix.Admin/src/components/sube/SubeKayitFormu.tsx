import type { FormEvent } from 'react'
import { Link } from 'react-router-dom'
import type { FirmaSubeOlusturIstek } from '../../models/FirmaSube'
import { Button, FormField, Input, Select, Textarea } from '../ui'

type Props = {
  form: FirmaSubeOlusturIstek
  duzenlemeMi: boolean
  kaydediliyor: boolean
  alanHatalari: Record<string, string>
  geriYol: string
  onAlanGuncelle: <K extends keyof FirmaSubeOlusturIstek>(
    alan: K,
    deger: FirmaSubeOlusturIstek[K],
  ) => void
  onKaydet: (e: FormEvent) => void
}

function SubeKayitFormu({
  form,
  duzenlemeMi,
  kaydediliyor,
  alanHatalari,
  geriYol,
  onAlanGuncelle,
  onKaydet,
}: Props) {
  return (
    <form className="ax-form-card" onSubmit={onKaydet} noValidate>
      <div className="ax-page__header" style={{ marginBottom: 0 }}>
        <div>
          <h2 className="ax-form-card__title">
            {duzenlemeMi ? 'Şube Düzenle' : 'Yeni Şube'}
          </h2>
          <p className="ax-text-muted">Şube iletişim ve vergi bilgilerini yönetin.</p>
        </div>
        <Link to={geriYol} className="ax-btn ax-btn--secondary ax-btn--sm">
          Geri
        </Link>
      </div>

      <div className="ax-form-section" style={{ borderTop: 0, paddingTop: 0 }}>
        <h3 className="ax-form-section__title">Temel Bilgiler</h3>
        <div className="ax-form-grid">
          <FormField label="Şube Adı" htmlFor="subeAdi" zorunluMu hata={alanHatalari.SubeAdi}>
            <Input
              id="subeAdi"
              value={form.SubeAdi}
              onChange={(e) => onAlanGuncelle('SubeAdi', e.target.value)}
              hataMi={!!alanHatalari.SubeAdi}
            />
          </FormField>
          <FormField label="Şube Kodu" htmlFor="subeKodu" zorunluMu hata={alanHatalari.SubeKodu}>
            <Input
              id="subeKodu"
              value={form.SubeKodu}
              onChange={(e) => onAlanGuncelle('SubeKodu', e.target.value)}
              hataMi={!!alanHatalari.SubeKodu}
            />
          </FormField>
          <FormField label="Yetkili Kişi" htmlFor="yetkiliKisi">
            <Input
              id="yetkiliKisi"
              value={form.YetkiliKisi}
              onChange={(e) => onAlanGuncelle('YetkiliKisi', e.target.value)}
            />
          </FormField>
          {!duzenlemeMi && (
            <FormField label="Durum" htmlFor="aktifMi">
              <Select
                id="aktifMi"
                value={form.AktifMi ? 'aktif' : 'pasif'}
                onChange={(e) => onAlanGuncelle('AktifMi', e.target.value === 'aktif')}
                options={[
                  { value: 'aktif', label: 'Aktif' },
                  { value: 'pasif', label: 'Pasif' },
                ]}
              />
            </FormField>
          )}
        </div>
      </div>

      <div className="ax-form-section">
        <h3 className="ax-form-section__title">İletişim</h3>
        <div className="ax-form-grid">
          <FormField label="Telefon" htmlFor="telefon">
            <Input
              id="telefon"
              value={form.Telefon}
              onChange={(e) => onAlanGuncelle('Telefon', e.target.value)}
            />
          </FormField>
          <FormField label="E-posta" htmlFor="email">
            <Input
              id="email"
              type="email"
              value={form.Email}
              onChange={(e) => onAlanGuncelle('Email', e.target.value)}
            />
          </FormField>
          <FormField label="Adres" htmlFor="adres" className="ax-field--full">
            <Textarea
              id="adres"
              rows={3}
              value={form.Adres}
              onChange={(e) => onAlanGuncelle('Adres', e.target.value)}
            />
          </FormField>
          <FormField label="İl" htmlFor="il">
            <Input
              id="il"
              value={form.Il}
              onChange={(e) => onAlanGuncelle('Il', e.target.value)}
            />
          </FormField>
          <FormField label="İlçe" htmlFor="ilce">
            <Input
              id="ilce"
              value={form.Ilce}
              onChange={(e) => onAlanGuncelle('Ilce', e.target.value)}
            />
          </FormField>
          <FormField label="Posta Kodu" htmlFor="postaKodu">
            <Input
              id="postaKodu"
              value={form.PostaKodu}
              onChange={(e) => onAlanGuncelle('PostaKodu', e.target.value)}
            />
          </FormField>
        </div>
      </div>

      <div className="ax-form-section">
        <h3 className="ax-form-section__title">Vergi</h3>
        <div className="ax-form-grid">
          <FormField label="Vergi Dairesi" htmlFor="vergiDairesi">
            <Input
              id="vergiDairesi"
              value={form.VergiDairesi}
              onChange={(e) => onAlanGuncelle('VergiDairesi', e.target.value)}
            />
          </FormField>
          <FormField label="Vergi No" htmlFor="vergiNo">
            <Input
              id="vergiNo"
              value={form.VergiNo}
              onChange={(e) => onAlanGuncelle('VergiNo', e.target.value)}
            />
          </FormField>
        </div>
      </div>

      <div className="ax-form-actions">
        <Button type="submit" variant="primary" loading={kaydediliyor}>
          Kaydet
        </Button>
        <Link to={geriYol} className="ax-btn ax-btn--secondary">
          İptal
        </Link>
      </div>
    </form>
  )
}

export default SubeKayitFormu

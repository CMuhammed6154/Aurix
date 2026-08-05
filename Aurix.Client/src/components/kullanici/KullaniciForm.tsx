import type { FormEvent } from 'react'
import type { FirmaKullanici, FirmaOturumSube, FirmaRol } from '../../models/FirmaAyarlar'
import { Button, FormField, Input, Select } from '../ui'

type Props = {
  baslik: string
  adSoyad: string
  email: string
  sifre: string
  sifreGoster: boolean
  aktifMi: boolean
  rolIdleri: number[]
  subeIdleri: number[]
  roller: FirmaRol[]
  subeler: FirmaOturumSube[]
  kaydediliyor: boolean
  onAdSoyad: (v: string) => void
  onEmail: (v: string) => void
  onSifre: (v: string) => void
  onAktifMi: (v: boolean) => void
  onRolToggle: (id: number) => void
  onSubeToggle: (id: number) => void
  onSubmit: (e: FormEvent) => void
  onIptal: () => void
}

function KullaniciForm(props: Props) {
  return (
    <form className="ax-form-card" onSubmit={props.onSubmit} noValidate>
      <h3 className="ax-form-card__title">{props.baslik}</h3>

      <div className="ax-form-grid">
        <FormField label="Ad Soyad" htmlFor="kullaniciAdSoyad" zorunluMu>
          <Input
            id="kullaniciAdSoyad"
            value={props.adSoyad}
            onChange={(e) => props.onAdSoyad(e.target.value)}
            required
          />
        </FormField>

        <FormField label="E-posta" htmlFor="kullaniciEmail" zorunluMu>
          <Input
            id="kullaniciEmail"
            type="email"
            value={props.email}
            onChange={(e) => props.onEmail(e.target.value)}
            required
          />
        </FormField>

        {props.sifreGoster && (
          <FormField
            label="Şifre"
            htmlFor="kullaniciSifre"
            zorunluMu
            aciklama="En az 8 karakter; büyük harf, küçük harf ve rakam."
            className="ax-field--full"
          >
            <Input
              id="kullaniciSifre"
              type="password"
              value={props.sifre}
              onChange={(e) => props.onSifre(e.target.value)}
              required
              minLength={8}
              autoComplete="new-password"
            />
          </FormField>
        )}

        <FormField label="Durum" htmlFor="kullaniciAktif">
          <Select
            id="kullaniciAktif"
            value={props.aktifMi ? 'aktif' : 'pasif'}
            onChange={(e) => props.onAktifMi(e.target.value === 'aktif')}
            options={[
              { value: 'aktif', label: 'Aktif' },
              { value: 'pasif', label: 'Pasif' },
            ]}
          />
        </FormField>

        <FormField label="Rol Seçimi" htmlFor="roller" className="ax-field--full">
          <div className="ax-secim-listesi">
            {props.roller
              .filter((r) => r.AktifMi)
              .map((rol) => (
                <label key={rol.Id} className="ax-secim-oge">
                  <input
                    type="checkbox"
                    checked={props.rolIdleri.includes(rol.Id)}
                    onChange={() => props.onRolToggle(rol.Id)}
                  />
                  {rol.RolAdi}
                </label>
              ))}
          </div>
        </FormField>

        <FormField label="Şube Seçimi" htmlFor="subeler" className="ax-field--full">
          <div className="ax-secim-listesi">
            {props.subeler.map((sube) => (
              <label key={sube.SubeId} className="ax-secim-oge">
                <input
                  type="checkbox"
                  checked={props.subeIdleri.includes(sube.SubeId)}
                  onChange={() => props.onSubeToggle(sube.SubeId)}
                />
                {sube.SubeAdi}
              </label>
            ))}
          </div>
        </FormField>
      </div>

      <div className="ax-form-actions">
        <Button type="submit" variant="primary" loading={props.kaydediliyor}>
          Kaydet
        </Button>
        <Button type="button" variant="secondary" onClick={props.onIptal}>
          İptal
        </Button>
      </div>
    </form>
  )
}

export type { FirmaKullanici }
export default KullaniciForm

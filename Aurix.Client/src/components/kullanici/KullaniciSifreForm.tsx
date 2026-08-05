import type { FormEvent } from 'react'
import { Button, FormField, Input } from '../ui'
import type { FirmaKullanici } from '../../models/FirmaAyarlar'

type Props = {
  kullanici: FirmaKullanici
  yeniSifre: string
  kaydediliyor: boolean
  onYeniSifre: (v: string) => void
  onSubmit: (e: FormEvent) => void
  onIptal: () => void
}

function KullaniciSifreForm({
  kullanici,
  yeniSifre,
  kaydediliyor,
  onYeniSifre,
  onSubmit,
  onIptal,
}: Props) {
  return (
    <form className="ax-form-card" onSubmit={onSubmit}>
      <h3 className="ax-form-card__title">Şifre Değiştir — {kullanici.AdSoyad}</h3>
      <p className="ax-text-muted">
        Yeni şifre en az 8 karakter olmalı; büyük harf, küçük harf ve rakam içermelidir.
      </p>
      <FormField label="Yeni Şifre" htmlFor="yeniSifre" zorunluMu>
        <Input
          id="yeniSifre"
          type="password"
          value={yeniSifre}
          onChange={(e) => onYeniSifre(e.target.value)}
          required
          minLength={8}
          autoComplete="new-password"
        />
      </FormField>
      <div className="ax-form-actions">
        <Button type="submit" variant="primary" loading={kaydediliyor}>
          Kaydet
        </Button>
        <Button type="button" variant="secondary" onClick={onIptal}>
          İptal
        </Button>
      </div>
    </form>
  )
}

export default KullaniciSifreForm

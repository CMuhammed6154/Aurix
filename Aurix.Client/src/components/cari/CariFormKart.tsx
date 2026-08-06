import type { FormEvent } from 'react'
import { Button, FormField, Input, Select, Textarea, Loading } from '../ui'
import type { SelectOption } from '../ui'
import { sinifBirlestir } from '../../utils/sinifBirlestir'
import type { CariFormSekme, CariOlustur } from '../../models/Cari'
import {
  CARI_FORM_SEKMELER,
  CARI_TIPLERI,
} from '../../models/Cari'

type Props = {
  baslik: string
  form: CariOlustur
  cariNo?: string
  duzenlemeMi?: boolean
  sekme: CariFormSekme
  onSekme: (s: CariFormSekme) => void
  yukleniyor?: boolean
  kaydediliyor: boolean
  hata: string
  onAlan: <K extends keyof CariOlustur>(alan: K, deger: CariOlustur[K]) => void
  onSubmit: (e: FormEvent) => void
  onIptal: () => void
}

const tipSecenekleri: SelectOption[] = CARI_TIPLERI.map((t) => ({
  value: t.deger,
  label: t.etiket,
}))

function CariFormKart({
  baslik,
  form,
  cariNo,
  duzenlemeMi,
  sekme,
  onSekme,
  yukleniyor,
  kaydediliyor,
  hata,
  onAlan,
  onSubmit,
  onIptal,
}: Props) {
  if (yukleniyor) {
    return <Loading metin="Form yükleniyor…" />
  }

  const kisiMi = form.CariTipi === 'Kisi'
  const firmaMi = form.CariTipi === 'Firma'

  return (
    <form className="ax-form-card" onSubmit={onSubmit}>
      <h2>{baslik}</h2>
      {hata && <div className="hata">{hata}</div>}

      <div className="ax-tabs" role="tablist" style={{ marginBottom: '1rem' }}>
        {CARI_FORM_SEKMELER.map((s) => (
          <button
            key={s.id}
            type="button"
            role="tab"
            aria-selected={sekme === s.id}
            className={sinifBirlestir('ax-tabs__btn', sekme === s.id && 'ax-tabs__btn--active')}
            onClick={() => onSekme(s.id)}
          >
            {s.etiket}
          </button>
        ))}
      </div>

      {sekme === 'genel' && (
        <div className="ax-form-grid">
          <FormField label="Cari No" htmlFor="cariNo" aciklama="Sistem tarafından otomatik üretilir">
            <Input
              id="cariNo"
              value={duzenlemeMi ? cariNo ?? '' : 'Kaydedince atanacak'}
              readOnly
              disabled
            />
          </FormField>
          <FormField label="Cari Tipi" htmlFor="cariTipi" zorunluMu>
            <Select
              id="cariTipi"
              options={tipSecenekleri}
              value={form.CariTipi}
              onChange={(e) => onAlan('CariTipi', e.target.value)}
            />
          </FormField>

          {kisiMi && (
            <FormField label="Ad Soyad" htmlFor="cariAdSoyad" zorunluMu className="ax-field--full">
              <Input
                id="cariAdSoyad"
                value={form.AdSoyad ?? ''}
                onChange={(e) => onAlan('AdSoyad', e.target.value)}
                required
                maxLength={150}
              />
            </FormField>
          )}

          {firmaMi && (
            <>
              <FormField label="Firma Adı" htmlFor="cariFirmaAdi" zorunluMu>
                <Input
                  id="cariFirmaAdi"
                  value={form.FirmaAdi ?? ''}
                  onChange={(e) => onAlan('FirmaAdi', e.target.value)}
                  required
                  maxLength={250}
                />
              </FormField>
              <FormField label="Ünvan" htmlFor="cariUnvan" aciklama="Resmi ünvan (opsiyonel)">
                <Input
                  id="cariUnvan"
                  value={form.Unvan ?? ''}
                  onChange={(e) => onAlan('Unvan', e.target.value)}
                  maxLength={250}
                />
              </FormField>
            </>
          )}

          <FormField label="Kısa Ad" htmlFor="cariKisaAdi" aciklama="Listeleme için kısa isim">
            <Input
              id="cariKisaAdi"
              value={form.KisaAdi ?? ''}
              onChange={(e) => onAlan('KisaAdi', e.target.value)}
              maxLength={100}
            />
          </FormField>
          <FormField label="Cari Grubu" htmlFor="cariGrubu">
            <Input
              id="cariGrubu"
              value={form.CariGrubu ?? ''}
              onChange={(e) => onAlan('CariGrubu', e.target.value)}
              maxLength={100}
              placeholder="Örn. Toptan, Perakende"
            />
          </FormField>
          <FormField label="Özel Kod 1" htmlFor="ozelKod1">
            <Input
              id="ozelKod1"
              value={form.OzelKod1 ?? ''}
              onChange={(e) => onAlan('OzelKod1', e.target.value)}
              maxLength={50}
            />
          </FormField>
          <FormField label="Özel Kod 2" htmlFor="ozelKod2">
            <Input
              id="ozelKod2"
              value={form.OzelKod2 ?? ''}
              onChange={(e) => onAlan('OzelKod2', e.target.value)}
              maxLength={50}
            />
          </FormField>
          <FormField label="Risk Limiti" htmlFor="riskLimiti">
            <Input
              id="riskLimiti"
              type="number"
              min={0}
              step="0.01"
              value={form.RiskLimiti ?? ''}
              onChange={(e) =>
                onAlan('RiskLimiti', e.target.value === '' ? null : Number(e.target.value))
              }
            />
          </FormField>
          <FormField label="Vade (gün)" htmlFor="vadeGun">
            <Input
              id="vadeGun"
              type="number"
              min={0}
              max={3650}
              value={form.VadeGun ?? ''}
              onChange={(e) =>
                onAlan('VadeGun', e.target.value === '' ? null : Number(e.target.value))
              }
            />
          </FormField>
          <FormField label="Açıklama" htmlFor="cariAciklama" className="ax-field--full">
            <Textarea
              id="cariAciklama"
              value={form.Aciklama ?? ''}
              onChange={(e) => onAlan('Aciklama', e.target.value)}
              rows={3}
            />
          </FormField>
        </div>
      )}

      {sekme === 'vergi' && (
        <div className="ax-form-grid">
          <FormField label="Vergi Dairesi" htmlFor="vergiDairesi">
            <Input
              id="vergiDairesi"
              value={form.VergiDairesi ?? ''}
              onChange={(e) => onAlan('VergiDairesi', e.target.value)}
              maxLength={150}
            />
          </FormField>
          {firmaMi && (
            <FormField label="Vergi No" htmlFor="vergiNo" aciklama="10 veya 11 hane">
              <Input
                id="vergiNo"
                value={form.VergiNumarasi ?? ''}
                onChange={(e) => onAlan('VergiNumarasi', e.target.value)}
                maxLength={11}
                inputMode="numeric"
              />
            </FormField>
          )}
          {kisiMi && (
            <FormField label="TC Kimlik No" htmlFor="tcKimlikNo">
              <Input
                id="tcKimlikNo"
                value={form.TcKimlikNo ?? ''}
                onChange={(e) => onAlan('TcKimlikNo', e.target.value)}
                maxLength={11}
                inputMode="numeric"
              />
            </FormField>
          )}
        </div>
      )}

      {sekme === 'iletisim' && (
        <div className="ax-form-grid">
          <FormField label="Telefon" htmlFor="cariTelefon">
            <Input
              id="cariTelefon"
              value={form.Telefon ?? ''}
              onChange={(e) => onAlan('Telefon', e.target.value)}
              maxLength={50}
            />
          </FormField>
          <FormField label="Telefon 2" htmlFor="cariTelefon2">
            <Input
              id="cariTelefon2"
              value={form.Telefon2 ?? ''}
              onChange={(e) => onAlan('Telefon2', e.target.value)}
              maxLength={50}
            />
          </FormField>
          <FormField label="E-posta" htmlFor="cariEmail">
            <Input
              id="cariEmail"
              type="email"
              value={form.Email ?? ''}
              onChange={(e) => onAlan('Email', e.target.value)}
              maxLength={200}
            />
          </FormField>
          <FormField label="Web Sitesi" htmlFor="webSitesi">
            <Input
              id="webSitesi"
              value={form.WebSitesi ?? ''}
              onChange={(e) => onAlan('WebSitesi', e.target.value)}
              maxLength={250}
              placeholder="https://"
            />
          </FormField>
        </div>
      )}

      <div className="ax-form-actions">
        <Button type="button" variant="outline" onClick={onIptal} disabled={kaydediliyor}>
          İptal
        </Button>
        <Button type="submit" variant="primary" disabled={kaydediliyor}>
          {kaydediliyor ? 'Kaydediliyor…' : 'Kaydet'}
        </Button>
      </div>
    </form>
  )
}

export default CariFormKart

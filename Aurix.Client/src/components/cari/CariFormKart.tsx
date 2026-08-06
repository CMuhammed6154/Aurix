import type { FormEvent } from 'react'
import { Button, FormField, Input, Select, Textarea, Loading } from '../ui'
import type { SelectOption } from '../ui'
import type { CariOlustur } from '../../models/Cari'
import { CARI_TIPLERI } from '../../models/Cari'

type Props = {
  baslik: string
  form: CariOlustur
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

  return (
    <form className="ax-form-card" onSubmit={onSubmit}>
      <h2>{baslik}</h2>
      {hata && <div className="hata">{hata}</div>}
      <div className="ax-form-grid">
        <FormField label="Cari Kodu" htmlFor="cariKodu" zorunluMu>
          <Input
            id="cariKodu"
            value={form.CariKodu}
            onChange={(e) => onAlan('CariKodu', e.target.value)}
            required
            maxLength={50}
          />
        </FormField>
        <FormField label="Ünvan" htmlFor="cariUnvan" zorunluMu>
          <Input
            id="cariUnvan"
            value={form.Unvan}
            onChange={(e) => onAlan('Unvan', e.target.value)}
            required
            maxLength={250}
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
        <FormField label="Vergi Dairesi" htmlFor="vergiDairesi">
          <Input
            id="vergiDairesi"
            value={form.VergiDairesi ?? ''}
            onChange={(e) => onAlan('VergiDairesi', e.target.value)}
            maxLength={150}
          />
        </FormField>
        <FormField label="Vergi Numarası" htmlFor="vergiNo">
          <Input
            id="vergiNo"
            value={form.VergiNumarasi ?? ''}
            onChange={(e) => onAlan('VergiNumarasi', e.target.value)}
            maxLength={50}
          />
        </FormField>
        <FormField label="Telefon" htmlFor="cariTelefon">
          <Input
            id="cariTelefon"
            value={form.Telefon ?? ''}
            onChange={(e) => onAlan('Telefon', e.target.value)}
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
        <FormField label="Açıklama" htmlFor="cariAciklama" className="ax-field--full">
          <Textarea
            id="cariAciklama"
            value={form.Aciklama ?? ''}
            onChange={(e) => onAlan('Aciklama', e.target.value)}
            rows={3}
          />
        </FormField>
      </div>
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

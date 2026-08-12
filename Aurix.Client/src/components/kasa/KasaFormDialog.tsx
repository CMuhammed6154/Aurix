import { Dialog, FormField, Input, Select, Textarea } from '../ui'
import type { SelectOption } from '../ui'
import type { FirmaSubeOzet } from '../../models/FirmaOturum'
import { KASA_PARA_BIRIMLERI } from '../../models/Kasa'

export type KasaFormState = {
  Id?: number
  SubeId: number | ''
  KasaAdi: string
  KasaKodu: string
  ParaBirimi: string
  Aciklama: string
  AktifMi: boolean
}

type Props = {
  acik: boolean
  form: KasaFormState
  subeler: FirmaSubeOzet[]
  kaydediliyor: boolean
  hata: string
  alanHatalari: Record<string, string>
  onAlan: <K extends keyof KasaFormState>(alan: K, deger: KasaFormState[K]) => void
  onKaydet: () => void
  onKapat: () => void
}

function KasaFormDialog({
  acik,
  form,
  subeler,
  kaydediliyor,
  hata,
  alanHatalari,
  onAlan,
  onKaydet,
  onKapat,
}: Props) {
  const duzenleme = form.Id != null && form.Id > 0
  const subeSecenekleri: SelectOption[] = [
    { value: '', label: 'Şube seçin' },
    ...subeler.map((s) => ({ value: String(s.SubeId), label: s.SubeAdi })),
  ]
  const pbSecenekleri: SelectOption[] = KASA_PARA_BIRIMLERI.map((p) => ({ value: p, label: p }))
  const durumSecenekleri: SelectOption[] = [
    { value: 'true', label: 'Aktif' },
    { value: 'false', label: 'Pasif' },
  ]

  return (
    <Dialog
      acik={acik}
      onKapat={onKapat}
      baslik={duzenleme ? 'Kasa Düzenle' : 'Yeni Kasa'}
      boyut="md"
      onKaydet={onKaydet}
      kaydetMetin="Kaydet"
      kaydediliyorMu={kaydediliyor}
      kapatmaEngelliMi={kaydediliyor}
    >
      <div className="ax-form-card">
        {hata ? <div className="hata">{hata}</div> : null}
        <FormField label="Şube" htmlFor="kasaSube" zorunluMu hata={alanHatalari.SubeId}>
          <Select
            id="kasaSube"
            options={subeSecenekleri}
            value={form.SubeId === '' ? '' : String(form.SubeId)}
            onChange={(e) => onAlan('SubeId', e.target.value ? Number(e.target.value) : '')}
            disabled={duzenleme}
          />
        </FormField>
        <FormField label="Kasa Adı" htmlFor="kasaAdi" zorunluMu hata={alanHatalari.KasaAdi}>
          <Input
            id="kasaAdi"
            value={form.KasaAdi}
            onChange={(e) => onAlan('KasaAdi', e.target.value)}
          />
        </FormField>
        <FormField label="Kasa Kodu" htmlFor="kasaKodu" zorunluMu hata={alanHatalari.KasaKodu}>
          <Input
            id="kasaKodu"
            value={form.KasaKodu}
            onChange={(e) => onAlan('KasaKodu', e.target.value.toUpperCase())}
          />
        </FormField>
        <FormField label="Para Birimi" htmlFor="kasaPb" zorunluMu hata={alanHatalari.ParaBirimi}>
          <Select
            id="kasaPb"
            options={pbSecenekleri}
            value={form.ParaBirimi}
            onChange={(e) => onAlan('ParaBirimi', e.target.value)}
            disabled={duzenleme}
          />
        </FormField>
        <FormField label="Açıklama" htmlFor="kasaAciklama" hata={alanHatalari.Aciklama}>
          <Textarea
            id="kasaAciklama"
            value={form.Aciklama}
            onChange={(e) => onAlan('Aciklama', e.target.value)}
            rows={3}
          />
        </FormField>
        {duzenleme ? (
          <FormField label="Durum" htmlFor="kasaDurum">
            <Select
              id="kasaDurum"
              options={durumSecenekleri}
              value={form.AktifMi ? 'true' : 'false'}
              onChange={(e) => onAlan('AktifMi', e.target.value === 'true')}
            />
          </FormField>
        ) : null}
      </div>
    </Dialog>
  )
}

export default KasaFormDialog

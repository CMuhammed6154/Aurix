import { Dialog, FormField, Input, Select, Textarea } from '../ui'
import type { SelectOption } from '../ui'
import type { FirmaSubeOzet } from '../../models/FirmaOturum'
import { BANKA_PARA_BIRIMLERI } from '../../models/Banka'

export type BankaFormState = {
  Id?: number
  SubeId: number | ''
  BankaAdi: string
  BankaSubeAdi: string
  BankaSubeKodu: string
  HesapAdi: string
  Iban: string
  HesapNo: string
  ParaBirimi: string
  Aciklama: string
  AktifMi: boolean
}

type Props = {
  acik: boolean
  form: BankaFormState
  subeler: FirmaSubeOzet[]
  kaydediliyor: boolean
  hata: string
  alanHatalari: Record<string, string>
  onAlan: <K extends keyof BankaFormState>(alan: K, deger: BankaFormState[K]) => void
  onKaydet: () => void
  onKapat: () => void
}

function BankaFormDialog({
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
  const pbSecenekleri: SelectOption[] = BANKA_PARA_BIRIMLERI.map((p) => ({ value: p, label: p }))
  const durumSecenekleri: SelectOption[] = [
    { value: 'true', label: 'Aktif' },
    { value: 'false', label: 'Pasif' },
  ]

  return (
    <Dialog
      acik={acik}
      onKapat={onKapat}
      baslik={duzenleme ? 'Banka Hesabı Düzenle' : 'Yeni Banka Hesabı'}
      boyut="md"
      onKaydet={onKaydet}
      kaydetMetin="Kaydet"
      kaydediliyorMu={kaydediliyor}
      kapatmaEngelliMi={kaydediliyor}
    >
      <div className="ax-form-card">
        {hata ? <div className="hata">{hata}</div> : null}
        <FormField label="Şube" htmlFor="bankaSube" zorunluMu hata={alanHatalari.SubeId}>
          <Select
            id="bankaSube"
            options={subeSecenekleri}
            value={form.SubeId === '' ? '' : String(form.SubeId)}
            onChange={(e) => onAlan('SubeId', e.target.value ? Number(e.target.value) : '')}
            disabled={duzenleme}
          />
        </FormField>
        <FormField label="Banka Adı" htmlFor="bankaAdi" zorunluMu hata={alanHatalari.BankaAdi}>
          <Input
            id="bankaAdi"
            value={form.BankaAdi}
            onChange={(e) => onAlan('BankaAdi', e.target.value)}
          />
        </FormField>
        <FormField label="Şube Adı" htmlFor="bankaSubeAdi" hata={alanHatalari.BankaSubeAdi}>
          <Input
            id="bankaSubeAdi"
            value={form.BankaSubeAdi}
            onChange={(e) => onAlan('BankaSubeAdi', e.target.value)}
          />
        </FormField>
        <FormField label="Şube Kodu" htmlFor="bankaSubeKodu" hata={alanHatalari.BankaSubeKodu}>
          <Input
            id="bankaSubeKodu"
            value={form.BankaSubeKodu}
            onChange={(e) => onAlan('BankaSubeKodu', e.target.value)}
          />
        </FormField>
        <FormField label="Hesap Adı" htmlFor="bankaHesapAdi" zorunluMu hata={alanHatalari.HesapAdi}>
          <Input
            id="bankaHesapAdi"
            value={form.HesapAdi}
            onChange={(e) => onAlan('HesapAdi', e.target.value)}
          />
        </FormField>
        <FormField label="IBAN" htmlFor="bankaIban" zorunluMu hata={alanHatalari.Iban}>
          <Input
            id="bankaIban"
            value={form.Iban}
            onChange={(e) => onAlan('Iban', e.target.value.toUpperCase())}
            placeholder="TR.. .... .... .... .... .... .."
          />
        </FormField>
        <FormField label="Hesap No" htmlFor="bankaHesapNo" hata={alanHatalari.HesapNo}>
          <Input
            id="bankaHesapNo"
            value={form.HesapNo}
            onChange={(e) => onAlan('HesapNo', e.target.value)}
          />
        </FormField>
        <FormField label="Para Birimi" htmlFor="bankaPb" zorunluMu hata={alanHatalari.ParaBirimi}>
          <Select
            id="bankaPb"
            options={pbSecenekleri}
            value={form.ParaBirimi}
            onChange={(e) => onAlan('ParaBirimi', e.target.value)}
            disabled={duzenleme}
          />
        </FormField>
        <FormField label="Açıklama" htmlFor="bankaAciklama" hata={alanHatalari.Aciklama}>
          <Textarea
            id="bankaAciklama"
            value={form.Aciklama}
            onChange={(e) => onAlan('Aciklama', e.target.value)}
            rows={3}
          />
        </FormField>
        {duzenleme ? (
          <FormField label="Durum" htmlFor="bankaDurum">
            <Select
              id="bankaDurum"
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

export default BankaFormDialog

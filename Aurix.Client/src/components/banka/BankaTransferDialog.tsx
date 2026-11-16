import { DatePicker, Dialog, FormField, Input, Select, Textarea } from '../ui'
import type { SelectOption } from '../ui'
import type { BankaHesapListe } from '../../models/Banka'

export type BankaTransferFormState = {
  KaynakHesapId: number | ''
  HedefHesapId: number | ''
  Tutar: string
  HareketTarihi: string
  Aciklama: string
}

type Props = {
  acik: boolean
  form: BankaTransferFormState
  hesaplar: BankaHesapListe[]
  kaydediliyor: boolean
  hata: string
  alanHatalari: Record<string, string>
  onAlan: <K extends keyof BankaTransferFormState>(
    alan: K,
    deger: BankaTransferFormState[K],
  ) => void
  onKaydet: () => void
  onKapat: () => void
}

function BankaTransferDialog({
  acik,
  form,
  hesaplar,
  kaydediliyor,
  hata,
  alanHatalari,
  onAlan,
  onKaydet,
  onKapat,
}: Props) {
  const aktif = hesaplar.filter((h) => h.AktifMi)
  const hesapSecenekleri: SelectOption[] = [
    { value: '', label: 'Hesap seçin' },
    ...aktif.map((h) => ({
      value: String(h.Id),
      label: `${h.BankaAdi} — ${h.HesapAdi} (${h.ParaBirimi})`,
    })),
  ]
  const kaynak = aktif.find((h) => h.Id === form.KaynakHesapId)

  return (
    <Dialog
      acik={acik}
      onKapat={onKapat}
      baslik="Banka Transferi"
      boyut="md"
      onKaydet={onKaydet}
      kaydetMetin="Transfer Yap"
      kaydediliyorMu={kaydediliyor}
      kapatmaEngelliMi={kaydediliyor}
    >
      <div className="ax-form-card">
        {hata ? <div className="hata">{hata}</div> : null}
        <FormField
          label="Kaynak Hesap"
          htmlFor="trKaynak"
          zorunluMu
          hata={alanHatalari.KaynakHesapId}
        >
          <Select
            id="trKaynak"
            options={hesapSecenekleri}
            value={form.KaynakHesapId === '' ? '' : String(form.KaynakHesapId)}
            onChange={(e) =>
              onAlan('KaynakHesapId', e.target.value ? Number(e.target.value) : '')
            }
          />
        </FormField>
        {kaynak ? (
          <p className="ax-muted">
            Kaynak bakiye:{' '}
            {kaynak.Bakiye.toLocaleString('tr-TR', { minimumFractionDigits: 2 })}{' '}
            {kaynak.ParaBirimi}
          </p>
        ) : null}
        <FormField
          label="Hedef Hesap"
          htmlFor="trHedef"
          zorunluMu
          hata={alanHatalari.HedefHesapId}
        >
          <Select
            id="trHedef"
            options={hesapSecenekleri}
            value={form.HedefHesapId === '' ? '' : String(form.HedefHesapId)}
            onChange={(e) =>
              onAlan('HedefHesapId', e.target.value ? Number(e.target.value) : '')
            }
          />
        </FormField>
        <FormField label="Tutar" htmlFor="trTutar" zorunluMu hata={alanHatalari.Tutar}>
          <Input
            id="trTutar"
            type="number"
            min={0}
            step="0.01"
            value={form.Tutar}
            onChange={(e) => onAlan('Tutar', e.target.value)}
          />
        </FormField>
        <FormField
          label="Tarih"
          htmlFor="trTarih"
          zorunluMu
          hata={alanHatalari.HareketTarihi}
        >
          <DatePicker
            id="trTarih"
            value={form.HareketTarihi}
            onChange={(e) => onAlan('HareketTarihi', e.target.value)}
          />
        </FormField>
        <FormField label="Açıklama" htmlFor="trAciklama">
          <Textarea
            id="trAciklama"
            value={form.Aciklama}
            onChange={(e) => onAlan('Aciklama', e.target.value)}
            rows={3}
          />
        </FormField>
      </div>
    </Dialog>
  )
}

export default BankaTransferDialog

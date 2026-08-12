import { DatePicker, Dialog, FormField, Input, Select, Textarea } from '../ui'
import type { SelectOption } from '../ui'
import type { KasaListe } from '../../models/Kasa'

export type KasaTransferFormState = {
  KaynakKasaId: number | ''
  HedefKasaId: number | ''
  Tutar: string
  HareketTarihi: string
  Aciklama: string
}

type Props = {
  acik: boolean
  form: KasaTransferFormState
  kasalar: KasaListe[]
  kaydediliyor: boolean
  hata: string
  alanHatalari: Record<string, string>
  onAlan: <K extends keyof KasaTransferFormState>(
    alan: K,
    deger: KasaTransferFormState[K],
  ) => void
  onKaydet: () => void
  onKapat: () => void
}

function KasaTransferDialog({
  acik,
  form,
  kasalar,
  kaydediliyor,
  hata,
  alanHatalari,
  onAlan,
  onKaydet,
  onKapat,
}: Props) {
  const aktif = kasalar.filter((k) => k.AktifMi)
  const kasaSecenekleri: SelectOption[] = [
    { value: '', label: 'Kasa seçin' },
    ...aktif.map((k) => ({
      value: String(k.Id),
      label: `${k.KasaKodu} — ${k.KasaAdi} (${k.ParaBirimi})`,
    })),
  ]
  const kaynak = aktif.find((k) => k.Id === form.KaynakKasaId)

  return (
    <Dialog
      acik={acik}
      onKapat={onKapat}
      baslik="Kasa Transferi"
      boyut="md"
      onKaydet={onKaydet}
      kaydetMetin="Transfer Yap"
      kaydediliyorMu={kaydediliyor}
      kapatmaEngelliMi={kaydediliyor}
    >
      <div className="ax-form-card">
        {hata ? <div className="hata">{hata}</div> : null}
        <FormField
          label="Kaynak Kasa"
          htmlFor="trKaynak"
          zorunluMu
          hata={alanHatalari.KaynakKasaId}
        >
          <Select
            id="trKaynak"
            options={kasaSecenekleri}
            value={form.KaynakKasaId === '' ? '' : String(form.KaynakKasaId)}
            onChange={(e) =>
              onAlan('KaynakKasaId', e.target.value ? Number(e.target.value) : '')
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
          label="Hedef Kasa"
          htmlFor="trHedef"
          zorunluMu
          hata={alanHatalari.HedefKasaId}
        >
          <Select
            id="trHedef"
            options={kasaSecenekleri}
            value={form.HedefKasaId === '' ? '' : String(form.HedefKasaId)}
            onChange={(e) =>
              onAlan('HedefKasaId', e.target.value ? Number(e.target.value) : '')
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

export default KasaTransferDialog
